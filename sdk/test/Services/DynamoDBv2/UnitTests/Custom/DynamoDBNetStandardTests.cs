#if !NETFRAMEWORK
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.IO.Hashing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AWSSDK.UnitTests.DynamoDBv2
{
    [TestClass]
    public class DynamoDBNetStandardTests
    {
        [TestMethod]
        [TestCategory("DynamoDBv2.Model.AttributeValue")]
        public void AttributeValueIsBOOLSetTest()
        {
            var boolAV = new AttributeValue();
            Assert.IsFalse(boolAV.IsBOOLSet);
            Assert.IsFalse(boolAV.BOOL.HasValue);

            boolAV.BOOL = false;
            Assert.IsTrue(boolAV.IsBOOLSet);
            Assert.IsFalse(boolAV.BOOL.Value);

            boolAV.BOOL = true;
            Assert.IsTrue(boolAV.IsBOOLSet);
            Assert.IsTrue(boolAV.BOOL.Value);

            boolAV.IsBOOLSet = true;
            Assert.IsTrue(boolAV.IsBOOLSet);
            Assert.IsTrue(boolAV.BOOL.Value);

            boolAV.IsBOOLSet = false;
            Assert.IsFalse(boolAV.IsBOOLSet);
            Assert.IsFalse(boolAV.BOOL.HasValue);
        }

        [TestMethod]
        [TestCategory("DynamoDBv2")]
        public void TestMockingTableClient_LoadTable_Throws()
        {
            var mockClient = new Mock<IAmazonDynamoDB>();
            mockClient.Setup(x => x.Config).Returns(new AmazonDynamoDBConfig());

            Assert.ThrowsExactly<InvalidOperationException>(() => Table.LoadTable(mockClient.Object, "TestTable"));
        }

        [TestMethod]
        [TestCategory("DynamoDBv2")]
        public async Task GzipResponsesAreRequestedAndDecompressed()
        {
            // The item is sized so that the JSON ends exactly at the end of the reader's 4096-byte buffer. The reader
            // then never asks for more, and the gzip trailer is still unread when the CRC is validated.
            const string itemStart = "{\"Item\":{\"Id\":{\"S\":\"", itemEnd = "\"}}}";
            var id = new string('a', 4096 - itemStart.Length - itemEnd.Length);
            var item = itemStart + id + itemEnd;

            var handler = new GzipHttpMessageHandler();
            var config = new AmazonDynamoDBConfig
            {
                ServiceURL = "http://localhost",
                MaxErrorRetry = 1,
                ResignRetries = true,
                HttpClientFactory = new GzipHttpClientFactory(handler)
            };
            using var client = new AmazonDynamoDBClient(new BasicAWSCredentials("ACCESS", "SECRET"), config);
            var request = new GetItemRequest("table", new Dictionary<string, AttributeValue> { ["Id"] = new AttributeValue(id) });

            handler.Enqueue(HttpStatusCode.InternalServerError, "{\"__type\":\"InternalServerError\"}");
            handler.Enqueue(HttpStatusCode.OK, item);
            Assert.AreEqual(id, (await client.GetItemAsync(request)).Item["Id"].S);

            handler.Enqueue(HttpStatusCode.BadRequest, "{\"__type\":\"ResourceNotFoundException\",\"message\":\"No table\"}");
            var notFound = await Assert.ThrowsExactlyAsync<ResourceNotFoundException>(() => client.GetItemAsync(request));
            Assert.AreEqual("No table", notFound.Message);

            handler.Enqueue(HttpStatusCode.OK, item, crcOffset: 1);
            handler.Enqueue(HttpStatusCode.OK, item, crcOffset: 1);
            await Assert.ThrowsExactlyAsync<IOException>(() => client.GetItemAsync(request));

            Assert.AreEqual(5, handler.Requests.Count);
            foreach (var sent in handler.Requests)
            {
                Assert.AreEqual("gzip", sent.AcceptEncoding);
                Assert.IsFalse(sent.Authorization.Contains("accept-encoding"), "A proxy may rewrite Accept-Encoding, so it must not be signed.");
            }

            config.EnableResponseCompression = false;
            using var uncompressedClient = new AmazonDynamoDBClient(new BasicAWSCredentials("ACCESS", "SECRET"), config);
            handler.Enqueue(HttpStatusCode.OK, item);
            Assert.AreEqual(id, (await uncompressedClient.GetItemAsync(request)).Item["Id"].S);
            Assert.AreEqual("", handler.Requests.Last().AcceptEncoding);
        }

        private class GzipHttpClientFactory : HttpClientFactory
        {
            private readonly HttpMessageHandler _handler;

            public GzipHttpClientFactory(HttpMessageHandler handler) => _handler = handler;

            public override HttpClient CreateHttpClient(IClientConfig clientConfig) => new HttpClient(_handler, disposeHandler: false);
        }

        /// <summary>
        /// Returns the queued responses, compressed if the request asks for gzip.
        /// </summary>
        private class GzipHttpMessageHandler : HttpMessageHandler
        {
            private readonly Queue<(HttpStatusCode StatusCode, string Json, uint CrcOffset)> _responses = new Queue<(HttpStatusCode, string, uint)>();

            public List<(string AcceptEncoding, string Authorization)> Requests { get; } = new List<(string, string)>();

            public void Enqueue(HttpStatusCode statusCode, string json, uint crcOffset = 0) => _responses.Enqueue((statusCode, json, crcOffset));

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var acceptEncoding = request.Headers.AcceptEncoding.ToString();
                Requests.Add((acceptEncoding, request.Headers.GetValues("Authorization").Single()));

                var (statusCode, json, crcOffset) = _responses.Dequeue();
                var body = Encoding.UTF8.GetBytes(json);
                if (acceptEncoding == "gzip")
                {
                    var compressed = new MemoryStream();
                    using (var gzip = new GZipStream(compressed, CompressionMode.Compress, leaveOpen: true))
                    {
                        gzip.Write(body);
                    }
                    body = compressed.ToArray();
                }

                var response = new HttpResponseMessage(statusCode) { Content = new StreamContent(new OneByteReadStream(body)) };
                response.Content.Headers.ContentLength = body.Length;
                if (acceptEncoding == "gzip")
                    response.Content.Headers.ContentEncoding.Add("gzip");
                response.Headers.Add("x-amz-crc32", (Crc32.HashToUInt32(body) + crcOffset).ToString());
                return Task.FromResult(response);
            }
        }

        private class OneByteReadStream : MemoryStream
        {
            public OneByteReadStream(byte[] content) : base(content) { }

            public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 1));

            public override int Read(Span<byte> buffer) => base.Read(buffer.Slice(0, Math.Min(buffer.Length, 1)));
        }
    }
}
#endif

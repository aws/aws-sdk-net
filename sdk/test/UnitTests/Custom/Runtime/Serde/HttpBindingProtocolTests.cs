/*
 * Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AWSSDK_DotNet.UnitTests.TestTools;
using Amazon.Runtime;
using Amazon.Runtime.Documents;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Serde;
using Amazon.Runtime.Serde.Internal;
using Amazon.Runtime.Serde.Internal.HttpBindings;
using Amazon.Runtime.Serde.Protocols;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// The request side of <see cref="HttpBindingProtocol"/> on hand-built schemas. The Smithy protocol tests (RestJsonProtocol)
    /// run the common cases; these cover what they don't reach: unset and required members, precedence, the content type
    /// and payload rules, and the operation flags.
    /// </summary>
    [TestClass]
    public class HttpBindingProtocolTests
    {
        private static readonly RestJson1Protocol Protocol = new RestJson1Protocol();

        private static readonly ServiceSchema Service = new ServiceSchema("TestService", "com.example")
        {
            Version = "2020-01-01",
            ServiceName = "Amazon.TestService",
            CreateServiceException = response => new AmazonServiceException(response.Message, response.InnerException, response.Type, response.Code, response.RequestId, response.StatusCode),
        };

        private sealed class Input : AmazonWebServiceRequest, ISerializableStruct, ITraitMemberValues
        {
            private readonly StructureSchema _schema;
            private readonly Action<ShapeWriter> _write;
            private readonly Func<int, string> _values;

            public Input(StructureSchema schema, Action<ShapeWriter> write, Func<int, string> values = null)
            {
                _schema = schema;
                _write = write;
                _values = values;
            }

            string ITraitMemberValues.GetTraitMemberValue(int index) => _values?.Invoke(index);

            StructureSchema ISerializableStruct.Schema => _schema;
            void ISerializableStruct.Write(ShapeWriter writer) => _write(writer);
            void ISerializableStruct.ReadMember(int index, ShapeReader reader) { }
        }

        private static IRequest Marshall(string method, string uri, StructureSchema shape, Action<ShapeWriter> write)
        {
            var operation = new OperationSchema("TestOperation")
            {
                Service = Service,
                Input = shape,
                Http = new HttpTrait(method, uri),
            };
            return Protocol.Marshall(operation, new Input(shape, write));
        }

        private static IRequest MarshallWith(OperationSchema operation, Action<ShapeWriter> write, Func<int, string> values = null)
        {
            return Protocol.Marshall(operation, new Input(operation.Input, write, values));
        }

        private static string Body(IRequest request)
        {
            if (request.Content != null)
                return Encoding.UTF8.GetString(request.Content);
            if (request.ContentStream == null)
                return null;
            using (var copy = new MemoryStream())
            {
                request.ContentStream.CopyTo(copy);
                return Encoding.UTF8.GetString(copy.ToArray());
            }
        }

        private static List<string> Query(IRequest request) =>
            request.ParameterCollection.GetSortedParametersList().Select(p => p.Key + "=" + p.Value).ToList();

#if NET8_0_OR_GREATER
        [TestMethod]
        [DataRow(1)]
        [DataRow(40)]
        public void TheHeaderDictionaryLeavesRoomForPipelineHeaders(int modeledHeaders)
        {
            var shape = new StructureSchema("Input")
            {
                Members = Enumerable.Range(0, modeledHeaders).Select(i =>
                    new MemberSchema($"Header{i}", Prelude.String) { Http = new() { Header = $"x-modeled-{i}" } }).ToArray(),
            };

            using var request = Marshall("PUT", "/", shape, writer =>
            {
                for (int i = 0; i < shape.MemberCount; i++)
                    writer.WriteString(shape.Member(i), "value");
            });
            var headers = (Dictionary<string, string>)request.Headers;
            var capacity = headers.EnsureCapacity(0);
            for (int i = 0; i < 8; i++)
                headers.Add($"x-pipeline-{i}", "value");

            Assert.AreEqual(capacity, headers.EnsureCapacity(0));
        }
#endif

        // Labels

        [TestMethod]
        public void LabelsFillThePathResourcesAndAGreedyOneLosesItsLeadingSlash()
        {
            var shape = new StructureSchema("Input")
            {
                Members =
                [
                    new MemberSchema("Id", Prelude.String) { Required = true, Http = new() { Label = true } },
                    new MemberSchema("Key", Prelude.String) { Required = true, Http = new() { Label = true } },
                    new MemberSchema("When", Prelude.Timestamp) { Required = true, Http = new() { Label = true } },
                    new MemberSchema("Num", Prelude.Integer) { Required = true, Http = new() { Label = true } },
                ],
            };

            using (var request = Marshall("GET", "/a/{Id}/b/{Key+}/{When}/{Num}", shape, w =>
            {
                w.WriteString(shape.Member(0), "i d");
                w.WriteString(shape.Member(1), "/x/y");
                w.WriteTimestamp(shape.Member(2), new DateTime(2019, 12, 16, 23, 48, 18, 500, DateTimeKind.Utc));
                w.WriteInteger(shape.Member(3), -4);
            }))
            {
                Assert.AreEqual("GET", request.HttpMethod);
                Assert.AreEqual("/a/{Id}/b/{Key+}/{When}/{Num}", request.ResourcePath);
                Assert.AreEqual("i d", request.PathResources["{Id}"]);
                Assert.AreEqual("x/y", request.PathResources["{Key+}"]);
                Assert.AreEqual("2019-12-16T23:48:18.500Z", request.PathResources["{When}"]);
                Assert.AreEqual("-4", request.PathResources["{Num}"]);
            }
        }

        private static void AssertMissingField(string name, string uri, MemberSchema[] members, Action<ShapeWriter> write)
        {
            var shape = new StructureSchema("Input") { Members = members };
            var e = Assert.ThrowsExactly<AmazonServiceException>(() => Marshall("GET", uri, shape, write));
            Assert.AreEqual($"Request object does not have required field {name} set", e.Message);
        }

        [TestMethod]
        public void AnUnsetLabelThrowsNamingTheMember()
        {
            var id = new MemberSchema("Id", Prelude.String) { Required = true, Http = new() { Label = true } };
            AssertMissingField("Id", "/a/{Id}", [id], w => { });
        }

        [TestMethod]
        public void AnUnsetLabelThrowsNamingItsProperty()
        {
            var vault = new MemberSchema("vaultName", Prelude.String) { Required = true, PropertyName = "VaultName", Http = new() { Label = true } };
            AssertMissingField("VaultName", "/vaults/{vaultName}", [vault], w => { });
        }

        [TestMethod]
        public void AnUnsetSecondLabelThrowsWhenTheFirstIsSet()
        {
            var first = new MemberSchema("First", Prelude.String) { Required = true, Http = new() { Label = true } };
            var second = new MemberSchema("Second", Prelude.String) { Required = true, Http = new() { Label = true } };
            AssertMissingField("Second", "/{First}/{Second}", [first, second], w => w.WriteString(first, "f"));
        }

        [TestMethod]
        public void AnUnsetRequiredQueryMemberThrowsNamingItsProperty()
        {
            var max = new MemberSchema("max-items", Prelude.Integer) { Required = true, PropertyName = "MaxItems", Http = new() { Query = "max" } };
            AssertMissingField("MaxItems", "/q", [max], w => { });
        }

        [TestMethod]
        public void AnEmptyRequiredQueryStringThrows()
        {
            var name = new MemberSchema("Name", Prelude.String) { Required = true, Http = new() { Query = "name" } };
            AssertMissingField("Name", "/q", [name], w => w.WriteString(name, ""));
        }

        [TestMethod]
        public void AnUnsetRequiredQueryListThrows()
        {
            var names = new MemberSchema("Names", new ListSchema<string>("Names", Prelude.String)) { Required = true, Http = new() { Query = "name" } };
            AssertMissingField("Names", "/q", [names], w => { });
        }

        [TestMethod]
        public void AnUnsetRequiredQueryMemberThrowsBesideAFilledInIdempotencyToken()
        {
            var token = new MemberSchema("Token", Prelude.String) { Required = true, IdempotencyToken = true, Http = new() { Query = "token" } };
            var name = new MemberSchema("Name", Prelude.String) { Required = true, Http = new() { Query = "name" } };
            AssertMissingField("Name", "/q", [token, name], w => w.WriteString(token, null));
        }

        [TestMethod]
        public void AnUnsetLabelThatSkipsValidationIsSentEmpty()
        {
            var shape = new StructureSchema("Input")
            {
                Members = [new MemberSchema("accountId", Prelude.String) { Required = true, Http = new() { Label = true, SkipLabelValidation = true } }],
            };

            using (var request = Marshall("GET", "/{accountId}/vaults", shape, w => { }))
            {
                Assert.AreEqual("", request.PathResources["{accountId}"]);
            }
            using (var request = Marshall("GET", "/{accountId}/vaults", shape, w => w.WriteString(shape.Member(0), "-")))
            {
                Assert.AreEqual("-", request.PathResources["{accountId}"]);
            }
        }

        [TestMethod]
        public void TheServicesContentTypeReplacesTheProtocolsOnEveryMethodWithOne()
        {
            var service = new ServiceSchema("TestService", "com.example") { Version = "1", ServiceName = "Amazon.Svc", OverrideContentType = "application/x-amz-json-1.1" };
            var shape = new StructureSchema("Input") { Members = [new MemberSchema("Name", Prelude.String)] };
            var empty = new StructureSchema("Empty");

            // With a body or without one, but not on GET and DELETE.
            using (var request = MarshallWith(new OperationSchema("Op") { Service = service, Input = shape, Http = new HttpTrait("POST", "/o") }, w => w.WriteString(shape.Member(0), "n")))
                Assert.AreEqual("application/x-amz-json-1.1", request.Headers["Content-Type"]);
            using (var request = MarshallWith(new OperationSchema("Op") { Service = service, Input = empty, Http = new HttpTrait("POST", "/o") }, w => { }))
                Assert.AreEqual("application/x-amz-json-1.1", request.Headers["Content-Type"]);
            using (var request = MarshallWith(new OperationSchema("Op") { Service = service, Input = shape, Http = new HttpTrait("GET", "/o") }, w => w.WriteString(shape.Member(0), "n")))
                Assert.IsFalse(request.Headers.ContainsKey("Content-Type"));
        }

        // Query string

        [TestMethod]
        public void AnEmptyStringQueryMemberThatIsNotRequiredIsSent()
        {
            var shape = new StructureSchema("Input") { Members = [new MemberSchema("Free", Prelude.String) { Http = new() { Query = "free" } }] };

            using (var request = Marshall("GET", "/q", shape, w => w.WriteString(shape.Member(0), "")))
            {
                CollectionAssert.AreEqual(new[] { "free=" }, Query(request));
            }
        }

        [TestMethod]
        public void AnUnsetIdempotencyTokenIsANewGuidInTheQueryStringAndLeftOutOfAHeader()
        {
            var shape = new StructureSchema("Input")
            {
                Members =
                [
                    new MemberSchema("QueryToken", Prelude.String) { IdempotencyToken = true, Http = new() { Query = "token" } },
                    new MemberSchema("HeaderToken", Prelude.String) { IdempotencyToken = true, Http = new() { Header = "x-token" } },
                ],
            };

            using (var request = Marshall("GET", "/q", shape, w =>
            {
                w.WriteString(shape.Member(0), null);
                w.WriteString(shape.Member(1), null);
            }))
            {
                Assert.IsTrue(Guid.TryParse(((StringParameterValue)request.ParameterCollection["token"]).Value, out _));
                Assert.IsFalse(request.Headers.ContainsKey("x-token"));
            }
        }

        [TestMethod]
        public void ANullElementOfASparseQueryListIsKept()
        {
            var element = new MemberSchema("member", Prelude.String);
            var shape = new StructureSchema("Input") { Members = [new MemberSchema("Names", new ListSchema<string>("Names", element)) { Http = new() { Query = "name" } }] };

            using (var request = Marshall("GET", "/q", shape, w =>
            {
                w.WriteStartList(shape.Member(0), 2);
                w.WriteString(element, "a");
                w.WriteNull(element);
                w.WriteEndList();
            }))
            {
                CollectionAssert.AreEqual(new[] { "a", null }, ((StringListParameterValue)request.ParameterCollection["name"]).Value);
            }
        }

        [TestMethod]
        public void AQueryStringListIsSentAsTheCallersList()
        {
            var shape = new StructureSchema("Input")
            {
                Members = [new MemberSchema("Names", new ListSchema<string>("Names", Prelude.String)) { Required = true, Http = new() { Query = "name" } }],
            };
            var names = new List<string> { "a", "b" };

            using (var request = Marshall("GET", "/q", shape, w => w.WriteStringList(shape.Member(0), names)))
            {
                Assert.AreSame(names, ((StringListParameterValue)request.ParameterCollection["name"]).Value);
            }
        }

        [TestMethod]
        public void QueryMembersBesideABodyStillUseTheQueryString()
        {
            var shape = new StructureSchema("Input")
            {
                Members =
                [
                    new MemberSchema("Filter", Prelude.String) { Http = new() { Query = "filter" } },
                    new MemberSchema("Name", Prelude.String),
                ],
            };

            using (var request = Marshall("POST", "/q", shape, w =>
            {
                w.WriteString(shape.Member(0), "f");
                w.WriteString(shape.Member(1), "n");
            }))
            {
                Assert.IsTrue(request.UseQueryString);
                Assert.AreEqual("{\"Name\":\"n\"}", Body(request));
            }
        }

        [TestMethod]
        public void GetAndDeleteNameNoContentTypeWhateverTheBody()
        {
            var shape = new StructureSchema("Input") { Members = [new MemberSchema("Name", Prelude.String)] };

            foreach (var method in new[] { "GET", "DELETE" })
            {
                using (var request = Marshall(method, "/b", shape, w => w.WriteString(shape.Member(0), "n")))
                {
                    Assert.IsFalse(request.Headers.ContainsKey("Content-Type"), method);
                }
            }
        }

        // Bound values

        [TestMethod]
        [DataRow("en-US")]
        [DataRow("de-DE")]
        [DataRow("ar-SA")]
        [DataRow("th-TH")]
        public void BoundNumbersAndTimestampsAreTheSameTextInEveryCulture(string culture)
        {
            var shape = new StructureSchema("Input")
            {
                Members =
                [
                    new MemberSchema("Ratio", Prelude.Double) { Http = new() { Header = "x-ratio" } },
                    new MemberSchema("When", Prelude.Timestamp) { Http = new() { Header = "x-time" } },
                    new MemberSchema("Count", Prelude.Integer) { Http = new() { Query = "count" } },
                    new MemberSchema("Since", Prelude.Timestamp) { Http = new() { Query = "since" } },
                ],
            };
            var timestamp = new DateTime(2019, 12, 16, 23, 48, 18, 500, DateTimeKind.Utc);

            HttpMessageReaderTests.UnderCulture(culture, () =>
            {
                using (var request = Marshall("GET", "/v", shape, w =>
                {
                    w.WriteDouble(shape.Member(0), -0.25);
                    w.WriteTimestamp(shape.Member(1), timestamp);
                    w.WriteInteger(shape.Member(2), 1234567);
                    w.WriteTimestamp(shape.Member(3), timestamp);
                }))
                {
                    Assert.AreEqual("-0.25", request.Headers["x-ratio"]);
                    Assert.AreEqual("Mon, 16 Dec 2019 23:48:18 GMT", request.Headers["x-time"]);
                    CollectionAssert.AreEqual(new[] { "count=1234567", "since=2019-12-16T23:48:18.500Z" }, Query(request));
                }
            });
        }

        [TestMethod]
        public void ATimestampFormatThatCantBeBoundThrows()
        {
            var shape = new StructureSchema("Input")
            {
                Members = [new MemberSchema("When", Prelude.Timestamp) { TimestampFormat = (TimestampFormat)999, Http = new() { Header = "x-when" } }],
            };

            Assert.ThrowsExactly<NotSupportedException>(() => Marshall("GET", "/v", shape, w => w.WriteTimestamp(shape.Member(0), DateTime.UtcNow)));
        }

        [TestMethod]
        public void AHeaderStringListWithAMediaTypeRoundTripsAsBase64()
        {
            var element = new MemberSchema("member", Prelude.String) { MediaType = "application/json" };
            var shape = new StructureSchema("Input") { Members = [new MemberSchema("Items", new ListSchema<string>("StringList", element)) { Http = new() { Header = "x-items" } }] };
            var original = new List<string> { "{\"a\":1}", "{\"b\":[1,2]}" };

            using (var request = Marshall("GET", "/v", shape, w => w.WriteStringList(shape.Member(0), original)))
            {
                Assert.AreEqual("\"eyJhIjoxfQ==\",\"eyJiIjpbMSwyXX0=\"", request.Headers["x-items"]);

                var reader = new HttpMessageReader();
                reader.Set(request.Headers["x-items"]);
                CollectionAssert.AreEqual(original, reader.ReadList<string>(shape.Member(0)));
            }
        }

        [TestMethod]
        [DataRow(TimestampFormat.HttpDate)]
        [DataRow(TimestampFormat.DateTime)]
        [DataRow(TimestampFormat.EpochSeconds)]
        public void AHeaderTimestampListRoundTripsInTheFormatsAHeaderCanHold(TimestampFormat format)
        {
            var element = new MemberSchema("member", Prelude.Timestamp) { TimestampFormat = format };
            var shape = new StructureSchema("Input") { Members = [new MemberSchema("Times", new ListSchema<DateTime>("TimestampList", element)) { Http = new() { Header = "x-times" } }] };
            var timestamps = new List<DateTime>
            {
                new DateTime(2019, 12, 16, 23, 48, 18, DateTimeKind.Utc),
                new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            };

            using (var request = Marshall("GET", "/v", shape, w =>
            {
                w.WriteStartList(shape.Member(0), timestamps.Count);
                foreach (var timestamp in timestamps)
                    w.WriteTimestamp(element, timestamp);
                w.WriteEndList();
            }))
            {
                var reader = new HttpMessageReader();
                reader.Set(request.Headers["x-times"]);
                CollectionAssert.AreEqual(timestamps, reader.ReadList<DateTime>(shape.Member(0)));
            }
        }

        // Payloads

        [TestMethod]
        public void ATextPayloadIsItsUtf8BytesAsTextOrItsMediaType()
        {
            foreach (var mediaType in new string[] { null, "text/x-custom" })
            {
                var shape = new StructureSchema("Input")
                {
                    Members = [new MemberSchema("Body", Prelude.String) { MediaType = mediaType, Http = new() { Payload = true } }],
                };

                using (var request = Marshall("POST", "/p", shape, w => w.WriteString(shape.Member(0), "héllo")))
                {
                    Assert.AreEqual("héllo", Body(request));
                    Assert.AreEqual(mediaType ?? "text/plain", request.Headers["Content-Type"]);
                }

                // Unset: no content, but the operation still says what it would have sent.
                using (var request = Marshall("POST", "/p", shape, w => { }))
                {
                    Assert.IsNull(Body(request));
                    Assert.AreEqual(mediaType ?? "text/plain", request.Headers["Content-Type"]);
                }
            }
        }

        private static StructureSchema BlobPayloadShape() => new StructureSchema("Input")
        {
            Members =
            [
                new MemberSchema("Blob", Prelude.Blob) { Http = new() { Payload = true } },
                new MemberSchema("Type", Prelude.String) { Http = new() { Header = "Content-Type" } },
            ],
        };

        [TestMethod]
        public void ABlobPayloadIsTheCallersStreamWithItsLengthAndOctetStream()
        {
            var shape = BlobPayloadShape();
            var stream = new MemoryStream(new byte[] { 1, 2, 3, 250 }) { Position = 2 };

            using (var request = Marshall("PUT", "/p", shape, w => w.WriteBlob(shape.Member(0), stream)))
            {
                Assert.AreSame(stream, request.ContentStream);
                Assert.AreEqual(0, stream.Position);
                Assert.AreEqual("4", request.Headers["Content-Length"]);
                Assert.AreEqual("application/octet-stream", request.Headers["Content-Type"]);
            }
        }

        [TestMethod]
        public void AModeledContentTypeHeaderWinsOverABlobPayloadsDefaultOnEveryMethod()
        {
            var shape = BlobPayloadShape();

            using (var request = Marshall("GET", "/p", shape, w =>
            {
                w.WriteBlob(shape.Member(0), new MemoryStream(new byte[4]));
                w.WriteString(shape.Member(1), "image/png");
            }))
            {
                Assert.AreEqual("image/png", request.Headers["Content-Type"]);
            }
            using (var request = Marshall("GET", "/p", shape, w => w.WriteBlob(shape.Member(0), new MemoryStream(new byte[4]))))
            {
                Assert.AreEqual("application/octet-stream", request.Headers["Content-Type"]);
            }
        }

        [TestMethod]
        public void AnUnsetBlobPayloadIsAnEmptyStream()
        {
            var shape = BlobPayloadShape();

            using (var request = Marshall("PUT", "/p", shape, w => { }))
            {
                Assert.AreEqual(0, request.ContentStream.Length);
                Assert.AreEqual("0", request.Headers["Content-Length"]);
            }
        }

        [TestMethod]
        public void ABlobPayloadTakesItsMediaType()
        {
            var shape = new StructureSchema("Input")
            {
                Members = [new MemberSchema("Blob", Prelude.Blob) { MediaType = "audio/mpeg", Http = new() { Payload = true } }],
            };

            using (var request = Marshall("PUT", "/p", shape, w => w.WriteBlob(shape.Member(0), new MemoryStream(new byte[1]))))
            {
                Assert.AreEqual("audio/mpeg", request.Headers["Content-Type"]);
            }
        }

        // A network stream: no length, no seeking.
        private sealed class NonSeekableStream : Stream
        {
            public override bool CanRead => true;
            public override bool CanSeek => false;
            public override bool CanWrite => false;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() { }
            public override int Read(byte[] buffer, int offset, int count) => 0;
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        }

        private static MemberSchema StreamingBlob(bool requiresLength) =>
            new MemberSchema("Blob", Prelude.Blob) { Http = new() { Payload = true }, Streaming = new() { IsStreaming = true, RequiresLength = requiresLength } };

        private static OperationSchema StreamingOperation(MemberSchema blob, bool unsignedPayload) =>
            new OperationSchema("Op") { Service = Service, Input = new StructureSchema("Input") { Members = [blob] }, Http = new HttpTrait("PUT", "/p"), UnsignedPayload = unsignedPayload };

        private static IRequest MarshallUnsignedStream(Stream stream)
        {
            var operation = StreamingOperation(StreamingBlob(requiresLength: false), unsignedPayload: true);
            return MarshallWith(operation, w => w.WriteStream(operation.Input.Member(0), stream));
        }

        [TestMethod]
        public void AnUnsignedStreamThatCantSeekIsSentChunked()
        {
            using (var request = MarshallUnsignedStream(new NonSeekableStream()))
            {
                Assert.AreEqual("chunked", request.Headers["transfer-encoding"]);
                Assert.IsFalse(request.Headers.ContainsKey("Content-Length"));
                Assert.AreEqual(true, request.DisablePayloadSigning);
            }
        }

        [TestMethod]
        public void AnUnsignedStreamThatCanSeekIsSentWithItsLength()
        {
            using (var request = MarshallUnsignedStream(new MemoryStream(new byte[5])))
            {
                Assert.AreEqual("5", request.Headers["Content-Length"]);
                Assert.IsFalse(request.Headers.ContainsKey("transfer-encoding"));
            }
        }

        [TestMethod]
        public void AStreamThatCantSeekFailsWhenItsLengthIsNeeded()
        {
            // The member requires a length.
            var unsignedNeedsLength = StreamingOperation(StreamingBlob(requiresLength: true), unsignedPayload: true);
            Assert.ThrowsExactly<InvalidOperationException>(() => MarshallWith(unsignedNeedsLength, w => w.WriteStream(unsignedNeedsLength.Input.Member(0), new NonSeekableStream())));

            // The payload is signed, so the length is asked for.
            var signed = StreamingOperation(StreamingBlob(requiresLength: false), unsignedPayload: false);
            Assert.ThrowsExactly<NotSupportedException>(() => MarshallWith(signed, w => w.WriteStream(signed.Input.Member(0), new NonSeekableStream())));
        }

        [TestMethod]
        public void AListPayloadIsRejected()
        {
            var shape = new StructureSchema("Input")
            {
                Members = [new MemberSchema("List", new ListSchema<string>("List", Prelude.String)) { Http = new() { Payload = true } }],
            };

            Assert.ThrowsExactly<AmazonClientException>(() => Marshall("POST", "/p", shape, w => { }));
        }

        [TestMethod]
        public void TheChecksumIsCalculatedOnlyForARequestWithABody()
        {
            var withBody = new StructureSchema("Input") { Members = [new MemberSchema("Name", Prelude.String)] };
            var operation = new OperationSchema("Op") { Service = Service, Input = withBody, Http = new HttpTrait("POST", "/f"), HttpChecksumRequired = true };
            using (var request = MarshallWith(operation, w => w.WriteString(withBody.Member(0), "n")))
            {
                Assert.IsTrue(request.ChecksumData.IsMD5Checksum);
            }

            var noBody = new StructureSchema("Input") { Members = [new MemberSchema("Id", Prelude.String) { Http = new() { Header = "x-id" } }] };
            operation = new OperationSchema("Op") { Service = Service, Input = noBody, Http = new HttpTrait("POST", "/f"), HttpChecksumRequired = true };
            using (var request = MarshallWith(operation, w => w.WriteString(noBody.Member(0), "i")))
            {
                Assert.IsNull(request.ChecksumData);
            }
        }
    }
}

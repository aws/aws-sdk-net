using System.IO.Hashing;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Runtime;
using BenchmarkDotNet.Attributes;
using EfficientDynamoDb;
using EfficientDynamoDb.Configs;

namespace AWSSDK.Benchmarks.DynamoDB;

/// <summary>
/// EfficientDynamoDb's comparison benchmarks, run against this SDK: both libraries map the same
/// <see cref="MixedEntity"/> and get the same response, served from memory.
/// </summary>
[MemoryDiagnoser]
public abstract class ComparisonBenchmark
{
    private readonly MockHandler _handler = new();

    protected AmazonDynamoDBClient SdkClient { get; }
    protected DynamoDBContext Sdk { get; }
    protected DynamoDbContext Efficient { get; }

    protected ComparisonBenchmark()
    {
        var httpClient = new HttpClient(_handler);

        SdkClient = new AmazonDynamoDBClient(
            new BasicAWSCredentials("test", "test"),
            new AmazonDynamoDBConfig { RegionEndpoint = Amazon.RegionEndpoint.USEast1, HttpClientFactory = new SdkHttpClientFactory(httpClient) });
        Sdk = new DynamoDBContextBuilder()
            .WithDynamoDBClient(() => SdkClient)
            .ConfigureContext(config =>
            {
                config.Conversion = DynamoDBEntryConversion.V2;
                config.DisableFetchingTableMetadata = true;
            })
            .Build();

        Efficient = new DynamoDbContext(
            new DynamoDbContextConfig(RegionEndpoint.USEast1, new AwsCredentials("test", "test"))
            {
                HttpClientFactory = new EfficientHttpClientFactory(httpClient)
            });
    }

    protected void SetResponse(object response) => _handler.SetResponse(JsonSerializer.SerializeToUtf8Bytes(response));

    /// <summary>One item as DynamoDB returns it, with the values EfficientDynamoDb's benchmark uses.</summary>
    protected static object Item(int index) => new
    {
        pk = new { S = $"pk_{index:0000}" },
        sk = new { S = $"sk_{index:0000}" },
        b = new { BOOL = index % 2 == 0 },
        n = new { N = index.ToString() },
        s = new { S = $"test_{index:0000}" },
        ns = new { NS = new[] { index.ToString() } },
        ss = new { SS = new[] { $"test_set_{index:0000}" } },
        m = MapObject($"test_p0_{index:0000}"),
        l1 = new { L = new[] { MapObject($"test_p1_{index:0000}") } },
        l2 = new { L = new[] { MapObject($"test_p2_{index:0000}") } },
        l3 = new { L = new[] { MapObject($"test_p3_{index:0000}") } }
    };

    private static object MapObject(string p1) => new { M = new { p1 = new { S = p1 } } };

    private sealed class MockHandler : HttpMessageHandler
    {
        private byte[] _body = [];
        private string _crc32 = "";

        public void SetResponse(byte[] body)
        {
            _body = body;
            // DynamoDB sends this checksum with every response.
            _crc32 = Crc32.HashToUInt32(body).ToString();
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var content = new ByteArrayContent(_body);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-amz-json-1.0");
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content, RequestMessage = request };
            response.Headers.Add("x-amz-crc32", _crc32);
            return Task.FromResult(response);
        }
    }

    private sealed class SdkHttpClientFactory(HttpClient httpClient) : HttpClientFactory
    {
        public override HttpClient CreateHttpClient(IClientConfig clientConfig) => httpClient;
        public override bool UseSDKHttpClientCaching(IClientConfig clientConfig) => false;
        public override bool DisposeHttpClientsAfterUse(IClientConfig clientConfig) => false;
    }

    private sealed class EfficientHttpClientFactory(HttpClient httpClient) : EfficientDynamoDb.Configs.Http.IHttpClientFactory
    {
        public HttpClient CreateHttpClient() => httpClient;
    }
}

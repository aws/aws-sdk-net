using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.Runtime;
using BenchmarkDotNet.Attributes;

namespace AWSSDK.Benchmarks.DynamoDB;

/// <summary>
/// Sets up a DynamoDB client whose HTTP layer answers from memory, so the benchmarks measure
/// the SDK's own work and need neither credentials nor a table.
/// </summary>
[MemoryDiagnoser]
public abstract class DynamoDBBenchmark
{
    public const string TableName = "BenchmarkTable";
    public const string PartitionKey = "pk";
    public const string SortKey = "sk";

    /// <summary>The number of items in each Query and Scan response.</summary>
    protected const int ItemCount = 100;

    protected DynamoDBContext Context { get; private set; } = null!;
    protected Table Table { get; private set; } = null!;
    protected BenchmarkItem Item { get; private set; } = null!;
    protected Document Document { get; private set; } = null!;

    [GlobalSetup]
    public async Task Setup()
    {
        var handler = new MockHandler();
        var client = new AmazonDynamoDBClient(
            new BasicAWSCredentials("access-key", "secret-key"),
            new AmazonDynamoDBConfig { RegionEndpoint = RegionEndpoint.USEast1, HttpClientFactory = new MockHttpClientFactory(handler) });

        Context = new DynamoDBContextBuilder()
            .WithDynamoDBClient(() => client)
            .ConfigureContext(config => config.DisableFetchingTableMetadata = true)
            .Build();
        Table = new TableBuilder(client, TableName)
            .AddHashKey(nameof(BenchmarkItem.PartitionKey), DynamoDBEntryType.String)
            .AddRangeKey(nameof(BenchmarkItem.SortKey), DynamoDBEntryType.String)
            .Build();
        Item = BenchmarkItem.Create();
        Document = Context.ToDocument(Item);

        // The responses are built from the item as the SDK itself writes it, so they always match the model.
        await Table.PutItemAsync(Document);
        handler.RespondWith(handler.LastRequestBody!, ItemCount);

        // Fail here if the responses stop matching the model, instead of timing an empty result.
        var loaded = await Context.LoadAsync<BenchmarkItem>(PartitionKey, SortKey);
        var queried = await Context.QueryAsync<BenchmarkItem>(PartitionKey).GetNextSetAsync();
        if (loaded?.Polymorphic is not PolymorphicAlpha || loaded.Flattened == null || queried.Count != ItemCount)
            throw new InvalidOperationException("The mocked DynamoDB responses do not round-trip through the DataModel.");
    }

    private sealed class MockHttpClientFactory(MockHandler handler) : HttpClientFactory
    {
        public override HttpClient CreateHttpClient(IClientConfig clientConfig) => new(handler, disposeHandler: false);

        public override bool UseSDKHttpClientCaching(IClientConfig clientConfig) => false;
    }

    private sealed class MockHandler : HttpMessageHandler
    {
        private static readonly byte[] Empty = "{}"u8.ToArray();
        private byte[]? _getItem;
        private byte[]? _items;

        public string? LastRequestBody { get; private set; }

        /// <summary>Takes the item out of a PutItem request body and answers reads with it.</summary>
        public void RespondWith(string putItemRequestBody, int itemCount)
        {
            using var request = JsonDocument.Parse(putItemRequestBody);
            var item = request.RootElement.GetProperty("Item").GetRawText();
            var items = string.Join(",", Enumerable.Repeat(item, itemCount));
            _getItem = Encoding.UTF8.GetBytes($$"""{"Item":{{item}}}""");
            _items = Encoding.UTF8.GetBytes($$"""{"Items":[{{items}}],"Count":{{itemCount}},"ScannedCount":{{itemCount}}}""");
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Only read request bodies during setup, to keep the mock's own cost out of the measurements.
            if (_getItem == null)
                LastRequestBody = await request.Content!.ReadAsStringAsync(cancellationToken);

            var operation = request.Headers.GetValues("X-Amz-Target").First().Split('.')[1];
            var body = operation switch
            {
                "GetItem" => _getItem,
                "Query" or "Scan" => _items,
                _ => null
            };

            var content = new ByteArrayContent(body ?? Empty);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-amz-json-1.0");
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = content, RequestMessage = request };
        }
    }
}

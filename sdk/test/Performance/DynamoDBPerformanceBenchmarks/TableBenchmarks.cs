using Amazon.DynamoDBv2.DocumentModel;
using BenchmarkDotNet.Attributes;

namespace AWSSDK.Benchmarks.DynamoDB;

public class TableBenchmarks : DynamoDBBenchmark
{
    [Benchmark]
    public Task<Document> GetItemAsync() => Table.GetItemAsync(PartitionKey, SortKey);

    [Benchmark]
    public Task<Document> PutItemAsync() => Table.PutItemAsync(Document);

    [Benchmark]
    public Task<Document> DeleteItemAsync() => Table.DeleteItemAsync(PartitionKey, SortKey);

    [Benchmark]
    public Task<List<Document>> QueryAsync() => Table.Query(PartitionKey, new QueryFilter()).GetNextSetAsync();

    [Benchmark]
    public Task<List<Document>> ScanAsync() => Table.Scan(new ScanFilter()).GetNextSetAsync();
}

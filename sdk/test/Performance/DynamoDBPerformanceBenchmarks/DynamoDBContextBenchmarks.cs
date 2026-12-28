using Amazon.DynamoDBv2.DataModel;
using BenchmarkDotNet.Attributes;

namespace AWSSDK.Benchmarks.DynamoDB;

public class DynamoDBContextBenchmarks : DynamoDBBenchmark
{
    [Benchmark]
    public Task<BenchmarkItem> LoadAsync() => Context.LoadAsync<BenchmarkItem>(PartitionKey, SortKey);

    [Benchmark]
    public Task SaveAsync() => Context.SaveAsync(Item);

    [Benchmark]
    public Task DeleteAsync() => Context.DeleteAsync(Item);

    [Benchmark]
    public Task<List<BenchmarkItem>> QueryAsync() => Context.QueryAsync<BenchmarkItem>(PartitionKey).GetNextSetAsync();

    [Benchmark]
    public Task<List<BenchmarkItem>> ScanAsync() => Context.ScanAsync<BenchmarkItem>([]).GetNextSetAsync();

    [Benchmark]
    public Task<List<BenchmarkItem>> ScanWithExpressionAsync()
    {
        var expression = new ContextExpression();
        expression.SetFilter<BenchmarkItem>(item => item.NumericValue > 1 && item.Renamed == "renamed");
        return Context.ScanAsync<BenchmarkItem>(expression).GetNextSetAsync();
    }
}

using BenchmarkDotNet.Attributes;
using EfficientDynamoDb.Extensions;

namespace AWSSDK.Benchmarks.DynamoDB;

/// <summary>SaveEntityComparisonBenchmark in EfficientDynamoDb's repository.</summary>
public class SaveBenchmark : ComparisonBenchmark
{
    [GlobalSetup]
    public void Setup() => SetResponse(new { Attributes = Item(1) });

    [Benchmark(Description = "aws-sdk-net", Baseline = true)]
    public Task SdkSave() => Sdk.SaveAsync(MixedEntity.Create(0));

    [Benchmark(Description = "EfficientDynamoDb")]
    public Task EfficientSave() => Efficient.SaveAsync(MixedEntity.Create(0));
}

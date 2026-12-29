using System.Text.Json;
using Amazon.DynamoDBv2.DataModel;
using BenchmarkDotNet.Attributes;
using EfficientDynamoDb;

namespace AWSSDK.Benchmarks.DynamoDB;

/// <summary>
/// QueryEntityComparisonBenchmark in EfficientDynamoDb's repository, plus its low-level Query comparison,
/// which returns attribute values instead of entities.
/// </summary>
public class QueryBenchmark : ComparisonBenchmark
{
    [Params(10, 100, 1000)]
    public int EntitiesCount;

    [GlobalSetup]
    public async Task Setup()
    {
        SetResponse(new
        {
            Count = EntitiesCount,
            Items = Enumerable.Range(0, EntitiesCount).Select(Item),
            ScannedCount = EntitiesCount
        });

        // Fail here if a library stops reading part of the response, instead of timing less work.
        var expected = JsonSerializer.Serialize(Enumerable.Range(0, EntitiesCount).Select(MixedEntity.Create));
        if (JsonSerializer.Serialize(await SdkQuery()) != expected || JsonSerializer.Serialize(await EfficientQuery()) != expected)
        {
            throw new InvalidOperationException("The entities read do not match the mocked response.");
        }
    }

    [Benchmark(Description = "aws-sdk-net", Baseline = true)]
    public Task<List<MixedEntity>> SdkQuery() => Sdk.QueryAsync<MixedEntity>("test").GetRemainingAsync();

    [Benchmark(Description = "EfficientDynamoDb")]
    public Task<IReadOnlyList<MixedEntity>> EfficientQuery() => Efficient.Query<MixedEntity>()
        .WithKeyExpression(Condition<MixedEntity>.On(entity => entity.Pk).EqualTo("test"))
        .ToListAsync();

    [Benchmark(Description = "aws-sdk-net low-level")]
    public Task<Amazon.DynamoDBv2.Model.QueryResponse> SdkLowLevelQuery() => SdkClient.QueryAsync(new Amazon.DynamoDBv2.Model.QueryRequest
    {
        TableName = "test",
        KeyConditionExpression = "pk = :pk",
        ExpressionAttributeValues = new() { [":pk"] = new() { S = "test" } }
    });

    [Benchmark(Description = "EfficientDynamoDb low-level")]
    public Task<EfficientDynamoDb.Operations.Query.QueryResponse> EfficientLowLevelQuery() => Efficient.LowLevel.QueryAsync(new EfficientDynamoDb.Operations.Query.QueryRequest
    {
        TableName = "test",
        KeyConditionExpression = "pk = :pk",
        ExpressionAttributeValues = new Dictionary<string, EfficientDynamoDb.DocumentModel.AttributeValue> { [":pk"] = "test" }
    });
}

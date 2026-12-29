using Amazon.DynamoDBv2.DataModel;
using Efficient = EfficientDynamoDb.Attributes;

namespace AWSSDK.Benchmarks.DynamoDB;

/// <summary>The entity of EfficientDynamoDb's own comparison benchmark, mapped for both libraries.</summary>
[DynamoDBTable("test")]
[Efficient.DynamoDbTable("test")]
public class MixedEntity
{
    /// <summary>The entity that <see cref="ComparisonBenchmark.Item"/> describes.</summary>
    public static MixedEntity Create(int index) => new()
    {
        Pk = $"pk_{index:0000}",
        Sk = $"sk_{index:0000}",
        B = index % 2 == 0,
        N = index,
        S = $"test_{index:0000}",
        Ns = [index],
        Ss = [$"test_set_{index:0000}"],
        M = new MapObject { P1 = $"test_p0_{index:0000}" },
        L1 = [new MapObject { P1 = $"test_p1_{index:0000}" }],
        L2 = [new MapObject { P1 = $"test_p2_{index:0000}" }],
        L3 = [new MapObject { P1 = $"test_p3_{index:0000}" }]
    };

    [DynamoDBHashKey("pk")]
    [Efficient.DynamoDbProperty("pk", Efficient.DynamoDbAttributeType.PartitionKey)]
    public string? Pk { get; set; }

    [DynamoDBRangeKey("sk")]
    [Efficient.DynamoDbProperty("sk", Efficient.DynamoDbAttributeType.SortKey)]
    public string? Sk { get; set; }

    [DynamoDBProperty("m")]
    [Efficient.DynamoDbProperty("m")]
    public MapObject? M { get; set; }

    [DynamoDBProperty("l1")]
    [Efficient.DynamoDbProperty("l1")]
    public List<MapObject>? L1 { get; set; }

    [DynamoDBProperty("l2")]
    [Efficient.DynamoDbProperty("l2")]
    public List<MapObject>? L2 { get; set; }

    [DynamoDBProperty("l3")]
    [Efficient.DynamoDbProperty("l3")]
    public List<MapObject>? L3 { get; set; }

    [DynamoDBProperty("ss")]
    [Efficient.DynamoDbProperty("ss")]
    public HashSet<string>? Ss { get; set; }

    [DynamoDBProperty("ns")]
    [Efficient.DynamoDbProperty("ns")]
    public HashSet<int>? Ns { get; set; }

    [DynamoDBProperty("s")]
    [Efficient.DynamoDbProperty("s")]
    public string? S { get; set; }

    [DynamoDBProperty("n")]
    [Efficient.DynamoDbProperty("n")]
    public int N { get; set; }

    [DynamoDBProperty("b")]
    [Efficient.DynamoDbProperty("b")]
    public bool B { get; set; }
}

public class MapObject
{
    [DynamoDBProperty("p1")]
    [Efficient.DynamoDbProperty("p1")]
    public string? P1 { get; set; }
}

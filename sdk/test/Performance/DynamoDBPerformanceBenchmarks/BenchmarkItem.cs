using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;

namespace AWSSDK.Benchmarks.DynamoDB;

/// <summary>
/// One item that uses the DataModel features with their own conversion code: a converter,
/// a renamed attribute, a version, a map, a nested object, a flattened object and a polymorphic one.
/// </summary>
[DynamoDBTable(DynamoDBBenchmark.TableName)]
public class BenchmarkItem
{
    [DynamoDBHashKey]
    public string? PartitionKey { get; set; }

    [DynamoDBRangeKey]
    public string? SortKey { get; set; }

    [DynamoDBProperty(typeof(UppercaseStringConverter))]
    public string? Payload { get; set; }

    [DynamoDBProperty("db_name")]
    public string? Renamed { get; set; }

    [DynamoDBVersion]
    public int? Version { get; set; }

    public int NumericValue { get; set; }
    public bool Flag { get; set; }
    public DateTime Timestamp { get; set; }
    public BenchmarkStatus Status { get; set; }
    public Dictionary<string, string>? Attributes { get; set; }
    public NestedDetails? Nested { get; set; }

    [DynamoDBFlatten]
    public FlattenedDetails? Flattened { get; set; }

    [DynamoDBPolymorphicType("alpha", typeof(PolymorphicAlpha))]
    [DynamoDBPolymorphicType("beta", typeof(PolymorphicBeta))]
    public PolymorphicDetails? Polymorphic { get; set; }

    public static BenchmarkItem Create()
    {
        var payload = new string('a', 64);
        return new BenchmarkItem
        {
            PartitionKey = DynamoDBBenchmark.PartitionKey,
            SortKey = DynamoDBBenchmark.SortKey,
            Payload = payload,
            Renamed = "renamed",
            Version = 1,
            NumericValue = 42,
            Flag = true,
            Timestamp = DateTime.UnixEpoch,
            Status = BenchmarkStatus.Active,
            Attributes = Enumerable.Range(0, 20).ToDictionary(i => $"attr{i:00}", _ => payload),
            Nested = new NestedDetails { DetailOne = payload, DetailTwo = payload },
            Flattened = new FlattenedDetails { FlatOne = payload, FlatTwo = payload },
            Polymorphic = new PolymorphicAlpha { BaseDetail = payload, AlphaDetail = payload }
        };
    }
}

public enum BenchmarkStatus { Active, Inactive }

public class NestedDetails
{
    public string? DetailOne { get; set; }
    public string? DetailTwo { get; set; }
}

public class FlattenedDetails
{
    public string? FlatOne { get; set; }
    public string? FlatTwo { get; set; }
}

public abstract class PolymorphicDetails
{
    public string? BaseDetail { get; set; }
}

public class PolymorphicAlpha : PolymorphicDetails
{
    public string? AlphaDetail { get; set; }
}

public class PolymorphicBeta : PolymorphicDetails
{
    public string? BetaDetail { get; set; }
}

public class UppercaseStringConverter : IPropertyConverter
{
    public DynamoDBEntry ToEntry(object value) => new Primitive(value?.ToString()?.ToUpperInvariant(), true);

    public object FromEntry(DynamoDBEntry entry) => entry.AsString();
}

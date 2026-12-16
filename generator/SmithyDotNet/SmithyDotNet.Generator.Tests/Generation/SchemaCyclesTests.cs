using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Generation;

/// <summary>
/// Reference cycles, which large real models (EC2) have in many shapes and which fail only at type initialization if missed.
/// </summary>
public class SchemaCyclesTests
{
    private readonly GenerationContext _context = TestModels.SchemaSerdeContext("Schemas/schema-model.json");

    private bool IsRecursive(string from, string to) =>
        _context.IsRecursiveReference(ShapeId.Parse($"com.example#{from}"), ShapeId.Parse($"com.example#{to}"));

    [Fact]
    public void SelfReferenceThroughACollectionIsRecursive()
    {
        Assert.True(IsRecursive("Node", "Node"));
    }

    [Fact]
    public void MutualReferenceIsRecursiveBothWays()
    {
        Assert.True(IsRecursive("PingPart", "PongPart"));
        Assert.True(IsRecursive("PongPart", "PingPart"));
    }

    [Fact]
    public void ReferenceOffACycleIsNot()
    {
        Assert.False(IsRecursive("PutThingInput", "Node"));
        Assert.False(IsRecursive("PutThingInput", "PingPart"));
        Assert.False(IsRecursive("Choice", "Tag"));
    }
}

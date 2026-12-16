using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Operations;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Writers.Service;
using SmithyDotNet.Generator.Writers.Shapes;
using Xunit;

namespace SmithyDotNet.Generator.Tests;

/// <summary>The generated source of a class in a schema test model, shared by the schema writer tests.</summary>
internal static class SchemaWriters
{
    public const string ModelFileName = "schema-model.json";
    public const string Serde = "Amazon.Runtime.Serde";

    public static string Request(GenerationContext context, string operation, string modelFileName = ModelFileName) =>
        new OperationWriter(context, modelFileName).WriteRequest(Operation(context, operation), TestContext.Current.CancellationToken);

    public static string Response(GenerationContext context, string operation, string modelFileName = ModelFileName) =>
        new OperationWriter(context, modelFileName).WriteResponse(Operation(context, operation), TestContext.Current.CancellationToken);

    public static string Structure(GenerationContext context, string name, string modelFileName = ModelFileName) =>
        new StructureWriter(context, modelFileName).Write(context.Structures[ShapeId.Parse($"com.example#{name}")], TestContext.Current.CancellationToken);

    /// <summary>The position of <paramref name="member"/> in the first <c>Members</c> list of <paramref name="source"/>, its <c>ShapeSchema.Member(i)</c>.</summary>
    public static int MemberIndex(string source, string member)
    {
        var members = source[source.IndexOf("Members =", StringComparison.Ordinal)..source.IndexOf("],", StringComparison.Ordinal)];
        var lines = members.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith("new(", StringComparison.Ordinal)).ToList();
        var index = lines.FindIndex(line => line.StartsWith($"""new("{member}",""", StringComparison.Ordinal));
        Assert.True(index >= 0, $"No member '{member}' in the schema.");
        return index;
    }

    private static Operation Operation(GenerationContext context, string name) => context.Operations.Single(operation => operation.Name == name);
}

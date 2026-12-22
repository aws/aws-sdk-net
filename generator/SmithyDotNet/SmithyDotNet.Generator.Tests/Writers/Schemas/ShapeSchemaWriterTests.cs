using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Customizations;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Writers.Service;
using SmithyDotNet.Generator.Writers.Shapes;
using Xunit;
using static SmithyDotNet.Generator.Tests.SchemaWriters;

namespace SmithyDotNet.Generator.Tests.Writers.Schemas;

/// <summary>
/// What the Smithy protocol tests cannot catch in a ShapeSchema. They run ordinary shapes, collections and traits end to
/// end, so those aren't asserted as text here. These cover member order (the protocol tests compare bodies, not byte
/// order), cycles, the property names a failure reports and the label customization, as real services have them, the
/// opt-in boundary, and what fails generation.
/// </summary>
public class ShapeSchemaWriterTests
{
    private readonly GenerationContext _context = TestModels.SchemaSerdeContext("Schemas/schema-model.json");

    [Fact]
    public void MembersFollowThePropertyOrder()
    {
        var request = Request(_context, "PutThing");

        // ResolveMembers sorts by property name, the order the generated marshallers write in.
        Assert.True(MemberIndex(request, "alias") < MemberIndex(request, "big"));
        Assert.True(MemberIndex(request, "weight") > MemberIndex(request, "tags"));
    }

    [Fact]
    public void ReferencesOnACycleAreLazy()
    {
        var request = Request(_context, "PutThing");

        // Not on a cycle: read directly.
        Assert.Contains("""new("tag", Amazon.Example.Model.Tag.ShapeSchema),""", request);
        Assert.Contains("""new("node", Amazon.Example.Model.Node.ShapeSchema),""", request);
        // Node through its own list, and the PingPart/PongPart pair, each read the other's field before it is set.
        Assert.Contains($"""new("children", new {Serde}.Internal.ListSchema<Node>("NodeList", () => Amazon.Example.Model.Node.ShapeSchema)),""", Structure(_context, "Node"));
        Assert.Contains("""new("pong", () => Amazon.Example.Model.PongPart.ShapeSchema),""", Structure(_context, "PingPart"));
        Assert.Contains("""new("ping", () => Amazon.Example.Model.PingPart.ShapeSchema),""", Structure(_context, "PongPart"));
    }

    [Fact]
    public void OnlyALabelOrARequiredQueryMemberNamesItsProperty()
    {
        var request = Request(_context, "PutThing");

        // The model member is camelCase and the property PascalCase; a failure over a label names the property.
        Assert.Contains($$"""new("name", {{Serde}}.Internal.Prelude.String) { Required = true, PropertyName = "Name", Http = new() { Label = true, HostLabel = true } },""", request);
        // A query member that isn't required, an idempotency token and a body member can't fail the request.
        Assert.Contains($$"""new("token", {{Serde}}.Internal.Prelude.String) { IdempotencyToken = true, Http = new() { Query = "token" } },""", request);
        Assert.Contains($"""new("created", {Serde}.Internal.Prelude.Timestamp),""", request);
    }

    [Fact]
    public void ALabelTheCustomizationExemptsSaysSo()
    {
        var customizations = new CustomizationsModel();
        customizations.SkipUriPropertyValidation.Add("Name");

        var request = Request(TestModels.SchemaSerdeContext("Schemas/schema-model.json", customizations), "PutThing");

        Assert.Contains($$"""new("name", {{Serde}}.Internal.Prelude.String) { Required = true, PropertyName = "Name", Http = new() { Label = true, SkipLabelValidation = true, HostLabel = true } },""", request);
        Assert.DoesNotContain("SkipLabelValidation", Request(_context, "PutThing"));
    }

    [Fact]
    public void EventStreamOperationHasNoSchemaAndStaysOnTheMarshallers()
    {
        // The request and response of an operation with an event stream have no schema and no OperationSchema, so the
        // pipeline sends the operation through the generated marshallers.
        var model = "Codegen/EventStreams/event-stream-output-model.json";
        var context = TestModels.SchemaSerdeContext(model);
        var operation = context.Operations.First(candidate => candidate.Output.Id.Name == "ConverseStreamResponse");
        var writer = new OperationWriter(context, Path.GetFileName(model));

        foreach (var source in new[] { writer.WriteRequest(operation, TestContext.Current.CancellationToken), writer.WriteResponse(operation, TestContext.Current.CancellationToken) })
        {
            Assert.DoesNotContain("ISerializableStruct", source);
            Assert.DoesNotContain("ShapeSchema", source);
            Assert.DoesNotContain("OperationSchema", source);
        }
        Assert.DoesNotContain("options.OperationSchema", new ClientClassWriter(context, Path.GetFileName(model)).Write(TestContext.Current.CancellationToken));
    }

    [Fact]
    public void UnlistedServiceEmitsNoSchema()
    {
        var context = TestModels.Context("Schemas/schema-model.json");

        Assert.DoesNotContain("ShapeSchema", Request(context, "PutThing"));
        Assert.DoesNotContain("ShapeSchema", Structure(context, "Tag"));
    }

    [Theory]
    [InlineData("Schemas/schema-model.json", "Clashing", "'Clashing' declares a member named ShapeSchema, which its generated schema field would collide with.")]
    [InlineData("Schemas/schema-model.json", "ShapeSchema", "'ShapeSchema' declares a member named ShapeSchema, which its generated schema field would collide with.")]
    [InlineData("Schemas/schema-model.json", "HidesAmazon", "'HidesAmazon' declares a member named Amazon, which would hide the Amazon namespace in its generated schema code.")]
    public void GenerationFails(string model, string shape, string message)
    {
        var context = TestModels.SchemaSerdeContext(model);
        var operation = context.Operations.FirstOrDefault(candidate => candidate.Output.Id.Name == shape);
        var fileName = Path.GetFileName(model);

        var ex = Assert.Throws<GeneratorException>(() => operation is null
            ? new StructureWriter(context, fileName).Write(context.Structures[ShapeId.Parse($"com.example#{shape}")], TestContext.Current.CancellationToken)
            : new OperationWriter(context, fileName).WriteResponse(operation, TestContext.Current.CancellationToken));
        Assert.Equal(message, ex.Message);
    }

    [Fact]
    public void ADataTypeSwapFailsGeneration()
    {
        // No protocol test model has a swap; each kind gets a schema with the batch PR of the services that use it.
        var swaps = new Dictionary<string, DataTypeSwap>();
        swaps["sizeMillis"] = new DataTypeSwap { Type = "DateTime?", Marshaller = "Amazon.Util.AWSSDKUtils.ConvertToUnixEpochMilliseconds", Unmarshaller = "NullableDateTimeEpochLongMillisecondsUnmarshaller" };
        var customizations = new CustomizationsModel();
        customizations.DataTypeSwaps["Widget"] = swaps;
        var context = TestModels.SchemaSerdeContext("Codegen/datatypeswap-model.json", customizations);

        var ex = Assert.Throws<GeneratorException>(() => new StructureWriter(context, "datatypeswap-model.json").Write(context.Structures[ShapeId.Parse("com.amazonaws.datatypeswap#Widget")], TestContext.Current.CancellationToken));
        Assert.Equal("Member 'Widget.sizeMillis' has a dataTypeSwap, which schema serde does not support.", ex.Message);
    }
}

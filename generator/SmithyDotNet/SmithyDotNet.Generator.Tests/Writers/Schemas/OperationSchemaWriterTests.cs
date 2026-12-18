using SmithyDotNet.Generator.Generation;
using Xunit;
using static SmithyDotNet.Generator.Tests.SchemaWriters;

namespace SmithyDotNet.Generator.Tests.Writers.Schemas;

/// <summary>
/// Operation traits the Smithy protocol test models don't have (error aliases, checksums, request compression, unsigned
/// payload), the opt-in boundary, and what fails generation. The http trait, host prefix and error lists are run end to
/// end by the protocol tests.
/// </summary>
public class OperationSchemaWriterTests
{
    private const string Model = "Amazon.Example.Model";
    private readonly GenerationContext _context = TestModels.SchemaSerdeContext("Schemas/schema-model.json");

    private string OperationSchema(string operation)
    {
        var request = Request(_context, operation);
        var start = request.IndexOf($"{Serde}.Internal.OperationSchema OperationSchema", StringComparison.Ordinal);
        Assert.True(start >= 0, $"No OperationSchema in {operation}Request.");
        return request[start..(request.IndexOf("};", start, StringComparison.Ordinal) + 2)];
    }

    [Fact]
    public void ErrorMergedIntoAnotherClassIsAnAlias()
    {
        // ThingGoneFault and ThingGoneException share the ThingGoneException class. PutThing lists only the Fault, so
        // its code matches through ErrorAliases and the class's own name doesn't match there; Ping lists the class.
        var put = OperationSchema("PutThing");

        Assert.DoesNotContain("ThingGoneException.ShapeSchema,", put[..put.IndexOf("ErrorAliases", StringComparison.Ordinal)]);
        Assert.Contains($$"""ErrorAliases = new System.Collections.Generic.Dictionary<string, {{Serde}}.Internal.ErrorSchema> { ["ThingGoneFault"] = {{Model}}.ThingGoneException.ShapeSchema },""", put);
        Assert.Contains($"Errors = [{Model}.ThingGoneException.ShapeSchema],", OperationSchema("Ping"));
        Assert.DoesNotContain("ErrorAliases", OperationSchema("Ping"));
    }

    [Fact]
    public void OperationSchemaCarriesEndpointChecksumCompressionAndUnsignedPayload()
    {
        var put = OperationSchema("PutThing");

        Assert.Contains($$"""HostPrefix = new {{Serde}}.Internal.HostPrefixTrait(literals: ["", "."], labels: [{{MemberIndex(Request(_context, "PutThing"), "name")}}]),""", put);
        Assert.Contains("HttpChecksum = new() { RequestAlgorithmMember = ShapeSchema.Member(", put);
        Assert.Contains("RequestChecksumRequired = true, RequestValidationModeMember = ShapeSchema.Member(", put);
        Assert.Contains("ResponseAlgorithms = [Amazon.Runtime.CoreChecksumAlgorithm.CRC32, Amazon.Runtime.CoreChecksumAlgorithm.SHA256] },", put);
        // ["br", "gzip"] resolves to the one supported encoding.
        Assert.Contains("RequestCompression = Amazon.Runtime.CompressionEncodingAlgorithm.gzip,", put);
        Assert.Contains("UnsignedPayload = true,", OperationSchema("GetData"));
        Assert.Contains("HttpChecksumRequired = true,", OperationSchema("Ping"));
    }

    [Fact]
    public void ChecksumMembersReferenceTheInputMembers()
    {
        var request = Request(_context, "PutThing");

        Assert.Contains($"RequestAlgorithmMember = ShapeSchema.Member({MemberIndex(request, "checksumAlgorithm")})", request);
        Assert.Contains($"RequestValidationModeMember = ShapeSchema.Member({MemberIndex(request, "validationMode")})", request);
    }

    [Fact]
    public void RequestExposesTheTraitMemberValuesItsTraitsRead()
    {
        // PutThing has a host label and a checksum algorithm member; both are handed out by index.
        var request = Request(_context, "PutThing");

        Assert.Contains($"ITraitMemberValues", request[..request.IndexOf("ShapeSchema =", StringComparison.Ordinal)]);
        Assert.Contains($"case {MemberIndex(request, "name")}: return Name;", request);
        Assert.Contains($"case {MemberIndex(request, "checksumAlgorithm")}: return ChecksumAlgorithm?.Value;", request);
        Assert.Contains("default: return null;", request);
    }

    [Fact]
    public void RequestWithoutHostLabelsOrAChecksumAlgorithmDoesNotExposeTraitMemberValues()
    {
        Assert.DoesNotContain("ITraitMemberValues", Request(_context, "GetData"));
    }

    [Fact]
    public void OperationWithoutErrorsOrFlagsOmitsThem()
    {
        var getData = OperationSchema("GetData");

        Assert.DoesNotContain("Errors =", getData);
        Assert.DoesNotContain("HttpChecksum ", getData);
        Assert.DoesNotContain("RequestCompression", getData);
    }

    [Fact]
    public void UnlistedServiceEmitsNoOperationSchema()
    {
        Assert.DoesNotContain("OperationSchema", Request(TestModels.Context("Schemas/schema-model.json"), "PutThing"));
    }

    [Theory]
    [InlineData("Clash", "'ClashRequest' declares a member named OperationSchema, which its generated schema field would collide with.")]
    public void GenerationFails(string operation, string message)
    {
        var ex = Assert.Throws<GeneratorException>(() => Request(_context, operation));
        Assert.Equal(message, ex.Message);
    }
}

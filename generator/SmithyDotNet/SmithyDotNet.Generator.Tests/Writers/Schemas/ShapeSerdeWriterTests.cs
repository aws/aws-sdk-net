using SmithyDotNet.Generator.Generation;
using Xunit;
using static SmithyDotNet.Generator.Tests.SchemaWriters;

namespace SmithyDotNet.Generator.Tests.Writers.Schemas;

/// <summary>
/// What the Smithy protocol tests cannot catch in Write and ReadMember: a member the class leaves to its base, which
/// only real services' responses and exceptions have. The protocol tests run every ordinary member end to end.
/// </summary>
public class ShapeSerdeWriterTests
{
    private readonly GenerationContext _context = TestModels.SchemaSerdeContext("Schemas/schema-model.json");

    [Fact]
    public void MemberTheBaseDeclaresIsWrittenAndReadThroughTheBaseProperty()
    {
        var response = Response(_context, "PutThing");
        var contentLength = $"ShapeSchema.Member({MemberIndex(response, "ContentLength")})";
        var write = response[response.IndexOf("ISerializableStruct.Write(", StringComparison.Ordinal)..response.IndexOf("ISerializableStruct.ReadMember(", StringComparison.Ordinal)];

        // AmazonWebServiceResponse.ContentLength is a non-nullable long with no IsSet.
        Assert.Contains($"writer.WriteLong({contentLength}, ContentLength);", write);
        Assert.DoesNotContain("IsSetContentLength()", response);
        Assert.Contains($"ContentLength = reader.ReadLong({contentLength}).GetValueOrDefault(); break;", response);
    }
}

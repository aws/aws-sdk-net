using SmithyDotNet.Generator.Generation.Schemas;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers.Schemas;

/// <summary>
/// The checks the generator makes on the traits it writes as text. The runtime does not repeat them, and a protocol test
/// cannot exercise an invalid trait.
/// </summary>
public class SchemaTraitValidatorTests
{
    [Theory]
    [InlineData("GET", "/")]
    [InlineData("PUT", "/buckets/{Bucket}/{Key+}?x-id=PutObject&uploads&a=b=c")]
    [InlineData("POST", "/things?")]
    public void AValidHttpPatternPasses(string method, string uri)
    {
        SchemaTraitValidator.ValidateHttpPattern("Op", method, uri);
    }

    [Theory]
    [InlineData("GET", "")]
    [InlineData("GET", "things")]
    [InlineData("", "/")]
    [InlineData("GET", "/a{Label}")]
    [InlineData("GET", "/{Label}b")]
    [InlineData("GET", "/{}")]
    [InlineData("GET", "/{+}")]
    [InlineData("GET", "/{A+}/{B+}")]
    [InlineData("GET", "/{A}/{A}")]
    [InlineData("GET", "/{A{B}}")]
    [InlineData("GET", "/things?q={Q}")]
    public void AnInvalidHttpPatternFailsGenerationAndNamesTheOperation(string method, string uri)
    {
        var exception = Assert.Throws<GeneratorException>(() => SchemaTraitValidator.ValidateHttpPattern("PutThing", method, uri));

        Assert.Contains("PutThing", exception.Message);
    }

    [Theory]
    [InlineData("data.")]
    [InlineData("{AccountId}.{Region}-data.")]
    public void AValidHostPrefixPasses(string template)
    {
        SchemaTraitValidator.ValidateHostPrefix("Op", template);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("}")]
    [InlineData("a}.")]
    [InlineData("{A.")]
    [InlineData("{}.")]
    [InlineData("{A{B}}.")]
    [InlineData("{A}}.")]
    public void AMalformedHostPrefixFailsGeneration(string template)
    {
        Assert.Throws<GeneratorException>(() => SchemaTraitValidator.ValidateHostPrefix("PutThing", template));
    }
}

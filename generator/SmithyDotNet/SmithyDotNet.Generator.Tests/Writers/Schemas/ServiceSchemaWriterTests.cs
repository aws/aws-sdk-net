using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Customizations;
using SmithyDotNet.Generator.Writers.Schemas;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Writers.Schemas;

/// <summary>
/// What the Smithy protocol tests cannot catch in a ServiceSchema: a service's content type customization, which no
/// protocol test model has, and the protocols schema serde does not support yet.
/// </summary>
public class ServiceSchemaWriterTests
{
    private static string Write(GenerationContext context, string modelFileName) =>
        new ServiceSchemaWriter(context, modelFileName).Write(TestContext.Current.CancellationToken);

    [Fact]
    public void TheServiceCarriesItsOverrideContentType()
    {
        var customizations = new CustomizationsModel { OverrideContentType = "application/x-amz-json-1.1" };

        var service = Write(TestModels.SchemaSerdeContext("Schemas/schema-model.json", customizations), "schema-model.json");

        Assert.Contains("""OverrideContentType = "application/x-amz-json-1.1",""", service);
        Assert.DoesNotContain("OverrideContentType", Write(TestModels.SchemaSerdeContext("Schemas/schema-model.json"), "schema-model.json"));
    }

    [Theory]
    [InlineData("Codegen/restxml-model.json", "RestXml")]
    public void AServiceOnAnUnsupportedProtocolFails(string model, string protocol)
    {
        var context = TestModels.SchemaSerdeContext(model);

        var ex = Assert.Throws<GeneratorException>(() => Write(context, Path.GetFileName(model)));
        Assert.Equal($"{context.ServiceTitle} uses {protocol}, which schema serde does not support.", ex.Message);
    }
}

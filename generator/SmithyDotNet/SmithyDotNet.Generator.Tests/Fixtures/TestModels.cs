using System.Text.Json;
using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Customizations;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Model.Converters;
using SmithyDotNet.Generator.Model.Shapes;

namespace SmithyDotNet.Generator.Tests;

/// <summary>
/// Loads test models from <c>TestData</c>. Every model lives in its own file there: real service
/// extracts at the root, auth-scenario models under <c>Auth/</c>, models driving codegen tests
/// under <c>Codegen/</c>, customization-transform models under <c>Customizations/</c>, and models driving
/// model-loading/resolution tests under <c>Model/</c>.
/// </summary>
internal static class TestModels
{
    public static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new ShapeConverter() },
    };

    public static SmithyModel Load(string relativePath)
    {
        var bytes = File.ReadAllBytes(Path.Combine("TestData", relativePath));
        return JsonSerializer.Deserialize<SmithyModel>(bytes, Options)
            ?? throw new InvalidOperationException($"Model '{relativePath}' deserialized to null.");
    }

    public static GenerationContext Context(string relativePath) => Context(Load(relativePath));

    public static GenerationContext Context(SmithyModel model) =>
        new(new ServiceIndex(model), TestManifests.Example());

    /// <summary>A context for a service listed in <c>_schema-serde-services.json</c>, with <paramref name="customizations"/> applied as <see cref="Context(SmithyModel, CustomizationsModel)"/> applies them.</summary>
    public static GenerationContext SchemaSerdeContext(string relativePath, CustomizationsModel? customizations = null)
    {
        var model = Load(relativePath);
        customizations ??= new CustomizationsModel();
        CustomizationTransform.Apply(model, customizations);
        CustomizationValidator.Validate(model, customizations);
        return new(new ServiceIndex(model), TestManifests.Example(), customizations: customizations) { UsesSchemaSerde = true };
    }

    /// <summary>Applies <paramref name="customizations"/> to <paramref name="model"/> in BatchGenerator's order, then builds the context.</summary>
    public static GenerationContext Context(SmithyModel model, CustomizationsModel customizations)
    {
        CustomizationTransform.Apply(model, customizations);
        CustomizationValidator.Validate(model, customizations);
        return new(new ServiceIndex(model), TestManifests.Example(), customizations: customizations);
    }

    // A shape read on its own has no dictionary key to take its id from.
    public static Shape DeserializeShape(string json)
    {
        var shape = JsonSerializer.Deserialize<Shape>(json, Options) ?? throw new InvalidOperationException("Shape deserialized to null.");
        return shape with { Id = ShapeId.Parse("com.example#Shape") };
    }
}

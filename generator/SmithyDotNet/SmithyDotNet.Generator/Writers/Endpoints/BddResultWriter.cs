using System.Text.Json;
using SmithyDotNet.Generator.Model.Traits;

namespace SmithyDotNet.Generator.Writers.Endpoints;

/// <summary>
/// Emits the statement a BDD result resolves to: a <c>return new Endpoint(...)</c> or a
/// <c>throw new AmazonClientException(...)</c>.
/// <para />
/// The endpoint is built with an object initializer, so nothing is parsed when it is resolved:
/// <c>properties.authSchemes</c> becomes the typed <c>AuthSchemes</c> array, the other properties a
/// <c>PropertyBag</c> and the headers a dictionary.
/// </summary>
public sealed class BddResultWriter
{
    private readonly EndpointBddCompiler _compiler;

    // The authSchemes arrays that read nothing from the context, in the order the results first use them.
    // Each is emitted once as a static field instead of being created on every resolve.
    private readonly List<string> _sharedAuthSchemes = [];

    public BddResultWriter(EndpointBdd bdd, EndpointBddCompiler compiler)
    {
        _compiler = compiler;

        foreach (var result in bdd.Results)
        {
            var authSchemes = BuildAuthSchemes(result.Endpoint);
            if (authSchemes is null || authSchemes.Contains("context."))
            {
                continue;
            }
            if (!_sharedAuthSchemes.Contains(authSchemes))
            {
                _sharedAuthSchemes.Add(authSchemes);
            }
        }
    }

    /// <summary>Emits the static fields the endpoints refer to: AuthSchemes1, AuthSchemes2, ...</summary>
    public void WriteSharedAuthSchemes(CodeWriter writer)
    {
        for (var i = 0; i < _sharedAuthSchemes.Count; i++)
        {
            writer.WriteLine($"private static readonly EndpointAuthScheme[] AuthSchemes{i + 1} = {_sharedAuthSchemes[i]};");
        }
    }

    public void Write(CodeWriter writer, EndpointRule result)
    {
        switch (result.Type)
        {
            case "endpoint":
                var endpoint = result.Endpoint ?? throw new GeneratorException("BDD endpoint result is missing its endpoint definition.");
                WriteEndpoint(writer, endpoint);
                break;
            case "error":
                var error = result.Error ?? throw new GeneratorException("BDD error result is missing its error message.");
                writer.WriteLine($"throw new AmazonClientException({_compiler.BuildTemplate(error)});");
                break;
            default:
                throw new GeneratorException($"Unsupported BDD result type '{result.Type}' (results must be 'endpoint' or 'error').");
        }
    }

    private void WriteEndpoint(CodeWriter writer, EndpointDefinition endpoint)
    {
        var members = new List<string>();

        var authSchemes = BuildAuthSchemes(endpoint);
        if (authSchemes is not null)
        {
            var shared = _sharedAuthSchemes.IndexOf(authSchemes);
            if (shared >= 0)
            {
                authSchemes = $"AuthSchemes{shared + 1}";
            }
            members.Add($"AuthSchemes = {authSchemes},");
        }

        if (endpoint.Properties is { ValueKind: JsonValueKind.Object } properties)
        {
            var entries = properties.EnumerateObject()
                .Where(property => property.Name != "authSchemes")
                .Select(property => $"[{CodeWriter.Literal(property.Name)}] = {BuildPropertyValue(property.Value)}")
                .ToList();
            if (entries.Count > 0)
            {
                members.Add($"Attributes = new PropertyBag {{ {string.Join(", ", entries)} }},");
            }
        }

        if (endpoint.Headers is { ValueKind: JsonValueKind.Object } headers)
        {
            var entries = headers.EnumerateObject()
                .Select(header => $"[{CodeWriter.Literal(header.Name)}] = {BuildStringList(header.Value, $"endpoint header '{header.Name}'")}")
                .ToList();
            if (entries.Count > 0)
            {
                members.Add($"Headers = new Dictionary<string, IList<string>> {{ {string.Join(", ", entries)} }},");
            }
        }

        var url = _compiler.BuildString(endpoint.Url);
        if (members.Count == 0)
        {
            writer.WriteLine($"return new Endpoint({url});");
            return;
        }

        writer.OpenBlock($"return new Endpoint({url})", "};", () => writer.WriteLines(members));
    }

    // The EndpointAuthScheme[] for an endpoint's properties.authSchemes, or null when it has none.
    private string? BuildAuthSchemes(EndpointDefinition? endpoint)
    {
        if (endpoint?.Properties is not { ValueKind: JsonValueKind.Object } properties)
        {
            return null;
        }
        if (!properties.TryGetProperty("authSchemes", out var schemes))
        {
            return null;
        }
        if (schemes.ValueKind != JsonValueKind.Array)
        {
            throw new GeneratorException("BDD endpoint property 'authSchemes' must be an array.");
        }

        return $"new EndpointAuthScheme[] {{ {string.Join(", ", schemes.EnumerateArray().Select(BuildAuthScheme))} }}";
    }

    private static readonly string[] AuthSchemeFields = ["name", "signingName", "signingRegion", "signingRegionSet", "disableDoubleEncoding"];

    private string BuildAuthScheme(JsonElement scheme)
    {
        if (scheme.ValueKind != JsonValueKind.Object)
        {
            throw new GeneratorException("BDD authSchemes entry must be an object.");
        }
        if (!scheme.TryGetProperty("name", out _))
        {
            throw new GeneratorException("BDD authSchemes entry is missing its 'name'.");
        }

        // An unknown field fails loudly rather than being dropped.
        foreach (var field in scheme.EnumerateObject())
        {
            if (!AuthSchemeFields.Contains(field.Name))
            {
                throw new GeneratorException($"Unsupported BDD authSchemes field '{field.Name}'.");
            }
        }

        var name = BuildAuthSchemeField(scheme, "name");
        var signingName = BuildAuthSchemeField(scheme, "signingName");
        var signingRegion = BuildAuthSchemeField(scheme, "signingRegion");
        var signingRegionSet = BuildAuthSchemeField(scheme, "signingRegionSet");
        var disableDoubleEncoding = BuildAuthSchemeField(scheme, "disableDoubleEncoding");
        return $"new EndpointAuthScheme({name}, {signingName}, {signingRegion}, {signingRegionSet}, {disableDoubleEncoding})";
    }

    private string BuildAuthSchemeField(JsonElement scheme, string field)
    {
        // A field the model leaves out is passed as null, so Endpoint.Attributes leaves it out too and the
        // bag matches the one the tree provider parses from JSON.
        if (!scheme.TryGetProperty(field, out var value))
        {
            return "null";
        }
        if (field == "signingRegionSet")
        {
            return BuildStringList(value, "authSchemes 'signingRegionSet'");
        }
        if (field == "disableDoubleEncoding")
        {
            if (value.ValueKind != JsonValueKind.True && value.ValueKind != JsonValueKind.False)
            {
                throw new GeneratorException("BDD authSchemes 'disableDoubleEncoding' must be a boolean literal.");
            }
            return _compiler.BuildValue(value);
        }

        return _compiler.BuildString(value);
    }

    private string BuildStringList(JsonElement values, string what)
    {
        if (values.ValueKind != JsonValueKind.Array)
        {
            throw new GeneratorException($"BDD {what} must be an array.");
        }

        return $"new List<string> {{ {string.Join(", ", values.EnumerateArray().Select(_compiler.BuildString))} }}";
    }

    // Mirrors PropertyBag.FromJsonElement: an array is a List<object> and a plain object a nested PropertyBag.
    private string BuildPropertyValue(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Array)
        {
            return $"new List<object> {{ {string.Join(", ", value.EnumerateArray().Select(BuildPropertyValue))} }}";
        }
        if (value.ValueKind != JsonValueKind.Object || value.TryGetProperty("ref", out _) || value.TryGetProperty("fn", out _))
        {
            return _compiler.BuildValue(value);
        }

        var entries = value.EnumerateObject().Select(property => $"[{CodeWriter.Literal(property.Name)}] = {BuildPropertyValue(property.Value)}");
        return $"new PropertyBag {{ {string.Join(", ", entries)} }}";
    }
}

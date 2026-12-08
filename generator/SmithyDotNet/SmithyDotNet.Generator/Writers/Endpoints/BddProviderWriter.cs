using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model.Traits;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SmithyDotNet.Generator.Writers.Endpoints;

/// <summary>
/// Emits the endpoint provider (e.g. <c>AmazonCloudTrailDataEndpointProvider</c>) for a service
/// carrying a <c>smithy.rules#endpointBdd</c> trait. This provider decodes a BDD node array and
/// resolves the endpoint by evaluating conditions on demand via <c>BddEvaluator</c>.
/// </summary>
public sealed class BddProviderWriter(GenerationContext context, string modelFileName)
{
    // Shared state for the expression emitter / template unroller (set at the top of Write, since
    // the writer is instantiated once per service). RenderRef reads both.
    private IReadOnlyDictionary<string, string> _fieldByAssign = new Dictionary<string, string>();
    private IReadOnlyDictionary<string, string> _typeByAssign = new Dictionary<string, string>();
    private HashSet<string> _paramNames = [];

    // The authSchemes arrays whose values are all literals, in the order they are first used. Each one is emitted
    // once as a static readonly field (AuthSchemes1, AuthSchemes2, ...) instead of being rebuilt on every resolve.
    private List<string> _constantAuthSchemes = [];

    /// <summary>
    /// Emits the BDD endpoint provider source. The BDD is required; callers gate on
    /// <see cref="GenerationContext.HasEndpointBdd"/>.
    /// </summary>
    public string Write(CancellationToken cancellationToken = default)
    {
        var bdd = context.EndpointBdd ?? throw new GeneratorException("BddProviderWriter requires an endpoint BDD.");
        var className = $"{context.ClientName}EndpointProvider";
        var parametersName = $"{context.BaseName}EndpointParameters";
        var assignFields = CollectAssignFields(bdd);
        _fieldByAssign = assignFields.ToDictionary(f => f.RawName, f => f.FieldName);
        _typeByAssign = assignFields.ToDictionary(f => f.RawName, f => f.Type);
        _paramNames = [.. bdd.Parameters.Keys];
        _constantAuthSchemes = CollectConstantAuthSchemes(bdd);

        var writer = new CodeWriter();
        FileHeader.WriteLicense(writer, modelFileName);
        FileHeader.WriteUsings(writer,
        [
            .. FileHeader.EndpointProviderUsings,
            "Amazon.Runtime.Internal.Endpoints",
            "Amazon.Runtime.Internal.Endpoints.StandardLibrary",
            $"{context.Namespace}.Endpoints",
        ]);
        writer.OpenNamespace($"{context.Namespace}.Internal", () =>
        {
            // Same class summary as the tree provider, since this is a drop-in replacement for it.
            writer.WriteLine("/// <summary>");
            writer.WriteLine($"/// Amazon {context.BaseName} endpoint provider.");
            writer.WriteLine("/// <para />");
            writer.WriteLine($"/// Resolves endpoint for given set of <see cref=\"{parametersName}\"/>.");
            writer.WriteLine("/// Can throw <see cref=\"AmazonClientException\"/> if endpoint resolution is unsuccessful.");
            writer.WriteLine("/// </summary>");
            // Context is private, so the base list names it qualified and EvaluateCondition is an explicit
            // interface implementation (a public signature cannot expose a private type).
            writer.OpenBlock($"public class {className} : IEndpointProvider, IBddConditionEvaluator<{className}.Context>", () =>
            {
                WriteContextClass(writer, parametersName, assignFields);
                writer.WriteLine();
                writer.WriteLine($"private static readonly int[] Nodes = BddNodeDecoder.Decode({CodeWriter.Literal(bdd.Nodes)});");
                writer.WriteLine($"private const int Root = {bdd.Root};");
                for (var i = 0; i < _constantAuthSchemes.Count; i++)
                {
                    writer.WriteLine($"private static readonly EndpointAuthScheme[] AuthSchemes{i + 1} = {_constantAuthSchemes[i]};");
                }
                writer.WriteLine();
                writer.WriteLine("/// <summary>");
                writer.WriteLine($"/// Resolves the endpoint for {parametersName}.");
                writer.WriteLine("/// </summary>");
                writer.OpenBlock("public Endpoint ResolveEndpoint(EndpointParameters parameters)", () =>
                {
                    WriteGuards(writer, bdd, parametersName);
                    writer.WriteLine();
                    writer.WriteLine("var context = new Context(typed);");
                    writer.WriteLine("var result = BddEvaluator.Evaluate(Nodes, Root, this, context);");
                    WriteResultsSwitch(writer, bdd);
                });
                writer.WriteLine();
                WriteEvaluateCondition(writer, bdd);
            });
        });

        return writer.ToFormattedString(cancellationToken);
    }

    /// <summary>How a resolved assign binding is emitted as a typed Context field.</summary>
    private sealed record AssignField(string RawName, string FieldName, string Type);

    /// <summary>
    /// Collects one typed field per distinct <c>assign</c> across the BDD's conditions, each named
    /// via <see cref="SdkNaming.ToPropertyIdentifier"/> and typed by its producing function.
    /// </summary>
    private static List<AssignField> CollectAssignFields(EndpointBdd bdd)
    {
        var usedNames = new Dictionary<string, int>();
        var seen = new HashSet<string>();
        var fields = new List<AssignField>();
        // Assigns precede their uses in condition order, so a getAttr's target type is already known.
        var typeByAssign = new Dictionary<string, string>();
        foreach (var condition in bdd.Conditions)
        {
            // The same assign can appear on several conditions (BDD node sharing); emit one field.
            if (condition.Assign is not { } assign || !seen.Add(assign))
            {
                continue;
            }

            var fieldName = SdkNaming.ToPropertyIdentifier(assign, usedNames);
            // A getAttr assign takes the attribute's static type when its target's type is known
            // (e.g. Arn.resourceId[1] -> string), so later reads of the field need no cast.
            var type = condition.Fn == "getAttr"
                ? StaticTypeOf(condition.Argv, "getAttr", typeByAssign) ?? "object"
                : AssignFieldType(condition.Fn);
            typeByAssign[assign] = type;
            fields.Add(new AssignField(assign, fieldName, type));
        }

        return fields;
    }

    /// <summary>
    /// Maps an assigning function to the runtime type its result binds to. Runtime types are fully
    /// qualified: inside <c>Amazon.{Service}.Internal</c> a bare <c>Arn</c> binds to <c>Amazon.Arn</c>.
    /// </summary>
    private static string AssignFieldType(string fn) => fn switch
    {
        "aws.partition" => PartitionType,
        "aws.parseArn" => ArnType,
        "parseURL" => UrlType,
        "substring" => "string",
        "uriEncode" => "string",
        "getAttr" => "object",
        "split" => "IList<string>",
        // Every ite assign in the fleet selects between two strings (e.g. ".dualstack" / "").
        "ite" => "string",
        _ => throw new GeneratorException($"BDD assign uses unsupported function '{fn}'."),
    };

    private const string PartitionType = "global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition";
    private const string ArnType = "global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Arn";
    private const string UrlType = "global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.URL";

    // Typed members of the Core result types, mirroring each type's indexer. Bool members read as
    // bool? because they are reached through ?. on a possibly-null target.
    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> TypedMembers =
        new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            [PartitionType] = new Dictionary<string, string>
            {
                ["name"] = "string",
                ["dnsSuffix"] = "string",
                ["dualStackDnsSuffix"] = "string",
                ["implicitGlobalRegion"] = "string",
                ["supportsFIPS"] = "bool?",
                ["supportsDualStack"] = "bool?",
            },
            [ArnType] = new Dictionary<string, string>
            {
                ["partition"] = "string",
                ["service"] = "string",
                ["region"] = "string",
                ["accountId"] = "string",
                ["resourceId"] = "List<string>",
            },
            [UrlType] = new Dictionary<string, string>
            {
                ["scheme"] = "string",
                ["authority"] = "string",
                ["path"] = "string",
                ["normalizedPath"] = "string",
                ["isIp"] = "bool?",
            },
        };

    // A getAttr path the typed emitter handles: "member", "member[n]" or "[n]" (n may be negative).
    private static readonly Regex TypedPath = new(@"^(?<member>[A-Za-z_][A-Za-z0-9_]*)?(\[(?<index>-?\d+)\])?$");

    /// <summary>
    /// The static type of <c>getAttr(target, path)</c> when the target's type is known and the path
    /// is one the typed emitter handles; otherwise null, and the read falls back to <c>Fn.GetAttr</c>.
    /// </summary>
    private static string? TypedAttrType(string? targetType, string path)
    {
        var match = TypedPath.Match(path);
        if (targetType is null || !match.Success || path.Length == 0)
        {
            return null;
        }

        var member = match.Groups["member"].Value;
        var memberType = member.Length == 0
            ? targetType
            : TypedMembers.TryGetValue(targetType, out var members) && members.TryGetValue(member, out var type) ? type : null;
        if (!match.Groups["index"].Success)
        {
            return member.Length == 0 ? null : memberType;
        }

        // Indexing goes through ListItemOrNull, which needs an IList<string>.
        return memberType is "List<string>" or "IList<string>" ? "string" : null;
    }

    // The static type of a function argument, or null when it isn't known at generation time.
    // Parameter refs are unknown on purpose: stringArray params are IEnumerable<string>, not IList.
    private static string? StaticTypeOf(JsonElement arg, IReadOnlyDictionary<string, string> typeByAssign)
    {
        if (arg.ValueKind != JsonValueKind.Object)
        {
            return null;
        }
        if (arg.TryGetProperty("ref", out var reference))
        {
            return typeByAssign.TryGetValue(reference.GetString() ?? string.Empty, out var type) ? type : null;
        }
        return arg.TryGetProperty("fn", out var fn) ? StaticTypeOf(ReadArgv(arg), fn.GetString() ?? string.Empty, typeByAssign) : null;
    }

    private static string? StaticTypeOf(IReadOnlyList<JsonElement> argv, string fn, IReadOnlyDictionary<string, string> typeByAssign) => fn switch
    {
        "getAttr" when argv.Count == 2 && argv[1].ValueKind == JsonValueKind.String
            => TypedAttrType(StaticTypeOf(argv[0], typeByAssign), argv[1].GetString() ?? string.Empty),
        "aws.partition" or "aws.parseArn" or "parseURL" or "split" => AssignFieldType(fn),
        _ => null,
    };

    /// <summary>
    /// Emits a typed read for <c>getAttr(target, path)</c>: <c>target?.member</c>, or
    /// <c>ListItemOrNull(target?.member, n)</c> for an indexed path. Same results as
    /// <c>Fn.GetAttr</c> (null target -> null, negative index counts from the end, out of range -> null)
    /// without parsing the path or boxing bool members. Returns null when the read must stay on GetAttr.
    /// </summary>
    private static string? TypedGetAttr(string target, string? targetType, string path)
    {
        if (TypedAttrType(targetType, path) is null)
        {
            return null;
        }

        var match = TypedPath.Match(path);
        var member = match.Groups["member"].Value;
        var access = member.Length == 0 ? target : $"{target}?.{member}";
        return match.Groups["index"].Success ? $"ListItemOrNull({access}, {match.Groups["index"].Value})" : access;
    }

    /// <summary>
    /// Emits the per-resolve <c>Context</c>: the typed parameters plus one mutable field per assign,
    /// replacing the tree provider's loosely-typed <c>refs</c> dictionary.
    /// </summary>
    private static void WriteContextClass(CodeWriter writer, string parametersName, List<AssignField> assignFields)
    {
        writer.OpenBlock("private sealed class Context", () =>
        {
            writer.WriteLine($"public {parametersName} Parameters {{ get; }}");
            foreach (var field in assignFields)
            {
                writer.WriteLine($"public {field.Type} {field.FieldName} {{ get; set; }}");
            }

            writer.WriteLine();
            writer.OpenBlock($"public Context({parametersName} parameters)", () =>
            {
                writer.WriteLine("Parameters = parameters;");
            });
        });
    }

    private static void WriteGuards(CodeWriter writer, EndpointBdd bdd, string parametersName)
    {
        writer.OpenBlock("if (parameters == null)", () =>
        {
            writer.WriteLine("throw new ArgumentNullException(\"parameters\");");
        });

        // Cast first so required checks read the typed property (no boxing) instead of the object
        // indexer. A plain EndpointParameters now fails this cast rather than the checks below.
        writer.WriteLine($"var typed = ({parametersName})parameters;");

        // Required parameters must be present before traversal reads them.
        foreach (var (name, parameter) in bdd.Parameters)
        {
            if (parameter.Required)
            {
                writer.OpenBlock($"if (typed.{name} == null)", () =>
                {
                    writer.WriteLine($"throw new AmazonClientException(\"{name} parameter must be set for endpoint resolution\");");
                });
            }
        }
    }

    private void WriteResultsSwitch(CodeWriter writer, EndpointBdd bdd)
    {
        writer.OpenBlock("switch (result)", () =>
        {
            // Result index 0 is the implicit NoMatchRule (not serialized in bdd.Results).
            writer.WriteLine("case 0:");
            writer.Indent(() =>
                writer.WriteLine("""throw new AmazonClientException("Cannot resolve endpoint");"""));

            // Serialized results start at index 1: bdd.Results[i] => result index i + 1.
            for (var i = 0; i < bdd.Results.Count; i++)
            {
                var rule = bdd.Results[i];
                writer.WriteLine($"case {i + 1}:");
                writer.Indent(() => WriteResultBody(writer, rule));
            }

            writer.WriteLine("default:");
            writer.Indent(() =>
                writer.WriteLine("""throw new AmazonClientException("Cannot resolve endpoint");"""));
        });
    }

    private void WriteResultBody(CodeWriter writer, EndpointRule rule)
    {
        switch (rule.Type)
        {
            case "endpoint":
                var endpoint = rule.Endpoint ?? throw new GeneratorException("BDD endpoint result is missing its endpoint definition.");
                WriteEndpoint(writer, endpoint);
                break;
            case "error":
                var error = rule.Error ?? throw new GeneratorException("BDD error result is missing its error message.");
                writer.WriteLine($"throw new AmazonClientException({UnrollTemplate(error)});");
                break;
            default:
                throw new GeneratorException($"Unsupported BDD result type '{rule.Type}' (results must be 'endpoint' or 'error').");
        }
    }

    private void WriteEvaluateCondition(CodeWriter writer, EndpointBdd bdd)
    {
        writer.WriteLine("/// <summary>");
        writer.WriteLine("/// Evaluates the BDD condition at <paramref name=\"conditionIndex\"/> against the context.");
        writer.WriteLine("/// </summary>");
        writer.OpenBlock("bool IBddConditionEvaluator<Context>.EvaluateCondition(int conditionIndex, Context context)", () =>
        {
            writer.OpenBlock("switch (conditionIndex)", () =>
            {
                for (var i = 0; i < bdd.Conditions.Count; i++)
                {
                    var expr = BuildCondition(bdd.Conditions[i]);
                    writer.WriteLine($"case {i}:");
                    writer.Indent(() => writer.WriteLine($"return {expr};"));
                }

                writer.WriteLine("default:");
                writer.Indent(() =>
                    writer.WriteLine("""throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");"""));
            });
        });
    }

    private string BuildCondition(EndpointCondition condition)
    {
        var call = BuildCall(condition.Fn, condition.Argv);

        if (condition.Assign is { } assign)
        {
            return $"({RenderRef(assign)} = {call}) != null";
        }

        if (!IsBooleanFn(condition.Fn))
        {
            return $"{call} != null";
        }

        return call;
    }

    private string RenderRef(string name)
    {
        if (_fieldByAssign.TryGetValue(name, out var field))
        {
            return $"context.{field}";
        }
        if (_paramNames.Contains(name))
        {
            return $"context.Parameters.{name}";
        }
        throw new GeneratorException($"BDD ref '{name}' is neither a parameter nor an assign.");
    }

    // ArgCasts apply by position to every reference/function argument. ObjectArgCast applies only to
    // arguments whose static type is object (getAttr calls and getAttr assigns), so a typed overload
    // binds without casting arguments that are already typed.
    private sealed record Fn(string Name, bool IsBoolean, string[] ArgCasts, string? ObjectArgCast = null);

    private static readonly IReadOnlyDictionary<string, Fn> Functions = new Dictionary<string, Fn>
    {
        ["isSet"] = new("IsSet", true, []),
        // Fn.BooleanEquals(bool?, bool): object.Equals would box both operands.
        ["booleanEquals"] = new("BooleanEquals", true, [], ObjectArgCast: "bool?"),
        // Fn.StringEquals(string, string): object.Equals dispatches through a slower virtual call.
        ["stringEquals"] = new("StringEquals", true, [], ObjectArgCast: "string"),
        ["getAttr"] = new("GetAttr", false, []),
        ["not"] = new("!", true, []),
        ["aws.partition"] = new("Partition", false, ["string"]),
        ["aws.parseArn"] = new("ParseArn", false, ["string"]),
        ["parseURL"] = new("ParseURL", false, ["string"]),
        ["isValidHostLabel"] = new("IsValidHostLabel", true, ["string", "bool"]),
        ["substring"] = new("Substring", false, ["string", "int", "int", "bool"]),
        ["uriEncode"] = new("UriEncode", false, ["string"]),
        ["split"] = new("Split", false, ["string", "string"]),
        ["aws.isVirtualHostableS3Bucket"] = new("IsVirtualHostableS3Bucket", true, ["string", "bool"]),
    };

    // coalesce/ite are emitted as C# operators (?? and the ?: ternary) rather than Fn.* calls, so
    // they are boolean when their operands are. Everything else reads IsBoolean off Functions.
    private static bool IsBooleanFn(string fn) => fn switch
    {
        // An unassigned coalesce/ite can't be typed here: it may yield bool? or a string. No model uses
        // one as a top-level condition, so fail loudly rather than emit a condition of unknown type.
        "coalesce" or "ite" => throw new GeneratorException($"BDD function '{fn}' is only supported as an argument or an assign, not as a top-level condition."),
        _ => Functions.TryGetValue(fn, out var spec) ? spec.IsBoolean
            : throw new GeneratorException($"BDD condition function '{fn}' is not supported yet."),
    };

    private string BuildCall(string fn, IReadOnlyList<JsonElement> argv)
    {
        // coalesce -> a ?? b ?? ... (no boxing for bool?); ite -> cond == true ? then : else.
        if (fn == "coalesce")
        {
            // Parenthesized so a surrounding cast or comparison applies to the whole expression.
            return $"({string.Join(" ?? ", argv.Select(arg => BuildArgument(arg, spec: null, index: 0)))})";
        }
        if (fn == "ite")
        {
            if (argv.Count != 3)
            {
                throw new GeneratorException($"BDD function 'ite' expects exactly three arguments but got {argv.Count}.");
            }
            return $"({BuildArgument(argv[0], spec: null, index: 0)} == true "
                 + $"? {BuildArgument(argv[1], spec: null, index: 1)} "
                 + $": {BuildArgument(argv[2], spec: null, index: 2)})";
        }

        if (!Functions.TryGetValue(fn, out var fnSpec))
        {
            throw new GeneratorException($"BDD condition function '{fn}' is not supported yet.");
        }

        // "not" negates its single argument (e.g. !IsSet(...)) rather than emitting a call.
        if (fn == "not")
        {
            if (argv.Count != 1)
            {
                throw new GeneratorException($"BDD function 'not' expects exactly one argument but got {argv.Count}.");
            }
            return $"!{BuildArgument(argv[0], fnSpec, 0)}";
        }

        // getAttr on a known type reads the member directly instead of Fn.GetAttr's path lookup.
        if (fn == "getAttr" && argv.Count == 2 && argv[1].ValueKind == JsonValueKind.String
            && TypedGetAttr(BuildArgument(argv[0], fnSpec, 0), StaticTypeOf(argv[0], _typeByAssign), argv[1].GetString() ?? string.Empty) is { } typedRead)
        {
            return typedRead;
        }

        // BooleanEquals(bool?, bool) needs the literal second; every booleanEquals in the fleet has one.
        if (fn == "booleanEquals" && (argv.Count != 2 || argv[1].ValueKind is not (JsonValueKind.True or JsonValueKind.False)))
        {
            throw new GeneratorException("BDD function 'booleanEquals' is only supported with a boolean literal as its second argument.");
        }

        var args = argv.Select((arg, i) =>
        {
            var built = BuildArgument(arg, fnSpec, i);
            return fnSpec.ObjectArgCast is { } cast && IsObjectTyped(arg) ? $"({cast}){built}" : built;
        });
        return $"{fnSpec.Name}({string.Join(", ", args)})";
    }

    // An untyped getAttr (one that falls back to Fn.GetAttr) returns object, and so do the fields its
    // assigns bind to. Typed getAttr reads already have their member's type.
    private bool IsObjectTyped(JsonElement arg) =>
        arg.ValueKind == JsonValueKind.Object
        && ((arg.TryGetProperty("fn", out var fn) && fn.GetString() == "getAttr" && StaticTypeOf(arg, _typeByAssign) is null)
            || (arg.TryGetProperty("ref", out var reference)
                && _typeByAssign.TryGetValue(reference.GetString() ?? string.Empty, out var type)
                && type == "object"));

    private string BuildArgument(JsonElement arg, Fn? spec, int index)
    {
        switch (arg.ValueKind)
        {
            case JsonValueKind.String:
                return UnrollTemplate(arg.GetString() ?? string.Empty);
            case JsonValueKind.Number:
                return arg.GetRawText();
            case JsonValueKind.True:
                return "true";
            case JsonValueKind.False:
                return "false";
            case JsonValueKind.Object:
                // Only reference and nested-function arguments carry the function's argument cast.
                var cast = spec is not null && index < spec.ArgCasts.Length ? $"({spec.ArgCasts[index]})" : string.Empty;
                if (arg.TryGetProperty("ref", out var reference))
                {
                    return $"{cast}{RenderRef(reference.GetString() ?? string.Empty)}";
                }
                if (arg.TryGetProperty("fn", out var nestedFn))
                {
                    return $"{cast}{BuildCall(nestedFn.GetString() ?? string.Empty, ReadArgv(arg))}";
                }
                throw new GeneratorException("BDD function argument object has neither a 'ref' nor an 'fn'.");
            default:
                throw new GeneratorException($"Unsupported BDD function argument of kind '{arg.ValueKind}'.");
        }
    }

    private static IReadOnlyList<JsonElement> ReadArgv(JsonElement functionObject) =>
        functionObject.TryGetProperty("argv", out var argv) && argv.ValueKind == JsonValueKind.Array
        ? argv.EnumerateArray().ToList()
        : [];

    // A URL is a template string, a {"ref": ...}, or a {"fn": ...}; the latter two are cast to string.
    private string UnrollUrl(JsonElement url)
    {
        if (url.ValueKind == JsonValueKind.String)
        {
            return UnrollTemplate(url.GetString() ?? string.Empty);
        }
        if (url.ValueKind == JsonValueKind.Object)
        {
            if (url.TryGetProperty("ref", out var reference))
            {
                return $"(string){RenderRef(reference.GetString() ?? string.Empty)}";
            }
            if (url.TryGetProperty("fn", out var fn))
            {
                return $"(string){BuildCall(fn.GetString() ?? string.Empty, ReadArgv(url))}";
            }
        }
        throw new GeneratorException("BDD endpoint URL is not a template string, a reference, or a function.");
    }

    // Builds the Endpoint with an object initializer instead of the tree path's attributesJson /
    // headersJson strings, so resolution never parses JSON: properties.authSchemes becomes the typed
    // AuthSchemes list (Endpoint.Attributes synthesizes the "authSchemes" bag on demand), other
    // properties become a PropertyBag in PropertyBag.FromJsonElement's shape, and headers become a
    // Dictionary<string, IList<string>>.
    private void WriteEndpoint(CodeWriter writer, EndpointDefinition endpoint)
    {
        var url = UnrollUrl(endpoint.Url);
        var members = new List<string>();
        JsonElement? authSchemes = null;
        var otherProperties = new List<JsonProperty>();

        if (endpoint.Properties is { ValueKind: JsonValueKind.Object } properties)
        {
            foreach (var property in properties.EnumerateObject())
            {
                if (property.Name == "authSchemes")
                {
                    authSchemes = property.Value;
                }
                else
                {
                    otherProperties.Add(property);
                }
            }
        }

        if (authSchemes is { } schemes)
        {
            if (schemes.ValueKind != JsonValueKind.Array)
            {
                throw new GeneratorException("BDD endpoint property 'authSchemes' must be an array.");
            }
            var expression = BuildAuthSchemes(schemes);
            var constantIndex = _constantAuthSchemes.IndexOf(expression);
            members.Add(constantIndex >= 0 ? $"AuthSchemes = AuthSchemes{constantIndex + 1}," : $"AuthSchemes = {expression},");
        }

        if (otherProperties.Count > 0)
        {
            var entries = otherProperties.Select(p => $"[{CodeWriter.Literal(p.Name)}] = {BuildPropertyValue(p.Value)}");
            members.Add($"Attributes = new PropertyBag {{ {string.Join(", ", entries)} }},");
        }

        if (endpoint.Headers is { ValueKind: JsonValueKind.Object } headers && headers.EnumerateObject().Any())
        {
            var entries = headers.EnumerateObject().Select(BuildHeader);
            members.Add($"Headers = new Dictionary<string, IList<string>> {{ {string.Join(", ", entries)} }},");
        }

        if (members.Count == 0)
        {
            writer.WriteLine($"return new Endpoint({url});");
            return;
        }

        writer.OpenBlock($"return new Endpoint({url})", "};", () =>
        {
            foreach (var member in members)
            {
                writer.WriteLine(member);
            }
        });
    }

    private string BuildAuthSchemes(JsonElement schemes) =>
        $"new EndpointAuthScheme[] {{ {string.Join(", ", schemes.EnumerateArray().Select(BuildAuthScheme))} }}";

    // The distinct authSchemes arrays across the results that contain no template, so every resolve that reaches
    // them can share one array instead of allocating it.
    private List<string> CollectConstantAuthSchemes(EndpointBdd bdd)
    {
        var constants = new List<string>();
        foreach (var rule in bdd.Results)
        {
            if (rule.Type == "endpoint"
                && rule.Endpoint?.Properties is { ValueKind: JsonValueKind.Object } properties
                && properties.TryGetProperty("authSchemes", out var schemes)
                && schemes.ValueKind == JsonValueKind.Array
                && schemes.EnumerateArray().All(IsConstantAuthScheme))
            {
                var expression = BuildAuthSchemes(schemes);
                if (!constants.Contains(expression))
                {
                    constants.Add(expression);
                }
            }
        }
        return constants;
    }

    private static bool IsConstantAuthScheme(JsonElement scheme) =>
        scheme.ValueKind == JsonValueKind.Object && scheme.EnumerateObject().All(field => IsConstantValue(field.Value));

    private static bool IsConstantValue(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => !(value.GetString() ?? string.Empty).Contains('{'),
        JsonValueKind.True or JsonValueKind.False => true,
        JsonValueKind.Array => value.EnumerateArray().All(IsConstantValue),
        _ => false,
    };

    // One authSchemes entry -> new EndpointAuthScheme(name, signingName, signingRegion, signingRegionSet,
    // disableDoubleEncoding). Absent fields are null so Endpoint.Attributes omits them, matching the
    // bag the tree path parses from JSON. Unknown keys fail loudly rather than being dropped.
    private string BuildAuthScheme(JsonElement scheme)
    {
        if (scheme.ValueKind != JsonValueKind.Object)
        {
            throw new GeneratorException("BDD authSchemes entry must be an object.");
        }

        string name = "null", signingName = "null", signingRegion = "null", signingRegionSet = "null", disableDoubleEncoding = "null";
        foreach (var field in scheme.EnumerateObject())
        {
            switch (field.Name)
            {
                case "name":
                    name = BuildStringValue(field.Value);
                    break;
                case "signingName":
                    signingName = BuildStringValue(field.Value);
                    break;
                case "signingRegion":
                    signingRegion = BuildStringValue(field.Value);
                    break;
                case "signingRegionSet":
                    if (field.Value.ValueKind != JsonValueKind.Array)
                    {
                        throw new GeneratorException("BDD authSchemes 'signingRegionSet' must be an array.");
                    }
                    signingRegionSet = $"new List<string> {{ {string.Join(", ", field.Value.EnumerateArray().Select(BuildStringValue))} }}";
                    break;
                case "disableDoubleEncoding":
                    disableDoubleEncoding = field.Value.ValueKind switch
                    {
                        JsonValueKind.True => "true",
                        JsonValueKind.False => "false",
                        _ => throw new GeneratorException("BDD authSchemes 'disableDoubleEncoding' must be a boolean literal."),
                    };
                    break;
                default:
                    throw new GeneratorException($"Unsupported BDD authSchemes field '{field.Name}'.");
            }
        }

        if (name == "null")
        {
            throw new GeneratorException("BDD authSchemes entry is missing its 'name'.");
        }
        return $"new EndpointAuthScheme({name}, {signingName}, {signingRegion}, {signingRegionSet}, {disableDoubleEncoding})";
    }

    // A header is a name -> array of template strings.
    private string BuildHeader(JsonProperty header)
    {
        if (header.Value.ValueKind != JsonValueKind.Array)
        {
            throw new GeneratorException($"BDD endpoint header '{header.Name}' must be an array.");
        }
        var values = header.Value.EnumerateArray().Select(BuildStringValue);
        return $"[{CodeWriter.Literal(header.Name)}] = new List<string> {{ {string.Join(", ", values)} }}";
    }

    // A string-typed value: a template string, or a {"ref"}/{"fn"} cast to string.
    private string BuildStringValue(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => UnrollTemplate(value.GetString() ?? string.Empty),
        JsonValueKind.Object => $"(string){BuildArgument(value, null, 0)}",
        _ => throw new GeneratorException($"Expected a string-valued BDD template but found '{value.ValueKind}'."),
    };

    // Mirrors PropertyBag.FromJsonElement: arrays -> List<object>, plain objects -> nested PropertyBag,
    // {"ref"}/{"fn"} objects and scalars -> the expression emitter.
    private string BuildPropertyValue(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Array:
                return $"new List<object> {{ {string.Join(", ", value.EnumerateArray().Select(BuildPropertyValue))} }}";
            case JsonValueKind.Object when !value.TryGetProperty("ref", out _) && !value.TryGetProperty("fn", out _):
                var entries = value.EnumerateObject().Select(p => $"[{CodeWriter.Literal(p.Name)}] = {BuildPropertyValue(p.Value)}");
                return $"new PropertyBag {{ {string.Join(", ", entries)} }}";
            default:
                return BuildArgument(value, null, 0);
        }
    }

    // Reproduces Fn.Interpolate's grammar at generation time, emitting a C# $"..." interpolated
    // literal instead of resolving: {ref} -> {RenderRef(ref)}, {ref#path} -> Fn.GetAttr(...), with
    // {{ and }} as literal braces. A template with no placeholders becomes a plain string literal.
    private string UnrollTemplate(string template)
    {
        if (!template.Contains('{'))
        {
            return CodeWriter.Literal(template);
        }

        var body = new System.Text.StringBuilder();
        var i = 0;
        while (i < template.Length)
        {
            var c = template[i];
            if (c == '{' && i + 1 < template.Length && template[i + 1] == '{')
            {
                body.Append("{{");
                i += 2;
            }
            else if (c == '}' && i + 1 < template.Length && template[i + 1] == '}')
            {
                body.Append("}}");
                i += 2;
            }
            else if (c == '{')
            {
                var close = template.IndexOf('}', i + 1);
                if (close < 0)
                {
                    throw new GeneratorException($"BDD template is missing a closing brace: '{template}'.");
                }
                var placeholder = template.Substring(i + 1, close - i - 1);
                var hash = placeholder.IndexOf('#');
                if (hash >= 0)
                {
                    var refName = placeholder.Substring(0, hash);
                    var path = placeholder.Substring(hash + 1).Replace("#", string.Empty);
                    var target = RenderRef(refName);
                    var read = TypedGetAttr(target, _typeByAssign.GetValueOrDefault(refName), path)
                        ?? $"Fn.GetAttr({target}, \"{path}\")";
                    body.Append($"{{{read}}}");
                }
                else
                {
                    body.Append($"{{{RenderRef(placeholder)}}}");
                }
                i = close + 1;
            }
            else
            {
                // Escape characters that are special inside a C# interpolated verbatim-free literal.
                body.Append(c switch
                {
                    '"' => "\\\"",
                    '\\' => "\\\\",
                    _ => c.ToString(),
                });
                i++;
            }
        }

        return $"$\"{body}\"";
    }
}

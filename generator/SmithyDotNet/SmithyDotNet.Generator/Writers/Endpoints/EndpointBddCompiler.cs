using System.Text.Json;
using System.Text.RegularExpressions;
using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model.Traits;

namespace SmithyDotNet.Generator.Writers.Endpoints;

/// <summary>
/// Compiles the conditions, values and templates of a Smithy endpoint BDD into C# expressions over the
/// provider's <c>Context</c>: parameters are read from <c>context.Parameters</c> and each <c>assign</c>
/// from its own typed property. The emitted code calls the runtime standard library, imported via
/// <c>using static Amazon.Runtime.Internal.Endpoints.StandardLibrary.Fn</c>.
/// <para />
/// Unsupported functions fail loudly rather than emitting code with unverified semantics.
/// </summary>
public sealed class EndpointBddCompiler
{
    /// <summary>The <c>Context</c> property an <c>assign</c> is stored in.</summary>
    public sealed record AssignField(string Name, string Type);

    private readonly IReadOnlyDictionary<string, EndpointParameter> _parameters;
    private readonly Dictionary<string, EndpointCondition> _conditionByAssign = [];
    private readonly Dictionary<string, string> _fieldNameByAssign = [];
    private readonly Dictionary<string, AssignField> _fieldByAssign = [];

    public EndpointBddCompiler(EndpointBdd bdd)
    {
        _parameters = bdd.Parameters;

        // Every assign is known before anything is compiled, so a condition can read one that a later condition sets.
        var assigns = new List<string>();
        var usedFieldNames = new Dictionary<string, int>();
        foreach (var condition in bdd.Conditions)
        {
            // Several conditions can carry the same assign (BDD node sharing); they share one field.
            if (condition.Assign is null || _conditionByAssign.ContainsKey(condition.Assign))
            {
                continue;
            }

            _conditionByAssign[condition.Assign] = condition;
            _fieldNameByAssign[condition.Assign] = SdkNaming.ToPropertyIdentifier(condition.Assign, usedFieldNames);
            assigns.Add(condition.Assign);
        }

        foreach (var assign in assigns)
        {
            AssignFields.Add(FieldFor(assign));
        }
        foreach (var condition in bdd.Conditions)
        {
            Conditions.Add(CompileCondition(condition));
        }
    }

    /// <summary>One field per distinct <c>assign</c>, in the order the conditions introduce them.</summary>
    public List<AssignField> AssignFields { get; } = [];

    /// <summary>The boolean expression for each of the BDD's conditions, by condition index.</summary>
    public List<string> Conditions { get; } = [];

    /// <summary>The expression for a literal, a template string, a <c>{"ref"}</c> or a <c>{"fn"}</c>.</summary>
    public string BuildValue(JsonElement value) => CompileValue(value).Code;

    /// <summary>The expression for a value used where a string is needed: a URL, a header or an auth scheme field.</summary>
    public string BuildString(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.String && value.ValueKind != JsonValueKind.Object)
        {
            throw new GeneratorException($"Expected a string-valued BDD template but found '{value.ValueKind}'.");
        }

        return CompileArgument(value, "string");
    }

    private static readonly Regex TemplateToken = new("""
          (?<escaped> \{\{ | \}\} )         # a literal brace, which a C# interpolated string escapes the same way
        | \{ (?<placeholder> [^{}]+ ) \}    # {ref} or {ref#path}
        | (?<unmatched> [{}] )              # any other brace
        """, RegexOptions.IgnorePatternWhitespace);

    /// <summary>
    /// Builds a template as an interpolated string, so nothing is parsed when the endpoint is resolved.
    /// A template with no placeholders becomes a plain string literal.
    /// </summary>
    public string BuildTemplate(string template)
    {
        var literal = CodeWriter.Literal(template);
        if (!template.Contains('{') && !template.Contains('}'))
        {
            return literal;
        }

        // Runs over the quoted literal, so the text between placeholders is already escaped for C#.
        return "$" + TemplateToken.Replace(literal, token =>
        {
            if (token.Groups["unmatched"].Success)
            {
                throw new GeneratorException($"BDD template has an unmatched brace: '{template}'.");
            }
            if (token.Groups["placeholder"].Success)
            {
                return "{" + BuildPlaceholder(token.Groups["placeholder"].Value) + "}";
            }

            return token.Value;
        });
    }

    // {ref} reads the value and {ref#path} one of its attributes.
    private string BuildPlaceholder(string placeholder)
    {
        var parts = placeholder.Split('#');
        var target = CompileRef(parts[0]);
        if (parts.Length == 1)
        {
            return target.Code;
        }

        return CompileAttributeRead(target, parts[1]).Code;
    }

    private string CompileCondition(EndpointCondition condition)
    {
        var call = CompileCall(condition.Fn, condition.Argv);
        if (condition.Assign is null)
        {
            if (call.Type == "bool")
            {
                return call.Code;
            }

            // A condition that isn't a bool holds when it has a value.
            return $"{call.Code} != null";
        }

        var field = FieldFor(condition.Assign);
        return $"(context.{field.Name} = {call.Code}) != null";
    }

    // The field's type is the type of the call that sets it, worked out the first time the field is needed.
    private AssignField FieldFor(string assign)
    {
        if (_fieldByAssign.TryGetValue(assign, out var existing))
        {
            return existing;
        }

        // A call that reads its own assign sees it as an object, since its type isn't known yet.
        var name = _fieldNameByAssign[assign];
        _fieldByAssign[assign] = new AssignField(name, "object");

        var condition = _conditionByAssign[assign];
        var type = CompileCall(condition.Fn, condition.Argv).Type;

        // An assigning condition holds when the value isn't null, which a bool never is.
        if (type == "bool")
        {
            throw new GeneratorException($"BDD assign '{assign}' stores a bool, which is not supported.");
        }

        var field = new AssignField(name, type);
        _fieldByAssign[assign] = field;
        return field;
    }

    // A C# expression and its C# type. The Compile* methods return one; the Build* methods return only the code.
    private sealed record Expression(string Code, string Type);

    private Expression CompileValue(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                return new(BuildTemplate(value.GetString() ?? string.Empty), "string");
            case JsonValueKind.Number:
                return new(value.GetRawText(), "int");
            case JsonValueKind.True:
                return new("true", "bool");
            case JsonValueKind.False:
                return new("false", "bool");
            case JsonValueKind.Object:
                if (value.TryGetProperty("ref", out var reference))
                {
                    return CompileRef(reference.GetString() ?? string.Empty);
                }
                if (value.TryGetProperty("fn", out var fn))
                {
                    return CompileCall(fn.GetString() ?? string.Empty, ArgvOf(value));
                }
                throw new GeneratorException("BDD value object has neither a 'ref' nor an 'fn'.");
            default:
                throw new GeneratorException($"Unsupported BDD value of kind '{value.ValueKind}'.");
        }
    }

    private Expression CompileRef(string name)
    {
        if (_conditionByAssign.ContainsKey(name))
        {
            var field = FieldFor(name);
            return new($"context.{field.Name}", field.Type);
        }
        if (_parameters.TryGetValue(name, out var parameter))
        {
            return new($"context.Parameters.{name}", EndpointParametersWriter.NativeType(parameter.Type));
        }

        throw new GeneratorException($"BDD ref '{name}' is neither a parameter nor an assign.");
    }

    // Fully qualified: inside Amazon.{Service}.Internal a bare Arn binds to Amazon.Arn.
    private const string PartitionType = "global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Partition";
    private const string ArnType = "global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.Arn";
    private const string UrlType = "global::Amazon.Runtime.Internal.Endpoints.StandardLibrary.URL";

    // The runtime method a BDD function calls.
    private sealed record RuntimeMethod(string Name, string ReturnType, string[] ParameterTypes);

    private static readonly IReadOnlyDictionary<string, RuntimeMethod> Methods = new Dictionary<string, RuntimeMethod>
    {
        ["isSet"] = new("IsSet", "bool", ["object"]),
        // The typed overloads avoid object.Equals, which boxes bools and is a virtual call for strings.
        ["booleanEquals"] = new("BooleanEquals", "bool", ["bool?", "bool"]),
        ["stringEquals"] = new("StringEquals", "bool", ["string", "string"]),
        ["getAttr"] = new("GetAttr", "object", ["object", "string"]),
        ["aws.partition"] = new("Partition", PartitionType, ["string"]),
        ["aws.parseArn"] = new("ParseArn", ArnType, ["string"]),
        ["parseURL"] = new("ParseURL", UrlType, ["string"]),
        ["isValidHostLabel"] = new("IsValidHostLabel", "bool", ["string", "bool"]),
        ["substring"] = new("Substring", "string", ["string", "int", "int", "bool"]),
        ["uriEncode"] = new("UriEncode", "string", ["string"]),
        ["split"] = new("Split", "IList<string>", ["string", "string", "int"]),
        ["aws.isVirtualHostableS3Bucket"] = new("IsVirtualHostableS3Bucket", "bool", ["string", "bool"]),
    };

    private Expression CompileCall(string fn, IReadOnlyList<JsonElement> argv)
    {
        switch (fn)
        {
            case "coalesce":
                return CompileCoalesce(argv);
            case "ite":
                return CompileIte(argv);
            case "not":
                return CompileNot(argv);
            case "getAttr":
                return CompileGetAttr(argv);
            case "stringEquals":
                return CompileStringEquals(argv);
            default:
                return CompileMethodCall(fn, argv);
        }
    }

    // The general case: the function is one runtime method and each argument one of its parameters.
    private Expression CompileMethodCall(string fn, IReadOnlyList<JsonElement> argv)
    {
        var method = MethodFor(fn);
        return new($"{method.Name}({CompileArguments(fn, argv)})", method.ReturnType);
    }

    private string CompileArguments(string fn, IReadOnlyList<JsonElement> argv)
    {
        var parameterTypes = MethodFor(fn).ParameterTypes;
        RequireArguments(fn, argv, parameterTypes.Length);

        var arguments = new List<string>();
        for (var i = 0; i < argv.Count; i++)
        {
            arguments.Add(CompileArgument(argv[i], parameterTypes[i]));
        }

        return string.Join(", ", arguments);
    }

    // Casts a value that doesn't already have the parameter's type, e.g. the object GetAttr returns.
    private string CompileArgument(JsonElement value, string parameterType)
    {
        var argument = CompileValue(value);
        if (parameterType == "object" || parameterType == argument.Type)
        {
            return argument.Code;
        }
        // A bool is also a bool?.
        if (parameterType == argument.Type + "?")
        {
            return argument.Code;
        }
        // Casting to a bool or an int would throw when the endpoint is resolved and the value is null.
        if (parameterType == "bool" || parameterType == "int")
        {
            throw new GeneratorException($"BDD argument '{argument.Code}' is a {argument.Type} where a {parameterType} is required.");
        }

        return $"({parameterType}){argument.Code}";
    }

    private static RuntimeMethod MethodFor(string fn)
    {
        if (Methods.TryGetValue(fn, out var method))
        {
            return method;
        }

        throw new GeneratorException($"BDD function '{fn}' is not supported yet.");
    }

    // coalesce, ite and not are emitted as C# operators rather than calls, so their operands are never boxed.
    private Expression CompileCoalesce(IReadOnlyList<JsonElement> argv)
    {
        if (argv.Count == 0)
        {
            throw new GeneratorException("BDD function 'coalesce' expects at least one argument.");
        }

        var operands = argv.Select(CompileValue).ToList();
        var code = $"({string.Join(" ?? ", operands.Select(operand => operand.Code))})";

        // a ?? b has b's type (bool for a bool? and false), unless an operand is an object.
        if (operands.Any(operand => operand.Type == "object"))
        {
            return new(code, "object");
        }

        return new(code, operands[^1].Type);
    }

    private Expression CompileIte(IReadOnlyList<JsonElement> argv)
    {
        RequireArguments("ite", argv, 3);
        var condition = CompileValue(argv[0]);
        var whenTrue = CompileValue(argv[1]);
        var whenFalse = CompileValue(argv[2]);

        // "== true" because the condition can be a bool?.
        return new($"({condition.Code} == true ? {whenTrue.Code} : {whenFalse.Code})", whenTrue.Type);
    }

    private Expression CompileNot(IReadOnlyList<JsonElement> argv)
    {
        RequireArguments("not", argv, 1);
        return new($"!{CompileValue(argv[0]).Code}", "bool");
    }

    private Expression CompileStringEquals(IReadOnlyList<JsonElement> argv)
    {
        RequireArguments("stringEquals", argv, 2);

        // stringEquals(coalesce(substring(...), ""), expected) -> SubstringEquals, which compares without creating the substring.
        var substring = CoalescedSubstring(argv[0]);
        if (substring is not null)
        {
            return new($"SubstringEquals({CompileArguments("substring", substring)}, {CompileArgument(argv[1], "string")})", "bool");
        }

        return CompileMethodCall("stringEquals", argv);
    }

    private Expression CompileGetAttr(IReadOnlyList<JsonElement> argv)
    {
        RequireArguments("getAttr", argv, 2);
        var path = StringLiteral(argv[1]);
        if (path is null)
        {
            // A computed path can only be followed at run time.
            return CompileMethodCall("getAttr", argv);
        }

        // getAttr(split(...), "[n]") -> SplitItemOrNull, which creates only the item it returns.
        var split = ArgumentsOf(argv[0], "split");
        var attribute = ParsePath(path);
        if (split is not null && attribute is not null && attribute.Member.Length == 0)
        {
            return new($"SplitItemOrNull({CompileArguments("split", split)}, {attribute.Index})", "string");
        }

        return CompileAttributeRead(CompileValue(argv[0]), path);
    }

    // Reads the attribute directly when the target's type is known. Otherwise calls the runtime's GetAttr,
    // which parses the path, boxes bools and returns object.
    private static Expression CompileAttributeRead(Expression target, string path)
    {
        var getAttr = new Expression($"GetAttr({target.Code}, {CodeWriter.Literal(path)})", "object");
        var attribute = ParsePath(path);
        if (attribute is null)
        {
            return getAttr;
        }

        var read = target;
        if (attribute.Member.Length > 0)
        {
            var memberType = MemberType(target.Type, attribute.Member);
            if (memberType is null)
            {
                return getAttr;
            }
            read = new($"{target.Code}?.{attribute.Member}", memberType);
        }

        if (attribute.Index.Length > 0)
        {
            // ListItemOrNull follows GetAttr's index rules, but only takes an IList<string>.
            if (read.Type != "List<string>" && read.Type != "IList<string>")
            {
                return getAttr;
            }
            read = new($"ListItemOrNull({read.Code}, {attribute.Index})", "string");
        }

        return read;
    }

    // A getAttr path that can be read directly: "member", "member[n]" or "[n]", where a negative n counts
    // from the end. Member or Index is empty when the path doesn't have one.
    private sealed record AttributePath(string Member, string Index);

    private static readonly Regex AttributePathPattern = new(@"^(?<member>\w*)(\[(?<index>-?\d+)\])?$");

    // Null for a path only the runtime's GetAttr can follow, e.g. "a.b".
    private static AttributePath? ParsePath(string path)
    {
        var match = AttributePathPattern.Match(path);
        if (!match.Success || path.Length == 0)
        {
            return null;
        }

        return new(match.Groups["member"].Value, match.Groups["index"].Value);
    }

    // The type of a member that is read directly, or null for any other member. Bool members are bool?
    // because they are read through ?. on a target that may be null.
    private static string? MemberType(string type, string member)
    {
        switch (type)
        {
            case PartitionType:
                return PartitionMemberType(member);
            case ArnType:
                return ArnMemberType(member);
            case UrlType:
                return UrlMemberType(member);
            default:
                return null;
        }
    }

    private static string? PartitionMemberType(string member) => member switch
    {
        "name" or "dnsSuffix" or "dualStackDnsSuffix" or "implicitGlobalRegion" => "string",
        "supportsFIPS" or "supportsDualStack" => "bool?",
        _ => null,
    };

    private static string? ArnMemberType(string member) => member switch
    {
        "partition" or "service" or "region" or "accountId" => "string",
        "resourceId" => "List<string>",
        _ => null,
    };

    private static string? UrlMemberType(string member) => member switch
    {
        "scheme" or "authority" or "path" or "normalizedPath" => "string",
        "isIp" => "bool?",
        _ => null,
    };

    // The arguments of substring in coalesce(substring(...), ""), or null for any other value.
    private static IReadOnlyList<JsonElement>? CoalescedSubstring(JsonElement value)
    {
        var coalesce = ArgumentsOf(value, "coalesce");
        if (coalesce is null || coalesce.Count != 2)
        {
            return null;
        }
        if (StringLiteral(coalesce[1]) != string.Empty)
        {
            return null;
        }

        return ArgumentsOf(coalesce[0], "substring");
    }

    // The arguments of a call to fn, or null when the value is anything else.
    private static IReadOnlyList<JsonElement>? ArgumentsOf(JsonElement value, string fn)
    {
        if (value.ValueKind != JsonValueKind.Object || !value.TryGetProperty("fn", out var name))
        {
            return null;
        }
        if (name.GetString() != fn)
        {
            return null;
        }

        return ArgvOf(value);
    }

    private static IReadOnlyList<JsonElement> ArgvOf(JsonElement call)
    {
        if (call.TryGetProperty("argv", out var argv) && argv.ValueKind == JsonValueKind.Array)
        {
            return argv.EnumerateArray().ToList();
        }

        return [];
    }

    // The value of a string literal, or null for any other value.
    private static string? StringLiteral(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.String)
        {
            return value.GetString();
        }

        return null;
    }

    private static void RequireArguments(string fn, IReadOnlyList<JsonElement> argv, int count)
    {
        if (argv.Count != count)
        {
            throw new GeneratorException($"BDD function '{fn}' expects {count} argument(s) but got {argv.Count}.");
        }
    }
}

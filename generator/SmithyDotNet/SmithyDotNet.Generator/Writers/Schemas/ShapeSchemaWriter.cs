using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.Serialization;

namespace SmithyDotNet.Generator.Writers.Schemas;

/// <summary>
/// Emits a model type's <c>ShapeSchema</c> field at the end of the class the structure, operation and exception writers
/// emit, then the members that write and read the type against it (<see cref="ShapeSerdeWriter"/>). See the Schema serde section of the smithy-generator skill.
/// </summary>
public static class ShapeSchemaWriter
{
    // Fully qualified from Amazon, so a model type named like a Serde type (CleanRooms Schema, Odb ShapeType) cannot shadow it.
    // In an expression, a class member named Amazon would hide that first segment, so generation fails for one.
    internal const string Serde = "Amazon.Runtime.Serde";
    internal const string FieldName = "ShapeSchema";

    /// <summary>The interface the class declares; its members are emitted explicitly, off the public surface.</summary>
    public const string InterfaceName = $"{Serde}.ISerializableStruct";

    /// <summary>The interface of a request that hands out the values of the input members its operation's traits read.</summary>
    public const string TraitMemberValuesName = $"{Serde}.Internal.ITraitMemberValues";

    /// <summary>
    /// A class's base list: <paramref name="baseClass"/>, plus the interface for a service that uses schema serde, and
    /// <see cref="TraitMemberValuesName"/> for a request that exposes member values.
    /// </summary>
    public static string BaseList(GenerationContext context, string baseClass, bool exposesTraitMemberValues = false) =>
        !context.UsesSchemaSerde ? baseClass : exposesTraitMemberValues ? $"{baseClass}, {InterfaceName}, {TraitMemberValuesName}" : $"{baseClass}, {InterfaceName}";

    /// <summary>
    /// A structure, union, or operation request or response class. <paramref name="members"/> are the members read and
    /// written; <paramref name="properties"/> the ones the class declares (a response leaves <c>ContentLength</c> to its base).
    /// </summary>
    public static void WriteStructure(CodeWriter writer, GenerationContext context, StructureShape shape, string className, IReadOnlyList<Member> members, IReadOnlyList<Member> properties)
    {
        var schemaType = shape is UnionShape ? "UnionSchema" : "StructureSchema";
        var traits = new SchemaInitializer().Add("Create", $"static () => new {className}()");
        Write(writer, context, shape, className, members, properties, $"{Serde}.Internal.StructureSchema", $"new {Serde}.Internal.{schemaType}({CodeWriter.Literal(shape.Id.Name)})", traits);
    }

    /// <summary>An exception: its schema holds the constructor, since <c>Message</c> is constructor-only.</summary>
    public static void WriteError(CodeWriter writer, GenerationContext context, StructureShape shape, string className, IReadOnlyList<Member> members, IReadOnlyList<Member> properties)
    {
        var create = $"static response => new {className}(response.Message, response.InnerException, response.Type, response.Code, response.RequestId, response.StatusCode)";
        var traits = new SchemaInitializer();
        if (shape.GetHttpError() is { } httpError)
        {
            traits.Add("HttpError", httpError.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
        if (shape.GetAwsQueryError() is { } queryError)
        {
            traits.Add("AwsQueryError", $"new({CodeWriter.Literal(queryError.Code)}, {queryError.HttpResponseCode})");
        }
        Write(writer, context, shape, className, members, properties, $"{Serde}.Internal.ErrorSchema", $"new({CodeWriter.Literal(shape.Id.Name)}, {create})", traits);
    }

    /// <summary>Fails generation when the class or one of its members has the generated field's name.</summary>
    internal static void RequireNoMemberNamed(string field, string className, IEnumerable<Member> members)
    {
        if (className == field || members.Any(member => member.PropertyName == field))
        {
            throw new GeneratorException($"'{className}' declares a member named {field}, which its generated schema field would collide with.");
        }
    }

    // The generated initializers read Amazon.Runtime.Serde.X and {Namespace}.Model.X.ShapeSchema as expressions, where a member named Amazon binds first.
    private static void RequireNoMemberNamedAmazon(string className, IEnumerable<Member> members)
    {
        if (members.Any(member => member.PropertyName == "Amazon"))
        {
            throw new GeneratorException($"'{className}' declares a member named Amazon, which would hide the Amazon namespace in its generated schema code.");
        }
    }

    private static void Write(CodeWriter writer, GenerationContext context, StructureShape shape, string className, IReadOnlyList<Member> members, IReadOnlyList<Member> properties, string fieldType, string creation, SchemaInitializer traits)
    {
        if (members.FirstOrDefault(member => member.Type.IsEventStream) is { } eventStream)
        {
            throw new GeneratorException($"'{className}.{eventStream.ModeledName}' is an event stream, which schema serde does not support.");
        }
        RequireNoMemberNamed(FieldName, className, members);
        RequireNoMemberNamedAmazon(className, members);

        if (shape.Id.Namespace != context.ServiceNamespace)
        {
            traits.Text("Namespace", shape.Id.Namespace);
        }

        writer.WriteLine();
        if (traits.IsEmpty && members.Count == 0)
        {
            writer.WriteLine($"internal static readonly {fieldType} {FieldName} = {creation};");
        }
        else
        {
            writer.OpenBlock($"internal static readonly {fieldType} {FieldName} = {creation}", "};", () =>
            {
                foreach (var trait in traits.Properties)
                {
                    writer.WriteLine($"{trait},");
                }
                if (members.Count > 0)
                {
                    writer.WriteLine("Members =");
                    writer.WriteLine("[");
                    writer.Indent(() =>
                    {
                        foreach (var member in members)
                        {
                            writer.WriteLine($"{MemberSchema(context, shape, member)},");
                        }
                    });
                    writer.WriteLine("],");
                }
            });
        }

        ShapeSerdeWriter.Write(writer, members, properties);
    }

    private static string MemberSchema(GenerationContext context, StructureShape owner, Member member)
    {
        var shape = owner.Members[member.ModeledName];
        var type = member.Type;
        if (type.IsSwapped)
        {
            throw new GeneratorException($"Member '{owner.Id.Name}.{member.ModeledName}' has a dataTypeSwap, which schema serde does not support.");
        }

        // The failure message names the .NET property, which differs from the modeled name when the model is camelCase.
        var namesProperty = (shape.IsHttpLabel() || (shape.GetHttpQuery() is not null && shape.IsRequired() && !shape.IsIdempotencyToken())) && member.PropertyName != member.ModeledName;
        var traits = new SchemaInitializer()
            .Flag("Required", shape.IsRequired())
            .Text("PropertyName", namesProperty ? member.PropertyName : null)
            .Flag("IdempotencyToken", shape.IsIdempotencyToken())
            .Flag("Sensitive", shape.IsSensitive() || type.Target.IsSensitive());
        if (type.TimestampFormat is { } timestampFormat)
        {
            traits.Add("TimestampFormat", TimestampFormat(timestampFormat));
        }
        traits
            .Text("MediaType", type.MediaType)
            .Text("Json", "Name", shape.GetJsonName())
            .Flag("Http", "Label", shape.IsHttpLabel())
            .Flag("Http", "SkipLabelValidation", shape.IsHttpLabel() && context.Customizations.SkipUriPropertyValidation.Contains(member.PropertyName))
            .Text("Http", "Query", shape.GetHttpQuery())
            .Flag("Http", "QueryParams", shape.IsHttpQueryParams())
            .Text("Http", "Header", shape.GetHttpHeader())
            .Text("Http", "PrefixHeaders", shape.GetHttpPrefixHeaders())
            .Flag("Http", "Payload", shape.IsHttpPayload())
            .Flag("Http", "ResponseCode", shape.IsHttpResponseCode())
            .Flag("Http", "HostLabel", shape.IsHostLabel())
            .Flag("Streaming", "IsStreaming", type.IsStreaming)
            .Flag("Streaming", "RequiresLength", type.RequiresLength);
        return $"new({CodeWriter.Literal(member.ModeledName)}, {Target(context, owner.Id, type)}){traits}";
    }

    // The schema a member, list element or map value targets: a prelude scalar, a collection built inline, or a
    // structure's own field. A structure on the owner's cycle is read lazily (see SchemaCycles).
    private static string Target(GenerationContext context, ShapeId owner, TypeDescriptor type)
    {
        switch (type.Target)
        {
            case ListShape list:
                var element = type.ListElement ?? throw new GeneratorException($"List '{list.Id.Name}' has no element type.");
                return $"new {Serde}.Internal.ListSchema<{element.DotNetType}>({CodeWriter.Literal(list.Id.Name)}, {Element(context, owner, element, "member")}){new SchemaInitializer().Flag("Sparse", list.IsSparse())}";
            case MapShape map:
                var value = type.MapValue ?? throw new GeneratorException($"Map '{map.Id.Name}' has no value type.");
                return $"new {Serde}.Internal.MapSchema<{value.DotNetType}>({CodeWriter.Literal(map.Id.Name)}, {Element(context, owner, value, "value")}){new SchemaInitializer().Flag("Sparse", map.IsSparse())}";
            case StructureShape structure:
                if (structure.IsError())
                {
                    throw new GeneratorException($"A member of '{owner.Name}' targets the error '{structure.Id.Name}', which schemas don't support.");
                }
                var field = $"{context.Namespace}.Model.{type.DotNetType}.{FieldName}";
                return context.IsRecursiveReference(owner, structure.Id) ? $"() => {field}" : field;
            default:
                var prelude = TypeMapper.MapPreludeSchema(type.Target) ?? throw new GeneratorException($"Shape '{type.Target.Id}' of type '{type.Target.Type}' has no prelude schema.");
                return $"{Serde}.Internal.Prelude.{prelude}";
        }
    }

    // A list element or map value: the bare target, or a member schema when it has a timestamp format of its own.
    private static string Element(GenerationContext context, ShapeId owner, TypeDescriptor type, string name) =>
        type.TimestampFormat is { } format
            ? $"new {Serde}.Internal.MemberSchema({CodeWriter.Literal(name)}, {Target(context, owner, type)}){new SchemaInitializer().Add("TimestampFormat", TimestampFormat(format))}"
            : Target(context, owner, type);

    private static string TimestampFormat(string format) => $"{Serde}.TimestampFormat.{HttpBindingConversions.SchemaTimestampFormat(format)}";
}

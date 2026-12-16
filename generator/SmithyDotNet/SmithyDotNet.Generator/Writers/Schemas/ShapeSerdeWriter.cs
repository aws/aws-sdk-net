using SmithyDotNet.Generator.Model.Shapes;

namespace SmithyDotNet.Generator.Writers.Schemas;

/// <summary>
/// Emits a model type's explicit <c>ISerializableStruct</c> members after its <c>ShapeSchema</c>: <c>Schema</c>, and the
/// <c>Write</c> and <c>ReadMember</c> bodies that write and read each member against <c>ShapeSchema.Member(i)</c>.
/// </summary>
internal static class ShapeSerdeWriter
{
    private const string Serde = ShapeSchemaWriter.Serde;
    private const string FieldName = ShapeSchemaWriter.FieldName;
    private const string InterfaceName = ShapeSchemaWriter.InterfaceName;

    /// <summary><paramref name="members"/> are in schema order; <paramref name="properties"/> are the ones the class declares.</summary>
    public static void Write(CodeWriter writer, IReadOnlyList<Member> members, IReadOnlyList<Member> properties)
    {
        var declared = properties.Select(property => property.PropertyName).ToHashSet();
        writer.WriteLine();
        writer.WriteLine($"{Serde}.Internal.StructureSchema {InterfaceName}.Schema => {FieldName};");
        writer.WriteLine();
        writer.OpenBlock($"void {InterfaceName}.Write({Serde}.ShapeWriter writer)", () =>
        {
            for (var i = 0; i < members.Count; i++)
            {
                WriteMember(writer, members[i], Schema(i), declared.Contains(members[i].PropertyName));
            }
        });
        writer.WriteLine();
        writer.OpenBlock($"void {InterfaceName}.ReadMember(int index, {Serde}.ShapeReader reader)", () =>
        {
            if (members.Count == 0)
            {
                return;
            }
            writer.OpenBlock("switch (index)", () =>
            {
                for (var i = 0; i < members.Count; i++)
                {
                    writer.WriteLine($"case {i}: {ReadMember(members[i], Schema(i), declared.Contains(members[i].PropertyName))} break;");
                }
            });
        });
    }

    private static string Schema(int index) => $"{FieldName}.Member({index})";

    // Guarded by the member's IsSet, as the generated marshallers guard it. A member the class leaves to its base (a
    // response's ContentLength, an exception's RequestId and ErrorCode) has no IsSet: a reference is written when not
    // null, a value always.
    private static void WriteMember(CodeWriter writer, Member member, string schema, bool declared)
    {
        var property = member.PropertyName;
        if (member.IsIdempotencyToken && member.Type.MarshalsAsString)
        {
            // Unguarded: the writer substitutes a new GUID for null.
            writer.WriteLine($"writer.WriteString({schema}, {property});");
            return;
        }
        if (!declared)
        {
            if (member.Type.IsNullableValueType)
            {
                writer.WriteLine($"writer.Write{ScalarMethod(member.Type.Target)}({schema}, {property});");
            }
            else
            {
                writer.OpenBlock($"if ({property} != null)", () => WriteValue(writer, member.Type, schema, property, 0));
            }
            return;
        }

        var value = member.Type.IsNullableValueType ? $"{property}.Value" : property;
        writer.OpenBlock($"if (IsSet{property}())", () => WriteValue(writer, member.Type with { IsNullableValueType = false }, schema, value, 0));
    }

    // A scalar in one call; a common dense collection through its ShapeWriter helper, any other as start, elements, end.
    private static void WriteValue(CodeWriter writer, TypeDescriptor type, string schema, string value, int depth)
    {
        if (type.IsSparse)
        {
            // A document is a struct; IsNull is how IsSet tests it too.
            var present = type.IsNullableValueType ? $"{value}.HasValue" : type.IsDocument ? $"!{value}.IsNull()" : $"{value} != null";
            writer.OpenBlock($"if ({present})", () => WriteValue(writer, type with { IsSparse = false, IsNullableValueType = false }, schema, type.IsNullableValueType ? $"{value}.Value" : value, depth));
            writer.OpenBlock("else", () => writer.WriteLine($"writer.WriteNull({schema});"));
            return;
        }

        switch (type.Target)
        {
            case ListShape:
                var element = ListElement(type);
                if (!element.IsSparse && ListHelper(element) is { } listHelper)
                {
                    writer.WriteLine($"writer.{listHelper}({schema}, {value});");
                    return;
                }
                var elementSchema = $"element{depth}";
                var item = $"item{depth}";
                writer.WriteLine($"var {elementSchema} = {schema}.ListMember;");
                writer.WriteLine($"writer.WriteStartList({schema}, {value}.Count);");
                writer.OpenBlock($"foreach (var {item} in {value})", () => WriteValue(writer, element, elementSchema, item, depth + 1));
                writer.WriteLine("writer.WriteEndList();");
                return;
            case MapShape:
                var mapValue = MapValue(type);
                if (!mapValue.IsSparse && MapHelper(mapValue) is { } mapHelper)
                {
                    writer.WriteLine($"writer.{mapHelper}({schema}, {value});");
                    return;
                }
                var valueSchema = $"value{depth}";
                var entry = $"entry{depth}";
                writer.WriteLine($"var {valueSchema} = {schema}.MapValue;");
                writer.WriteLine($"writer.WriteStartMap({schema}, {value}.Count);");
                writer.OpenBlock($"foreach (var {entry} in {value})", () =>
                {
                    writer.WriteLine($"writer.WriteKey({entry}.Key);");
                    WriteValue(writer, mapValue, valueSchema, $"{entry}.Value", depth + 1);
                });
                writer.WriteLine("writer.WriteEndMap();");
                return;
            case StructureShape:
                writer.WriteLine($"writer.WriteStruct({schema}, {value});");
                return;
            case StringShape or EnumShape:
                writer.WriteLine($"writer.WriteString({schema}, {value});");
                return;
            case BlobShape:
                writer.WriteLine(type.IsStreaming ? $"writer.WriteStream({schema}, {value});" : $"writer.WriteBlob({schema}, {value});");
                return;
            case DocumentShape:
                writer.WriteLine($"writer.WriteDocument({schema}, {value});");
                return;
            default:
                writer.WriteLine($"writer.Write{ScalarMethod(type.Target)}({schema}, {value});");
                return;
        }
    }

    // The ShapeWriter helper for a dense list, or null for the generic loop.
    private static string? ListHelper(TypeDescriptor element) => element.Target switch
    {
        StringShape => "WriteStringList",
        DoubleShape => "WriteDoubleList",
        BlobShape when !element.IsStreaming => "WriteBlobList",
        StructureShape => "WriteStructList",
        _ => null,
    };

    // The ShapeWriter helper for a dense map, or null for the generic loop.
    private static string? MapHelper(TypeDescriptor value) => value.Target switch
    {
        StringShape => "WriteStringMap",
        StructureShape => "WriteStructMap",
        _ => null,
    };

    // The assignment ReadMember makes for a member. A member left to its base is a non-nullable value there.
    private static string ReadMember(Member member, string schema, bool declared)
    {
        var type = member.Type;
        var read = type.Target switch
        {
            ListShape => $"reader.ReadList<{ListElement(type).DotNetType}>({schema})",
            MapShape => $"reader.ReadMap<{MapValue(type).DotNetType}>({schema})",
            StructureShape => $"reader.ReadStruct<{type.DotNetType}>({schema})",
            StringShape or EnumShape => $"reader.ReadString({schema})",
            BlobShape => type.IsStreaming ? $"reader.ReadStream({schema})" : $"reader.ReadBlob({schema})",
            DocumentShape => $"reader.ReadDocument({schema})",
            _ => $"reader.Read{ScalarMethod(type.Target)}({schema})",
        };
        if (!declared && type.IsNullableValueType)
        {
            read += ".GetValueOrDefault()";
        }
        return $"{member.PropertyName} = {read};";
    }

    // The ShapeWriter and ShapeReader methods for a value-type scalar are named after its prelude schema.
    private static string ScalarMethod(Shape target) =>
        (target is BlobShape or StringShape or EnumShape or DocumentShape ? null : TypeMapper.MapPreludeSchema(target))
        ?? throw new GeneratorException($"Shape '{target.Id}' of type '{target.Type}' is not a value-type scalar.");

    private static TypeDescriptor ListElement(TypeDescriptor type) => type.ListElement ?? throw new GeneratorException($"List '{type.Target.Id.Name}' has no element type.");

    private static TypeDescriptor MapValue(TypeDescriptor type) => type.MapValue ?? throw new GeneratorException($"Map '{type.Target.Id.Name}' has no value type.");
}

using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Operations;
using SmithyDotNet.Generator.Generation.Schemas;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.Serialization;
using SmithyDotNet.Generator.Writers.Service;
using SmithyDotNet.Generator.Writers.Shapes;

namespace SmithyDotNet.Generator.Writers.Schemas;

/// <summary>
/// Emits a request class's <c>OperationSchema</c> field: the operation's service, input, output and errors, and the
/// traits the protocols apply to the request.
/// </summary>
internal static class OperationSchemaWriter
{
    private const string Serde = ShapeSchemaWriter.Serde;
    private const string FieldName = "OperationSchema";

    /// <summary>Written after the request's <c>ShapeSchema</c>, which the initializer reads: fields initialize in textual order.</summary>
    public static void Write(CodeWriter writer, GenerationContext context, Operation operation, IReadOnlyList<Member> properties)
    {
        ShapeSchemaWriter.RequireNoMemberNamed(FieldName, $"{operation.Name}Request", properties);

        var model = $"{context.Namespace}.Model";
        var traits = new SchemaInitializer()
            .Add("Service", ServiceSchemaWriter.Reference(context))
            .Add("Input", ShapeSchemaWriter.FieldName)
            .Add("Output", $"{model}.{operation.Name}Response.{ShapeSchemaWriter.FieldName}");

        // An error whose class is another error's (CloudWatch's LimitExceededFault has LimitExceededException's) matches
        // by its own code through ErrorAliases, so the codes that match are the ones the operation lists, as in the
        // generated unmarshallers.
        var errors = new List<string>();
        var aliases = new List<string>();
        foreach (var error in operation.Errors)
        {
            var exception = $"{model}.{ExceptionWriter.ToExceptionName(context.ToDotNetName(error.Id))}.{ShapeSchemaWriter.FieldName}";
            if (context.Errors.ContainsKey(error.Id))
            {
                errors.Add(exception);
            }
            else
            {
                aliases.Add($"[{CodeWriter.Literal(error.Id.Name)}] = {exception}");
            }
        }
        if (errors.Count > 0)
        {
            traits.Add("Errors", $"[{string.Join(", ", errors)}]");
        }
        if (aliases.Count > 0)
        {
            traits.Add("ErrorAliases", $"new System.Collections.Generic.Dictionary<string, {Serde}.Internal.ErrorSchema> {{ {string.Join(", ", aliases)} }}");
        }

        if (operation.Shape.GetHttp() is { } http)
        {
            SchemaTraitValidator.ValidateHttpPattern(operation.Name, http.Method, http.Uri);
            var code = http.Code == 200 ? string.Empty : $", {http.Code}";
            traits.Add("Http", $"new({CodeWriter.Literal(http.Method)}, {CodeWriter.Literal(http.Uri)}{code})");
        }
        if (operation.Shape.GetEndpoint()?.HostPrefix is { Length: > 0 } hostPrefix)
        {
            SchemaTraitValidator.ValidateHostPrefix(operation.Name, hostPrefix);
            var inputMembers = TypeMapper.ResolveMembers(operation.Input, context).ConvertAll(member => member.ModeledName);
            var split = HostPrefixTemplate.Split(operation.Name, hostPrefix, inputMembers);
            traits.Add("HostPrefix", $"new {Serde}.Internal.HostPrefixTrait(literals: [{string.Join(", ", split.Literals.Select(CodeWriter.Literal))}], labels: [{string.Join(", ", split.Labels)}])");
        }

        traits.Flag("HttpChecksumRequired", operation.Shape.RequiresHttpChecksum());
        if (operation.Shape.GetHttpChecksum() is { } checksum)
        {
            traits.Add("HttpChecksum", $"new(){Checksum(context, operation, checksum)}");
        }
        traits
            .Flag("UnsignedPayload", operation.Shape.HasUnsignedPayload())
            .Flag("RequiresHttp2", operation.RequiresHttp2);
        if (MarshallerCommon.CompressionEncoding(operation) is { } encoding)
        {
            traits.Add("RequestCompression", $"Amazon.Runtime.CompressionEncodingAlgorithm.{encoding}");
        }

        writer.WriteLine();
        writer.OpenBlock($"internal static readonly {Serde}.Internal.OperationSchema {FieldName} = new({CodeWriter.Literal(operation.Name)})", "};", () =>
        {
            foreach (var trait in traits.Properties)
            {
                writer.WriteLine($"{trait},");
            }
        });

        var sources = TraitMemberValues(context, operation);
        if (sources.Count > 0)
        {
            WriteTraitMemberValues(writer, sources);
        }
    }

    /// <summary>
    /// Whether the operation's request and response carry schemas and the operation an <c>OperationSchema</c>: the service
    /// is listed, and the operation has no event stream. An event stream operation has none, so it stays on the generated
    /// marshallers, which the pipeline uses for a request without an operation schema.
    /// </summary>
    public static bool UsesSchema(GenerationContext context, Operation operation) =>
        context.UsesSchemaSerde
        && !TypeMapper.ResolveMembers(operation.Input, context).Any(member => member.Type.IsEventStream)
        && !TypeMapper.ResolveMembers(operation.Output, context).Any(member => member.Type.IsEventStream);

    /// <summary>
    /// The input members whose string values the request's traits read, with their schema indexes: the host prefix labels
    /// and the checksum algorithm member. The request hands them out through <c>ITraitMemberValues</c>, so the protocol
    /// does not run the whole <c>Write</c> to find them.
    /// </summary>
    public static IReadOnlyList<(int Index, Member Member)> TraitMemberValues(GenerationContext context, Operation operation)
    {
        var members = TypeMapper.ResolveMembers(operation.Input, context);
        var indexes = new SortedSet<int>();
        if (operation.Shape.GetEndpoint()?.HostPrefix is { Length: > 0 } hostPrefix)
        {
            foreach (var label in HostPrefixTemplate.Split(operation.Name, hostPrefix, members.ConvertAll(member => member.ModeledName)).Labels)
            {
                indexes.Add(label);
            }
        }
        if (operation.Shape.GetHttpChecksum()?.RequestAlgorithmMember is { } algorithm)
        {
            var index = members.FindIndex(member => member.ModeledName == algorithm);
            if (index >= 0)
            {
                indexes.Add(index);
            }
        }
        return indexes.Select(index => (index, members[index])).ToList();
    }

    private static void WriteTraitMemberValues(CodeWriter writer, IReadOnlyList<(int Index, Member Member)> sources)
    {
        writer.WriteLine();
        writer.OpenBlock($"string {ShapeSchemaWriter.TraitMemberValuesName}.GetTraitMemberValue(int index)", () =>
        {
            writer.OpenBlock("switch (index)", () =>
            {
                foreach (var (index, member) in sources)
                {
                    // An enum member is a ConstantClass, whose Value is the string written to the wire.
                    var value = member.Type.Target is EnumShape ? $"{member.PropertyName}?.Value" : member.PropertyName;
                    writer.WriteLine($"case {index}: return {value};");
                }
                writer.WriteLine("default: return null;");
            });
        });
    }

    // The httpChecksum trait. Its members are the input's, referenced as ShapeSchema.Member(i), so the runtime recognizes
    // them by reference.
    private static SchemaInitializer Checksum(GenerationContext context, Operation operation, HttpChecksumTrait checksum)
    {
        var members = TypeMapper.ResolveMembers(operation.Input, context);
        string InputMember(string name)
        {
            var index = members.FindIndex(member => member.ModeledName == name);
            return index >= 0
                ? $"{ShapeSchemaWriter.FieldName}.Member({index})"
                : throw new GeneratorException($"Operation '{operation.Name}' names httpChecksum member '{name}', which is not a member of its input.");
        }

        var traits = new SchemaInitializer();
        if (checksum.RequestAlgorithmMember is { } algorithm)
        {
            traits.Add("RequestAlgorithmMember", InputMember(algorithm));
        }
        traits.Flag("RequestChecksumRequired", checksum.RequestChecksumRequired);
        if (checksum.RequestValidationModeMember is { } validationMode)
        {
            traits.Add("RequestValidationModeMember", InputMember(validationMode));
        }
        // Only the algorithms the SDK can validate, as the request classes' ChecksumResponseAlgorithms.
        var responseAlgorithms = checksum.ResponseAlgorithms.Where(OperationWriter.ValidatableResponseAlgorithms.Contains).ToList();
        if (responseAlgorithms.Count > 0)
        {
            traits.Add("ResponseAlgorithms", $"[{string.Join(", ", responseAlgorithms.Select(name => $"Amazon.Runtime.CoreChecksumAlgorithm.{name}"))}]");
        }
        return traits;
    }
}

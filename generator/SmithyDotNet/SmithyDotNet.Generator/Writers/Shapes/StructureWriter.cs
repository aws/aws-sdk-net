using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.Schemas;

namespace SmithyDotNet.Generator.Writers.Shapes;

/// <summary>
/// Emits the C# source for a plain Smithy structure shape (a model class with no base type),
/// matching the public API surface of the existing AWS SDK for .NET.
/// <para />
/// Phase 1 scope: structures whose members all resolve to <c>string</c>. Any other member
/// type throws a <see cref="GeneratorException"/>. Request, response, exception, and
/// collection handling are deferred to later writers.
/// </summary>
public sealed class StructureWriter(GenerationContext context, string modelFileName)
{
    /// <summary>
    /// Emits the complete formatted source file for one structure.
    /// </summary>
    public string Write(StructureShape structure, CancellationToken cancellationToken = default)
    {
        var className = context.ToDotNetName(structure.Id);
        var members = TypeMapper.ResolveMembers(structure, context);
        var isEventStreamEvent = context.RequestEventStreams.Any(stream => stream.Events.Contains(structure.Id))
            || context.ResponseEventStreams.Any(stream => stream.Events.Contains(structure.Id));

        var writer = new CodeWriter();
        FileHeader.WriteLicense(writer, modelFileName);
        FileHeader.WriteUsings(writer, FileHeader.ModelUsings);
        FileHeader.WritePragma(writer, FileHeader.ModelWarnings);
        writer.OpenNamespace($"{context.Namespace}.Model", () =>
        {
            DocumentationFormatter.WriteClassSummary(writer, DocumentationFormatter.Cleanup(structure.GetDocumentation()));
            if (TypeMapper.BuildObsolete(structure) is string obsolete)
            {
                writer.WriteLine(obsolete);
            }
            // Fully qualified so it can't clash with a same-service {Namespace}.Model.IEventStreamEvent
            // (the per-stream interface generated for a union named "EventStream").
            List<string> bases = [];
            if (context.Customizations.AlternateBaseClassFor(structure.Id.Name) is { } baseClass)
            {
                bases.Add(baseClass);
            }
            if (isEventStreamEvent)
            {
                bases.Add("Amazon.Runtime.EventStreams.IEventStreamEvent");
            }
            if (context.UsesSchemaSerde)
            {
                bases.Add(ShapeSchemaWriter.InterfaceName);
            }
            var declaration = bases.Count > 0
                ? $"public partial class {className} : {string.Join(", ", bases)}"
                : $"public partial class {className}";
            writer.OpenBlock(declaration, () =>
            {
                SimpleConstructorWriter.Write(writer, context, className, members);
                MemberWriter.WriteMembers(writer, members);
                if (context.UsesSchemaSerde)
                {
                    ShapeSchemaWriter.WriteStructure(writer, context, structure, className, members, members);
                }
            });
        });

        return writer.ToFormattedString(cancellationToken);
    }
}

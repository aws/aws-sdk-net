using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model.Traits;

namespace SmithyDotNet.Generator.Writers.Endpoints;

/// <summary>
/// Emits the endpoint provider (e.g. <c>AmazonCloudTrailDataEndpointProvider</c>) for a service
/// carrying a <c>smithy.rules#endpointBdd</c> trait. This provider decodes a BDD node array and
/// resolves the endpoint by evaluating conditions on demand via <c>BddEvaluator</c>. The conditions
/// are compiled by <see cref="EndpointBddCompiler"/> and the results by <see cref="BddResultWriter"/>;
/// this writer supplies the surrounding class.
/// </summary>
public sealed class BddProviderWriter(GenerationContext context, string modelFileName)
{
    /// <summary>
    /// Emits the BDD endpoint provider source. The BDD is required; callers gate on
    /// <see cref="GenerationContext.HasEndpointBdd"/>.
    /// </summary>
    public string Write(CancellationToken cancellationToken = default)
    {
        var bdd = context.EndpointBdd ?? throw new GeneratorException("BddProviderWriter requires an endpoint BDD.");
        var compiler = new EndpointBddCompiler(bdd);
        var results = new BddResultWriter(bdd, compiler);
        var className = $"{context.ClientName}EndpointProvider";
        var parametersName = $"{context.BaseName}EndpointParameters";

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
            writer.WriteLine($"/// {context.ServiceTitle} endpoint provider.");
            writer.WriteLine("/// <para />");
            writer.WriteLine($"""/// Resolves endpoint for given set of <see cref="{parametersName}"/>.""");
            writer.WriteLine("""/// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.""");
            writer.WriteLine("/// </summary>");
            // Context is private, so the base list names it qualified and EvaluateCondition is an explicit
            // interface implementation (a public signature cannot expose a private type).
            writer.OpenBlock($"public class {className} : IEndpointProvider, IBddConditionEvaluator<{className}.Context>", () =>
            {
                WriteContextClass(writer, parametersName, compiler);
                writer.WriteLine();
                writer.WriteLine($"private static readonly int[] Nodes = BddNodeDecoder.Decode({CodeWriter.Literal(bdd.Nodes)});");
                writer.WriteLine($"private const int Root = {bdd.Root};");
                results.WriteSharedAuthSchemes(writer);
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
                    WriteResultsSwitch(writer, bdd, results);
                });
                writer.WriteLine();
                WriteEvaluateCondition(writer, compiler);
            });
        });

        return writer.ToFormattedString(cancellationToken);
    }

    /// <summary>
    /// Emits the per-resolve <c>Context</c>: the typed parameters plus one mutable field per assign,
    /// replacing the tree provider's loosely-typed <c>refs</c> dictionary.
    /// </summary>
    private static void WriteContextClass(CodeWriter writer, string parametersName, EndpointBddCompiler compiler)
    {
        writer.OpenBlock("private sealed class Context", () =>
        {
            writer.WriteLine($"public {parametersName} Parameters {{ get; }}");
            foreach (var field in compiler.AssignFields)
            {
                writer.WriteLine($"public {field.Type} {field.Name} {{ get; set; }}");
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
            writer.WriteLine("""throw new ArgumentNullException("parameters");""");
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
                    writer.WriteLine($"""throw new AmazonClientException("{name} parameter must be set for endpoint resolution");""");
                });
            }
        }
    }

    private static void WriteResultsSwitch(CodeWriter writer, EndpointBdd bdd, BddResultWriter results)
    {
        writer.OpenBlock("switch (result)", () =>
        {
            // Serialized results start at index 1: bdd.Results[i] => result index i + 1.
            for (var i = 0; i < bdd.Results.Count; i++)
            {
                var result = bdd.Results[i];
                writer.WriteLine($"case {i + 1}:");
                writer.Indent(() => results.Write(writer, result));
            }

            // Covers result index 0, the implicit NoMatchRule (not serialized in bdd.Results).
            writer.WriteLine("default:");
            writer.Indent(() =>
                writer.WriteLine("""throw new AmazonClientException("Cannot resolve endpoint");"""));
        });
    }

    private static void WriteEvaluateCondition(CodeWriter writer, EndpointBddCompiler compiler)
    {
        writer.WriteLine("/// <summary>");
        writer.WriteLine("""/// Evaluates the BDD condition at <paramref name="conditionIndex"/> against the context.""");
        writer.WriteLine("/// </summary>");
        writer.OpenBlock("bool IBddConditionEvaluator<Context>.EvaluateCondition(int conditionIndex, Context context)", () =>
        {
            writer.OpenBlock("switch (conditionIndex)", () =>
            {
                for (var i = 0; i < compiler.Conditions.Count; i++)
                {
                    var condition = compiler.Conditions[i];
                    writer.WriteLine($"case {i}:");
                    writer.Indent(() => writer.WriteLine($"return {condition};"));
                }

                writer.WriteLine("default:");
                writer.Indent(() =>
                    writer.WriteLine("""throw new AmazonClientException($"Unknown BDD condition index {conditionIndex}");"""));
            });
        });
    }
}

using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Protocols;

namespace SmithyDotNet.Generator.Writers.Schemas;

/// <summary>
/// Emits the service's schema for schema-based serde: one internal class in the service's <c>.Internal</c> namespace,
/// next to the metadata class, holding what the protocols take from the service shape. Operations point at it.
/// </summary>
public sealed class ServiceSchemaWriter(GenerationContext context, string modelFileName)
{
    /// <summary>The class name, <c>{Client}ServiceSchema</c> (e.g. <c>AmazonDynamoDBServiceSchema</c>).</summary>
    public static string ClassName(GenerationContext context) => $"{context.ClientName}ServiceSchema";

    /// <summary>The expression operations reference the service schema by.</summary>
    public static string Reference(GenerationContext context) => $"{context.Namespace}.Internal.{ClassName(context)}.Service";

    public string Write(CancellationToken cancellationToken = default)
    {
        if (context.Protocol is not (AWSProtocol.AwsJson1_0 or AWSProtocol.AwsJson1_1 or AWSProtocol.RestJson1))
        {
            throw new GeneratorException($"{context.ServiceTitle} uses {context.Protocol}, which schema serde does not support.");
        }

        var exception = $"{context.Namespace}.{context.ClientName}Exception";
        var writer = new CodeWriter();
        FileHeader.WriteLicense(writer, modelFileName);
        writer.OpenNamespace($"{context.Namespace}.Internal", () =>
        {
            writer.WriteLine("/// <summary>");
            writer.WriteLine($"/// The service schema of {context.ServiceTitle}, for schema-based serde.");
            writer.WriteLine("/// </summary>");
            writer.OpenBlock($"internal static class {ClassName(context)}", () =>
            {
                var creation = $"new({CodeWriter.Literal(context.ServiceShapeName)}, {CodeWriter.Literal(context.ServiceNamespace)})";
                writer.OpenBlock($"internal static readonly Amazon.Runtime.Serde.Internal.ServiceSchema Service = {creation}", "};", () =>
                {
                    writer.WriteLine($"Version = {CodeWriter.Literal(context.ApiVersion)},");
                    writer.WriteLine($"ServiceName = {CodeWriter.Literal(context.Namespace)},");
                    writer.WriteLine($"CreateServiceException = static response => new {exception}(response.Message, response.InnerException, response.Type, response.Code, response.RequestId, response.StatusCode),");
                    if (!string.IsNullOrEmpty(context.Customizations.OverrideContentType))
                    {
                        writer.WriteLine($"OverrideContentType = {CodeWriter.Literal(context.Customizations.OverrideContentType)},");
                    }
                    if (context.IsAwsQueryCompatible)
                    {
                        writer.WriteLine("AwsQueryCompatible = true,");
                    }
                });
            });
        });

        return writer.ToFormattedString(cancellationToken);
    }
}

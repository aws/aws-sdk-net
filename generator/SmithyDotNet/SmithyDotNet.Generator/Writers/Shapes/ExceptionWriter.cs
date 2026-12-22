using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.Schemas;

namespace SmithyDotNet.Generator.Writers.Shapes;

/// <summary>
/// Emits the C# source for Smithy error shapes (exception classes) and the service-level
/// exception base class.
/// </summary>
public sealed class ExceptionWriter(GenerationContext context, string modelFileName)
{
    private static readonly string[] BaseExceptionUsings =
    [
        "System",
        "System.Collections.Generic",
        "System.Net",
        "System.Text",
        "Amazon.Runtime",
    ];

    /// <summary>
    /// Emits the service-level exception base class (e.g. <c>AmazonCloudTrailDataException</c>).
    /// </summary>
    public string WriteServiceException(CancellationToken cancellationToken = default)
    {
        var className = $"{context.ClientName}Exception";

        var writer = new CodeWriter();
        FileHeader.WriteLicense(writer, modelFileName);
        FileHeader.WriteUsings(writer, BaseExceptionUsings);
        writer.OpenNamespace(context.Namespace, () =>
        {
            writer.WriteLine("///<summary>");
            writer.WriteLine($"/// Common exception for the {context.BaseName} service.");
            writer.WriteLine("/// </summary>");
            WriteSerializableAttribute(writer);
            writer.OpenBlock($"public partial class {className} : AmazonServiceException", () =>
            {
                WriteBaseConstructors(writer, className);
                writer.WriteLine();
                WriteSerializationBlock(writer, className, [], includeGetObjectData: false);
            });
        });

        return writer.ToFormattedString(cancellationToken);
    }

    /// <summary>
    /// Emits a per-operation exception class (e.g. <c>ChannelNotFoundException</c>).
    /// </summary>
    public string WriteException(StructureShape errorShape, CancellationToken cancellationToken = default)
    {
        var className = ToExceptionName(context.ToDotNetName(errorShape.Id));
        var baseClassName = $"{context.ClientName}Exception";
        var serializedMembers = ResolveSerializedMembers(errorShape, context);
        // Class properties are the serialized members minus base-owned RequestId/ErrorCode, which
        // AmazonServiceException already declares — emitting them as properties would shadow the base (CS0108).
        var propertyMembers = serializedMembers.Where(m => m.PropertyName is not ("RequestId" or "ErrorCode")).ToList();
        var retryable = errorShape.GetRetryable();

        var writer = new CodeWriter();
        FileHeader.WriteLicense(writer, modelFileName);
        FileHeader.WriteUsings(writer, FileHeader.ModelUsings);
        FileHeader.WritePragma(writer, FileHeader.ModelWarnings);
        writer.OpenNamespace($"{context.Namespace}.Model", () =>
        {
            DocumentationFormatter.WriteClassSummary(writer, DocumentationFormatter.Cleanup(errorShape.GetDocumentation()));
            if (TypeMapper.BuildObsolete(errorShape) is string obsolete)
            {
                writer.WriteLine(obsolete);
            }
            WriteSerializableAttribute(writer);
            writer.OpenBlock($"public partial class {className} : {ShapeSchemaWriter.BaseList(context.UsesSchemaSerde, baseClassName)}", () =>
            {
                WriteConstructors(writer, className, withAmazonIds: context.Customizations.Service?.CustomErrorHandling is not null);
                if (propertyMembers.Count > 0)
                {
                    writer.WriteLine();
                    MemberWriter.WriteMembers(writer, propertyMembers);
                }

                writer.WriteLine();
                WriteSerializationBlock(writer, className, serializedMembers, includeGetObjectData: true);

                if (retryable is not null)
                {
                    writer.WriteLine();
                    WriteRetryable(writer, retryable);
                }

                if (context.UsesSchemaSerde)
                {
                    ShapeSchemaWriter.WriteError(writer, context, errorShape, className, serializedMembers, propertyMembers);
                }
            });
        });

        return writer.ToFormattedString(cancellationToken);
    }

    private static void WriteRetryable(CodeWriter writer, RetryableTrait retryable)
    {
        writer.WriteLine("/// <summary>");
        writer.WriteLine("/// Flag indicating if the exception is retryable and the associated retry");
        writer.WriteLine("/// details. A null value indicates that the exception is not retryable.");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public override RetryableDetails Retryable {{ get; }} = new RetryableDetails({(retryable.Throttling ? "true" : "false")});");
    }

    /// <summary>
    /// Members carried by the serialization block and the JSON error unmarshaller: every modeled
    /// member except <c>Message</c> (which flows to <c>Exception.Message</c> via the constructor).
    /// Base-owned <c>RequestId</c>/<c>ErrorCode</c> ARE kept here. Also renames errorType→RequestErrorType
    /// and flags a modeled Retryable as <c>new</c>.
    /// </summary>
    public static List<Member> ResolveSerializedMembers(StructureShape errorShape, GenerationContext context)
    {
        var members = new List<Member>();
        foreach (var member in TypeMapper.ResolveMembers(errorShape, context))
        {
            if (member.PropertyName == "Message")
            {
                continue;
            }

            // A property named ErrorType would hide AmazonServiceException.ErrorType (the Amazon.Runtime.ErrorType
            // enum, not the member's type).
            var resolved = member.PropertyName == "ErrorType" ? member with { PropertyName = "RequestErrorType" } : member;

            // A modeled member named Retryable hides AmazonServiceException.Retryable (the CloudHSM
            // case).
            members.Add(resolved.PropertyName == "Retryable"
                ? resolved with { BaseMemberModifier = BaseMemberModifier.New }
                : resolved);
        }

        // The errorType→RequestErrorType rename above changes a member's sort key, so re-sort to
        // keep emitted order aligned with TypeMapper's property-name ordering.
        return [.. members.OrderBy(m => m.PropertyName, StringComparer.Ordinal)];
    }

    internal static void WriteSerializableAttribute(CodeWriter writer)
    {
        writer.WriteLine("#if !NETSTANDARD");
        writer.WriteLine("[Serializable]");
        writer.WriteLine("#endif");
    }

    private static void WriteConstructors(CodeWriter writer, string className, bool withAmazonIds)
    {
        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Default constructor for {className}");
        writer.WriteLine("/// message.");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}() : base() {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Constructs a new {className} with the specified error");
        writer.WriteLine("/// message.");
        writer.WriteLine("/// </summary>");
        writer.WriteLine("""/// <param name="message">""");
        writer.WriteLine("/// Describes the error encountered.");
        writer.WriteLine("/// </param>");
        writer.WriteLine($"public {className}(string message) : base(message) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(string message, Exception innerException) : base(message, innerException) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(Exception innerException) : base(innerException) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) {{ }}");

        if (withAmazonIds)
        {
            writer.WriteLine();
            writer.WriteLine("/// <summary>");
            writer.WriteLine($"/// Construct instance of {className}");
            writer.WriteLine("/// </summary>");
            writer.WriteLine($"public {className}(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode, string amazonId2, string amazonCfId) : base(message, innerException, errorType, errorCode, requestId, statusCode, amazonId2, amazonCfId) {{ }}");
        }
    }

    // Base service-exception constructors. The first two carry their own doc comments; the rest reuse the
    // "Construct instance of" summary. The innerException-only ctor forwards to base(innerException), and
    // the message-with-inner all-args ctor precedes the message-only one.
    private static void WriteBaseConstructors(CodeWriter writer, string className)
    {
        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Default constructor for {className}");
        writer.WriteLine("/// message.");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}() : base() {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Constructs a new {className} with the specified error");
        writer.WriteLine("/// message.");
        writer.WriteLine("/// </summary>");
        writer.WriteLine("""/// <param name="message">""");
        writer.WriteLine("/// Describes the error encountered.");
        writer.WriteLine("/// </param>");
        writer.WriteLine($"public {className}(string message) : base(message) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(string message, Exception innerException) : base(message, innerException) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(Exception innerException) : base(innerException) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) {{ }}");
        writer.WriteLine();

        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Construct instance of {className}");
        writer.WriteLine("/// </summary>");
        writer.WriteLine($"public {className}(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) {{ }}");
    }

    internal static void WriteSerializationBlock(CodeWriter writer, string className, IReadOnlyList<Member> members, bool includeGetObjectData)
    {
        writer.WriteLine("#if !NETSTANDARD");
        writer.WriteLine("/// <summary>");
        writer.WriteLine($"/// Constructs a new instance of the {className} class with serialized data.");
        writer.WriteLine("/// </summary>");
        writer.WriteLine("""/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>""");
        writer.WriteLine("""/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>""");
        writer.WriteLine("""/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>""");
        writer.WriteLine("""/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>""");
        writer.WriteLine($"protected {className}(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)");
        writer.WriteLine("    : base(info, context)");
        writer.WriteLine("{");
        writer.Indent(() =>
        {
            foreach (var member in members)
            {
                writer.WriteLine($"""this.{member.PropertyName} = ({member.Type.DotNetType})info.GetValue("{member.PropertyName}", typeof({member.Type.DotNetType}));""");
            }
        });
        writer.WriteLine("}");

        if (includeGetObjectData)
        {
            writer.WriteLine();
            writer.WriteLine("/// <summary>");
            writer.WriteLine("""/// Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.""");
            writer.WriteLine("/// </summary>");
            writer.WriteLine("""/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>""");
            writer.WriteLine("""/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>""");
            writer.WriteLine("""/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (Nothing in Visual Basic). </exception>""");
            writer.WriteLine("[System.Security.SecurityCritical]");
            writer.OpenBlock("public override void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)", () =>
            {
                writer.WriteLine("base.GetObjectData(info, context);");
                foreach (var member in members)
                {
                    writer.WriteLine($"""info.AddValue("{member.PropertyName}", this.{member.PropertyName});""");
                }
            });
        }

        writer.WriteLine("#endif");
    }

    /// <summary>
    /// Applies the exception-suffix naming rule: append "Exception" unless already present,
    /// or replace "Fault" with "Exception".
    /// </summary>
    public static string ToExceptionName(string shapeName)
    {
        if (shapeName.EndsWith("Exception", StringComparison.Ordinal))
        {
            return shapeName;
        }

        if (shapeName.EndsWith("Fault", StringComparison.Ordinal))
        {
            // Strip the trailing "Fault" suffix only (not mid-string occurrences).
            var trimmed = shapeName[..^"Fault".Length];
            return trimmed + "Exception";
        }

        return shapeName + "Exception";
    }
}

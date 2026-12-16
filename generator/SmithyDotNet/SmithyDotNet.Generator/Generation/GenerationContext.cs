using SmithyDotNet.Generator.Generation.Auth;
using SmithyDotNet.Generator.Generation.Customizations;
using SmithyDotNet.Generator.Generation.EndpointDiscovery;
using SmithyDotNet.Generator.Generation.Endpoints;
using SmithyDotNet.Generator.Generation.EventStreams;
using SmithyDotNet.Generator.Generation.Manifests;
using SmithyDotNet.Generator.Generation.Operations;
using SmithyDotNet.Generator.Generation.Paginators;
using SmithyDotNet.Generator.Generation.ProjectFiles;
using SmithyDotNet.Generator.Generation.Protocols;
using SmithyDotNet.Generator.Generation.Schemas;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.Shapes;

namespace SmithyDotNet.Generator.Generation;

/// <summary>
/// Aggregates everything code writers need about a single service: derived names,
/// detected protocol, resolved operations, and partitioned reachable shapes.
/// Built from a validated <see cref="ServiceIndex"/>.
/// </summary>
public class GenerationContext
{
    /// <summary>The .NET namespace for generated code (e.g. "Amazon.CloudTrailData").</summary>
    public string Namespace { get; }

    /// <summary>The base name for generated type names (e.g. "CloudTrailData" in AmazonCloudTrailDataClient). Not the raw metadata.json <c>base-name</c> value: <see cref="ResolveBaseName"/> only uses that as an override.</summary>
    public string BaseName { get; }

    /// <summary>The SDK-facing service name (e.g. "SimpleEmailV2"): the namespace minus its "Amazon." prefix. Names the sdk src/test trees, the AWSSDK.{X} packages, the <c>_sdk-versions.json</c> keys, and the paginator factory types. Equals <see cref="BaseName"/> unless metadata.json overrides the namespace.</summary>
    public string ServiceName { get; }

    /// <summary>The raw, unmodified <c>sdkId</c> from the <c>aws.api#service</c> trait (e.g. "CloudTrail Data"). Unlike <see cref="BaseName"/>, this is not normalized; it is the verbatim ServiceId the SDK metadata exposes.</summary>
    public string SdkId { get; }

    /// <summary>The client class name without "Client" suffix (e.g. "AmazonCloudTrailData").</summary>
    public string ClientName { get; }

    /// <summary>The service's API version from the service shape (e.g. "2021-08-11").</summary>
    public string ApiVersion { get; }

    /// <summary>The service's <c>endpointPrefix</c> from the <c>aws.api#service</c> trait (e.g. "cloudtrail-data").</summary>
    public string EndpointPrefix { get; }

    /// <summary>The C2J <c>uid</c> slug (e.g. "sso-oidc-2019-06-10") used in generated doc links.</summary>
    public string ServiceUid { get; }

    /// <summary>
    /// The signing name used as the service config's <c>AuthenticationServiceName</c> (e.g.
    /// "cloudtrail-data"): the <c>aws.auth#sigv4</c> trait's <c>name</c>, falling back to the
    /// <c>aws.api#service</c> trait's <c>arnNamespace</c>, then the lowercase service shape name
    /// (with <c>execute-api</c> taking precedence to preserve API Gateway signing).
    /// </summary>
    public string AuthenticationServiceName { get; }

    /// <summary>
    /// Whether the service carries a Smithy endpoint rule set (<c>smithy.rules#endpointRuleSet</c>).
    /// The service config emits its endpoint resolver field, <c>EndpointProvider</c> wiring, and
    /// <c>DetermineServiceOperationEndpoint</c> override only when this is true: the Smithy-AST
    /// equivalent of the legacy template's <c>EndpointsRuleSet != null</c> branch.
    /// </summary>
    public bool HasEndpointRuleSet { get; }

    /// <summary>
    /// The parsed endpoint rule set, or <c>null</c> when <see cref="HasEndpointRuleSet"/> is false.
    /// The endpoint writers compile this into the parameters class and the endpoint provider.
    /// </summary>
    public EndpointRuleSet? EndpointRuleSet { get; }

    /// <summary>
    /// Whether the service carries a Smithy endpoint BDD (<c>smithy.rules#endpointBdd</c>). When present,
    /// the BDD provider writer is emitted. This trait is prioritized over <see cref="HasEndpointRuleSet"/>.
    /// </summary>
    public bool HasEndpointBdd { get; }

    /// <summary>
    /// The parsed endpoint BDD, or <c>null</c> when <see cref="HasEndpointBdd"/> is false.
    /// The Bdd writer decodes its node array and emits the endpoint provider.
    /// </summary>
    public EndpointBdd? EndpointBdd { get; }

    /// <summary>
    /// The endpoint parameters the parameters class and resolver are generated from: the BDD's, which
    /// the provider reads, or the rule set's for a service without a BDD. <c>null</c> when the service
    /// has neither trait.
    /// </summary>
    public IReadOnlyDictionary<string, EndpointParameter>? EndpointParameters => EndpointBdd?.Parameters ?? EndpointRuleSet?.Parameters;

    /// <summary>
    /// The service's <c>clientContextParams</c> as client-config properties, empty when the trait is
    /// absent. The config writer emits a property per entry; the endpoint resolver assigns from it.
    /// </summary>
    public IReadOnlyList<ClientContextParameter> ClientContextParameters { get; }

    /// <summary>
    /// Per-operation endpoint parameter assignments from <c>staticContextParams</c>,
    /// <c>operationContextParams</c>, and member <c>contextParam</c>. Only operations that contribute
    /// an assignment appear, so this is empty for a service using none.
    /// </summary>
    public IReadOnlyList<OperationEndpointContext> OperationEndpointContexts { get; }

    /// <summary>
    /// Whether the service carries a Smithy endpoint test suite (<c>smithy.rules#endpointTests</c>).
    /// The endpoint provider tests file is emitted only when this is true. The constructor throws if
    /// this is true while both <see cref="HasEndpointRuleSet"/> and <see cref="HasEndpointBdd"/> are
    /// false: the generated tests reference the endpoint parameters/provider types, which only exist
    /// when a rule set or BDD is present.
    /// </summary>
    public bool HasEndpointTests { get; }

    /// <summary>
    /// The parsed endpoint test suite, or <c>null</c> when <see cref="HasEndpointTests"/> is false.
    /// </summary>
    public EndpointTestSuite? EndpointTests { get; }

    /// <summary>
    /// The service-level auth scheme shape IDs the resolver's <c>default</c> arm returns (e.g.
    /// <c>["aws.auth#sigv4"]</c>): the service's <c>smithy.api#auth</c> trait when present, otherwise
    /// derived from its auth traits.
    /// </summary>
    public IReadOnlyList<string> ServiceAuthSchemes { get; }

    /// <summary>
    /// Whether the service supports SigV4 (its auth scheme list contains <c>aws.auth#sigv4</c>). The
    /// auth resolver emits the <c>Region</c> parameter only when this is true.
    /// </summary>
    public bool SupportsSigV4 { get; }

    /// <summary>
    /// The operations that model their own auth (a <c>smithy.api#auth</c> override), each paired with
    /// its scheme list and ordered by name. These become the auth resolver's per-operation switch
    /// arms; operations without an override fall through to <see cref="ServiceAuthSchemes"/>.
    /// </summary>
    public IReadOnlyList<OperationAuth> OperationsWithModeledAuth { get; }

    /// <summary>
    /// The service shape's <c>@xmlNamespace</c> (restXml), or null when absent. Its uri is the default
    /// namespace the request marshaller declares on the body's root element.
    /// </summary>
    public XmlNamespaceTrait? XmlNamespace { get; }

    /// <summary>The service shape's <c>@documentation</c>, or null if absent. Used for the client interface/class summary.</summary>
    public string? ServiceDocumentation { get; }

    /// <summary>The service's <c>smithy.api#title</c> (e.g. "AWS CloudTrail Data Service"). Used in the assembly description.</summary>
    public string? ServiceTitle { get; }

    /// <summary>The NuGet package description, in the Core package's form; the nuspec and the packable csproj both emit it. Not the metadata.json synopsis: that is the launch-time blurb and goes stale.</summary>
    public string NuGetPackageDescription => $"The Amazon Web Services SDK for .NET - {ServiceTitle}";

    /// <summary>The wire protocol detected from the service shape's protocol trait.</summary>
    public AWSProtocol Protocol { get; }

    /// <summary>
    /// Whether the protocol honors the HTTP binding traits (<c>@http</c>, <c>@httpHeader</c>, <c>@httpQuery</c>,
    /// <c>@httpLabel</c>, <c>@httpPayload</c>, ...) and <c>@jsonName</c>. awsJson1.x sends every operation as
    /// <c>POST /</c> with all members in the body and, per its spec, ignores those traits when present. The
    /// writers consult this where the trait is read.
    /// </summary>
    public bool UsesHttpBindings { get; }

    /// <summary>Whether the service carries <c>aws.protocols#awsQueryCompatible</c>: the request sends <c>x-amzn-query-mode</c> and error dispatch runs before the query error code overwrites the shape name.</summary>
    public bool IsAwsQueryCompatible { get; }

    /// <summary>
    /// The service shape's name (e.g. <c>Kinesis_20131202</c>). awsJson1.x routes requests with it:
    /// <c>X-Amz-Target: {ServiceShapeName}.{OperationName}</c>.
    /// </summary>
    public string ServiceShapeName { get; }

    /// <summary>The service shape's namespace (e.g. <c>com.amazonaws.dynamodb</c>); the generated schemas name a shape's namespace only when it differs.</summary>
    public string ServiceNamespace { get; }

    private readonly Lazy<IReadOnlyDictionary<ShapeId, int>> _schemaComponents;

    /// <summary>
    /// Whether a member of <paramref name="from"/> targeting <paramref name="to"/> (directly or through collections) is
    /// on a cycle, so the generated schema reads <paramref name="to"/>'s schema lazily. See <see cref="SchemaCycles"/>.
    /// </summary>
    public bool IsRecursiveReference(ShapeId from, ShapeId to) =>
        _schemaComponents.Value.TryGetValue(from, out var fromComponent)
        && _schemaComponents.Value.TryGetValue(to, out var toComponent)
        && fromComponent == toComponent;

    /// <summary>All operations with their input/output/error shapes resolved.</summary>
    public IReadOnlyList<Operation> Operations { get; }

    /// <summary>
    /// The operation the client calls to discover endpoints (<c>aws.api#clientEndpointDiscovery</c>), or
    /// <c>null</c> when the service doesn't use endpoint discovery.
    /// </summary>
    public Operation? EndpointDiscoveryOperation { get; }

    /// <summary>
    /// Operations carrying <c>aws.api#clientDiscoveredEndpoint</c>, by shape ID, to whether they require a discovered
    /// endpoint. Empty without an <see cref="EndpointDiscoveryOperation"/>, and never holds that operation itself.
    /// </summary>
    public IReadOnlyDictionary<ShapeId, bool> DiscoveredOperations { get; }

    /// <summary>
    /// The operations whose request/response classes and marshallers are generated: all but the
    /// <c>operationModifiers</c> <c>clientMethodOnly</c> ones, which get only their client methods.
    /// </summary>
    public IReadOnlyList<Operation> GeneratedOperations { get; }

    /// <summary>Operations carrying <c>@paginated</c> or a <c>paginators</c> customization, with token/items members resolved to .NET property names. Sorted by operation name.</summary>
    public IReadOnlyList<PaginatedOperation> PaginatedOperations { get; }

    /// <summary>Whether the service has any paginated operations.</summary>
    public bool HasPaginators => PaginatedOperations.Count > 0;

    /// <summary>The <c>@streaming</c> unions used as an operation input member, one entry per union (the protocol test client sends one union from four operations). Sorted by union name.</summary>
    public IReadOnlyList<RequestEventStream> RequestEventStreams { get; }

    /// <summary>The <c>@streaming</c> unions used as an operation output member, one entry per union. Any entry gates the per-service event stream exception. Sorted by union name.</summary>
    public IReadOnlyList<ResponseEventStream> ResponseEventStreams { get; }

    /// <summary>Reachable structures excluding input, output, and error shapes, keyed by shape ID. Sorted by shape ID for deterministic output.</summary>
    public IReadOnlyDictionary<ShapeId, StructureShape> Structures { get; }

    /// <summary>Reachable structures that carry the <c>@error</c> trait, keyed by shape ID. Sorted by shape ID for deterministic output.</summary>
    public IReadOnlyDictionary<ShapeId, StructureShape> Errors { get; }

    /// <summary>
    /// Operation outputs already named <c>{Op}Response</c>. The <c>{Op}Response</c> class is then also the
    /// shape's model class, so a member targeting the shape is typed with it and its structure unmarshaller needs a name
    /// distinct from the operation's response unmarshaller (see <see cref="StructureUnmarshallerName"/>).
    /// </summary>
    /// <remarks>TODO: an input named <c>{Op}Request</c> that a member targets collides the same way (model class and marshaller); no model has one yet.
    /// Its marshaller rule goes in <see cref="StructureMarshallerName"/>.</remarks>
    public IReadOnlySet<ShapeId> ResponseNamedOutputs { get; }

    /// <summary>
    /// The service's <c>enum</c> shapes (<see cref="ServiceIndex.AllEnums"/>: reachable ones plus
    /// same-namespace orphans), ordered by name for stable output (the API does not depend on declaration order). <c>intEnum</c> shapes are excluded:
    /// C2J emits a <c>ConstantClass</c> only for string enums, so an <c>intEnum</c>-typed member maps to
    /// a plain integer with no enumeration entry.
    /// </summary>
    public IReadOnlyList<EnumShape> Enums { get; }

    /// <summary>
    /// The service's <c>metadata.json</c>, or <c>null</c> when no metadata file was supplied.
    /// Carries package/naming values (synopsis, base-name, tags, ...) and other metadata that the Smithy model can't
    /// express.
    /// </summary>
    public ServiceMetadata? Metadata { get; }

    /// <summary>
    /// Whether this is a test-only service (metadata.json <c>test-service</c>): generated into
    /// <c>sdk/test/Services/{Name}</c>, with no packaging or code-analysis artifacts.
    /// </summary>
    public bool IsTestService => Metadata?.TestService == true;

    private readonly ServiceIndex _index;

    /// <summary>
    /// The manifest for the service, read from _sdk-versions.json
    /// </summary>
    public SdkVersionManifest Manifest { get; }

    /// <summary>The unit-test project settings from <c>_manifest.json</c>; set by the batch run, which writes the unit-test projects.</summary>
    public UnitTestProjectManifest? UnitTestProject { get; init; }

    /// <summary>
    /// Whether the service is listed in <c>_schema-serde-services.json</c>: its model types also carry schemas and
    /// write and read themselves, and its operations carry an <c>OperationSchema</c>. Set by the batch run.
    /// </summary>
    public bool UsesSchemaSerde { get; init; }

    /// <summary>
    /// The service's customizations, for hooks applied at generation time (enum constant names, member
    /// renames, runtime pipeline overrides, and later code injection). Hooks with a Smithy trait equivalent never
    /// surface here — <see cref="CustomizationTransform"/> merges them into the model before the index is built.
    /// </summary>
    public CustomizationsModel Customizations { get; }

    /// <summary>
    /// The name of the Assembly for the service, without the dll suffix i.e. AWSSDK.CloudTrailData.
    /// </summary>
    public string AssemblyName { get; }

    /// <summary>The <c>AWSSDK.Extensions.*</c> packages the service depends on; rpcv2Cbor's runtime lives in CborProtocol.</summary>
    public IReadOnlyList<SdkExtension> ExtensionDependencies { get; }

    // TODO: Accept SmithyModel for shapes not reachable from operations (e.g. shared error shapes).
    // TODO: Add enum values to AWSProtocol as protocols are implemented.
    public GenerationContext(ServiceIndex index, SdkVersionManifest manifest, ServiceMetadata? metadata = null, CustomizationsModel? customizations = null)
    {
        _index = index;
        Metadata = metadata;
        Manifest = manifest;
        Customizations = customizations ?? new CustomizationsModel();

        var serviceTrait = index.Service.GetAWSService() ?? throw new GeneratorException("Service shape is missing the aws.api#service trait.");
        SdkId = serviceTrait.SdkId;
        BaseName = ResolveBaseName(SdkId, metadata);
        Namespace = metadata?.Namespace ?? $"Amazon.{BaseName}";
        ClientName = $"Amazon{BaseName}";
        ServiceName = ResolveServiceName(SdkId, metadata);
        ApiVersion = index.Service.ApiVersion;
        AssemblyName = $"AWSSDK.{ServiceName}";

        var signingName = SdkNaming.ResolveSigningName(index.ServiceId.Name, serviceTrait.ArnNamespace, index.Service.GetSigV4()?.SigningName);

        // Use the aws.api#service trait's endpointPrefix when modeled, otherwise the resolved signing
        // name (some services, e.g. inspector-scan, omit endpointPrefix and rely on it).
        EndpointPrefix = (serviceTrait.EndpointPrefix ?? signingName).ToLowerInvariant();

        // Use docId when modeled (some services override the default, e.g. CloudWatch → monitoring-...);
        // otherwise derive from the sdkId slug + apiVersion.
        ServiceUid = serviceTrait.DocId ?? $"{SdkId.Replace(' ', '-').ToLowerInvariant()}-{ApiVersion}";

        // AuthenticationServiceName is the resolved signing name.
        AuthenticationServiceName = signingName;

        EndpointRuleSet = index.Service.GetEndpointRuleSet();
        HasEndpointRuleSet = EndpointRuleSet is not null;
        EndpointBdd = index.Service.GetEndpointBdd();
        HasEndpointBdd = EndpointBdd is not null;
        if (Customizations.Service?.EndpointResolverPartial == true && !HasEndpointRuleSet)
        {
            throw new GeneratorException("service.endpointResolverPartial needs an endpoint rule set; the service has no endpoint resolver to make partial.");
        }

        if (Customizations.Service?.ClientDisposeMethod is { } disposeMethod && string.IsNullOrWhiteSpace(disposeMethod))
        {
            throw new GeneratorException("service.clientDisposeMethod is empty; name the method Dispose(bool) should call.");
        }
        ClientContextParameters = EndpointContextResolver.ResolveClientParameters(index, Customizations);

        EndpointTests = index.Service.GetEndpointTests();
        HasEndpointTests = EndpointTests is not null;
        if (HasEndpointTests && !HasEndpointRuleSet && !HasEndpointBdd)
        {
            throw new GeneratorException("Service carries smithy.rules#endpointTests but no smithy.rules#endpointRuleSet or smithy.rules#endpointBdd.");
        }

        ServiceDocumentation = index.Service.GetDocumentation();
        ServiceTitle = index.Service.GetTitle();
        XmlNamespace = index.Service.GetXmlNamespace();
        Protocol = ProtocolResolver.Resolve(index.Service, SdkId);
        UsesHttpBindings = Protocol is AWSProtocol.RestJson1 or AWSProtocol.RestXml;

        // flattenShapes is XML-specific: the flattened members are written under the restXml body's root element.
        if (Protocol is not AWSProtocol.RestXml && Customizations.FlattenShapes.Keys.FirstOrDefault() is { } flattenedShape)
        {
            throw new GeneratorException($"flattenShapes['{flattenedShape}'] flattens a payload, which is only supported for restXml.");
        }

        // The element is still read as a string; restXml adds each one to the list (an implicit conversion), but the
        // JSON and CBOR list unmarshallers build a List<string>.
        if (Protocol is not AWSProtocol.RestXml && Customizations.OverrideTreatEnumsAsString.FirstOrDefault(entry => !entry.Value).Key is { } enumList)
        {
            throw new GeneratorException($"overrideTreatEnumsAsString['{enumList}'] types a list's elements as their enum, which is only supported for restXml.");
        }

        // The other protocols' writers read a list or structure with its modeled unmarshaller, which builds the modeled type.
        foreach (var (shapeName, swaps) in Protocol is AWSProtocol.RestXml ? [] : Customizations.DataTypeSwaps)
        {
            if (swaps.Values.Any(swap => swap.AlternateLocationName is not null))
            {
                throw new GeneratorException($"dataTypeSwap['{shapeName}'] sets alternateLocationName, which is only supported for restXml.");
            }

            var structure = index.Shapes.Values.OfType<StructureShape>().FirstOrDefault(shape => shape.Id.Name == shapeName);
            foreach (var (memberName, member) in structure?.Members ?? [])
            {
                if (swaps.ContainsKey(Customizations.EmittedName(shapeName, memberName)) && Resolve(member.Target) is ListShape or StructureShape)
                {
                    throw new GeneratorException($"dataTypeSwap['{shapeName}'] swaps list or structure member '{memberName}', which is only supported for restXml.");
                }
            }
        }

        foreach (var (shapeName, modifier) in Customizations.ShapeModifiers)
        {
            if (modifier.HasRestXmlHooks() && Protocol is not AWSProtocol.RestXml)
            {
                throw new GeneratorException($"shapeModifiers['{shapeName}'] sets a marshalling hook that is only supported for restXml.");
            }
        }

        // The wrapped output is read as the whole response body, which only awsJson's, rpcv2Cbor's and ec2Query's responses are.
        var supportsWrappedOutput = Protocol is AWSProtocol.AwsJson1_0 or AWSProtocol.AwsJson1_1 or AWSProtocol.RpcV2Cbor or AWSProtocol.Ec2Query;
        foreach (var (operationName, modifier) in Customizations.OperationModifiers)
        {
            if (modifier.UseWrappingResult && !supportsWrappedOutput)
            {
                throw new GeneratorException($"operationModifiers['{operationName}'] wraps the output, which is only supported for awsJson, rpcv2Cbor and ec2Query.");
            }

            // allowEmptyResult only drives the restXml response unmarshaller's empty-body early-return; on any
            // other protocol it would generate silently without the guard, where C2J throws.
            if (modifier.AllowEmptyResult && Protocol is not AWSProtocol.RestXml)
            {
                throw new GeneratorException($"operationModifiers['{operationName}'] allows an empty result, which is only supported for restXml.");
            }

            // A rename only changes the C# name; protocols that put the operation name on the wire (X-Amz-Target,
            // Action, the rpcv2Cbor path) would also need the marshaller to keep the modeled name, which no writer does.
            if (modifier.Name is not null && !UsesHttpBindings)
            {
                throw new GeneratorException($"operationModifiers['{operationName}'] renames the operation, which is only supported for restXml and restJson1.");
            }
        }
        IsAwsQueryCompatible = index.Service.HasAwsQueryCompatible();
        ServiceShapeName = index.ServiceId.Name;
        ServiceNamespace = index.ServiceId.Namespace;
        _schemaComponents = new Lazy<IReadOnlyDictionary<ShapeId, int>>(() => SchemaCycles.Components(index.Shapes));
        Operations = OperationResolver.Resolve(index, Protocol, Customizations);
        EndpointDiscoveryOperation = EndpointDiscoveryResolver.ResolveDiscoveryOperation(Operations, index);
        DiscoveredOperations = EndpointDiscoveryResolver.ResolveDiscoveredOperations(Operations, EndpointDiscoveryOperation);

        // A SigV2 service (sdb) models no auth trait; C2J still resolved it to SigV4 so the handler resolves AWS credentials.
        ServiceAuthSchemes = Metadata?.SignatureVersion == SignatureVersion.V2 ? [AuthSchemeIds.SigV4] : ModeledAuth.ServiceSchemes(index.Service);
        SupportsSigV4 = AuthSchemeMapping.ContainsSigV4(ServiceAuthSchemes);
        OperationsWithModeledAuth = ModeledAuth.OperationOverrides(Operations);
        PaginatedOperations = PaginationResolver.Resolve(Operations, index, Customizations);
        GeneratedOperations = Operations.Where(operation => !Customizations.IsClientMethodOnly(operation.Shape.Id.Name)).ToList();

        if (Customizations.Service?.EndpointResolvedLabel is { } endpointResolvedLabel)
        {
            var isInAUri = false;
            foreach (var operation in GeneratedOperations)
            {
                var uri = operation.Shape.GetHttp()?.Uri;
                if (uri is not null && uri.Contains("/{" + endpointResolvedLabel + "}"))
                {
                    isInAUri = true;
                }
            }
            if (!isInAUri)
            {
                throw new GeneratorException($"service.endpointResolvedLabel is '{endpointResolvedLabel}', which no generated operation's URI has.");
            }
        }

        // Only the restXml marshaller reads it; on any other protocol it would be silently ignored.
        if (Customizations.Service?.RequiredLabelServiceExceptionOperations is not null && Protocol is not AWSProtocol.RestXml)
        {
            throw new GeneratorException("service.requiredLabelServiceExceptionOperations is only supported for restXml.");
        }

        foreach (var operationName in Customizations.Service?.RequiredLabelServiceExceptionOperations ?? [])
        {
            var isGenerated = false;
            foreach (var operation in GeneratedOperations)
            {
                if (operation.Name == operationName)
                {
                    isGenerated = true;
                }
            }
            if (!isGenerated)
            {
                throw new GeneratorException($"service.requiredLabelServiceExceptionOperations lists '{operationName}', which is not a generated operation.");
            }
        }

        RequestEventStreams = EventStreamResolver.ResolveRequestStreams(GeneratedOperations, index);
        ResponseEventStreams = EventStreamResolver.ResolveResponseStreams(GeneratedOperations, index);
        OperationEndpointContexts = EndpointContextResolver.ResolveOperations(Operations, index, Customizations);

        var structures = new Dictionary<ShapeId, StructureShape>();
        var errors = new Dictionary<ShapeId, StructureShape>();
        // The shapes only a clientMethodOnly operation reaches are hand-written too.
        var generatedShapes = index.ShapesReachableFrom(GeneratedOperations.Select(operation => operation.Shape));

        foreach (var (shapeId, shape) in generatedShapes.OrderBy(kvp => kvp.Key.AbsoluteName, StringComparer.Ordinal))
        {
            if (shape is not StructureShape structure)
            {
                continue;
            }

            if (structure.IsError())
            {
                errors[shapeId] = structure;
            }
            else
            {
                // An emitFromMember wrapper is never emitted: members typed as it expose its value (TypeMapper.ResolveType).
                // An excludeShapes structure is hand-written.
                var isHandWritten = Customizations.EmittedValueMember(shapeId.Name) is not null
                    || Customizations.IsExcludedShape(shapeId.Name);
                if (!structure.IsInput() && !structure.IsOutput() && !isHandWritten)
                {
                    structures[shapeId] = structure;
                }
            }
        }

        // Nothing reaches a flattened payload's target any more, but its class is still part of the API (S3's Delete).
        foreach (var target in Customizations.FlattenedTargets.Where(target => !Customizations.IsExcludedShape(target.Id.Name)))
        {
            structures.TryAdd(target.Id, target);
        }

        // monitoring models LimitExceededFault next to LimitExceededException, and ResourceNotFound next to
        // ResourceNotFoundException. Each pair maps to one class; C2J ships the one already named like the class, and
        // the other's wire code still dispatches to it.
        var errorNames = errors.Keys.Select(errorId => errorId.Name).ToHashSet();
        foreach (var errorId in errors.Keys.ToList())
        {
            var exceptionName = ExceptionWriter.ToExceptionName(ToDotNetName(errorId));
            if (exceptionName != errorId.Name && errorNames.Contains(exceptionName))
            {
                errors.Remove(errorId);
            }
        }

        // smithy.api#Unit as a union-member target gets a per-service empty model class: C2J
        // ships one, and the generated member properties reference it (e.g. lambda-microvms
        // PortSpecification.AllPorts). Prelude shapes never appear in index.Shapes, so the loop
        // above cannot collect it. Operation input/output references to Unit don't count — those
        // emit empty Request/Response classes instead (see ResolveStructure).
        if (generatedShapes.Values.OfType<StructureShape>().Any(s => s.Members.Values.Any(m => m.Target == ShapeId.Unit)))
        {
            structures[ShapeId.Unit] = new StructureShape { Id = ShapeId.Unit };
        }

        Structures = structures;
        Errors = errors;
        ResponseNamedOutputs = Operations
            .Where(o => ToDotNetName(o.Shape.Output) == $"{o.Name}Response")
            .Select(o => o.Shape.Output)
            .ToHashSet();

        // Ordered by shape name for stable output. AllEnums already scopes the set: reachable
        // enums plus same-namespace orphans, matching C2J's *ExceptionReason enums.
        Enums = index.AllEnums
            .Where(e => !Customizations.IsExcludedShape(e.Id.Name) && !Customizations.MergedEnums.ContainsKey(e.Id.Name))
            .OrderBy(e => e.Id.Name, StringComparer.Ordinal)
            .ToList();

        ExtensionDependencies = Protocol == AWSProtocol.RpcV2Cbor ? [SdkExtension.CborProtocol] : [];
    }

    /// <summary>
    /// Resolves the base name: the <c>base-name</c> override, else the sanitized
    /// <c>legacy-service-id</c> (services released before the sdkId existed keep their original id),
    /// else the sanitized sdkId. C2J-only naming inputs (e.g. <c>serviceAbbreviation</c>) are
    /// backfilled as explicit <c>base-name</c> values instead.
    /// </summary>
    public static string ResolveBaseName(string sdkId, ServiceMetadata? metadata)
    {
        if (metadata?.BaseName is { } baseName)
        {
            return baseName.Length > 0 ? baseName : throw new GeneratorException("metadata.json has an empty base-name.");
        }

        var id = metadata?.LegacyServiceId is { Length: > 0 } legacyId ? legacyId : sdkId;
        return SdkNaming.SanitizeClassName(id);
    }

    /// <summary>
    /// Resolves the SDK-facing service name (the namespace minus its "Amazon." prefix) without
    /// building a full context — BatchGenerator needs it at discovery time, before the
    /// version manifest is consulted.
    /// </summary>
    public static string ResolveServiceName(string sdkId, ServiceMetadata? metadata)
    {
        var ns = metadata?.Namespace ?? $"Amazon.{ResolveBaseName(sdkId, metadata)}";
        return ns.StartsWith("Amazon.", StringComparison.Ordinal) ? ns["Amazon.".Length..] : ns;
    }

    /// <summary>
    /// Looks up a shape by its <see cref="ShapeId"/>.
    /// <para />
    /// Prelude shapes (e.g. <c>smithy.api#String</c>)
    /// are not in the index but resolve via <see cref="PreludeShapes"/>, so callers never need to
    /// special-case them. Throws if the shape is genuinely absent.
    /// </summary>
    public Shape Resolve(ShapeId shapeId)
    {
        if (_index.Shapes.TryGetValue(shapeId, out var shape))
        {
            return shape;
        }

        return PreludeShapes.Resolve(shapeId) ?? throw new GeneratorException($"Shape '{shapeId}' not found.");
    }

    /// <inheritdoc cref="ServiceIndex.ToDotNetName"/>
    /// <remarks>
    /// Customization renames don't belong here — <see cref="CustomizationTransform"/> merges them
    /// into the model.
    /// </remarks>
    public string ToDotNetName(ShapeId shapeId) => _index.ToDotNetName(shapeId);

    /// <summary>
    /// The generated unmarshaller class for a structure: <c>{Name}Unmarshaller</c>, or
    /// <c>{Name}StructureUnmarshaller</c> for a <see cref="ResponseNamedOutputs"/> shape, whose
    /// <c>{Name}Unmarshaller</c> is the operation's response unmarshaller.
    /// </summary>
    public string StructureUnmarshallerName(ShapeId shapeId) =>
        ResponseNamedOutputs.Contains(shapeId) ? $"{ToDotNetName(shapeId)}StructureUnmarshaller" : $"{ToDotNetName(shapeId)}Unmarshaller";

    /// <summary>
    /// The generated marshaller class for a structure: <c>{Name}Marshaller</c>. The single source for
    /// the name; writers read it from here or <see cref="Writers.TypeDescriptor.MarshallerName"/>.
    /// </summary>
    public string StructureMarshallerName(ShapeId shapeId) => $"{ToDotNetName(shapeId)}Marshaller";
}

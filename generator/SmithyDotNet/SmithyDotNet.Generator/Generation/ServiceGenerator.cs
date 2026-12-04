using System.Collections.Concurrent;
using SmithyDotNet.Generator.Generation.Manifests;
using SmithyDotNet.Generator.Generation.Protocols;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers;
using SmithyDotNet.Generator.Writers.CodeAnalysis;
using SmithyDotNet.Generator.Writers.EndpointDiscovery;
using SmithyDotNet.Generator.Writers.Endpoints;
using SmithyDotNet.Generator.Writers.EventStreams;
using SmithyDotNet.Generator.Writers.Examples;
using SmithyDotNet.Generator.Writers.NuGet;
using SmithyDotNet.Generator.Writers.Paginators;
using SmithyDotNet.Generator.Writers.ProjectFiles;
using SmithyDotNet.Generator.Writers.Serialization;
using SmithyDotNet.Generator.Writers.Service;
using SmithyDotNet.Generator.Writers.Shapes;

namespace SmithyDotNet.Generator.Generation;

/// <summary>
/// Orchestrates the writers for a single service: invokes each one, maps its output to the
/// SDK-conventional relative path, and writes the files under the <c>outputPath</c> passed to
/// <see cref="Generate"/>.
/// Most generated source lands under <c>Generated/</c>; <c>Properties/AssemblyInfo.cs</c> and
/// the <c>code-analysis/</c> tree sit alongside it at the service root.
/// </summary>
public sealed class ServiceGenerator(GenerationContext context, string modelFileName, string serviceFileVersion, IReadOnlyList<ResolvedDefaultConfigurationMode> defaultConfigurationModes, StandaloneOptions? standalone = null)
{
    private readonly ConcurrentBag<string> _writtenFiles = [];

    /// <summary>
    /// The full path of every file <see cref="Generate"/> produced under all three roots, whether or not it had
    /// to be rewritten. <see cref="BatchGenerator"/> removes anything else left in the generated trees.
    /// </summary>
    public IReadOnlyCollection<string> WrittenFiles => _writtenFiles;

    /// <summary>
    /// Generates every file for the service and writes it under <paramref name="outputPath"/>.
    /// Returns the relative paths written under <paramref name="outputPath"/>, for logging and tests.
    /// <para />
    /// The code-analysis files are written under <paramref name="codeAnalysisPath"/> — the caller
    /// supplies the real per-service root (<c>sdk/code-analysis/ServiceAnalysis/{Service}/</c>),
    /// which the SDK lays out outside the source tree.
    /// <para />
    /// When <paramref name="testsOutputPath"/> is supplied, the unit-test project file is written
    /// under <c>{testsOutputPath}/UnitTests/</c>, plus the endpoint provider tests file under
    /// <c>UnitTests/Generated/Endpoints/</c> when the service carries endpoint tests
    /// (<see cref="GenerationContext.HasEndpointTests"/>) — a separate root because the SDK lays out
    /// its test tree (<c>sdk/test/Services/{Service}/</c>) as a sibling of the source tree
    /// (<c>sdk/src/Services/{Service}/</c>), not nested under it. Code-analysis and test files get
    /// the same duplicate-path guard (via <c>EmitUnder</c>) but aren't tracked in the returned list,
    /// which stays scoped to <paramref name="outputPath"/>.
    /// </summary>
    public IReadOnlyList<string> Generate(string outputPath, string codeAnalysisPath, string? testsOutputPath = null, CancellationToken cancellationToken = default)
    {
        var clientName = context.ClientName;

        // Concurrent-safe so Emit can be called from parallel writers later. TryAdd both reserves
        // the path (atomic fail-fast on duplicates) and records it as written, so there is a single
        // collection to reason about.
        var written = new ConcurrentDictionary<string, byte>();
        var writtenCodeAnalysis = new ConcurrentDictionary<string, byte>();
        var writtenTests = new ConcurrentDictionary<string, byte>();

        void EmitUnder(string root, ConcurrentDictionary<string, byte> tracker, string relativePath, string contents)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Fail fast: two writers targeting the same path would silently overwrite, producing
            // wrong output while still reporting success.
            if (!tracker.TryAdd(relativePath, 0))
            {
                throw new GeneratorException($"Two writers produced the same output path: '{relativePath}'.");
            }

            // Only C# goes through the Roslyn formatter; the csproj, nuspec, slnx, xml and readme output is written
            // as the writer produced it. (The writers return raw text either way, see CodeWriter.ToFormattedString.)
            var fullPath = Path.Combine(root, relativePath);
            _writtenFiles.Add(fullPath);
            WriteFile(fullPath, contents, format: relativePath.EndsWith(".cs", StringComparison.Ordinal), cancellationToken);
        }

        void Emit(string relativePath, string contents) => EmitUnder(outputPath, written, relativePath, contents);
        void EmitCodeAnalysis(string relativePath, string contents) => EmitUnder(codeAnalysisPath, writtenCodeAnalysis, relativePath, contents);

        var generated = "Generated";
        var model = Path.Combine(generated, "Model");
        var @internal = Path.Combine(generated, "Internal");
        var marshalling = Path.Combine(model, "Internal", "MarshallTransformations");

        // Standalone mode (see StandaloneGenerator) emits only the client source and a single csproj:
        // no AssemblyInfo (MSBuild generates the attributes), code analysis, nuspec, csproj pair, or
        // slnx. Those all read the version manifest or the repo tree layout.
        if (standalone is null)
        {
            var assemblyInfoWriter = new AssemblyInfoWriter(context, serviceFileVersion);
            Emit(Path.Combine("Properties", "AssemblyInfo.cs"), assemblyInfoWriter.Write(cancellationToken));
        }

        var interfaceWriter = new ClientInterfaceWriter(context, modelFileName);
        Emit(Path.Combine(generated, $"IAmazon{context.BaseName}.g.cs"), interfaceWriter.Write(cancellationToken));

        var clientWriter = new ClientClassWriter(context, modelFileName);
        Emit(Path.Combine(generated, $"{clientName}Client.g.cs"), clientWriter.Write(cancellationToken));

        var configWriter = new ConfigWriter(context, modelFileName, serviceFileVersion);
        // Plain .cs (not .g.cs): the SDK release automation stages Amazon*Config.cs after the
        // post-version generator run rewrites the embedded file version; the same name keeps the
        // Smithy config on the existing staging path.
        Emit(Path.Combine(generated, $"{clientName}Config.cs"), configWriter.Write(cancellationToken));

        var defaultConfigurationWriter = new DefaultConfigurationWriter(context, modelFileName, defaultConfigurationModes);
        Emit(Path.Combine(generated, $"{clientName}DefaultConfiguration.g.cs"), defaultConfigurationWriter.Write(cancellationToken));

        var serviceEnumerationsWriter = new ServiceEnumerationsWriter(context, modelFileName);
        Emit(Path.Combine(generated, "ServiceEnumerations.g.cs"), serviceEnumerationsWriter.Write(cancellationToken));

        var metadataWriter = new MetadataWriter(context, modelFileName);
        Emit(Path.Combine(@internal, $"{clientName}Metadata.g.cs"), metadataWriter.Write(cancellationToken));

        // Test services ship no code-analysis project (matching the C2J generator's IsTestService skip).
        if (!context.IsTestService && standalone is null)
        {
            var nullCollectionInitializerAnalyzer = new NullCollectionInitializerAnalyzerWriter(context, modelFileName);
            EmitCodeAnalysis(Path.Combine(generated, "NullCollectionInitializerAnalyzer.g.cs"), nullCollectionInitializerAnalyzer.Write(cancellationToken));

            var deprecatedTargetFrameworkAnalyzerWriter = new DeprecatedTargetFrameworkAnalyzerWriter(context, modelFileName);
            EmitCodeAnalysis(Path.Combine(generated, "DeprecatedTargetFrameworkAnalyzer.g.cs"), deprecatedTargetFrameworkAnalyzerWriter.Write(cancellationToken));

            var propertyValueAssignmentAnalyzerWriter = new PropertyValueAssignmentAnalyzerWriter(context, modelFileName);
            EmitCodeAnalysis(Path.Combine(generated, "PropertyValueAssignmentAnalyzer.g.cs"), propertyValueAssignmentAnalyzerWriter.Write(cancellationToken));

            var propertyValueRulesWriter = new PropertyValueRulesWriter(context);
            EmitCodeAnalysis(Path.Combine(generated, "PropertyValueRules.xml"), propertyValueRulesWriter.Write(cancellationToken));

            var codeAnalysisAssemblyInfoWriter = new CodeAnalysisAssemblyInfoWriter(context);
            EmitCodeAnalysis(Path.Combine("Properties", "AssemblyInfo.cs"), codeAnalysisAssemblyInfoWriter.Write());

            // The writer probes the existing csproj to preserve its ProjectGuid, so it needs the full
            // on-disk path, not the root-relative one used for emission.
            var codeAnalysisProjectFileWriter = new CodeAnalysisProjectFileWriter(context);
            var codeAnalysisProjectFileName = $"{context.AssemblyName}.CodeAnalysis.csproj";
            EmitCodeAnalysis(codeAnalysisProjectFileName, codeAnalysisProjectFileWriter.Write(Path.Combine(codeAnalysisPath, codeAnalysisProjectFileName)));
        }

        // Endpoint files are emitted when the service carries either an endpoint rule set or an
        // endpoint BDD. The parameters class lives in the *.Endpoints namespace (emitted under
        // Generated/), the provider and resolver under Internal/. Only the provider differs between
        // the two traits — the params and resolver writers are shared, since a BDD changes the
        // resolution algorithm, not the parameters shape or the request plumbing. Per the SEP, when
        // endpointBdd is present it is prioritized over endpointRuleSet.
        if (context.HasEndpointRuleSet || context.HasEndpointBdd)
        {
            var endpointParametersWriter = new EndpointParametersWriter(context, modelFileName);
            Emit(Path.Combine(generated, $"{clientName}EndpointParameters.g.cs"), endpointParametersWriter.Write(cancellationToken));

            // The BDD path emits a drop-in replacement provider: same filename, namespace, and type
            // name as the tree provider, so the downstream SDK references it by name regardless of
            // how it was generated.
            string endpointProviderSource = context.HasEndpointBdd
                ? new BddProviderWriter(context, modelFileName).Write(cancellationToken)
                : new EndpointProviderWriter(context, modelFileName).Write(cancellationToken);
            Emit(Path.Combine(@internal, $"{clientName}EndpointProvider.g.cs"), endpointProviderSource);

            var endpointResolverWriter = new EndpointResolverWriter(context, modelFileName);
            Emit(Path.Combine(@internal, $"{clientName}EndpointResolver.g.cs"), endpointResolverWriter.Write(cancellationToken));
        }

        // The endpoint provider tests file lives under the test project's tree, a sibling of the
        // source tree rather than a descendant of outputPath, so it's tracked in its own dictionary
        // under testsOutputPath rather than outputPath's — but it still goes through the same
        // collision-guarded, cancellation-checked EmitUnder as everything else.
        if (context.HasEndpointTests && testsOutputPath is not null)
        {
            var endpointProviderTestSuiteWriter = new EndpointProviderTestSuiteWriter(context, modelFileName);
            var testsRelativePath = Path.Combine("UnitTests", "Generated", "Endpoints", $"{context.BaseName}EndpointProviderTests.g.cs");
            EmitUnder(testsOutputPath, writtenTests, testsRelativePath, endpointProviderTestSuiteWriter.Write(cancellationToken));
        }

        // Convenience-customization tests live beside the endpoint tests under the test tree, each
        // gated (like C2J's GenerateCustomizationTests) on the service carrying that hook. Reflection
        // tests, so they pin the public surface simpleConstructors/simpleMethods add.
        if (testsOutputPath is not null)
        {
            if (context.Customizations.SimpleConstructors is { Constructors.Count: > 0 })
            {
                var simpleConstructorTestsWriter = new SimpleConstructorTestsWriter(context, modelFileName);
                EmitUnder(testsOutputPath, writtenTests, Path.Combine("UnitTests", "Generated", "Customizations", "Constructors", $"{context.BaseName}ConstructorTests.cs"), simpleConstructorTestsWriter.Write(cancellationToken));
            }

            if (context.Customizations.SimpleMethods is { Operations.Count: > 0 })
            {
                var simpleMethodTestsWriter = new SimpleMethodTestsWriter(context, modelFileName);
                EmitUnder(testsOutputPath, writtenTests, Path.Combine("UnitTests", "Generated", "Customizations", "SimpleMethods", $"{context.BaseName}MethodTests.cs"), simpleMethodTestsWriter.Write(cancellationToken));
            }
        }

        // Every service gets a unit-test project so the files under UnitTests/ (generated endpoint
        // tests today, hand-written tests as they are added) have a project to compile under. Not
        // gated on endpoint tests — the legacy generator emits it for every service.
        if (testsOutputPath is not null)
        {
            var unitTestProjectFileWriter = new UnitTestProjectFileWriter(context);
            var embedsResources = Directory.Exists(Path.Combine(testsOutputPath, "UnitTests", "Custom", "EmbeddedResource"));
            EmitUnder(testsOutputPath, writtenTests, Path.Combine("UnitTests", $"AWSSDK.UnitTests.{context.ServiceName}.csproj"), unitTestProjectFileWriter.Write(embedsResources));
        }

        var exceptionWriter = new ExceptionWriter(context, modelFileName);
        // Custom error handling pairs with a hand-written service exception that takes the extra ids.
        if (context.Customizations.Service?.CustomErrorHandling is null)
        {
            Emit(Path.Combine(generated, $"{clientName}Exception.g.cs"), exceptionWriter.WriteServiceException(cancellationToken));
        }

        if (context.Customizations.Service?.RetryPolicyRequestList == true)
        {
            // Sits at the top of Generated/ rather than Generated/Internal/ despite its namespace,
            // because that is where the shipped file lives.
            var retryPolicyWriter = new RetryPolicyWriter(context, modelFileName);
            Emit(Path.Combine(generated, $"{clientName}RetryPolicy.g.cs"), retryPolicyWriter.Write(cancellationToken));
        }

        if (context.ResponseEventStreams.Count > 0)
        {
            var eventStreamExceptionWriter = new EventStreamExceptionWriter(context, modelFileName);
            Emit(Path.Combine(model, $"{context.BaseName}EventStreamException.g.cs"), eventStreamExceptionWriter.Write(cancellationToken));

            // The union's model class is the event stream itself (see the structure loop below).
            var eventStreamOutputWriter = new EventStreamOutputWriter(context, modelFileName);
            foreach (var stream in context.ResponseEventStreams)
            {
                Emit(Path.Combine(model, $"{context.ToDotNetName(stream.Id)}.g.cs"), eventStreamOutputWriter.Write(context.Structures[stream.Id], cancellationToken));
            }
        }

        var operationWriter = new OperationWriter(context, modelFileName);
        var endpointDiscoveryMarshallerWriter = new EndpointDiscoveryMarshallerWriter(context, modelFileName);
        var nuspecWriter = new NuspecWriter(context);
        var serviceProjectFileWriter = new ServiceProjectFileWriter(context);

        Emit(Path.Combine(model, $"{clientName}Request.g.cs"), operationWriter.WriteServiceRequest(cancellationToken));

        // Test services are never packaged, so they get no nuspec or NuGet readme. The nuspec is
        // repo-only; the standalone csproj packs the readme itself.
        if (!context.IsTestService)
        {
            if (standalone is null)
            {
                Emit(Path.Combine($"{context.AssemblyName}.nuspec"), nuspecWriter.Write());
            }

            // The NuGet README is the service documentation converted to Markdown, falling back to the
            // synopsis when the model carries no @documentation (see aws/aws-sdk-net#3186). Named
            // nuget-readme.md (not README.md) so it can be gitignored as a generated artifact without
            // catching hand-written READMEs.
            var readme = DocumentationFormatter.ToMarkdown(context.ServiceDocumentation);
            if (standalone is not null && readme.Length == 0)
            {
                // NuGet rejects an empty readme (NU5040), so the standalone csproj could not be packed.
                throw new GeneratorException("The service has no @documentation to write nuget-readme.md from.");
            }

            if (readme.Length == 0)
            {
                readme = context.Metadata?.Synopsis ?? string.Empty;
            }

            var readmeWriter = new CodeWriter();
            readmeWriter.WriteLine(readme);

            // The getting started example calls the service's first operation. The request is left for
            // the reader to fill in.
            if (context.GeneratedOperations.Count > 0)
            {
                var exampleOperation = context.GeneratedOperations[0];

                readmeWriter.WriteLine();
                readmeWriter.WriteLine("## Getting started");
                readmeWriter.WriteLine();
                readmeWriter.WriteLine("```csharp");
                readmeWriter.WriteLine($"using {context.Namespace};");
                readmeWriter.WriteLine($"using {context.Namespace}.Model;");
                readmeWriter.WriteLine();
                readmeWriter.WriteLine($"var client = new {clientName}Client();");
                readmeWriter.WriteLine($"var response = await client.{exampleOperation.Name}Async(new {exampleOperation.Name}Request");
                readmeWriter.WriteLine("{");
                readmeWriter.WriteLine("    // request parameters");
                readmeWriter.WriteLine("});");
                readmeWriter.WriteLine("```");
            }

            // A hand-written Custom/nuget-readme.md goes last, after a horizontal rule.
            var customReadmePath = Path.Combine(outputPath, "Custom", "nuget-readme.md");
            if (File.Exists(customReadmePath))
            {
                readmeWriter.WriteLine();
                readmeWriter.WriteLine("---");
                readmeWriter.WriteLine();
                readmeWriter.WriteLine(File.ReadAllText(customReadmePath).TrimEnd());
            }

            Emit("nuget-readme.md", readmeWriter.ToRawString().Trim());
        }

        if (standalone is not null)
        {
            Emit($"{context.AssemblyName}.csproj", serviceProjectFileWriter.WriteStandalone(standalone));
        }
        else
        {
            Emit($"{context.AssemblyName}.NetFramework.csproj", serviceProjectFileWriter.WriteNetFramework());
            if (context.Metadata?.NetStandardSupport ?? true)
            {
                Emit($"{context.AssemblyName}.NetStandard.csproj", serviceProjectFileWriter.WriteNetStandard());
            }
        }

        // The unified csproj (ServiceProjectFileWriter.WriteUnified) is deliberately not emitted:
        // nothing consumes it yet, and the build system still assumes the NetFramework/NetStandard pair.

        // Per-operation walk, mirroring the existing generator: emit the request/response classes
        // and request marshaller, then the (un)marshaller for each structure the operation references
        // — input-side structures get a marshaller, output-side an unmarshaller. The seen-sets skip
        // structures shared across operations. The operation input/output shapes are tracked so they
        // aren't re-emitted as plain model classes below.
        var operationShapes = new HashSet<ShapeId>();
        var marshalledStructures = new HashSet<ShapeId>();
        var unmarshalledStructures = new HashSet<ShapeId>();

        void EmitStructureUnmarshaller(StructureShape structure)
        {
            if (!unmarshalledStructures.Add(structure.Id))
            {
                return;
            }

            var structureUnmarshallerCode = context.Protocol switch
            {
                AWSProtocol.RpcV2Cbor => new CborStructureUnmarshallerWriter(context, modelFileName).Write(structure, cancellationToken),
                AWSProtocol.RestXml or AWSProtocol.AwsQuery or AWSProtocol.Ec2Query => new XmlStructureUnmarshallerWriter(context, modelFileName).Write(structure, cancellationToken),
                _ => new JsonStructureUnmarshallerWriter(context, modelFileName).Write(structure, cancellationToken),
            };

            Emit(Path.Combine(marshalling, $"{context.StructureUnmarshallerName(structure.Id)}.g.cs"), structureUnmarshallerCode);
        }

        foreach (var operation in context.GeneratedOperations)
        {
            // smithy.api#Unit as an operation input/output means "no value" — it is not a model
            // structure, and adding it here would suppress the plain Unit model class that union
            // members reference (GenerationContext collects Unit into Structures in that case).
            if (operation.Shape.Input != ShapeId.Unit)
            {
                operationShapes.Add(operation.Shape.Input);
            }
            if (operation.Shape.Output != ShapeId.Unit)
            {
                operationShapes.Add(operation.Shape.Output);
            }

            Emit(Path.Combine(model, $"{operation.Name}Request.g.cs"), operationWriter.WriteRequest(operation, cancellationToken));
            Emit(Path.Combine(model, $"{operation.Name}Response.g.cs"), operationWriter.WriteResponse(operation, cancellationToken));
            var requestMarshallerCode = context.Protocol switch
            {
                AWSProtocol.RpcV2Cbor => new CborRequestMarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
                AWSProtocol.RestXml => new XmlRequestMarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
                AWSProtocol.AwsQuery or AWSProtocol.Ec2Query => new QueryRequestMarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
                _ => new JsonRequestMarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
            };

            Emit(Path.Combine(marshalling, $"{operation.Name}RequestMarshaller.g.cs"), requestMarshallerCode);

            var responseUnmarshallerCode = context.Protocol switch
            {
                AWSProtocol.RpcV2Cbor => new CborResponseUnmarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
                AWSProtocol.RestXml => new XmlResponseUnmarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
                AWSProtocol.AwsQuery or AWSProtocol.Ec2Query => new QueryResponseUnmarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
                _ => new JsonResponseUnmarshallerWriter(context, modelFileName).Write(operation, cancellationToken),
            };

            Emit(Path.Combine(marshalling, $"{operation.Name}ResponseUnmarshaller.g.cs"), responseUnmarshallerCode);

            if (context.DiscoveredOperations.TryGetValue(operation.Shape.Id, out var discoveryRequired))
            {
                Emit(Path.Combine(marshalling, $"{operation.Name}EndpointDiscoveryMarshaller.g.cs"), endpointDiscoveryMarshallerWriter.Write(operation, discoveryRequired, cancellationToken));
            }

            // awsQuery and ec2Query serialize the whole request inline into request.Parameters (QueryRequestMarshaller
            // recurses through nested structures), so there is no per-structure request marshaller class.
            if (context.Protocol is not (AWSProtocol.AwsQuery or AWSProtocol.Ec2Query))
            {
                foreach (var structure in ReferencedStructures(operation.Input))
                {
                    if (marshalledStructures.Add(structure.Id))
                    {
                        var structureMarshallerCode = context.Protocol switch
                        {
                            AWSProtocol.RpcV2Cbor => new CborStructureMarshallerWriter(context, modelFileName).Write(structure, cancellationToken),
                            AWSProtocol.RestXml => new XmlStructureMarshallerWriter(context, modelFileName).Write(structure, cancellationToken),
                            _ => new JsonStructureMarshallerWriter(context, modelFileName).Write(structure, cancellationToken),
                        };

                        Emit(Path.Combine(marshalling, $"{context.StructureMarshallerName(structure.Id)}.g.cs"), structureMarshallerCode);
                    }
                }
            }

            foreach (var structure in ReferencedStructures(operation.Output))
            {
                // A response event stream is read by its own class (new {Union}(context.Stream)), so the
                // union gets no structure unmarshaller. Its event structures DO get one — the event stream
                // class calls {Event}Unmarshaller per message, and the structure unmarshaller handles the
                // @eventPayload/@eventHeader split when the event carries an explicit payload member.
                if (context.ResponseEventStreams.Any(stream => stream.Id == structure.Id))
                {
                    continue;
                }

                EmitStructureUnmarshaller(structure);
            }
        }

        // Every error shape in the model gets an unmarshaller, not just those an operation lists:
        // an error declared only on the service (or reachable only as a member of a response, as
        // eventstream operations do) should still be returnable.
        foreach (var errorShape in context.Errors.Values)
        {
            var name = ExceptionWriter.ToExceptionName(context.ToDotNetName(errorShape.Id));
            var exceptionUnmarshallerCode = context.Protocol switch
            {
                AWSProtocol.RpcV2Cbor => new CborExceptionUnmarshallerWriter(context, modelFileName).Write(errorShape, cancellationToken),
                AWSProtocol.RestXml or AWSProtocol.AwsQuery or AWSProtocol.Ec2Query => new XmlExceptionUnmarshallerWriter(context, modelFileName).Write(errorShape, cancellationToken),
                _ => new JsonExceptionUnmarshallerWriter(context, modelFileName).Write(errorShape, cancellationToken),
            };

            Emit(Path.Combine(marshalling, $"{name}Unmarshaller.g.cs"), exceptionUnmarshallerCode);

            // An exception's rich members can target structures (directly, or as list/map
            // elements); the exception unmarshaller deserializes them, so those nested
            // structures need unmarshallers too. Exceptions are response-only, so only the
            // unmarshaller side is walked (never a marshaller), deduped against the shared set
            // so a structure also reachable from an output isn't emitted twice.
            foreach (var structure in ReferencedStructures(errorShape))
            {
                EmitStructureUnmarshaller(structure);
            }
        }

        // Structures only requests use, whose unmarshallers C2J still ships as public types.
        foreach (var structure in context.Structures.Values.Where(structure => context.Customizations.GenerateUnmarshaller.Contains(structure.Id.Name)))
        {
            EmitStructureUnmarshaller(structure);
        }

        // Every service gets an auth resolver: a service that models no auth falls back to noAuth, so
        // this is emitted unconditionally (unlike the endpoint files, which are gated on a rule set).
        var authResolverWriter = new AuthResolverWriter(context, modelFileName);
        Emit(Path.Combine(@internal, $"{clientName}AuthResolver.g.cs"), authResolverWriter.Write(cancellationToken));

        if (context.HasPaginators)
        {
            var paginatorInterfaceWriter = new PaginatorInterfaceWriter(context, modelFileName);
            var paginatorClassWriter = new PaginatorClassWriter(context, modelFileName);

            foreach (var paginatedOp in context.PaginatedOperations)
            {
                if (context.Customizations.ExcludesPaginators(paginatedOp.Operation.Name))
                {
                    continue;
                }

                Emit(Path.Combine(model, $"I{paginatedOp.Operation.Name}Paginator.g.cs"), paginatorInterfaceWriter.Write(paginatedOp, cancellationToken));
                Emit(Path.Combine(model, $"{paginatedOp.Operation.Name}Paginator.g.cs"), paginatorClassWriter.Write(paginatedOp, cancellationToken));
            }

            var factoryInterfaceWriter = new PaginatorFactoryInterfaceWriter(context, modelFileName);
            Emit(Path.Combine(model, $"I{context.ServiceName}PaginatorFactory.g.cs"), factoryInterfaceWriter.Write(cancellationToken));

            var factoryClassWriter = new PaginatorFactoryClassWriter(context, modelFileName);
            Emit(Path.Combine(model, $"{context.ServiceName}PaginatorFactory.g.cs"), factoryClassWriter.Write(cancellationToken));
        }

        var eventInterfaceWriter = new EventStreamEventInterfaceWriter(context, modelFileName);
        var publisherMarshallerWriter = new EventStreamPublisherMarshallerWriter(context, modelFileName);
        foreach (var eventStream in context.RequestEventStreams)
        {
            Emit(Path.Combine(model, $"{eventStream.InterfaceName}.g.cs"), eventInterfaceWriter.WriteInterface(eventStream, cancellationToken));
            foreach (var eventId in eventStream.Events)
            {
                Emit(Path.Combine(model, $"{context.ToDotNetName(eventId)}.{eventStream.InterfaceName}.g.cs"), eventInterfaceWriter.WriteEventImplementation(eventStream, eventId, cancellationToken));
            }
            Emit(Path.Combine(marshalling, $"{context.ToDotNetName(eventStream.Id)}PublisherMarshaller.g.cs"), publisherMarshallerWriter.Write(eventStream, cancellationToken));
        }

        var structureWriter = new StructureWriter(context, modelFileName);

        // A structure that doubles as an operation input/output normally gets only its
        // {Op}Request/{Op}Response wrappers. But when other generated code references the shape
        // through a member (directly, or as a list/map element — e.g. drs SourceServer via
        // SourceServersList, lambda FunctionConfiguration via FunctionList), those properties are
        // typed with the plain class name, so C2J also ships the standalone class and we must too.
        // Unreferenced ones stay wrapper-only, matching C2J (kinesis EnhancedMonitoringOutput has
        // no standalone class), which also avoids colliding with {Op}Request/{Op}Response file
        // names for shapes named like their wrapper.
        var memberReferencedOperationShapes = new HashSet<ShapeId>();
        var referenceSources = context.GeneratedOperations.SelectMany(o => new[] { o.Input, o.Output })
            .Concat(context.Structures.Values)
            .Concat(context.Errors.Values);
        foreach (var source in referenceSources)
        {
            foreach (var member in source.Members.Values)
            {
                var leaf = CollectionLeaf(member.Target);
                if (operationShapes.Contains(leaf))
                {
                    memberReferencedOperationShapes.Add(leaf);
                }
            }
        }

        foreach (var structure in context.Structures.Values)
        {
            if (operationShapes.Contains(structure.Id) && !memberReferencedOperationShapes.Contains(structure.Id))
            {
                continue;
            }

            // Already emitted: the {Op}Response wrapper is this shape's class.
            if (context.ResponseNamedOutputs.Contains(structure.Id))
            {
                continue;
            }

            // Emitted above as the EnumerableEventOutputStream subclass instead.
            if (context.ResponseEventStreams.Any(stream => stream.Id == structure.Id))
            {
                continue;
            }

            // A request event stream's union is the publisher/interface, not a plain model class.
            if (context.RequestEventStreams.Any(stream => stream.Id == structure.Id))
            {
                continue;
            }

            Emit(Path.Combine(model, $"{context.ToDotNetName(structure.Id)}.g.cs"), structureWriter.Write(structure, cancellationToken));
        }

        foreach (var errorShape in context.Errors.Values)
        {
            var exceptionName = ExceptionWriter.ToExceptionName(context.ToDotNetName(errorShape.Id));
            Emit(Path.Combine(model, $"{exceptionName}.g.cs"), exceptionWriter.WriteException(errorShape, cancellationToken));
        }

        // Last on purpose: the solution writer scans outputPath for the service csprojs to build
        // the /Services/ dependency folder, so it must run after every csproj has been emitted —
        // otherwise a clean first run produces a .slnx missing the service dependencies that a
        // re-run would then pick up. Test services get no per-service solution (C2J emits none;
        // they build through sdk/test consumers like AWSSDK.ProtocolTests).
        if (!context.IsTestService && standalone is null)
        {
            var serviceSpecificSolutionWriter = new ServiceSpecificSolutionFileWriter(context);
            Emit($"{context.ServiceName}.slnx", serviceSpecificSolutionWriter.Write(outputPath));
        }

        return written.Keys.ToList();
    }

    /// <summary>
    /// Builds the API reference samples, <c>{Service}/{Service}.GeneratedSamples.cs</c> and
    /// <c>{Service}.GeneratedSamples.extra.xml</c>, with paths relative to the shared
    /// <c>docgenerator/AWSSDKDocSamples</c> tree; none when the service has no examples.
    /// </summary>
    public IReadOnlyList<(string Path, string Contents)> BuildDocSamples()
    {
        var samples = DocSamplesWriter.Collect(context);
        if (samples.Count == 0)
        {
            return [];
        }

        return
        [
            (Path.Combine(context.ServiceName, $"{context.ServiceName}.GeneratedSamples.cs"), new DocSamplesWriter(context).Write(samples)),
            ($"{context.ServiceName}.GeneratedSamples.extra.xml", new DocSampleMetadataWriter(context).Write(samples)),
        ];
    }

    // Every structure transitively referenced from a request or response (directly or as a list/map
    // element) gets its own (un)marshaller. The parent itself is included when it is self-referencing.
    private IEnumerable<StructureShape> ReferencedStructures(StructureShape parent) =>
        ReferencedStructuresRecursive(parent, new HashSet<ShapeId>());

    private IEnumerable<StructureShape> ReferencedStructuresRecursive(StructureShape parent, HashSet<ShapeId> visited)
    {
        foreach (var member in parent.Members.Values)
        {
            // If the member is a (possibly nested) list/map, the structure is its leaf element/value;
            // otherwise the member targets the structure directly.
            var structureId = CollectionLeaf(member.Target);

            if (!visited.Add(structureId))
            {
                continue;
            }

            if (context.Resolve(structureId) is StructureShape structure)
            {
                if (structure.IsError() || context.Customizations.EmittedValueMember(structureId.Name) is not null)
                {
                    continue;
                }

                // A request event stream's @streaming union is not a wire structure: its events still need
                // their own marshallers, so recurse into them, but the union itself gets none. An excludeShapes
                // structure's (un)marshaller is hand-written, but the structures it holds may not be (S3's
                // NotificationConfiguration holds the generated TopicConfiguration).
                if (context.RequestEventStreams.Any(stream => stream.Id == structureId) || context.Customizations.IsExcludedShape(structureId.Name))
                {
                    foreach (var nested in ReferencedStructuresRecursive(structure, visited))
                    {
                        yield return nested;
                    }
                    continue;
                }

                yield return structure;
                foreach (var nested in ReferencedStructuresRecursive(structure, visited))
                {
                    yield return nested;
                }
            }
        }
    }

    // Descends to the leaf of an arbitrarily nested list/map so a structure buried under more than
    // one collection level (e.g. map<string, list<Struct>>) is still found. A one-level unwrap
    // would resolve to the inner collection shape, not the structure.
    private ShapeId CollectionLeaf(ShapeId id) => context.Resolve(id) switch
    {
        ListShape list => CollectionLeaf(list.Member.Target),
        MapShape map => CollectionLeaf(map.Value.Target),
        _ => id,
    };

    /// <summary>
    /// Writes <paramref name="contents"/> to <paramref name="fullPath"/> unless the file already holds it, running
    /// C# through the Roslyn formatter first. The formatter is most of a generator run, so it is skipped when
    /// the raw output already matches the file: that file came out of the formatter (it is idempotent), so
    /// formatting again would change nothing. An unchanged file is also left untouched on disk.
    /// </summary>
    internal static void WriteFile(string fullPath, string contents, bool format, CancellationToken cancellationToken = default)
    {
        // Line endings differ between a CRLF checkout and the LF the writers emit; git
        // normalizes them, so they are not a content difference.
        // TODO: remove once .gitattributes fixes the line ending of generated files.
        static bool SameContent(string a, string b) => a.Replace("\r\n", "\n") == b.Replace("\r\n", "\n");

        var existing = File.Exists(fullPath) ? File.ReadAllText(fullPath) : null;
        if (existing is not null && SameContent(existing, contents))
        {
            return;
        }

        if (format)
        {
            contents = CodeWriter.Format(contents, cancellationToken);
            if (existing is not null && SameContent(existing, contents))
            {
                return;
            }
        }

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? throw new GeneratorException($"'{fullPath}' has no parent directory."));
        File.WriteAllText(fullPath, contents);
    }
}

using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using SmithyDotNet.Generator.Generation.Customizations;
using SmithyDotNet.Generator.Generation.Manifests;
using SmithyDotNet.Generator.Generation.ProjectFiles;
using SmithyDotNet.Generator.Model;
using SmithyDotNet.Generator.Model.Converters;
using SmithyDotNet.Generator.Model.Shapes;
using SmithyDotNet.Generator.Model.Traits;
using SmithyDotNet.Generator.Writers.CodeAnalysis;
using SmithyDotNet.Generator.Writers.Core;
using SmithyDotNet.Generator.Writers.ProjectFiles;

namespace SmithyDotNet.Generator.Generation;

/// <summary>
/// The deserialized <c>_schema-serde-services.json</c> control file: the SDK service names (ServiceFolderName, e.g.
/// <c>JSONRPC10</c>) that are also generated with schema-based serde.
/// </summary>
public sealed record SchemaSerdeServicesFile
{
    [JsonPropertyName("services")]
    public IReadOnlyList<string> Services { get; init; } = [];
}

/// <summary>
/// Generates every service that has a Smithy model under <c>generator/ServiceModels</c> or
/// <c>generator/TestServiceModels</c> into the real SDK tree, then removes whatever else was left in each service's generated trees so
/// leftover C2J output (plain <c>.cs</c> names, <c>_bcl/</c>/<c>_netstandard/</c>) can't collide with
/// the <c>.g.cs</c> output as duplicate types. Services that no longer have a model lose their folders and
/// doc samples.
/// </summary>
public sealed class BatchGenerator(string repoRoot)
{
    private static readonly JsonSerializerOptions ModelOptions = new()
    {
        Converters = { new ShapeConverter() },
    };

    private readonly string _modelsRoot = SdkTreeLayout.ModelsRoot(repoRoot);
    private readonly string _testModelsRoot = SdkTreeLayout.TestModelsRoot(repoRoot);
    private readonly string _sdkRoot = SdkTreeLayout.SdkRoot(repoRoot);

    // Built from partitions.json, not S3's model, so it's written with Core's files and S3's own run must not delete it.
    private readonly string _s3EnumerationsPath = Path.Combine(SdkTreeLayout.ServiceSourceRoot(repoRoot, "S3"), "Generated", "S3Enumerations.cs");

    // A case-insensitive volume treats the old-cased entry of a renamed file as the written file; compare paths like it does.
    private readonly StringComparer _pathComparer = Directory.Exists(SdkTreeLayout.SdkRoot(repoRoot).ToUpperInvariant()) ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    /// <summary>
    /// Runs the batch generation: Core's and the extensions' files, every service with a Smithy model, then the
    /// solutions and legacy unit-test projects that span them. Returns the generated ServiceFolderNames (empty when
    /// no model directory has a Smithy model). Throws <see cref="GeneratorException"/> on configuration errors.
    /// </summary>
    public IReadOnlyList<string> Run(CancellationToken ct = default)
    {
        // Per-service lines below log repo-relative paths; the root is logged once here.
        Log.Info($"Generating under '{repoRoot}'.");
        var unitTestProject = UnitTestProjectManifest.Load(Path.Combine(_modelsRoot, "_manifest.json"));
        var versionManifest = SdkVersionManifest.Load(SdkTreeLayout.VersionManifestPath(repoRoot));
        var defaultConfigurationModes = DefaultConfigurationManifest.Load(Path.Combine(SdkTreeLayout.CoreRoot(repoRoot), "sdk-default-configuration.json"));
        TargetPlatforms.Initialize(_sdkRoot);
        GenerateCoreFiles(versionManifest, defaultConfigurationModes, ct);
        ExtensionVersionUpdater.Update(SdkTreeLayout.ExtensionsRoot(repoRoot), versionManifest);

        var discovered = DiscoverModels(ct);
        if (discovered.Count == 0)
        {
            Log.Info($"No Smithy models found under '{Relative(_modelsRoot)}'; no services to generate or remove.");
        }

        var schemaSerde = LoadSchemaSerdeServices(discovered);

        // Each service writes to its own roots (and its own files in the shared doc-samples tree) and
        // ServiceGenerator's trackers are concurrent, so no shared state needs guarding.
        var generated = new ConcurrentBag<string>();
        ForEachParallel(discovered.Values, ct, service =>
        {
            GenerateService(service, schemaSerde.Contains(service.Name), versionManifest, defaultConfigurationModes, unitTestProject, ct);
            generated.Add(service.Name);
        });

        RemoveOrphanedServices(discovered.Values);

        GenerateRepoFiles(unitTestProject, ct);
        return generated.ToList();
    }

    // Core's files come from partitions.json, _sdk-versions.json and sdk-default-configuration.json rather than a
    // service model, so they're written even when there is no service to generate. They're written unformatted, as C2J's
    // templates produced them.
    private void GenerateCoreFiles(SdkVersionManifest versionManifest, IReadOnlyList<ResolvedDefaultConfigurationMode> defaultConfigurationModes, CancellationToken ct)
    {
        var coreRoot = SdkTreeLayout.CoreRoot(repoRoot);
        var partitions = PartitionsManifest.Load(Path.Combine(coreRoot, "partitions.json"));
        var coreVersion = new CoreVersionWriter(versionManifest);
        (string Path, string Contents)[] files =
        [
            (Path.Combine("RegionEndpoint", "RegionEndpoint.generated.cs"), new RegionEndpointWriter(partitions).Write()),
            (Path.Combine("Amazon.Runtime", "Internal", "Endpoints", "StandardLibrary", "Partition.generated.cs"), new PartitionWriter(partitions).Write()),
            (Path.Combine("Amazon.Runtime", "DefaultConfigurationMode.generated.cs"), new DefaultConfigurationModeWriter(defaultConfigurationModes).Write()),
            (Path.Combine("Properties", "AssemblyInfo.cs"), coreVersion.WriteAssemblyInfo()),
            (Path.Combine("Amazon.Util", "Internal", "InternalSDKUtils.generated.cs"), coreVersion.WriteInternalSdkUtils()),
            ("AWSSDK.Core.nuspec", coreVersion.WriteNuspec()),
        ];
        foreach (var (path, contents) in files)
        {
            ServiceGenerator.WriteFile(Path.Combine(coreRoot, path), contents, format: false, ct);
        }
        ServiceGenerator.WriteFile(_s3EnumerationsPath, new S3RegionWriter(partitions).Write(), format: false, ct);
        Log.Info($"Generated Core's files under '{Relative(coreRoot)}'.");
    }

    // The solutions and the legacy unit-test projects span every service, so they're written after the services, and the
    // solutions last, as they list every project file.
    private void GenerateRepoFiles(UnitTestProjectManifest unitTestProject, CancellationToken ct)
    {
        ServiceProjectConfiguration[] configurations = [ServiceProjectConfigurations.NetFramework, ServiceProjectConfigurations.NetStandard];
        var legacyUnitTests = new LegacyUnitTestProjectFileWriter(unitTestProject);
        foreach (var configuration in configurations)
        {
            ServiceGenerator.WriteFile(Path.Combine(_sdkRoot, "test", "UnitTests", $"AWSSDK.UnitTests.{configuration.Variant}.csproj"), legacyUnitTests.Write(configuration), format: false, ct);
        }
        var solutions = new SdkSolutionFileWriter(_sdkRoot);
        foreach (var configuration in configurations)
        {
            ServiceGenerator.WriteFile(Path.Combine(_sdkRoot, SdkSolutionFileWriter.FileName(configuration.Variant)), solutions.Write(configuration.Variant), format: false, ct);
        }
        ServiceGenerator.WriteFile(Path.Combine(_sdkRoot, CodeAnalysisSolutionFileWriter.FileName), new CodeAnalysisSolutionFileWriter(_sdkRoot).Write(), format: false, ct);
        Log.Info($"Generated the SDK's solutions and legacy unit-test projects under '{Relative(_sdkRoot)}'.");
    }

    // The work is CPU-bound (mostly the Roslyn formatter), so one worker per core: at two per core the threads
    // mostly contended on Roslyn's trivia cache lock. Parallel.ForEach wraps worker exceptions; the first is
    // rethrown with its original stack trace so Program's catch filter reports a clean error instead of an
    // unhandled AggregateException.
    private static void ForEachParallel<T>(IEnumerable<T> items, CancellationToken ct, Action<T> body)
    {
        try
        {
            Parallel.ForEach(items, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount, CancellationToken = ct }, body);
        }
        catch (AggregateException ex)
        {
            ExceptionDispatchInfo.Throw(ex.InnerExceptions[0]);
        }
    }

    // A listed service this run doesn't generate is a typo, so it fails instead of silently getting no schemas.
    private HashSet<string> LoadSchemaSerdeServices(IReadOnlyDictionary<string, DiscoveredModel> discovered)
    {
        var path = Path.Combine(_modelsRoot, SdkTreeLayout.SchemaSerdeServicesFileName);
        if (!File.Exists(path))
        {
            return [];
        }

        using var stream = File.OpenRead(path);
        var listed = (JsonSerializer.Deserialize<SchemaSerdeServicesFile>(stream) ?? throw new GeneratorException($"'{path}' deserialized to null.")).Services;
        var unknown = listed.Where(name => !discovered.ContainsKey(name)).ToList();
        if (unknown.Count > 0)
        {
            throw new GeneratorException($"{SdkTreeLayout.SchemaSerdeServicesFileName} lists service(s) this run does not generate: {string.Join(", ", unknown)}.");
        }

        return new HashSet<string>(listed, StringComparer.OrdinalIgnoreCase);
    }

    private sealed record DiscoveredModel(string Name, string ModelPath, SmithyModel Model, ServiceMetadata Metadata)
    {
        /// <summary>Test services (metadata.json <c>test-service</c>) generate into sdk/test/Services/{Name} and skip the shipping artifacts.</summary>
        public bool IsTestService => Metadata.TestService;
    }

    // Scans generator/ServiceModels/*/ and generator/TestServiceModels/*/ for the single
    // all-inclusive Smithy model each service carries at a fixed name, smithy.json. Every model found
    // is generated, so one that fails to load fails the batch: skipping it would silently drop that
    // service from the SDK. A model has to be parsed to learn its name, and they're parsed in
    // parallel: sequentially they took ~4 s before the first service could start.
    private IReadOnlyDictionary<string, DiscoveredModel> DiscoverModels(CancellationToken ct)
    {
        if (!Directory.Exists(_modelsRoot))
        {
            throw new GeneratorException($"Service models directory not found: '{_modelsRoot}'.");
        }

        var modelDirectories = Directory.EnumerateDirectories(_modelsRoot);
        if (Directory.Exists(_testModelsRoot))
        {
            modelDirectories = modelDirectories.Concat(Directory.EnumerateDirectories(_testModelsRoot));
        }

        var discovered = new ConcurrentDictionary<string, DiscoveredModel>(StringComparer.OrdinalIgnoreCase);
        ForEachParallel(modelDirectories, ct, directory =>
        {
            var modelPath = Path.Combine(directory, SdkTreeLayout.SmithyModelFileName);
            if (!File.Exists(modelPath))
            {
                return;
            }

            SmithyModel model;
            try
            {
                model = LoadModel(modelPath);
            }
            catch (Exception ex) when (ex is JsonException or GeneratorException)
            {
                // Models load in parallel, so the message has to name the one that failed.
                throw new GeneratorException($"'{modelPath}' failed to load: {ex.Message}", ex);
            }

            // Validate guaranteed one service shape.
            var service = model.Shapes.Values.OfType<ServiceShape>().Single();
            var serviceTrait = service.GetAWSService() ?? throw new GeneratorException($"'{modelPath}': service shape is missing the aws.api#service trait.");

            // Every service in ServiceModels has a metadata.json; its base-name/namespace overrides feed
            // the service name below, so it loads at discovery rather than at generation.
            // TODO: a generic Smithy model won't carry one; relax the throw when that becomes real.
            var metadataPath = Path.Combine(directory, "metadata.json");
            if (!File.Exists(metadataPath))
            {
                throw new GeneratorException($"'{metadataPath}' not found.");
            }

            var metadata = ServiceMetadata.Load(metadataPath);
            var name = GenerationContext.ResolveServiceName(serviceTrait.SdkId, metadata);

            if (!discovered.TryAdd(name, new DiscoveredModel(name, modelPath, model, metadata)))
            {
                throw new GeneratorException($"Service '{name}' resolves from both '{discovered[name].ModelPath}' and '{modelPath}'.");
            }
        });

        return discovered;
    }

    internal static SmithyModel LoadModel(string modelPath)
    {
        using var stream = File.OpenRead(modelPath);
        var model = JsonSerializer.Deserialize<SmithyModel>(stream, ModelOptions) ?? throw new GeneratorException($"'{modelPath}' deserialized to null.");
        ModelValidator.Validate(model);

        return model;
    }

    private void GenerateService(DiscoveredModel service, bool usesSchemaSerde, SdkVersionManifest versionManifest, IReadOnlyList<ResolvedDefaultConfigurationMode> defaultConfigurationModes, UnitTestProjectManifest unitTestProject, CancellationToken ct)
    {
        var codeAnalysisRoot = SdkTreeLayout.ServiceCodeAnalysisRoot(repoRoot, service.Name);
        var testsRoot = SdkTreeLayout.ServiceTestsRoot(repoRoot, service.Name);
        var sourceRoot = service.IsTestService ? testsRoot : SdkTreeLayout.ServiceSourceRoot(repoRoot, service.Name);

        try
        {
            // Customizations merge into the model before the index is built.
            var modelDirectory = Path.GetDirectoryName(service.ModelPath) ?? throw new GeneratorException($"'{service.ModelPath}' has no parent directory.");
            var customizationFiles = Directory.EnumerateFiles(modelDirectory, "*.customizations*.json").OrderBy(file => file, StringComparer.Ordinal);
            var customizations = CustomizationsModel.Load(customizationFiles);
            CustomizationTransform.Apply(service.Model, customizations);
            CustomizationValidator.Validate(service.Model, customizations);

            var index = new ServiceIndex(service.Model);

            // Everything that can fail without writing a file happens before any file is touched.
            var context = new GenerationContext(index, versionManifest, service.Metadata, customizations) { UnitTestProject = unitTestProject, UsesSchemaSerde = usesSchemaSerde };
            UnsupportedTraitValidator.Validate(index, context.Protocol);

            var serviceFileVersion = versionManifest.GetServiceVersion(context.ServiceName);
            var generator = new ServiceGenerator(context, Path.GetFileName(service.ModelPath), serviceFileVersion, defaultConfigurationModes);

            // Built first so a bad example fails the service before anything is written, but written only once
            // the service's code has generated. Test services never ship samples.
            IReadOnlyList<(string Path, string Contents)> docSamples = service.IsTestService ? [] : generator.BuildDocSamples();

            var generatedTrees = GeneratedTrees(sourceRoot, codeAnalysisRoot, testsRoot, service.IsTestService);
            var stale = generatedTrees.Where(Directory.Exists).SelectMany(tree => Directory.EnumerateFiles(tree, "*", SearchOption.AllDirectories)).ToHashSet(_pathComparer);

            var written = generator.Generate(sourceRoot, codeAnalysisRoot, testsRoot, ct);
            Log.Info($"Generated {written.Count} files for {service.Name} under '{Relative(sourceRoot)}'.");

            var docSamplesRoot = SdkTreeLayout.DocSamplesRoot(repoRoot);
            foreach (var (path, contents) in docSamples)
            {
                // Never formatted: the samples .cs holds placeholders like <binary data> the formatter would mangle.
                ServiceGenerator.WriteFile(Path.Combine(docSamplesRoot, path), contents, format: false, ct);
            }

            if (docSamples.Count > 0)
            {
                Log.Info($"Generated {docSamples.Count} doc sample files for {service.Name} under '{Relative(docSamplesRoot)}'.");
            }

            stale.ExceptWith(generator.WrittenFiles);
            stale.Remove(_s3EnumerationsPath);
            RemoveStaleOutput(service.Name, sourceRoot, generatedTrees, stale);
        }
        catch (GeneratorException ex)
        {
            // Services generate in parallel, so the message has to name the one that failed.
            throw new GeneratorException($"[{service.Name}] {ex.Message}", ex);
        }
    }

    // The trees this generator owns outright: anything in them it didn't just generate is stale. Test services
    // have no code-analysis tree (and sourceRoot == testsRoot), so only the two under the test root.
    private static string[] GeneratedTrees(string sourceRoot, string codeAnalysisRoot, string testsRoot, bool isTestService) => isTestService
        ?
        [
            Path.Combine(testsRoot, "Generated"),
            Path.Combine(testsRoot, "UnitTests", "Generated"),
        ]
        :
        [
            Path.Combine(sourceRoot, "Generated"),
            Path.Combine(codeAnalysisRoot, "Generated"),
            Path.Combine(testsRoot, "UnitTests", "Generated"),
        ];

    // Deletion is the destructive step, so it runs only after the service generated, and what is removed is
    // logged. Only the generated trees and the superseded C2J solution file are touched — never Custom/ or
    // anything hand-written.
    private void RemoveStaleOutput(string serviceName, string sourceRoot, string[] generatedTrees, HashSet<string> stale)
    {
        foreach (var file in stale)
        {
            File.Delete(file);
        }

        if (stale.Count > 0)
        {
            Log.Info($"[{serviceName}] Deleted {stale.Count} stale generated file(s).");
        }

        foreach (var tree in generatedTrees.Where(Directory.Exists))
        {
            DeleteEmptyDirectories(tree);
        }

        // The solution writer emits {Name}.slnx, which never overwrites the differently-named C2J
        // {Name}.sln, so without this the folder keeps both files forever.
        var staleSolution = Path.Combine(sourceRoot, $"{serviceName}.sln");
        if (File.Exists(staleSolution))
        {
            File.Delete(staleSolution);
            Log.Info($"[{serviceName}] Deleted stale C2J solution '{Relative(staleSolution)}'.");
        }
    }

    // A service whose model was removed would otherwise keep its folders, and the solutions, which list the projects on
    // disk, would keep building it. Runs only once every service has generated, as a failure throws before it.
    private void RemoveOrphanedServices(IEnumerable<DiscoveredModel> services)
    {
        var allServices = services.Select(service => service.Name).ToHashSet(_pathComparer);
        var shippingServices = services.Where(service => !service.IsTestService).Select(service => service.Name).ToHashSet(_pathComparer);

        // No shipping model means a broken checkout, not every service removed; test models alone
        // would mark every shipping service's tests and samples as orphaned.
        if (shippingServices.Count == 0)
        {
            return;
        }

        (string Root, HashSet<string> Keep)[] roots =
        [
            (SdkTreeLayout.SrcServicesRoot(repoRoot), shippingServices),
            (SdkTreeLayout.ServiceAnalysisRoot(repoRoot), shippingServices),
            (SdkTreeLayout.TestServicesRoot(repoRoot), allServices),
        ];

        // Dot-folders are IDE state (.vs/, .idea/), not services.
        var orphaned = roots
            .Where(root => Directory.Exists(root.Root))
            .SelectMany(root => Directory.GetDirectories(root.Root)
                .Order(StringComparer.Ordinal)
                .Select(directory => (Path: directory, Name: Path.GetFileName(directory)))
                .Where(entry => !entry.Name.StartsWith('.') && !root.Keep.Contains(entry.Name)))
            .ToList();

        // Samples go first: once the service folders are gone, a rerun would no longer know the name.
        var docSamplesRoot = SdkTreeLayout.DocSamplesRoot(repoRoot);
        foreach (var name in orphaned.Select(entry => entry.Name).Distinct(_pathComparer))
        {
            DeleteOrphan(Path.Combine(docSamplesRoot, name), name);
            DeleteOrphan(Path.Combine(docSamplesRoot, $"{name}.GeneratedSamples.extra.xml"), name);
            DeleteOrphan(Path.Combine(docSamplesRoot, $"{name}.extra.xml"), name);
        }

        foreach (var (path, name) in orphaned)
        {
            DeleteOrphan(path, name);
        }
    }

    private void DeleteOrphan(string path, string serviceName)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
        else if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            return;
        }

        Log.Info($"Deleted '{Relative(path)}': no model generates '{serviceName}'.");
    }

    // Directories a stale C2J layout left behind (_bcl/, _netstandard/) empty out once their files go.
    private static void DeleteEmptyDirectories(string directory)
    {
        foreach (var child in Directory.EnumerateDirectories(directory))
        {
            DeleteEmptyDirectories(child);
        }

        if (!Directory.EnumerateFileSystemEntries(directory).Any())
        {
            Directory.Delete(directory);
        }
    }

    // Logged paths are repo-relative to keep the (possibly very verbose) root out of every line;
    // Run logs the root once up front.
    private string Relative(string path) => Path.GetRelativePath(repoRoot, path);
}

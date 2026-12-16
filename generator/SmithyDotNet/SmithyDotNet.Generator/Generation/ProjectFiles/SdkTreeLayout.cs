namespace SmithyDotNet.Generator.Generation.ProjectFiles;

/// <summary>
/// The SDK repository tree layout, defined once: the absolute per-service roots the batch driver
/// generates into, and the relative prefixes the project and solution writers embed in generated
/// files.
/// </summary>
public static class SdkTreeLayout
{
    /// <summary>generator/ServiceModels — model dirs and _sdk-versions.json.</summary>
    public static string ModelsRoot(string repoRoot) => Path.Combine(repoRoot, "generator", "ServiceModels");

    /// <summary>generator/TestServiceModels — model dirs for the test-only services (protocol test clients, benchmark data planes).</summary>
    public static string TestModelsRoot(string repoRoot) => Path.Combine(repoRoot, "generator", "TestServiceModels");

    /// <summary>The all-inclusive Smithy model each service directory under ModelsRoot carries at a fixed name.</summary>
    public const string SmithyModelFileName = "smithy.json";

    /// <summary>The control file under ModelsRoot listing the services generated with schema-based serde.</summary>
    public const string SchemaSerdeServicesFileName = "_schema-serde-services.json";

    /// <summary>generator/ServiceModels/_sdk-versions.json — also the marker file that identifies the repo root.</summary>
    public static string VersionManifestPath(string repoRoot) => Path.Combine(ModelsRoot(repoRoot), "_sdk-versions.json");

    public static string SdkRoot(string repoRoot) => Path.Combine(repoRoot, "sdk");

    /// <summary>sdk/src/Services — one source tree per service.</summary>
    public static string SrcServicesRoot(string repoRoot) => Path.Combine(SdkRoot(repoRoot), "src", "Services");

    /// <summary>sdk/code-analysis/ServiceAnalysis — one code-analysis project per service.</summary>
    public static string ServiceAnalysisRoot(string repoRoot) => Path.Combine(SdkRoot(repoRoot), "code-analysis", "ServiceAnalysis");

    /// <summary>sdk/test/Services — one test tree per service and per test service.</summary>
    public static string TestServicesRoot(string repoRoot) => Path.Combine(SdkRoot(repoRoot), "test", "Services");

    /// <summary>sdk/src/Services/{Name} — the service source tree; csprojs, nuspec, and slnx land at its root.</summary>
    public static string ServiceSourceRoot(string repoRoot, string serviceName) => Path.Combine(SrcServicesRoot(repoRoot), serviceName);

    /// <summary>sdk/code-analysis/ServiceAnalysis/{Name} — the service's code-analysis project.</summary>
    public static string ServiceCodeAnalysisRoot(string repoRoot, string serviceName) => Path.Combine(ServiceAnalysisRoot(repoRoot), serviceName);

    /// <summary>sdk/test/Services/{Name} — the service test tree; the unit-test csproj lands under UnitTests/. For a test service this is also its source root (there is no sdk/src tree).</summary>
    public static string ServiceTestsRoot(string repoRoot, string serviceName) => Path.Combine(TestServicesRoot(repoRoot), serviceName);

    /// <summary>Root of the doc-sample tree the API reference builds from (<c>docgenerator/AWSSDKDocSamples</c>).</summary>
    public static string DocSamplesRoot(string repoRoot) => Path.Combine(repoRoot, "docgenerator", "AWSSDKDocSamples");

    /// <summary>sdk/src/Core — the runtime, home of <c>partitions.json</c> and the files generated from it.</summary>
    public static string CoreRoot(string repoRoot) => Path.Combine(SdkRoot(repoRoot), "src", "Core");

    /// <summary>extensions/src — one folder per extension package.</summary>
    public static string ExtensionsRoot(string repoRoot) => Path.Combine(repoRoot, "extensions", "src");

    // Relative prefixes embedded in generated files. Forward-slash so the generated references are
    // byte-identical whether the generator runs on Windows or Linux.

    /// <summary>From sdk/src/Services/{Name}/ up to sdk/.</summary>
    public const string SdkRootFromServiceSource = "../../..";

    /// <summary>From sdk/src/Services/{Name}/ up to sdk/src/.</summary>
    public const string SrcRootFromServiceSource = "../..";

    /// <summary>From sdk/test/Services/{Name}/ up to sdk/src/ — a test service's Core reference crosses into the src tree.</summary>
    public const string SrcRootFromServiceTests = "../../../src";

    /// <summary>From sdk/src/Services/{Name}/ (same depth from sdk/test/Services/{Name}/) to extensions/src/.</summary>
    public const string ExtensionsRootFromServiceSource = "../../../../extensions/src";

    /// <summary>From sdk/test/Services/{Name}/UnitTests/ up to sdk/.</summary>
    public const string SdkRootFromUnitTests = "../../../..";

    /// <summary>From sdk/test/Services/{Name}/UnitTests/ up to sdk/test/.</summary>
    public const string TestRootFromUnitTests = "../../..";

    /// <summary>From sdk/code-analysis/ServiceAnalysis/{Name}/ up to sdk/code-analysis/.</summary>
    public const string CodeAnalysisRootFromServiceAnalysis = "../..";
}

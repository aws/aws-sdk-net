using System.Text.Json;
using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.ProjectFiles;
using Xunit;

namespace SmithyDotNet.Generator.Tests.Generation;

public class BatchGeneratorTests : IDisposable
{
    private readonly string _repoRoot;

    public BatchGeneratorTests()
    {
        _repoRoot = Path.Combine(Path.GetTempPath(), $"smithy-batch-test-{Guid.NewGuid():N}");
        SeedRepoSkeleton();
    }

    public void Dispose()
    {
        if (Directory.Exists(_repoRoot))
        {
            Directory.Delete(_repoRoot, recursive: true);
        }
    }

    // With no Smithy model to generate, Core's files and the solutions are written regardless.
    [Fact]
    public void NoModelsWritesOnlyRepoLevelFiles()
    {
        RemoveSeededModel();

        var generated = new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);
        Assert.Empty(generated);
        Assert.False(Directory.Exists(Path.Combine(_repoRoot, "sdk", "src", "Services", "CloudTrailData", "Generated")));
        var coreDir = SdkTreeLayout.CoreRoot(_repoRoot);
        Assert.Contains("public static readonly RegionEndpoint USEast1 =", File.ReadAllText(Path.Combine(coreDir, "RegionEndpoint", "RegionEndpoint.generated.cs")));
        Assert.Contains("_defaultPartition = aws;", File.ReadAllText(Path.Combine(coreDir, "Amazon.Runtime", "Internal", "Endpoints", "StandardLibrary", "Partition.generated.cs")));
        Assert.Contains("""CoreVersionNumber = "4.0.100.3";""", File.ReadAllText(Path.Combine(coreDir, "Amazon.Util", "Internal", "InternalSDKUtils.generated.cs")));
        Assert.Contains("public static readonly S3Region USEast1 =", File.ReadAllText(Path.Combine(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "S3"), "Generated", "S3Enumerations.cs")));
        Assert.True(File.Exists(Path.Combine(SdkTreeLayout.SdkRoot(_repoRoot), "AWSSDK.NetStandard.sln")));
    }

    [Fact]
    public void GeneratesServiceIntoRealSdkPaths()
    {
        var generated = new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);
        Assert.Equal(["CloudTrailData"], generated);
        Assert.True(File.Exists(Path.Combine(_repoRoot, "sdk", "src", "Services", "CloudTrailData", "Generated", "IAmazonCloudTrailData.g.cs")));
        Assert.True(File.Exists(Path.Combine(_repoRoot, "sdk", "code-analysis", "ServiceAnalysis", "CloudTrailData", "AWSSDK.CloudTrailData.CodeAnalysis.csproj")));
        Assert.True(File.Exists(Path.Combine(_repoRoot, "sdk", "test", "Services", "CloudTrailData", "UnitTests", "Generated", "Endpoints", "CloudTrailDataEndpointProviderTests.g.cs")));
    }

    // Paths are spelled out rather than taken from SdkTreeLayout: they are where the docgenerator looks.
    [Fact]
    public void WritesDocSamplesIntoTheDocgeneratorTree()
    {
        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        var samplesRoot = Path.Combine(_repoRoot, "docgenerator", "AWSSDKDocSamples");
        Assert.Contains("#region PutAuditEvents-1", File.ReadAllText(Path.Combine(samplesRoot, "CloudTrailData", "CloudTrailData.GeneratedSamples.cs")), StringComparison.Ordinal);
        Assert.Contains("""region="PutAuditEvents-1" />""", File.ReadAllText(Path.Combine(samplesRoot, "CloudTrailData.GeneratedSamples.extra.xml")), StringComparison.Ordinal);
    }

    // Samples are built before the wipe, so an example without its required title fails the service with its
    // generated trees intact and nothing written.
    [Fact]
    public void InvalidExampleFailsBeforeTheWipe()
    {
        RemoveSeededModel();
        var modelDir = Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "invalid-examples");
        Directory.CreateDirectory(modelDir);
        File.Copy("TestData/Codegen/invalid-examples-model.json", Path.Combine(modelDir, SdkTreeLayout.SmithyModelFileName));
        File.Copy("TestData/metadata.json", Path.Combine(modelDir, "metadata.json"));
        SeedFile(SdkTreeLayout.VersionManifestPath(_repoRoot), JsonSerializer.Serialize(TestManifests.Example()));
        var stale = Path.Combine(_repoRoot, "sdk", "src", "Services", "Example", "Generated", "Stale.cs");
        SeedFile(stale, "// stale");

        var ex = Assert.Throws<GeneratorException>(() => new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken));

        Assert.Contains("[Example] 'com.example#DoThing' has an invalid smithy.api#examples trait", ex.Message, StringComparison.Ordinal);
        Assert.True(File.Exists(stale));
        Assert.False(Directory.Exists(Path.Combine(_repoRoot, "docgenerator")));
    }

    [Fact]
    public void TestServiceWritesNoDocSamples()
    {
        ConvertModelToTestService();
        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        Assert.False(Directory.Exists(Path.Combine(_repoRoot, "docgenerator")));
    }

    [Fact]
    public void WipesStaleGeneratedTreesButKeepsCustom()
    {
        var sourceRoot = Path.Combine(_repoRoot, "sdk", "src", "Services", "CloudTrailData");
        var codeAnalysisRoot = Path.Combine(_repoRoot, "sdk", "code-analysis", "ServiceAnalysis", "CloudTrailData");
        var testsRoot = Path.Combine(_repoRoot, "sdk", "test", "Services", "CloudTrailData");

        // Stale C2J output in all three trees, the superseded C2J solution, and a hand-written file.
        SeedFile(Path.Combine(sourceRoot, "Generated", "_bcl", "Stale.cs"), "// stale");
        SeedFile(Path.Combine(codeAnalysisRoot, "Generated", "Stale.cs"), "// stale");
        SeedFile(Path.Combine(testsRoot, "UnitTests", "Generated", "Stale.cs"), "// stale");
        SeedFile(Path.Combine(sourceRoot, "CloudTrailData.sln"), "stale c2j solution");
        SeedFile(Path.Combine(sourceRoot, "Custom", "HandWritten.cs"), "// keep me");

        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        Assert.False(File.Exists(Path.Combine(sourceRoot, "Generated", "_bcl", "Stale.cs")));
        Assert.False(File.Exists(Path.Combine(codeAnalysisRoot, "Generated", "Stale.cs")));
        Assert.False(File.Exists(Path.Combine(testsRoot, "UnitTests", "Generated", "Stale.cs")));
        Assert.False(File.Exists(Path.Combine(sourceRoot, "CloudTrailData.sln")));
        Assert.True(File.Exists(Path.Combine(sourceRoot, "CloudTrailData.slnx")));
        Assert.True(File.Exists(Path.Combine(sourceRoot, "Custom", "HandWritten.cs")));
    }

    [Fact]
    public void RemovesServicesWithNoModel()
    {
        var docSamplesRoot = SdkTreeLayout.DocSamplesRoot(_repoRoot);
        string[] orphanedFolders =
        [
            SdkTreeLayout.ServiceSourceRoot(_repoRoot, "Removed"),
            SdkTreeLayout.ServiceCodeAnalysisRoot(_repoRoot, "Removed"),
            SdkTreeLayout.ServiceTestsRoot(_repoRoot, "Removed"),
            Path.Combine(docSamplesRoot, "Removed"),
        ];
        string[] orphanedFiles =
        [
            Path.Combine(docSamplesRoot, "Removed.GeneratedSamples.extra.xml"),
            Path.Combine(docSamplesRoot, "Removed.extra.xml"),
        ];
        string[] kept =
        [
            Path.Combine(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "CloudTrailData"), "Custom", "HandWritten.cs"),
            Path.Combine(SdkTreeLayout.TestServicesRoot(_repoRoot), "ProtocolTestServices.NetStandard.sln"),
            Path.Combine(SdkTreeLayout.TestServicesRoot(_repoRoot), ".vs", "state"),
            Path.Combine(docSamplesRoot, ".vs", "state"),
            Path.Combine(docSamplesRoot, "Util", "HandWritten.cs"),
            Path.Combine(docSamplesRoot, "AWSSDK.extra.xml"),
        ];
        SeedFile(Path.Combine(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "Removed"), "AWSSDK.Removed.NetStandard.csproj"), "seeded");
        foreach (var file in orphanedFolders.Select(folder => Path.Combine(folder, "Seeded.cs")).Concat(orphanedFiles).Concat(kept))
        {
            SeedFile(file, "seeded");
        }

        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        Assert.All(orphanedFolders, folder => Assert.False(Directory.Exists(folder), folder));
        Assert.All(orphanedFiles, file => Assert.False(File.Exists(file), file));
        Assert.All(kept, file => Assert.True(File.Exists(file), file));
        Assert.DoesNotContain("AWSSDK.Removed", File.ReadAllText(Path.Combine(SdkTreeLayout.SdkRoot(_repoRoot), "AWSSDK.NetStandard.sln")), StringComparison.Ordinal);
    }

    // A test service generates only into sdk/test/Services, so a folder of its name in the shipping trees is left over.
    [Fact]
    public void TestServiceKeepsOnlyItsTestTree()
    {
        var modelDir = Path.Combine(SdkTreeLayout.TestModelsRoot(_repoRoot), "echo");
        Directory.CreateDirectory(modelDir);
        File.Copy("TestData/cloudtrail-data-model.json", Path.Combine(modelDir, SdkTreeLayout.SmithyModelFileName));
        File.WriteAllText(Path.Combine(modelDir, "metadata.json"), """{ "test-service": true, "namespace": "Amazon.Echo" }""");
        SeedFile(Path.Combine(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "Echo"), "Custom", "HandWritten.cs"), "seeded");

        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        Assert.False(Directory.Exists(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "Echo")));
        Assert.True(File.Exists(Path.Combine(SdkTreeLayout.ServiceTestsRoot(_repoRoot, "Echo"), "Generated", "IAmazonCloudTrailData.g.cs")));
    }

    // With only test models found, ServiceModels is broken rather than every service removed.
    [Fact]
    public void OnlyTestModelsLeaveTheShippingTreesAlone()
    {
        ConvertModelToTestService();
        var docSamplesRoot = SdkTreeLayout.DocSamplesRoot(_repoRoot);
        string[] kept =
        [
            Path.Combine(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "Removed"), "Custom", "HandWritten.cs"),
            Path.Combine(SdkTreeLayout.ServiceTestsRoot(_repoRoot, "Removed"), "UnitTests", "Custom", "HandWritten.cs"),
            Path.Combine(docSamplesRoot, "Removed", "Removed.GeneratedSamples.cs"),
            Path.Combine(docSamplesRoot, "Removed.extra.xml"),
        ];
        foreach (var path in kept)
        {
            SeedFile(path, "seeded");
        }

        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        Assert.All(kept, path => Assert.True(File.Exists(path), path));
    }

    // On a case-insensitive volume the service generates into the differently-cased folder, so it must not be deleted.
    [Fact]
    public void ServiceFolderNamesCompareLikeTheVolume()
    {
        var handWritten = Path.Combine(SdkTreeLayout.SrcServicesRoot(_repoRoot), "cloudtraildata", "Custom", "HandWritten.cs");
        SeedFile(handWritten, "seeded");
        var caseInsensitive = Directory.Exists(_repoRoot.ToUpperInvariant());

        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        Assert.Equal(caseInsensitive, File.Exists(handWritten));
    }

    // S3Enumerations.cs comes from partitions.json, not S3's model, so S3's own run mustn't delete it as stale.
    [Fact]
    public void S3RunKeepsS3Enumerations()
    {
        File.WriteAllText(Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "cloudtrail-data", "metadata.json"), """{ "namespace": "Amazon.S3" }""");
        SeedFile(SdkTreeLayout.VersionManifestPath(_repoRoot), JsonSerializer.Serialize(TestManifests.CloudTrailData("S3")));
        var generated = new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);

        Assert.Equal(["S3"], generated);
        Assert.True(File.Exists(Path.Combine(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "S3"), "Generated", "S3Enumerations.cs")));
    }

    [Fact]
    public void GeneratesTestServiceIntoTestTree()
    {
        ConvertModelToTestService();
        var generated = new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);
        Assert.Equal(["CloudTrailData"], generated);

        var testsRoot = Path.Combine(_repoRoot, "sdk", "test", "Services", "CloudTrailData");
        Assert.True(File.Exists(Path.Combine(testsRoot, "Generated", "IAmazonCloudTrailData.g.cs")));
        Assert.True(File.Exists(Path.Combine(testsRoot, "AWSSDK.CloudTrailData.NetFramework.csproj")));

        // No shipping artifacts: no src tree, no code-analysis project, no nuspec, no solution.
        Assert.False(Directory.Exists(Path.Combine(_repoRoot, "sdk", "src", "Services", "CloudTrailData")));
        Assert.False(Directory.Exists(Path.Combine(_repoRoot, "sdk", "code-analysis", "ServiceAnalysis", "CloudTrailData")));
        Assert.False(File.Exists(Path.Combine(testsRoot, "AWSSDK.CloudTrailData.nuspec")));
        Assert.False(File.Exists(Path.Combine(testsRoot, "CloudTrailData.slnx")));
    }

    [Fact]
    public void TestServiceWipesOnlyItsGeneratedTrees()
    {
        ConvertModelToTestService();
        var testsRoot = Path.Combine(_repoRoot, "sdk", "test", "Services", "CloudTrailData");
        SeedFile(Path.Combine(testsRoot, "Generated", "Stale.cs"), "// stale");
        SeedFile(Path.Combine(testsRoot, "UnitTests", "Generated", "Stale.cs"), "// stale");
        SeedFile(Path.Combine(testsRoot, "UnitTests", "Custom", "HandWritten.cs"), "// keep me");

        new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);
        Assert.False(File.Exists(Path.Combine(testsRoot, "Generated", "Stale.cs")));
        Assert.False(File.Exists(Path.Combine(testsRoot, "UnitTests", "Generated", "Stale.cs")));
        Assert.True(File.Exists(Path.Combine(testsRoot, "UnitTests", "Custom", "HandWritten.cs")));
    }

    [Fact]
    public void SchemaSerdeServiceThatIsNotGeneratedFails()
    {
        WriteSchemaSerdeFile("cloudtraildata", "NotGenerated");

        var ex = Assert.Throws<GeneratorException>(() => new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken));
        Assert.Equal($"{SdkTreeLayout.SchemaSerdeServicesFileName} lists service(s) this run does not generate: NotGenerated.", ex.Message);
    }

    [Fact]
    public void SchemaSerdeServiceGenerates()
    {
        WriteSchemaSerdeFile("CloudTrailData");

        var generated = new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken);
        Assert.Equal(["CloudTrailData"], generated);
    }

    [Fact]
    public void BadCustomizationsFileFailsTheBatch()
    {
        SeedFile(Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "cloudtrail-data", "cloudtrail-data.customizations.json"), """{ "unsupportedHook": {} }""");
        var orphaned = Path.Combine(SdkTreeLayout.ServiceSourceRoot(_repoRoot, "Removed"), "Custom", "HandWritten.cs");
        SeedFile(orphaned, "seeded");

        var ex = Assert.Throws<GeneratorException>(() => new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken));
        Assert.Contains("[CloudTrailData]", ex.Message);
        Assert.True(File.Exists(orphaned));
    }

    [Fact]
    public void MalformedMetadataFailsTheBatch()
    {
        SeedFile(Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "cloudtrail-data", "metadata.json"), "{ not json");

        var ex = Assert.Throws<GeneratorException>(() => new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken));
        Assert.Contains("metadata.json", ex.Message);
    }

    [Fact]
    public void MissingMetadataFailsTheBatch()
    {
        File.Delete(Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "cloudtrail-data", "metadata.json"));

        var ex = Assert.Throws<GeneratorException>(() => new BatchGenerator(_repoRoot).Run(TestContext.Current.CancellationToken));
        Assert.Contains("metadata.json", ex.Message);
    }

    // Builds the minimal repo layout BatchGenerator expects, reusing the TestData fixtures: the
    // CloudTrailData Smithy model + metadata sidecar in its C2J-style model dir, the version
    // manifest, the default-configuration and partitions files, and the TFM props.
    private void SeedRepoSkeleton()
    {
        var modelDir = Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "cloudtrail-data");
        Directory.CreateDirectory(modelDir);
        File.Copy("TestData/cloudtrail-data-model.json", Path.Combine(modelDir, SdkTreeLayout.SmithyModelFileName));
        File.Copy("TestData/metadata.json", Path.Combine(modelDir, "metadata.json"));

        SeedFile(SdkTreeLayout.VersionManifestPath(_repoRoot), JsonSerializer.Serialize(TestManifests.CloudTrailData()));

        var coreDir = SdkTreeLayout.CoreRoot(_repoRoot);
        Directory.CreateDirectory(coreDir);
        File.Copy("TestData/sdk-default-configuration.json", Path.Combine(coreDir, "sdk-default-configuration.json"));
        File.Copy("TestData/partitions.json", Path.Combine(coreDir, "partitions.json"));
        File.Copy("TestData/Directory.Build.props", Path.Combine(SdkTreeLayout.SdkRoot(_repoRoot), "Directory.Build.props"));
        Directory.CreateDirectory(SdkTreeLayout.ExtensionsRoot(_repoRoot));
        File.Copy("TestData/_manifest.json", Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "_manifest.json"));
        foreach (var directory in new[] { Path.Combine("src", "Services"), Path.Combine("test", "Services"), "code-analysis" })
        {
            Directory.CreateDirectory(Path.Combine(SdkTreeLayout.SdkRoot(_repoRoot), directory));
        }
    }

    // Relocates the seeded CloudTrailData model into TestServiceModels and marks it test-service.
    private void ConvertModelToTestService()
    {
        var testModelsRoot = SdkTreeLayout.TestModelsRoot(_repoRoot);
        Directory.CreateDirectory(testModelsRoot);
        var modelDir = Path.Combine(testModelsRoot, "cloudtrail-data");
        Directory.Move(Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "cloudtrail-data"), modelDir);
        File.WriteAllText(Path.Combine(modelDir, "metadata.json"), """{ "test-service": true }""");
    }

    private void RemoveSeededModel() => Directory.Delete(Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), "cloudtrail-data"), recursive: true);

    private void WriteSchemaSerdeFile(params string[] services)
    {
        var json = JsonSerializer.Serialize(new SchemaSerdeServicesFile { Services = services });
        SeedFile(Path.Combine(SdkTreeLayout.ModelsRoot(_repoRoot), SdkTreeLayout.SchemaSerdeServicesFileName), json);
    }

    private static void SeedFile(string path, string contents)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
        File.WriteAllText(path, contents);
    }
}

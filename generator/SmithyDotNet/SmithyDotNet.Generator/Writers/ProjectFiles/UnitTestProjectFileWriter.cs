using SmithyDotNet.Generator.Generation;
using SmithyDotNet.Generator.Generation.Manifests;
using SmithyDotNet.Generator.Generation.ProjectFiles;
using static SmithyDotNet.Generator.Writers.ProjectFiles.ProjectFileSections;

namespace SmithyDotNet.Generator.Writers.ProjectFiles;

/// <summary>
/// Emits the service's unit-test project file (<c>AWSSDK.UnitTests.{Service}.csproj</c>): a single
/// csproj that multi-targets every shipped TFM and compiles everything under
/// <c>sdk/test/Services/{Service}/UnitTests/</c> — the generated endpoint provider tests today,
/// hand-written tests as they are added. References Core, CrtIntegration, and the service's runtime
/// project per target framework family, plus the shared CommonTest and UnitTestUtilities projects.
/// Ported from the legacy generator's <c>UnitTestProjectFileCreator</c>; package versions and NoWarn
/// come from <c>_manifest.json</c>'s <c>unittestprojects</c> entry.
/// </summary>
public sealed class UnitTestProjectFileWriter(GenerationContext context)
{
    private const string TestRoot = SdkTreeLayout.TestRootFromUnitTests;
    private const string SdkRoot = SdkTreeLayout.SdkRootFromUnitTests;

    private UnitTestProjectManifest Settings => context.UnitTestProject ?? throw new GeneratorException("Writing a unit-test project needs the _manifest.json unit-test settings.");

    /// <summary>
    /// Writes <c>AWSSDK.UnitTests.{Service}.csproj</c>. <paramref name="embedsResources"/> embeds the hand-written
    /// tests' <c>Custom/EmbeddedResource</c> files (S3's <c>mapping.json</c>), as C2J does when that folder exists.
    /// </summary>
    public string Write(bool embedsResources = false)
    {
        var netStandardSupport = context.Metadata?.NetStandardSupport ?? true;
        var sections = new List<Action<CodeWriter>>
        {
            w => WriteMainPropertyGroup(w, netStandardSupport),
            w => WriteSigningChoose(w, $"{SdkRoot}/awssdk.dll.snk"),
            WriteCompileExcludes,
            w => WritePlatformFolderExcludes(w, netStandardSupport),
            WriteSharedTestProjectReferences,
            w => WriteRuntimeProjectReferences(w, netStandardSupport),
            WritePackageReferences,
            w => WriteSystemConfigurationReference(w, netStandardSupport)
        };
        if (embedsResources)
        {
            sections.Add(w => w.OpenXmlBlock("ItemGroup", () => w.WriteLine("""<EmbeddedResource Include="Custom/EmbeddedResource/*"/>""")));
        }

        var writer = new CodeWriter();
        WriteProjectElement(writer, sections);
        return writer.ToRawString();
    }

    private void WriteMainPropertyGroup(CodeWriter writer, bool netStandardSupport)
    {
        // Reference the centralized MSBuild target-framework properties from sdk/Directory.Build.props
        // rather than restating TFMs. The MSTest test targets exclude netstandard2.0 (a test project is
        // an executable and can't run on it), so a netstandard-supporting service uses
        // SdkMSTestAllTestTargets; a net-framework-only service uses SdkNetFrameworkTargets.
        var targetFrameworksProperty = netStandardSupport ? "$(SdkMSTestAllTestTargets)" : "$(SdkNetFrameworkTargets)";

        writer.OpenXmlBlock("PropertyGroup", () =>
        {
            writer.WriteLine("""<RunAnalyzersDuringBuild Condition="'$(RunAnalyzersDuringBuild)'==''">true</RunAnalyzersDuringBuild>""");
            writer.WriteLine($"<TargetFrameworks>{targetFrameworksProperty}</TargetFrameworks>");
            if (netStandardSupport)
            {
                WriteAsyncEnumerablesDefine(writer);
            }
            WriteTestProjectProperties(writer, $"AWSSDK.UnitTests.{context.ServiceName}", Settings.NoWarn);
        });
    }

    // Hand-written tests use the _bcl/_netstandard platform-folder convention of the existing
    // sdk/test/Services/*/UnitTests projects, so the per-family excludes stay (generated test
    // source is single-file and doesn't need them).
    private static void WritePlatformFolderExcludes(CodeWriter writer, bool netStandardSupport)
    {
        WriteFrameworkSplitItemGroups(writer, netStandardSupport,
            w => WritePlatformFolderExclude(w, ServiceProjectConfigurations.NetFramework),
            w => WritePlatformFolderExclude(w, ServiceProjectConfigurations.NetStandard));
    }

    private static void WritePlatformFolderExclude(CodeWriter writer, ServiceProjectConfiguration configuration)
    {
        writer.WriteLine($"""<Compile Remove="**/{configuration.OtherVariantFolder}/**"/>""");
    }

    private static void WriteSharedTestProjectReferences(CodeWriter writer)
    {
        writer.OpenXmlBlock("ItemGroup", () =>
        {
            writer.WriteLine($"""<ProjectReference Include="{TestRoot}/Common/{ProjectFileNames.CommonTest}"/>""");
            writer.WriteLine($"""<ProjectReference Include="{TestRoot}/UnitTests/Custom/{ProjectFileNames.UnitTestUtility}"/>""");
        });
    }

    private void WriteRuntimeProjectReferences(CodeWriter writer, bool netStandardSupport)
    {
        WriteFrameworkSplitItemGroups(writer, netStandardSupport,
            w => WriteRuntimeReferences(w, ServiceProjectConfigurations.NetFramework.Variant),
            w => WriteRuntimeReferences(w, ServiceProjectConfigurations.NetStandard.Variant));
    }

    private void WriteRuntimeReferences(CodeWriter writer, string variant)
    {
        writer.WriteLine($"""<ProjectReference Include="{SdkRoot}/src/Core/AWSSDK.Core.{variant}.csproj"/>""");
        writer.WriteLine($"""<ProjectReference Include="{SdkRoot}/../extensions/src/AWSSDK.Extensions.CrtIntegration/AWSSDK.Extensions.CrtIntegration.{variant}.csproj"/>""");

        // A test service's client project is the parent directory, not the sdk/src tree.
        var serviceProject = context.IsTestService
            ? $"../{context.AssemblyName}.{variant}.csproj"
            : $"{SdkRoot}/src/Services/{context.ServiceName}/{context.AssemblyName}.{variant}.csproj";
        writer.WriteLine($"""<ProjectReference Include="{serviceProject}"/>""");
    }

    private void WritePackageReferences(CodeWriter writer)
    {
        writer.OpenXmlBlock("ItemGroup", () =>
        {
            foreach (var package in Settings.PackageReferences)
            {
                writer.WriteLine($"""<PackageReference Include="{package.Id}" Version="{package.Version}"/>""");
            }
        });
    }

    // Hand-written net472 tests read app configuration through System.Configuration.
    private static void WriteSystemConfigurationReference(CodeWriter writer, bool netStandardSupport)
    {
        WriteFrameworkSplitItemGroups(writer, netStandardSupport,
            w => w.WriteLine("""<Reference Include="System.Configuration"/>"""));
    }

    // Emits the .NETFramework item group (unconditional when net472 is the only target) and, when
    // NetStandard targets are present, the conditioned non-Framework group.
    private static void WriteFrameworkSplitItemGroups(CodeWriter writer, bool netStandardSupport, Action<CodeWriter> netFramework, Action<CodeWriter>? notNetFramework = null)
    {
        if (!netStandardSupport)
        {
            writer.OpenXmlBlock("ItemGroup", () => netFramework(writer));
            return;
        }

        writer.WriteXmlBlock($"""<ItemGroup Condition="{IsNetFramework}">""", "ItemGroup", () => netFramework(writer));
        if (notNetFramework is not null)
        {
            writer.WriteXmlBlock($"""<ItemGroup Condition="{IsNotNetFramework}">""", "ItemGroup", () => notNetFramework(writer));
        }
    }
}

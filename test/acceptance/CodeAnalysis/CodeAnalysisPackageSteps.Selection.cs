using System.Text.Json.Nodes;
using System.Threading.Tasks;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.CodeAnalysis;

public sealed partial class CodeAnalysisPackageSteps
{
    [Given("a consumer with the analysis package installed")]
    public async Task GivenAConsumerWithTheAnalysisPackage() => await InstallForSelection(string.Empty);

    [Given("a consumer test project with the analysis package installed")]
    public async Task GivenAConsumerTestProjectWithTheAnalysisPackage() =>
        await InstallForSelection("<IsTestProject>true</IsTestProject>");

    [Given("a manifest that holds no analysis section")]
    public async Task GivenAManifestWithNoAnalysisSection() =>
        await ChangeManifest(static manifest => manifest.AsObject().Remove("codeAnalysis").Should().BeTrue());

    [Given("^a manifest whose analysis section is (valid|empty|invalid)$")]
    public async Task GivenAManifestWhoseAnalysisSectionIs(string section) => await ChangeManifest(manifest =>
    {
        if (section == "empty")
        {
            manifest["codeAnalysis"] = new JsonObject();
        }
        else if (section == "invalid")
        {
            manifest["codeAnalysis"]!["projects"]![0]!["targetFrameworks"] = new JsonArray();
        }
    });

    [Given("no manifest above the consumer's project")]
    public void GivenNoManifestAboveTheProject() => File.Delete(Path.Combine(_consumer!, ".specht", "manifest.json"));

    [Given("a malformed binding in the consumer's project")]
    public async Task GivenAMalformedBinding()
    {
        Directory.CreateDirectory(Path.Combine(_consumer!, "src"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, MalformedBinding), """
            namespace Consumer;

            /// <summary>A widget.</summary>
            public sealed class Widget
            {
                /// <implements claim="B-001" />
                public void Run() { }
            }
            """);
    }

    [When("the consumer's project is compiled")]
    public async Task WhenTheConsumerProjectIsCompiled()
    {
        var project = Path.Combine(_consumer!, "Consumer.csproj");
        var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("restore", project, "--source", Path.GetDirectoryName(_analysisPackage)!,
            "--source", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages"),
            "--packages", Path.Combine(_consumer!, "packages"));
        ExitCode.Should().Be(0, Stdout + Stderr);
        (_analysis, _exitCode) = await Build();
    }

    [Then("the consumer is told once, at the manifest, that analysis is not configured")]
    public async Task ThenToldOnceAtTheManifest()
    {
        var notice = (await Results("SPCT0014")).Should().ContainSingle(_analysis).Subject;
        notice["locations"]![0]!["physicalLocation"]!["artifactLocation"]!["uri"]!.GetValue<string>()
            .Should().EndWith("/.specht/manifest.json");
    }

    [Then("that finding's default severity is information")]
    public async Task ThenTheFindingIsInformation() =>
        (await Results("SPCT0014")).Should().ContainSingle(_analysis).Which["level"]!.GetValue<string>().Should().Be("note");

    [Then("the consumer is not told that analysis is not configured")]
    public async Task ThenNotToldThatAnalysisIsNotConfigured()
    {
        (await Results("SPCT0014")).Should().BeEmpty(_analysis);
        _analysis.Should().NotContain("SPCT0014");
    }

    [Then("the build warns that no manifest was found")]
    public void ThenTheBuildWarnsThatNoManifestWasFound() =>
        _analysis.Should().MatchRegex(@"warning[^\r\n]*Specht\.CodeAnalysis could not find \.specht/manifest\.json above");

    [Then("no finding is reported for that binding")]
    public async Task ThenNoFindingForThatBinding()
    {
        if (_undeclared is null)
        {
            await NoFindingWithoutAnAnalysisSelection();
        }
        else
        {
            NoFindingInTheUnselectedCompilation();
        }
    }

    [Then("no test evidence is exported for that project")]
    public async Task ThenNoTestEvidenceIsExported()
    {
        Exports().Should().BeEmpty(_analysis);
        var configured = await BuildConfigured();
        Exports().Should().ContainSingle(configured);
    }

    [Then("an ordinary comment on a declaration surface is still reported")]
    public async Task ThenTheSurfaceCommentIsStillReported() =>
        (await Results("SPCT0013")).Should().ContainSingle(_analysis)
            .Which["locations"]![0]!["physicalLocation"]!["artifactLocation"]!["uri"]!.GetValue<string>()
            .Should().EndWith("/" + SurfaceComment);

    private async Task NoFindingWithoutAnAnalysisSelection()
    {
        _compilations.Should().BeEmpty();
        foreach (var id in BindingDiagnostics)
        {
            (await Results(id)).Should().BeEmpty(_analysis);
        }

        _analysis.Should().NotContain(MalformedBinding + "(");
        var configured = await BuildConfigured();
        configured.Should().MatchRegex(@"src/Widget\.cs\([^\r\n]*warning SPCT0002");
    }

    private async Task InstallForSelection(string testProject)
    {
        await GivenConsumerInstallingThePackage();
        var project = Path.Combine(_consumer!, "Consumer.csproj");
        await File.WriteAllTextAsync(project, $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)</TargetFramework>
                <GenerateDocumentationFile>true</GenerateDocumentationFile>
                <NoWarn>$(NoWarn);CS1591</NoWarn>
                <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
                <CompilerGeneratedFilesOutputPath>$(MSBuildProjectDirectory)/obj/generated</CompilerGeneratedFilesOutputPath>
                <ErrorLog>$(MSBuildProjectDirectory)/obj/analysis.sarif,version=2.1</ErrorLog>
                {testProject}
              </PropertyGroup>
              <ItemGroup><PackageReference Include="Specht.CodeAnalysis" Version="{VersionOf(_analysisPackage!, "Specht.CodeAnalysis.")}" /></ItemGroup>
            </Project>
            """);
        var result = Path.Combine(_consumer!, "obj", "bundled-framework.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(result)!);
        var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("msbuild", project, "-getProperty:BundledNETCoreAppTargetFrameworkVersion",
            $"-getResultOutputFile:{result}", "-nologo");
        ExitCode.Should().Be(0, Stdout + Stderr);
        var framework = "net" + (await File.ReadAllTextAsync(result)).Trim();
        await ChangeManifest(manifest => manifest["codeAnalysis"]!["projects"]![0]!["targetFrameworks"] = new JsonArray(framework));
        _configured = await File.ReadAllTextAsync(Path.Combine(_consumer!, ".specht", "manifest.json"));
        Directory.CreateDirectory(Path.Combine(_consumer!, "src"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, SurfaceComment), """
            namespace Consumer;

            // an ordinary surface comment
            public sealed class Gadget
            {
            }
            """);
    }

    private async Task ChangeManifest(Action<JsonNode> change)
    {
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        change(manifest);
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
    }

    private async Task<string> BuildConfigured()
    {
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var original = File.Exists(path) ? await File.ReadAllTextAsync(path) : null;
        await File.WriteAllTextAsync(path, _configured);
        try
        {
            var (output, _) = await Build();
            return output;
        }
        finally
        {
            if (original is null)
            {
                File.Delete(path);
            }
            else
            {
                await File.WriteAllTextAsync(path, original);
            }
        }
    }

    private async Task<JsonNode[]> Results(string id)
    {
        var log = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(_consumer!, "obj", "analysis.sarif")))!;
        return [.. log["runs"]!.AsArray().SelectMany(static run => run!["results"]?.AsArray() ?? [])
            .Where(result => result!["ruleId"]?.GetValue<string>() == id).Select(static result => result!)];
    }

    private string[] Exports()
    {
        var generated = Path.Combine(_consumer!, "obj", "generated");
        return Directory.Exists(generated)
            ? Directory.GetFiles(generated, "Specht.TestEvidence.CompilationExport.g.cs", SearchOption.AllDirectories)
            : [];
    }

    private const string MalformedBinding = "src/Widget.cs";
    private const string SurfaceComment = "src/Gadget.cs";

    private static readonly string[] BindingDiagnostics =
        ["SPCT0002", "SPCT0003", "SPCT0004", "SPCT0005", "SPCT0006", "SPCT0007", "SPCT0008", "SPCT0009", "SPCT0010", "SPCT0011", "SPCT0012"];

    private string? _configured;
}

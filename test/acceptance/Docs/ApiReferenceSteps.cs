using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Reqnroll;
using Specht.Check;
using Specht.Tool;

namespace Specht.Acceptance.Docs;

/// <summary>
/// Steps for <c>docs/.spec/docs-as-first-class-citizen.feature</c> (0002-F1) B-002 and B-004. Each scenario writes a
/// synthetic tree to a temporary directory - an engine and a tool project at the paths the repository's own
/// <c>docs/docfx.json</c> names, beside copies of that configuration and the repository's tool manifest - and runs this
/// repository's real entry script against it with <c>--root</c>, as the build's own scenarios do. Tools restore from
/// NuGet's own package folder, so no step reaches the network. Whether a copy of the reference is tracked is asked of
/// this repository's git.
/// </summary>
[Binding]
[Scope(Feature = "Docs as first-class citizen")]
public sealed partial class ApiReferenceSteps : IDisposable
{
    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Given("every public type and member carries an XML doc comment")]
    public void GivenEveryPublicTypeAndMemberCarriesAnXmlDocComment() => WriteSurface();

    [When("the documentation target runs")]
    public void WhenTheDocumentationTargetRuns()
    {
        if (!_written)
        {
            WriteSurface();
        }

        WriteBuild();

        _before = AcceptanceTool.Snapshot(_root);
        var (fileName, arguments) = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? ("cmd.exe", new[] { "/c", Path.Combine(Repository, "build.cmd") })
            : ("bash", new[] { Path.Combine(Repository, "build.sh") });
        var start = new ProcessStartInfo(fileName)
        {
            WorkingDirectory = _root,
            RedirectStandardInput = true,
            Environment = { ["NO_COLOR"] = "1", ["NUKE_TELEMETRY_OPTOUT"] = "1" },
        };
        foreach (var argument in arguments.Concat([Target, "--skip", "Specht", "--root", _root, "--no-logo"]))
        {
            start.ArgumentList.Add(argument);
        }

        var (stdout, stderr, exitCode) = AcceptanceTool.Run(start, string.Empty);
        _output = AnsiEscape().Replace(stdout + stderr, string.Empty);
        _exitCode = exitCode;
    }

    [Then("an API reference for the current public surface is written under the artifacts folder")]
    public void ThenAnApiReferenceForTheCurrentPublicSurfaceIsWrittenUnderTheArtifactsFolder()
    {
        _exitCode.Should().Be(0, _output);
        var reference = Path.Combine(_root, ".artifacts", "api");
        Directory.Exists(reference).Should().BeTrue($"the documentation target writes the reference under .artifacts/api/ (B-002)\n{_output}");
        var pages = Directory.EnumerateFiles(reference, "*", SearchOption.AllDirectories)
            .ToDictionary(path => Path.GetRelativePath(_root, path).Replace('\\', '/'), File.ReadAllText, StringComparer.Ordinal);

        pages.Values.Should().Contain(
            static page => page.Contains(DocumentedEngine, StringComparison.Ordinal) && page.Contains(EngineSummary, StringComparison.Ordinal),
            "the engine's public type is in the reference with its doc comment (B-002)");
        pages.Values.Should().Contain(
            static page => page.Contains(DocumentedCommand, StringComparison.Ordinal) && page.Contains(CommandSummary, StringComparison.Ordinal),
            "the tool's public type is in the reference with its doc comment (B-002)");
        pages.Values.Should().NotContain(
            static page => page.Contains(InternalType, StringComparison.Ordinal) || page.Contains(InternalSummary, StringComparison.Ordinal),
            "an internal type is not the public surface (B-002)");
        pages.Keys.Should().NotContain(StalePage, "a page left by an earlier run documents no current type (B-002)");
        pages.Where(page => page.Value.Contains(Path.GetFileName(_root), StringComparison.Ordinal)).Select(static page => page.Key)
            .Should().BeEmpty("the reference carries no absolute path (C-4)");
    }

    [Then("no copy of that reference is tracked in the repository")]
    public void ThenNoCopyOfThatReferenceIsTrackedInTheRepository()
    {
        Git("check-ignore", "--quiet", ".artifacts/api/toc.yml").ExitCode.Should().Be(0, "git ignores the folder the reference is written to (B-002, C-4)");
        var tracked = Git("ls-files", "-z").Stdout.Split('\0', StringSplitOptions.RemoveEmptyEntries);
        tracked.Should().NotContain(static path => path.StartsWith(".artifacts/", StringComparison.Ordinal), "nothing under .artifacts/ is tracked (C-4)");
        var surface = new[] { typeof(SpechtCheck).Assembly, typeof(ExitCodes).Assembly }
            .SelectMany(static assembly => assembly.GetExportedTypes())
            .SelectMany(static type => new[] { type.FullName!.Replace('`', '-'), type.Namespace! })
            .ToHashSet(StringComparer.Ordinal);
        tracked.Where(path => path.EndsWith(".md", StringComparison.Ordinal) || path.EndsWith(".yml", StringComparison.Ordinal))
            .Where(path => surface.Contains(Path.GetFileNameWithoutExtension(path)))
            .Should().BeEmpty("no hand-maintained page of the public surface is tracked (B-002)");
    }

    [Then("nothing is published")]
    public void ThenNothingIsPublished()
    {
        _exitCode.Should().Be(0, _output);
        SummaryLine().Matches(_output).Where(static line => line.Groups[2].Value == "Succeeded").Select(static line => line.Groups[1].Value)
            .Should().Contain(Target).And.BeSubsetOf([Target, "Restore"], "the documentation target runs no publishing target (B-004, C-2)");
        var after = AcceptanceTool.Snapshot(_root);
        after.Where(file => !_before.TryGetValue(file.Key, out var hash) || hash != file.Value)
            .Select(static file => file.Key)
            .Where(static path => !path.Split('/').Any(static part => part is "bin" or "obj") && !path.StartsWith(".nuke/temp/", StringComparison.Ordinal))
            .Should().OnlyContain(static path => path.StartsWith(".artifacts/api/", StringComparison.Ordinal),
                "the target writes the reference and no site or package (B-004, C-2)");
    }

    private static string Repository { get; } = FindRepository(AppContext.BaseDirectory);

    private static string FindRepository(string directory) =>
        File.Exists(Path.Combine(directory, "build.sh")) && Directory.Exists(Path.Combine(directory, ".nuke"))
            ? directory
            : FindRepository(Path.GetDirectoryName(directory.TrimEnd(Path.DirectorySeparatorChar))
                             ?? throw new InvalidOperationException("No repository root above the test assembly."));

    private static (string Stdout, int ExitCode) Git(params string[] arguments)
    {
        var start = new ProcessStartInfo("git") { WorkingDirectory = Repository };
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        var (stdout, _, exitCode) = AcceptanceTool.Run(start);
        return (stdout, exitCode);
    }

    private static string GlobalPackagesFolder() =>
        Environment.GetEnvironmentVariable("NUGET_PACKAGES")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");

    [GeneratedRegex(@"\x1b\[[0-9;]*m")]
    private static partial Regex AnsiEscape();

    [GeneratedRegex(@"^(\w+)\s+(Succeeded|Failed|NotRun|Skipped)\b", RegexOptions.Multiline)]
    private static partial Regex SummaryLine();

    private void WriteBuild()
    {
        var workflows = Directory.EnumerateFiles(Path.Combine(Repository, ".github", "workflows"))
            .Select(static path => $".github/workflows/{Path.GetFileName(path)}");
        foreach (var file in Copied.Concat(workflows).Where(static file => File.Exists(Path.Combine([Repository, .. file.Split('/')]))))
        {
            var target = Path.Combine([_root, .. file.Split('/')]);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(Path.Combine([Repository, .. file.Split('/')]), target);
        }

        Write(".nuke/parameters.json", """{ "Solution": "fixture.slnx" }""");
        Write("nuget.config", $"""
            <?xml version="1.0" encoding="utf-8"?>
            <configuration>
              <packageSources>
                <clear />
                <add key="local" value="{GlobalPackagesFolder()}" />
              </packageSources>
            </configuration>
            """);
    }

    private void WriteSurface()
    {
        Write("fixture.slnx", "<Solution>\n  <Project Path=\"src/specht/specht.csproj\" />\n  <Project Path=\"src/tool/tool.csproj\" />\n</Solution>\n");
        Write("src/specht/specht.csproj", Library);
        Write("src/specht/DocumentedEngine.cs", $$"""
            namespace Fixture.Engine;

            /// <summary>{{EngineSummary}}</summary>
            public sealed class {{DocumentedEngine}}
            {
                /// <summary>Checks nothing.</summary>
                /// <returns>Zero.</returns>
                public int Check() => 0;
            }
            """);
        Write("src/specht/UndisclosedEngine.cs", $$"""
            namespace Fixture.Engine;

            /// <summary>{{InternalSummary}}</summary>
            internal sealed class {{InternalType}}
            {
            }
            """);
        Write("src/tool/tool.csproj", Library);
        Write("src/tool/DocumentedCommand.cs", $$"""
            namespace Fixture.Tool;

            /// <summary>{{CommandSummary}}</summary>
            public sealed class {{DocumentedCommand}}
            {
                /// <summary>Runs nothing.</summary>
                /// <returns>Zero.</returns>
                public int Run() => 0;
            }
            """);
        Write(StalePage, "# Fixture.Retired.RetiredType\n");
        _written = true;
    }

    private void Write(string path, string content)
    {
        var full = Path.Combine([_root, .. path.Split('/')]);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, content);
    }

    private const string Target = "ApiReference";
    private const string DocumentedEngine = "DocumentedEngine";
    private const string DocumentedCommand = "DocumentedCommand";
    private const string InternalType = "UndisclosedEngine";
    private const string EngineSummary = "The engine fixture's documented public type.";
    private const string CommandSummary = "The tool fixture's documented public type.";
    private const string InternalSummary = "The engine fixture's internal type.";
    private const string StalePage = ".artifacts/api/Fixture.Retired.RetiredType.md";

    private const string Library = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)</TargetFramework>
            <GenerateDocumentationFile>true</GenerateDocumentationFile>
          </PropertyGroup>
        </Project>
        """;

    private static readonly string[] Copied =
        ["global.json", "package.json", "build.cmd", ".nuke/build.schema.json", ".config/dotnet-tools.json", "docs/docfx.json"];

    private readonly string _root = Directory.CreateTempSubdirectory("specht-api-").FullName;

    private IReadOnlyDictionary<string, string> _before = new Dictionary<string, string>();

    private string _output = string.Empty;

    private int _exitCode;

    private bool _written;
}

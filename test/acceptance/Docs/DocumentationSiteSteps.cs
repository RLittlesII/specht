using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Docs;

/// <summary>
/// Steps for <c>docs/site/.spec/documentation-site.feature</c> (0002-F2) B-001. Each scenario writes a synthetic tree to
/// a temporary directory - an engine and a tool project at the paths the repository's own <c>docs/docfx.json</c> names,
/// top-level documentation pages, a rule page and a specification under <c>docs/</c> that are not content, beside copies
/// of that configuration, the site's <c>docs/site/</c> files and the repository's tool manifest - and runs this
/// repository's real entry script against it with <c>--root</c>, as the API reference's scenarios do. Tools restore from
/// NuGet's own package folder, so no step reaches the network. Whether the site is tracked is asked of this
/// repository's git.
/// </summary>
[Binding]
[Scope(Feature = "Documentation site")]
public sealed partial class DocumentationSiteSteps : IDisposable
{
    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Given("0002-F1 has produced an API reference")]
    public void Given0002F1HasProducedAnApiReference()
    {
        Write("fixture.slnx", "<Solution>\n  <Project Path=\"src/specht/specht.csproj\" />\n  <Project Path=\"src/tool/tool.csproj\" />\n</Solution>\n");
        Write("src/specht/specht.csproj", Library);
        Write("src/specht/DocumentedEngine.cs", $$"""
            namespace Fixture.Engine;

            /// <summary>{{EngineSummary}}</summary>
            public sealed class DocumentedEngine
            {
                /// <summary>Checks nothing.</summary>
                /// <returns>Zero.</returns>
                public int Check() => 0;
            }
            """);
        Write("src/tool/tool.csproj", Library);
        Write("src/tool/DocumentedCommand.cs", $$"""
            namespace Fixture.Tool;

            /// <summary>{{CommandSummary}}</summary>
            public sealed class DocumentedCommand
            {
                /// <summary>Runs nothing.</summary>
                /// <returns>Zero.</returns>
                public int Run() => 0;
            }
            """);
    }

    [Given("the documentation pages exist")]
    public void GivenTheDocumentationPagesExist()
    {
        Write("docs/README.md", $"""
            ---
            title: Fixture documentation
            description: The fixture's documentation index
            type: reference
            ---

            # Fixture documentation

            {IndexText} See [the guide](guide.md).
            """);
        Write("docs/guide.md", $"""
            ---
            title: Fixture guide
            description: The fixture's second page
            type: reference
            ---

            # Fixture guide

            {GuideText}
            """);
        Write("docs/rules/SPEC9999.md", $"""
            ---
            title: SPEC9999
            description: A fixture rule page
            type: reference
            ---

            # SPEC9999

            {RulePageText}
            """);
        Write("docs/.spec/README.md", $"""
            ---
            title: "Specification: Fixture documentation"
            description: A fixture specification under docs/
            type: feature
            ---

            # Specification: Fixture documentation

            {SpecificationText}
            """);
    }

    [When("the site builds")]
    public void WhenTheSiteBuilds()
    {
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

    [Then("its content is that reference and those pages")]
    public void ThenItsContentIsThatReferenceAndThosePages()
    {
        _exitCode.Should().Be(0, _output);
        var site = Path.Combine(_root, ".artifacts", "site");
        Directory.Exists(site).Should().BeTrue($"the site target writes the site under .artifacts/site/ (B-001)\n{_output}");
        var html = Pages(site);

        html.Should().ContainKey("README.html").WhoseValue.Should().Contain(IndexText, "the documentation index is a page of the site (B-001)");
        html.Should().ContainKey("guide.html").WhoseValue.Should().Contain(GuideText, "each top-level docs page is a page of the site (B-001)");

        var reference = Directory.EnumerateFiles(Path.Combine(_root, ".artifacts", "api"), "*.md")
            .Select(static path => Path.GetFileNameWithoutExtension(path))
            .ToList();
        reference.Should().NotBeEmpty("the site waits on the generated reference (C-1)");
        html.Keys.Should().Contain(
            reference.Select(static page => $"api/{page}.html"),
            "each page of the generated reference is a page of the site (B-001, C-1)");
        html.Where(static page => page.Key.StartsWith("api/", StringComparison.Ordinal)).Select(static page => page.Value)
            .Should().Contain(static page => page.Contains(EngineSummary, StringComparison.Ordinal), "the engine's doc comment reaches the site (B-001)")
            .And.Contain(static page => page.Contains(CommandSummary, StringComparison.Ordinal), "the tool's doc comment reaches the site (B-001)");

        html.Where(static page =>
                page.Value.Contains(RulePageText, StringComparison.Ordinal) || page.Value.Contains(SpecificationText, StringComparison.Ordinal))
            .Select(static page => page.Key)
            .Should().BeEmpty("a rule page and a specification under docs/ are not content (§ 5 row 2)");

        var files = Directory.EnumerateFiles(site, "*", SearchOption.AllDirectories)
            .ToDictionary(path => Path.GetRelativePath(_root, path).Replace('\\', '/'), File.ReadAllText, StringComparer.Ordinal);
        files.Keys.Should().NotContain(".artifacts/site/manifest.json", "the manifest records the build folder's absolute path (0002-F1 C-4)");
        files.Where(file => file.Value.Contains(Path.GetFileName(_root), StringComparison.Ordinal)).Select(static file => file.Key)
            .Should().BeEmpty("the site carries no absolute path (0002-F1 C-4)");
        files.Where(static file => Timestamp().IsMatch(file.Value)).Select(static file => file.Key)
            .Should().BeEmpty("the site carries no timestamp, so one tree builds one site (0002-F1 C-4)");

        Git("check-ignore", "--quiet", ".artifacts/site/index.html").ExitCode.Should().Be(0, "git ignores the folder the site is written to (0002-F1 C-4)");

        SummaryLine().Matches(_output).Where(static line => line.Groups[2].Value == "Succeeded").Select(static line => line.Groups[1].Value)
            .Should().Contain(Target).And.BeSubsetOf([Target, "ApiReference", "Restore"], "the site target runs no publishing target (item 0407)");
        AcceptanceTool.Snapshot(_root)
            .Where(file => !_before.TryGetValue(file.Key, out var hash) || hash != file.Value)
            .Select(static file => file.Key)
            .Where(static path => !path.Split('/').Any(static part => part is "bin" or "obj") && !path.StartsWith(".nuke/temp/", StringComparison.Ordinal))
            .Should().OnlyContain(
                static path => path.StartsWith(".artifacts/api/", StringComparison.Ordinal) || path.StartsWith(".artifacts/site/", StringComparison.Ordinal),
                "the target writes the reference and the site, and nothing else (item 0407)");
    }

    [Then("no page is written by hand in their place")]
    public void ThenNoPageIsWrittenByHandInTheirPlace()
    {
        _exitCode.Should().Be(0, _output);
        var site = Path.Combine(_root, ".artifacts", "site");
        var html = Pages(site);

        html.Keys.Where(page => !FromAnInput(page)).Should().BeEmpty("every page of the site is a docs page or a reference page (B-001, C-1)");
        html.Should().ContainKey("index.html").WhoseValue
            .Should().MatchRegex(@"refresh[^>]*README\.html", "the landing page sends the reader to the documentation index (B-001)")
            .And.NotContain("<body", "the landing page says nothing of its own (B-001)");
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

    private static Dictionary<string, string> Pages(string site) =>
        Directory.Exists(site)
            ? Directory.EnumerateFiles(site, "*.html", SearchOption.AllDirectories)
                .ToDictionary(path => Path.GetRelativePath(site, path).Replace('\\', '/'), File.ReadAllText, StringComparer.Ordinal)
            : [];

    [GeneratedRegex(@"\x1b\[[0-9;]*m")]
    private static partial Regex AnsiEscape();

    [GeneratedRegex(@"^(\w+)\s+(Succeeded|Failed|NotRun|Skipped)\b", RegexOptions.Multiline)]
    private static partial Regex SummaryLine();

    [GeneratedRegex(@"\d{4}-\d{2}-\d{2}T\d{2}:\d{2}")]
    private static partial Regex Timestamp();

    private bool FromAnInput(string page)
    {
        var parts = page.Split('/');
        var name = Path.GetFileNameWithoutExtension(parts[^1]);
        return page == "index.html"
               || parts[^1] == "toc.html"
               || (parts is ["api", _] && File.Exists(Path.Combine(_root, ".artifacts", "api", $"{name}.md")))
               || (parts.Length == 1 && File.Exists(Path.Combine(_root, "docs", $"{name}.md")));
    }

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

    private void Write(string path, string content)
    {
        var full = Path.Combine([_root, .. path.Split('/')]);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, content);
    }

    private const string Target = "DocumentationSite";
    private const string EngineSummary = "The documented public type of the engine fixture.";
    private const string CommandSummary = "The documented public type of the tool fixture.";
    private const string IndexText = "The documentation index of the fixture opens here.";
    private const string GuideText = "The guide of the fixture explains nothing in particular.";
    private const string RulePageText = "The rule page of the fixture is not site content.";
    private const string SpecificationText = "The specification of the fixture is not site content.";

    private const string Library = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)</TargetFramework>
            <GenerateDocumentationFile>true</GenerateDocumentationFile>
          </PropertyGroup>
        </Project>
        """;

    private static readonly string[] Copied =
    [
        "global.json", "package.json", "build.cmd", ".nuke/build.schema.json", ".config/dotnet-tools.json",
        "docs/docfx.json", "docs/site/toc.yml", "docs/site/index.md",
    ];

    private readonly string _root = Directory.CreateTempSubdirectory("specht-site-").FullName;

    private IReadOnlyDictionary<string, string> _before = new Dictionary<string, string>();

    private string _output = string.Empty;

    private int _exitCode;
}

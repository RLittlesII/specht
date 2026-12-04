using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using YamlDotNet.RepresentationModel;

namespace Specht.Build.Tests;

/// <summary>The committed DocFX site configuration the site target reads (0002-F2 B-001, C-1, § 5 row 2; 0002-F1 C-4).</summary>
[Trait("Tier", "Integration")]
public sealed class DocumentationSiteIntegrationTests
{
    [Fact]
    public void TheDocFxConfiguration_WhenRead_ShouldBuildTheSiteUnderTheArtifactsFolderWithGitFeaturesOff()
    {
        // Given
        var path = Path.Combine(FindRepositoryRoot(), "docs", "docfx.json");

        // When
        var build = JsonNode.Parse(File.ReadAllText(path), documentOptions: JsonOptions)?["build"];

        // Then
        build.Should().NotBeNull("docs/docfx.json configures the site in a build section (B-001)");
        build!["disableGitFeatures"]?.GetValue<bool>().Should().BeTrue("no page carries a repository, branch or commit (0002-F1 C-4)");
        build["output"]?.GetValue<string>().Replace('\\', '/')
            .Should().StartWith("../.artifacts/", "the site is a build artifact, never tracked (0002-F1 C-4)");
    }

    [Fact]
    public void TheDocFxConfiguration_WhenRead_ShouldTakeOnlyTopLevelPagesFromTheDocsFolder()
    {
        // Given
        var docs = Path.Combine(FindRepositoryRoot(), "docs");

        // When
        var content = Content(docs)
            .Where(entry => Path.GetFullPath(Path.Combine(docs, entry.Source)).StartsWith(Path.GetFullPath(docs), StringComparison.Ordinal))
            .ToList();

        // Then
        content.Should().ContainSingle(static entry => entry.Source == "." || entry.Source == "./")
            .Which.Files.Should().Equal(["*.md"], "the docs pages are the top-level docs/*.md files (B-001)");
        content.SelectMany(static entry => entry.Files).Should().NotContain(
            static glob => glob.Contains("**", StringComparison.Ordinal) || glob.Contains('/', StringComparison.Ordinal),
            "no rule page or specification below docs/ is content (§ 5 row 2)");
    }

    [Fact]
    public void TheDocFxConfiguration_WhenRead_ShouldTakeTheApiReferenceFromTheGeneratedFolder()
    {
        // Given
        var docs = Path.Combine(FindRepositoryRoot(), "docs");

        // When
        var sources = Content(docs).Select(static entry => entry.Source.Replace('\\', '/').TrimEnd('/')).ToList();

        // Then
        sources.Should().Contain("../.artifacts/api", "the site's reference is 0002-F1's generated output (C-1)");
        sources.Should().NotContain(static source => source.StartsWith("../src", StringComparison.Ordinal), "the site generates no reference of its own (C-1)");
    }

    [Fact]
    public void TheLandingPage_WhenRead_ShouldRedirectToTheDocumentationIndexAndSayNothing()
    {
        // Given
        var path = Path.Combine(FindRepositoryRoot(), "docs", "site", "index.md");
        File.Exists(path).Should().BeTrue("DocFX serves docs/site/index.md at the site's root (B-001)");
        var lines = File.ReadAllLines(path);

        // When
        var close = Array.IndexOf(lines, "---", 1);
        var header = new YamlStream();
        header.Load(new StringReader(string.Join('\n', lines[1..Math.Max(close, 1)])));
        var keys = ((YamlMappingNode) header.Documents[0].RootNode).Children
            .ToDictionary(static pair => ((YamlScalarNode) pair.Key).Value!, static pair => ((YamlScalarNode) pair.Value).Value, StringComparer.Ordinal);

        // Then
        lines[0].Should().Be("---");
        close.Should().BePositive("the landing page is a YAML header");
        keys.Should().ContainKey("redirect_url").WhoseValue.Should().Be("README.html", "the landing page sends the reader to the documentation index (B-001)");
        lines[(close + 1)..].Should().OnlyContain(static line => string.IsNullOrWhiteSpace(line), "no page is written by hand in place of the content (B-001)");
    }

    [Fact]
    public void TheSiteNavigation_WhenRead_ShouldLinkOnlyToTheDocumentationIndexAndTheGeneratedReference()
    {
        // Given
        var path = Path.Combine(FindRepositoryRoot(), "docs", "site", "toc.yml");
        File.Exists(path).Should().BeTrue("docs/site/toc.yml is the site's navigation (B-001)");
        var toc = new YamlStream();
        toc.Load(new StringReader(File.ReadAllText(path)));

        // When
        var hrefs = toc.Documents[0].AllNodes.OfType<YamlMappingNode>()
            .SelectMany(static node => node.Children)
            .Where(static pair => pair.Key is YamlScalarNode { Value: "href" })
            .Select(static pair => ((YamlScalarNode) pair.Value).Value!)
            .ToList();

        // Then
        hrefs.Should().NotBeEmpty();
        hrefs.Should().OnlyContain(
            static href => href == "../README.md" || href.StartsWith("../../.artifacts/api/", StringComparison.Ordinal),
            "the navigation leads to the documentation index and the generated reference, not to a page of its own (B-001, C-1)");
    }

    private static IEnumerable<(string Source, string[] Files)> Content(string docs)
    {
        var build = JsonNode.Parse(File.ReadAllText(Path.Combine(docs, "docfx.json")), documentOptions: JsonOptions)?["build"];
        build.Should().NotBeNull("docs/docfx.json configures the site in a build section (B-001)");
        return build!["content"]!.AsArray().Select(static entry => (
            entry?["src"]?.GetValue<string>() ?? ".",
            entry?["files"]?.AsArray().Select(static file => file!.GetValue<string>()).ToArray() ?? []));
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "specht.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not locate the repository root.");
    }

    private static readonly JsonDocumentOptions JsonOptions = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
}

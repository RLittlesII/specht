using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;

namespace Specht.Build.Tests;

/// <summary>The committed DocFX configuration and tool pin the documentation target reads (0002-F1 B-002, C-4; ADR-0037).</summary>
[Trait("Tier", "Integration")]
public sealed class ApiReferenceIntegrationTests
{
    [Fact]
    public void TheDocFxConfiguration_WhenRead_ShouldTurnGitFeaturesOffForEveryMetadataEntry()
    {
        // Given
        var path = Path.Combine(FindRepositoryRoot(), "docs", "docfx.json");
        File.Exists(path).Should().BeTrue("docs/docfx.json configures the API reference (B-002)");

        // When
        var metadata = JsonNode.Parse(File.ReadAllText(path), documentOptions: JsonOptions)?["metadata"]?.AsArray();

        // Then
        metadata.Should().NotBeNullOrEmpty();
        metadata!.Select(static entry => entry?["disableGitFeatures"]?.GetValue<bool>())
            .Should().AllBeEquivalentTo(true, "DocFX reads no remote, branch or commit into the reference (C-4)");
    }

    [Fact]
    public void TheToolManifest_WhenRead_ShouldPinDocFxToAnExactVersionThatDoesNotRollForward()
    {
        // Given
        var path = Path.Combine(FindRepositoryRoot(), ".config", "dotnet-tools.json");

        // When
        var docfx = JsonNode.Parse(File.ReadAllText(path))?["tools"]?["docfx"];

        // Then
        docfx.Should().NotBeNull("the local tool manifest pins the generator the documentation target runs (B-002)");
        docfx!["version"]!.GetValue<string>().Should().MatchRegex(@"^\d+\.\d+\.\d+$", "one generator version gives one reference (C-4)");
        docfx["rollForward"]!.GetValue<bool>().Should().BeFalse("no newer installed generator stands in for the pinned one (C-4)");
        docfx["commands"]!.AsArray().Select(static command => command!.GetValue<string>()).Should().Contain("docfx");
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

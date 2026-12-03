using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Discovery;
using Specht.Manifest;
using Specht.Tests.Discovery;
using Specht.Tests.Shared;

namespace Specht.Tests.Model;

/// <summary>
/// The model reader asks discovery for the record folders once, with the manifest's record folder names, repository-wide
/// record folders and exclusions, under a manifest pinned to <c>0.5.0</c>, and not at all below it (<c>0001-F6</c> B-016,
/// B-020; item 0467), and carries the folders it found on the model for the record number rule (<c>0101-F7</c> C-4; item
/// 0469), over a synthetic tree held in an injected file system.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtModelReaderRecordFoldersUnitTests
{
    [Fact]
    public void AManifestPinnedTo050_WhenTheTreeIsRead_ShouldAskDiscoveryOnceForTheRecordFoldersByTheManifestsNamesRootsAndExclusions()
    {
        // Given
        var fileSystem = new MockFileSystem(
            new Dictionary<string, MockFileData>
            {
                [Path.Combine("repo", SpechtTree.ManifestPath)] = new("""{ "schemaVersion": "0.5.0", "exclusions": ["/build"] }"""),
                [Path.Combine("repo", "src", "area", ".spec", "README.md")] = new("---\nepic: \"0001\"\nid: F1\n---\n\n# Specification: F1\n"),
                [Path.Combine("repo", "src", "area", ".spec", "decisions", "0001-a.md")] = new("# Decision\n"),
                [Path.Combine("repo", ".spec", "adr", "0001-b.md")] = new("# ADR\n"),
            });
        var discovery = new RecordingSpecDiscovery(new SpechtDiscovery(fileSystem, new UnexpectedChildProcess()));
        var root = fileSystem.Path.GetFullPath("repo");

        // When
        EngineServices.Reader(fileSystem, discovery).Read(root, null);

        // Then
        var search = discovery.RecordFolderSearches.Should().ContainSingle().Subject;
        search.Specifications.Should().Equal("src/area/.spec/README.md");
        search.Names.Should().BeEquivalentTo(
            [new SpechtRecordFolder("decisions", "decision"), new SpechtRecordFolder("adr", "adr"), new SpechtRecordFolder("lessons", "lesson")]);
        search.Roots.Should().BeEquivalentTo([new SpechtRecordFolder(".spec/adr", "adr"), new SpechtRecordFolder(".spec/lessons", "lesson")]);
        search.Exclusions.Should().Equal("/build");
    }

    [Fact]
    public void AManifestPinnedTo050_WhenTheTreeIsRead_ShouldCarryTheRecordFoldersDiscoveryFoundOnTheModel()
    {
        // Given
        var fileSystem = new MockFileSystem(
            new Dictionary<string, MockFileData>
            {
                [Path.Combine("repo", SpechtTree.ManifestPath)] = new("""{ "schemaVersion": "0.5.0", "exclusions": ["/.spec"] }"""),
                [Path.Combine("repo", "src", "area", ".spec", "README.md")] = new("---\nepic: \"0001\"\nid: F1\n---\n\n# Specification: F1\n"),
                [Path.Combine("repo", "src", "area", ".spec", "decisions", "0001-a.md")] = new("# Decision\n"),
                [Path.Combine("repo", "src", "area", ".spec", "decisions", "0001-b.md")] = new("# Decision\n"),
                [Path.Combine("repo", ".spec", "adr", "0001-c.md")] = new("# ADR\n"),
            });
        var root = fileSystem.Path.GetFullPath("repo");

        // When
        var model = EngineServices.Reader(fileSystem).Read(root, null);

        // Then
        model.RecordFolders.Select(static folder => $"{folder.Path} {folder.Type} {string.Join(",", folder.Files)}")
            .Should()
            .Equal(
                ".spec/adr adr .spec/adr/0001-c.md",
                "src/area/.spec/decisions decision src/area/.spec/decisions/0001-a.md,src/area/.spec/decisions/0001-b.md");
    }

    [Fact]
    public void AManifestPinnedTo040_WhenTheTreeIsRead_ShouldNotAskDiscoveryForRecordFolders()
    {
        // Given
        var fileSystem = new MockFileSystem(
            new Dictionary<string, MockFileData>
            {
                [Path.Combine("repo", SpechtTree.ManifestPath)] = new("""{ "schemaVersion": "0.4.0" }"""),
                [Path.Combine("repo", "src", "area", ".spec", "README.md")] = new("---\nepic: \"0001\"\nid: F1\n---\n\n# Specification: F1\n"),
                [Path.Combine("repo", "src", "area", ".spec", "decisions", "0001-a.md")] = new("# Decision\n"),
                [Path.Combine("repo", ".spec", "adr", "0001-b.md")] = new("# ADR\n"),
            });
        var discovery = new RecordingSpecDiscovery(new SpechtDiscovery(fileSystem, new UnexpectedChildProcess()));
        var root = fileSystem.Path.GetFullPath("repo");

        // When
        EngineServices.Reader(fileSystem, discovery).Read(root, null);

        // Then
        discovery.RecordFolderSearches.Should().BeEmpty();
    }
}

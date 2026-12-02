using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Tests.Shared;

namespace Specht.Tests.Model;

/// <summary>
/// The model reader hands discovery the manifest's work-item globs, so a file beside a specification that a work-item glob
/// and the task shape both match is not read as an item (<c>0001-F6</c> B-023; item 0471), over a synthetic tree held in an
/// injected file system.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtModelReaderWorkItemsUnitTests
{
    [Fact]
    public void AFileAWorkItemGlobAndTheTaskShapeBothMatch_WhenTheTreeIsRead_ShouldNotBeReadAsAnItem()
    {
        // Given
        var fileSystem = new MockFileSystem(
            new Dictionary<string, MockFileData>
            {
                [Path.Combine("repo", SpechtTree.ManifestPath)] =
                    new("""{ "schemaVersion": "0.5.0", "workItemFiles": ["**/.spec/0001-01-*.md"], "workItemGrammar": "\\d{4}-\\d{2}" }"""),
                [Path.Combine("repo", "src", "area", ".spec", "README.md")] = new("---\nepic: \"0001\"\nid: F1\n---\n\n# Specification: F1\n"),
                [Path.Combine("repo", "src", "area", ".spec", "0001-01-work.md")] = new("---\nid: \"0001-01\"\n---\n\n# Work item\n"),
                [Path.Combine("repo", "src", "area", ".spec", "0001-02-child.md")] = new("---\nid: \"0001-02\"\n---\n\n# Item\n"),
            });
        var root = fileSystem.Path.GetFullPath("repo");

        // When
        var model = EngineServices.Reader(fileSystem).Read(root, null);

        // Then
        model.Items.Select(static item => item.RelativePath).Should().Equal("src/area/.spec/0001-02-child.md");
    }
}

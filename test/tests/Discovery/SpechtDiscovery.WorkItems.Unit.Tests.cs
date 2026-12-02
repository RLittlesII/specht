using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Discovery;
using Specht.Tests.Shared;

namespace Specht.Tests.Discovery;

/// <summary>
/// The work-item files (<c>0001-F6</c> B-021 to B-023; item 0471): each file a declared work-item glob matches outside the
/// exclusions, found the same through a canned git listing as by walking, and by walking without entering an excluded
/// directory (C-1); none, with nothing listed, where no glob is declared; and a file a work-item glob and the task shape
/// both match is not a child item. Its git command line is a row of <see cref="GitCommandLines"/>.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtDiscoveryWorkItemsUnitTests
{
    [Theory]
    [InlineData("no .git at the root is outside a work tree, so the tree is walked", false)]
    [InlineData("a .git directory at the root is a work tree, so git lists it", true)]
    public void WorkItemsInsideAndOutsideTheExclusions_WhenWorkItemsAreFoundInEitherMode_ShouldListEachFileAGlobMatchesOutsideThemInOrdinalOrder(
        string because,
        bool workTree)
    {
        // Given
        string[] listed =
        [
            "src/a/.issue/0002-b.yml",
            ".issue/0001-a.yml",
            ".issue/.sequence",
            ".issue/notes.md",
            "src/a/.spec/README.md",
            "src/a/.spec/0001-01-x.yml",
        ];
        var files = listed.Append("node_modules/p/.issue/0003-c.yml").ToDictionary(
            static path => $"{Root}/{path}",
            static _ => new MockFileData(string.Empty));
        if (workTree)
        {
            files[$"{Root}/.git"] = new MockDirectoryData();
        }

        var git = new CannedGit(new ChildProcessResult(0, string.Concat(listed.Select(static path => path + "\0"))));
        var discovery = new SpechtDiscovery(new MockFileSystem(files), git);

        // When
        var workItems = discovery.FindWorkItems(Root, [WorkItemGlob], ["node_modules"]);

        // Then
        (git.Calls.Count > 0).Should().Be(workTree, because);
        workItems.Should().Equal([".issue/0001-a.yml", "src/a/.issue/0002-b.yml"], because);
    }

    [Fact]
    public void AnExcludedDirectoryHoldingAWorkItem_WhenWorkItemsAreFoundByWalking_ShouldListNoneOfItsFilesAndNeverOpenIt()
    {
        // Given
        var fileSystem = new RecordingFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/.issue/0001-a.yml"] = new(string.Empty),
            [$"{Root}/src/obj/.issue/0002-b.yml"] = new(string.Empty),
            [$"{Root}/src/obj/x/.issue/0003-c.yml"] = new(string.Empty),
        });
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var workItems = discovery.FindWorkItems(Root, [WorkItemGlob], ["obj"]);

        // Then
        workItems.Should().Equal(".issue/0001-a.yml");
        fileSystem.Recording.Should().NotBeEmpty("the tree was walked");
        fileSystem.Recording.Select(listing => Relative(fileSystem, listing.Asked))
            .Should().NotContain(static path => path == "src/obj" || path.StartsWith("src/obj/", StringComparison.Ordinal));
        fileSystem.Recording.SelectMany(static listing => listing.Returned).Select(path => Relative(fileSystem, path))
            .Should().NotContain(static path => path.StartsWith("src/obj/", StringComparison.Ordinal));
    }

    [Fact]
    public void NoWorkItemGlobs_WhenWorkItemsAreFoundInAWorkTree_ShouldListNothingAndNeitherOpenADirectoryNorStartGit()
    {
        // Given
        var fileSystem = new RecordingFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/.git"] = new MockDirectoryData(),
            [$"{Root}/.issue/0001-a.yml"] = new(string.Empty),
        });
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var workItems = discovery.FindWorkItems(Root, [], ["obj"]);

        // Then
        workItems.Should().BeEmpty();
        fileSystem.Recording.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(WorkItemChildItems))]
    public void AFileAWorkItemGlobAndTheTaskShapeBothMatch_WhenChildItemsAreFound_ShouldListItAsAChildItemOnlyWhereNoWorkItemGlobMatchesIt(
        string because,
        string[] workItemGlobs,
        string[] expected)
    {
        // Given
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] = new("{}"),
            [$"{Root}/src/a/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/0001-01-first.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/0001-02-second.md"] = new(string.Empty),
        });
        var structure = EngineServices.Manifest(fileSystem, Root);
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());
        var specifications = discovery.FindSpecifications(Root, structure.Discovery);

        // When
        var items = discovery.FindChildItems(Root, specifications, structure.Discovery, structure.Identifiers["task"], workItemGlobs);

        // Then
        items.Should().Equal(expected, because);
    }

    private static string Relative(IFileSystem fileSystem, string path) =>
        fileSystem.Path.GetRelativePath(fileSystem.Path.GetFullPath(Root), fileSystem.Path.GetFullPath(path))
            .Replace(fileSystem.Path.DirectorySeparatorChar, '/') is var relative and not "." ? relative : string.Empty;

    private sealed class CannedGit(ChildProcessResult answer) : IChildProcess
    {
        public List<string> Calls { get; } = [];

        /// <inheritdoc />
        public ChildProcessResult? Run(string fileName, IReadOnlyList<string> arguments, string workingDirectory)
        {
            Calls.Add(fileName);
            return answer;
        }
    }

    private const string Root = "repo";

    private const string WorkItemGlob = "**/.issue/*.yml";
}

using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Discovery;
using Specht.Tests.Shared;

namespace Specht.Tests.Discovery;

/// <summary>
/// The record folders (<c>0001-F6</c> B-005, B-006, B-016 to B-020, B-024; item 0467), over the record folder values a
/// manifest pinned to <c>0.5.0</c> gives: a folder beside a specification of any layout whose name is a record folder name,
/// compared by text, found without starting git; a declared list of names alone; a repository-wide folder under an excluded
/// directory read at its exact path and nothing else under that directory listed; an exclusion naming the folder itself
/// holding; and a folder reached twice read once, with the repository-wide entry's record type. Its git command line, which
/// it leaves unchanged, is a row of <see cref="GitCommandLines"/>.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtDiscoveryRecordFoldersUnitTests
{
    [Theory]
    [InlineData("no .git at the root is outside a work tree", false)]
    [InlineData("a .git directory at the root is a work tree, and git is not asked for a record folder", true)]
    public void RecordFoldersBesideSpecificationsInEachLayout_WhenRecordFoldersAreFoundInEitherMode_ShouldFindEachByItsNameWithoutStartingGit(
        string because,
        bool workTree)
    {
        // Given
        var files = new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] = new("""{ "schemaVersion": "0.5.0" }"""),
            [$"{Root}/src/a/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/decisions/0001-a.md"] = new(string.Empty),
            [$"{Root}/epics/0001-epic/F1-x/spec.md"] = new(string.Empty),
            [$"{Root}/epics/0001-epic/F1-x/decisions/0001-b.md"] = new(string.Empty),
        };
        if (workTree)
        {
            files[$"{Root}/.git"] = new MockDirectoryData();
        }

        var fileSystem = new MockFileSystem(files);
        var folders = EngineServices.Manifest(fileSystem, Root).RecordFolders!;
        SpechtLocation[] specifications =
        [
            new SpechtLocationFixture().WithRelativePath("src/a/.spec/README.md").WithDirectory("src/a/.spec"),
            new SpechtLocationFixture()
                .WithRelativePath("epics/0001-epic/F1-x/spec.md")
                .WithLayout(new SpechtLayout("epics", "epics/**/spec.md"))
                .WithDirectory("epics/0001-epic/F1-x"),
        ];
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.FindRecordFolders(Root, specifications, folders.Names, folders.Roots, ["/.spec"]);

        // Then
        found.Select(static folder => folder.Path).Should().Equal(["epics/0001-epic/F1-x/decisions", "src/a/.spec/decisions"], because);
    }

    [Fact]
    public void AFolderNamedLikeARecordFolderInAnotherCase_WhenRecordFoldersAreFound_ShouldNotFindIt()
    {
        // Given
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] = new("""{ "schemaVersion": "0.5.0" }"""),
            [$"{Root}/src/a/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/Decisions/0001-a.md"] = new(string.Empty),
            [$"{Root}/src/b/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/b/.spec/decisions/0001-b.md"] = new(string.Empty),
        });
        var folders = EngineServices.Manifest(fileSystem, Root).RecordFolders!;
        SpechtLocation[] specifications =
        [
            new SpechtLocationFixture().WithRelativePath("src/a/.spec/README.md").WithDirectory("src/a/.spec"),
            new SpechtLocationFixture().WithRelativePath("src/b/.spec/README.md").WithDirectory("src/b/.spec"),
        ];
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.FindRecordFolders(Root, specifications, folders.Names, folders.Roots, ["/.spec"]);

        // Then
        found.Select(static folder => folder.Path).Should().Equal("src/b/.spec/decisions");
    }

    [Fact]
    public void DeclaredRecordFolderNames_WhenRecordFoldersAreFound_ShouldFindFoldersByThoseNamesAloneAndNotByADefaultNameLeftOut()
    {
        // Given
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] =
                new("""{ "schemaVersion": "0.5.0", "recordFolders": [{ "name": "rulings", "type": "decision" }] }"""),
            [$"{Root}/src/a/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/rulings/0001-a.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/decisions/0001-b.md"] = new(string.Empty),
        });
        var folders = EngineServices.Manifest(fileSystem, Root).RecordFolders!;
        SpechtLocation specification = new SpechtLocationFixture().WithRelativePath("src/a/.spec/README.md").WithDirectory("src/a/.spec");
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.FindRecordFolders(Root, [specification], folders.Names, folders.Roots, ["/.spec"]);

        // Then
        found.Select(static folder => folder.Path).Should().Equal("src/a/.spec/rulings");
    }

    [Theory]
    [ClassData(typeof(RepositoryWideRecordFolderExclusions))]
    public void ARepositoryWideRecordFolderUnderAnExcludedDirectory_WhenRecordFoldersAreFound_ShouldReadTheFilesDirectlyInItAndNothingElseUnderIt(
        string because,
        string exclusion,
        bool workTree)
    {
        // Given
        var files = new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] =
                new($$"""{ "schemaVersion": "0.5.0", "exclusions": ["{{exclusion}}"], "rootRecordFolders": [".spec/adr"] }"""),
            [$"{Root}/.spec/adr/0001-a.md"] = new(string.Empty),
            [$"{Root}/.spec/adr/sub/0002-b.md"] = new(string.Empty),
            [$"{Root}/.spec/templates/t.md"] = new(string.Empty),
        };
        if (workTree)
        {
            files[$"{Root}/.git"] = new MockDirectoryData();
        }

        var fileSystem = new RecordingFileSystem(files);
        var structure = EngineServices.Manifest(fileSystem, Root);
        var folders = structure.RecordFolders!;
        fileSystem.Recording.Clear();
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.FindRecordFolders(Root, [], folders.Names, folders.Roots, structure.Discovery.Exclusions);

        // Then
        structure.Discovery.Exclusions.Should().Equal([exclusion], because);
        found.Should().ContainSingle(because).Which.Should().BeEquivalentTo(
            new SpechtRecordFolderFiles(".spec/adr", "adr", [".spec/adr/0001-a.md"]),
            static options => options.WithStrictOrdering(),
            because);
        fileSystem.Recording.Select(listing => Relative(fileSystem, listing.Asked))
            .Where(static path => path == ".spec" || path.StartsWith(".spec/", StringComparison.Ordinal))
            .Should().Equal([".spec/adr"], because);
        fileSystem.Recording.SelectMany(static listing => listing.Returned).Select(path => Relative(fileSystem, path))
            .Where(static path => path.StartsWith(".spec/", StringComparison.Ordinal))
            .Should().Equal([".spec/adr/0001-a.md"], because);
    }

    [Theory]
    [ClassData(typeof(ExcludedRecordFolders))]
    public void AnExclusionNamingARecordFolder_WhenRecordFoldersAreFound_ShouldReadNoFileFromThatFolderAndFindTheOthers(
        string because,
        string exclusion,
        string excluded,
        string[] expected)
    {
        // Given
        var fileSystem = new RecordingFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] = new($$"""{ "schemaVersion": "0.5.0", "exclusions": ["{{exclusion}}"] }"""),
            [$"{Root}/.spec/adr/0001-a.md"] = new(string.Empty),
            [$"{Root}/.spec/lessons/0001-l.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/decisions/0001-d.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/lessons/0001-x.md"] = new(string.Empty),
        });
        var structure = EngineServices.Manifest(fileSystem, Root);
        var folders = structure.RecordFolders!;
        SpechtLocation specification = new SpechtLocationFixture().WithRelativePath("src/a/.spec/README.md").WithDirectory("src/a/.spec");
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.FindRecordFolders(Root, [specification], folders.Names, folders.Roots, structure.Discovery.Exclusions);

        // Then
        found.Select(static folder => folder.Path).Should().Equal(expected, because);
        fileSystem.Recording.SelectMany(static listing => listing.Returned).Select(path => Relative(fileSystem, path))
            .Should().NotContain(path => path.StartsWith(excluded + "/", StringComparison.Ordinal), because);
    }

    [Fact]
    public void ARecordFolderBesideASpecificationThatTheManifestAlsoNamesRepositoryWide_WhenRecordFoldersAreFound_ShouldFindItOnce()
    {
        // Given
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] = new(
                """{ "schemaVersion": "0.5.0", "rootRecordFolders": [{ "name": "src/a/.spec/decisions", "type": "decision" }] }"""),
            [$"{Root}/src/a/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/decisions/0001-a.md"] = new(string.Empty),
        });
        var folders = EngineServices.Manifest(fileSystem, Root).RecordFolders!;
        SpechtLocation specification = new SpechtLocationFixture().WithRelativePath("src/a/.spec/README.md").WithDirectory("src/a/.spec");
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.FindRecordFolders(Root, [specification], folders.Names, folders.Roots, ["/.spec"]);

        // Then
        found.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new SpechtRecordFolderFiles("src/a/.spec/decisions", "decision", ["src/a/.spec/decisions/0001-a.md"]),
            static options => options.WithStrictOrdering());
    }

    [Fact]
    public void ARecordFolderReachedTwiceWithTwoRecordTypes_WhenRecordFoldersAreFound_ShouldGiveItTheRecordTypeTheRepositoryWideEntryDeclares()
    {
        // Given
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [$"{Root}/{SpechtTree.ManifestPath}"] = new(
                """{ "schemaVersion": "0.5.0", "rootRecordFolders": [{ "name": "src/a/.spec/decisions", "type": "adr" }] }"""),
            [$"{Root}/src/a/.spec/README.md"] = new(string.Empty),
            [$"{Root}/src/a/.spec/decisions/0001-a.md"] = new(string.Empty),
        });
        var folders = EngineServices.Manifest(fileSystem, Root).RecordFolders!;
        SpechtLocation specification = new SpechtLocationFixture().WithRelativePath("src/a/.spec/README.md").WithDirectory("src/a/.spec");
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.FindRecordFolders(Root, [specification], folders.Names, folders.Roots, ["/.spec"]);

        // Then
        folders.Names.Should().ContainSingle(static name => name.Path == "decisions").Which.Type.Should().Be("decision");
        found.Should().ContainSingle().Which.Should().Match<SpechtRecordFolderFiles>(static folder =>
            folder.Path == "src/a/.spec/decisions" && folder.Type == "adr");
    }

    private static string Relative(IFileSystem fileSystem, string path) =>
        fileSystem.Path.GetRelativePath(fileSystem.Path.GetFullPath(Root), fileSystem.Path.GetFullPath(path))
            .Replace(fileSystem.Path.DirectorySeparatorChar, '/') is var relative and not "." ? relative : string.Empty;

    private const string Root = "repo";
}

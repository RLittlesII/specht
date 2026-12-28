using AwesomeAssertions;
using Specht.Mcp.Features.PinnedTool;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds where the host finds the programs it starts, over folders on disk (0132-F3 B-062): its own folder, then the folders the path
/// lists by full path, in order, and nowhere else. No program is started.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class ProgramLookupIntegrationTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Fact]
    public void AProgramInTheOwnFolderAndOnThePath_WhenItIsLookedFor_ShouldGiveTheOwnFoldersOne()
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.Own).WithPlace(ProgramFoldersFixture.First);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithOwnFolder(Path.Combine(tree.Root, ProgramFoldersFixture.Own))
            .WithPath(Path.Combine(tree.Root, ProgramFoldersFixture.First));

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        Path.GetDirectoryName(found).Should().Be(Path.Combine(tree.Root, ProgramFoldersFixture.Own));
    }

    [Fact]
    public void AProgramInTwoFoldersOfThePath_WhenItIsLookedFor_ShouldGiveTheFirstFoldersOne()
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.First).WithPlace(ProgramFoldersFixture.Second);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithOwnFolder(Path.Combine(tree.Root, ProgramFoldersFixture.Own))
            .WithPath(Path.Combine(tree.Root, ProgramFoldersFixture.Second), Path.Combine(tree.Root, ProgramFoldersFixture.First));

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        Path.GetDirectoryName(found).Should().Be(Path.Combine(tree.Root, ProgramFoldersFixture.Second));
    }

    [Fact(Skip = "A relative path cannot reach another Windows drive.", SkipWhen = nameof(IsWindows))]
    public void AProgramInARelativeFolderOfThePath_WhenItIsLookedFor_ShouldGiveTheOneOfTheFolderNamedInFull()
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.First).WithPlace(ProgramFoldersFixture.Second);
        ProgramLookup programs = new ProgramLookupFixture().WithPath(
            Path.GetRelativePath(Environment.CurrentDirectory, Path.Combine(tree.Root, ProgramFoldersFixture.First)),
            Path.Combine(tree.Root, ProgramFoldersFixture.Second));

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        found.Should().Be(Path.Combine(tree.Root, ProgramFoldersFixture.Second, ProgramFoldersFixture.Name));
    }

    [Theory(Skip = "A relative path cannot reach another Windows drive.", SkipWhen = nameof(IsWindows))]
    [InlineData("")]
    [InlineData(".")]
    public void AProgramReachedOnlyFromTheCurrentDirectory_WhenItIsLookedFor_ShouldGiveNothing(string entry)
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.First);
        var name = Path.GetRelativePath(
            Environment.CurrentDirectory,
            Path.Combine(tree.Root, ProgramFoldersFixture.First, ProgramFoldersFixture.Name));
        ProgramLookup programs = new ProgramLookupFixture().WithPath(entry, Path.Combine(tree.Root, ProgramFoldersFixture.Second));

        // When
        var found = programs.Find(name);

        // Then
        found.Should().BeNull();
    }

    [Theory(Skip = "Windows files have no Unix mode.", SkipWhen = nameof(IsWindows))]
    [InlineData(ProgramPlace.Folder)]
    [InlineData(ProgramPlace.FileNobodyMayExecute)]
    [InlineData(ProgramPlace.LinkToNothing)]
    public void ANameThatIsNoProgramInAnEarlierFolder_WhenTheProgramIsLookedFor_ShouldGiveTheLaterFoldersProgram(ProgramPlace place)
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.First, place).WithPlace(ProgramFoldersFixture.Second);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithPath(Path.Combine(tree.Root, ProgramFoldersFixture.First), Path.Combine(tree.Root, ProgramFoldersFixture.Second));

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        found.Should().Be(Path.Combine(tree.Root, ProgramFoldersFixture.Second, ProgramFoldersFixture.Name));
    }

    [Fact(Skip = "Windows needs a privilege to create a link.", SkipWhen = nameof(IsWindows))]
    public void ALinkToAProgram_WhenTheProgramIsLookedFor_ShouldGiveTheLink()
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.First, ProgramPlace.LinkToAProgram);
        ProgramLookup programs = new ProgramLookupFixture().WithPath(Path.Combine(tree.Root, ProgramFoldersFixture.First));

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        found.Should().Be(Path.Combine(tree.Root, ProgramFoldersFixture.First, ProgramFoldersFixture.Name));
    }

    [Fact]
    public void AProgramInTheOwnFolder_WhenThereIsNoPath_ShouldBeFound()
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.Own);
        ProgramLookup programs = new ProgramLookupFixture().WithOwnFolder(Path.Combine(tree.Root, ProgramFoldersFixture.Own));

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        Path.GetDirectoryName(found).Should().Be(Path.Combine(tree.Root, ProgramFoldersFixture.Own));
    }

    [Fact]
    public void FoldersWithoutTheProgram_WhenItIsLookedFor_ShouldGiveNothing()
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture();
        ProgramLookup programs = new ProgramLookupFixture()
            .WithOwnFolder(Path.Combine(tree.Root, ProgramFoldersFixture.Own))
            .WithPath(Path.Combine(tree.Root, ProgramFoldersFixture.First), Path.Combine(tree.Root, "missing"));

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        found.Should().BeNull();
    }

    [Fact]
    public void NoOwnFolderAndNoPath_WhenAProgramIsLookedFor_ShouldGiveNothing()
    {
        // Given
        ProgramLookup programs = new ProgramLookupFixture();

        // When
        var found = programs.Find(ProgramFoldersFixture.Name);

        // Then
        found.Should().BeNull();
    }

    [Theory(Skip = "The Unix file has no extension.", SkipWhen = nameof(IsWindows))]
    [InlineData(ProgramFoldersFixture.First, true)]
    [InlineData(ProgramFoldersFixture.Second, false)]
    public void AFullPath_WhenItIsLookedFor_ShouldBeGivenOnlyWhenTheProgramExists(string folder, bool exists)
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture().WithPlace(ProgramFoldersFixture.First);
        ProgramLookup programs = new ProgramLookupFixture().WithPath(Path.Combine(tree.Root, ProgramFoldersFixture.First));
        var name = Path.Combine(tree.Root, folder, ProgramFoldersFixture.Name);

        // When
        var found = programs.Find(name);

        // Then
        found.Should().Be(exists ? name : null);
    }
}

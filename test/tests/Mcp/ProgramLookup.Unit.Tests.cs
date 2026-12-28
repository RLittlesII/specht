using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds where the host finds the programs it starts (0132-F3 B-062): its own folder, then the folders the path lists by full path, in
/// order, and nowhere else. The files are in memory.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class ProgramLookupUnitTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Fact]
    public void AProgramInTheOwnFolderAndOnThePath_WhenItIsLookedFor_ShouldGiveTheOwnFoldersOne()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture()
            .WithProgram(_own)
            .WithProgram(_first);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithFiles(files)
            .WithOwnFolder(_own)
            .WithPath(_first);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().Be(Path.Combine(_own, _fileName));
    }

    [Fact]
    public void AProgramInTwoFoldersOfThePath_WhenItIsLookedFor_ShouldGiveTheFirstListedFoldersOne()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture()
            .WithProgram(_first)
            .WithProgram(_second);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithFiles(files)
            .WithOwnFolder(_own)
            .WithPath(_second, _first);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().Be(Path.Combine(_second, _fileName));
    }

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("relative")]
    public void AProgramAnEarlierEntryReachesFromTheCurrentDirectory_WhenItIsLookedFor_ShouldGiveTheOneOfTheFolderNamedInFull(string entry)
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture().WithProgram(entry).WithProgram(_second);
        ProgramLookup programs = new ProgramLookupFixture().WithFiles(files).WithPath(entry, _second);
        files.File.Exists(Path.Combine(entry, _fileName)).Should().BeTrue();

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().Be(Path.Combine(_second, _fileName));
    }

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("relative")]
    public void AProgramReachedOnlyFromTheCurrentDirectory_WhenItIsLookedFor_ShouldGiveNothing(string entry)
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture().WithProgram(entry);
        ProgramLookup programs = new ProgramLookupFixture().WithFiles(files).WithPath(entry);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().BeNull();
    }

    [Fact]
    public void ANameWithAFolderPart_WhenItIsLookedFor_ShouldGiveNothing()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture().WithProgram(Path.Combine(_first, "nested"));
        ProgramLookup programs = new ProgramLookupFixture().WithFiles(files).WithPath(_first);

        // When
        var found = programs.Find(Path.Combine("nested", ProgramFilesFixture.Name));

        // Then
        found.Should().BeNull();
    }

    [Fact]
    public void AFolderOfTheProgramsNameInAnEarlierFolder_WhenItIsLookedFor_ShouldGiveTheLaterFoldersProgram()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture()
            .WithFolderOfTheName(_first)
            .WithProgram(_second);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithFiles(files)
            .WithPath(_first, _second);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().Be(Path.Combine(_second, _fileName));
    }

    [Fact(Skip = "Windows files have no Unix mode.", SkipWhen = nameof(IsWindows))]
    public void AFileNobodyMayExecuteInAnEarlierFolder_WhenItIsLookedFor_ShouldGiveTheLaterFoldersProgram()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture()
            .WithFileNobodyMayExecute(_first)
            .WithProgram(_second);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithFiles(files)
            .WithPath(_first, _second);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().Be(Path.Combine(_second, _fileName));
    }

    [Theory(Skip = "Windows files have no Unix mode.", SkipWhen = nameof(IsWindows))]
    [InlineData(typeof(FileNotFoundException))]
    [InlineData(typeof(UnauthorizedAccessException))]
    public void AFileThatCannotBeRead_WhenItIsLookedFor_ShouldGiveNothing(Type refusal)
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture()
            .WithProgram(_first)
            .WithRefusal((Exception) Activator.CreateInstance(refusal)!);
        ProgramLookup programs = new ProgramLookupFixture().WithFiles(files).WithPath(_first);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().BeNull();
    }

    [Fact]
    public void AProgramInTheOwnFolder_WhenThereIsNoPath_ShouldBeFound()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture().WithProgram(_own);
        ProgramLookup programs = new ProgramLookupFixture().WithFiles(files).WithOwnFolder(_own);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().Be(Path.Combine(_own, _fileName));
    }

    [Fact]
    public void FoldersWithoutTheProgram_WhenItIsLookedFor_ShouldGiveNothing()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture().WithProgram(_unlisted);
        ProgramLookup programs = new ProgramLookupFixture()
            .WithFiles(files)
            .WithOwnFolder(_own)
            .WithPath(_first, _second);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().BeNull();
    }

    [Fact]
    public void NoOwnFolderAndNoPath_WhenAProgramIsLookedFor_ShouldGiveNothing()
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture().WithProgram(string.Empty);
        ProgramLookup programs = new ProgramLookupFixture().WithFiles(files);

        // When
        var found = programs.Find(ProgramFilesFixture.Name);

        // Then
        found.Should().BeNull();
    }

    [Theory]
    [InlineData("first", true)]
    [InlineData("second", false)]
    public void AFullPath_WhenItIsLookedFor_ShouldBeGivenOnlyWhenTheProgramExists(string folder, bool exists)
    {
        // Given
        MockFileSystem files = new ProgramFilesFixture().WithProgram(_first);
        ProgramLookup programs = new ProgramLookupFixture().WithFiles(files).WithPath(_first);
        var name = Path.Combine(folder == "first" ? _first : _second, _fileName);

        // When
        var found = programs.Find(name);

        // Then
        found.Should().Be(exists ? name : null);
    }

    private readonly string _fileName = OperatingSystem.IsWindows() ? ProgramFilesFixture.Name + ".exe" : ProgramFilesFixture.Name;

    private readonly string _own = Path.GetFullPath("/programs/own");

    private readonly string _first = Path.GetFullPath("/programs/first");

    private readonly string _second = Path.GetFullPath("/programs/second");

    private readonly string _unlisted = Path.GetFullPath("/programs/unlisted");
}

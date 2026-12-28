using AwesomeAssertions;
using Specht.Mcp.Features.PinnedTool;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds that links and execute bits on a real disk decide what counts as a program (0132-F3 B-062). The order of the folders and what
/// is passed over are <see cref="ProgramLookupUnitTests"/>'s. No program is started.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class ProgramLookupIntegrationTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Theory(Skip = "Windows files have no Unix mode.", SkipWhen = nameof(IsWindows))]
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
}

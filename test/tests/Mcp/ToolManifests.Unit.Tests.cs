using AwesomeAssertions;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds which package the command <c>specht</c> resolves to, over manifests in memory and no process (0132-F3 A-2, B-017, B-057): the
/// first entry, from the folder up, that is the pinned package or declares the command must be both.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class ToolManifestsUnitTests
{
    [Theory]
    [ClassData(typeof(ManifestsWhereSpechtIsThePins))]
    public void ManifestsWhereThePinSuppliesTheCommand_WhenRead_ShouldSayTheCommandIsThePins(string shown, string[] files)
    {
        // Given
        ToolManifests manifests = new ToolManifestsFixture().WithFiles(new ScriptedManifestFilesFixture().WithFiles(files));

        // When
        var isThePins = manifests.SpechtIsThePins(Path.GetFullPath("outer/middle/inner"));

        // Then
        isThePins.Should().BeTrue(shown);
    }

    [Theory]
    [ClassData(typeof(ManifestsWhereSpechtIsNotThePins))]
    public void ManifestsWhereThePinDoesNotSupplyTheCommand_WhenRead_ShouldNotSayTheCommandIsThePins(string shown, string[] files)
    {
        // Given
        ToolManifests manifests = new ToolManifestsFixture().WithFiles(new ScriptedManifestFilesFixture().WithFiles(files));

        // When
        var isThePins = manifests.SpechtIsThePins(Path.GetFullPath("outer/middle/inner"));

        // Then
        isThePins.Should().BeFalse(shown);
    }
}

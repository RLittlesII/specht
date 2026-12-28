using AwesomeAssertions;
using Specht.Mcp.Features.PinnedTool;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>Holds what the disk's manifests read as (0132-F3 B-057): a missing file is none, and one that cannot be read is an error and not none.</summary>
[Trait("Tier", "Integration")]
public sealed class SystemManifestFilesIntegrationTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Theory]
    [InlineData("dotnet-tools.json")]
    [InlineData("missing/dotnet-tools.json")]
    public void AFileThatDoesNotExist_WhenRead_ShouldGiveNothing(string path)
    {
        // Given
        using var tree = new SpechtTree();

        // When
        var text = new SystemManifestFiles().Read(Path.Combine(tree.Root, path));

        // Then
        text.Should().BeNull();
    }

    [Fact]
    public void AFileThatExists_WhenRead_ShouldGiveItsText()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw("dotnet-tools.json", "{\"version\":1}");

        // When
        var text = new SystemManifestFiles().Read(Path.Combine(tree.Root, "dotnet-tools.json"));

        // Then
        text.Should().Be("{\"version\":1}");
    }

    [Fact(Skip = "Windows files have no Unix mode.", SkipWhen = nameof(IsWindows))]
    public void AFileThatMayNotBeRead_WhenRead_ShouldThrowAndNotGiveNothing()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw("dotnet-tools.json", "{\"version\":1}");
        var path = Path.Combine(tree.Root, "dotnet-tools.json");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(path, UnixFileMode.None);
        }

        // When
        var read = () => new SystemManifestFiles().Read(path);

        // Then
        read.Should().Throw<UnauthorizedAccessException>();
    }
}

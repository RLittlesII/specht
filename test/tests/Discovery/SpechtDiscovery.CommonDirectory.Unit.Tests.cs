using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Discovery;

namespace Specht.Tests.Discovery;

/// <summary>
/// The git common directory a root lies in, the directory every worktree of its clone shares (<c>0001-F19</c> B-081, B-086,
/// B-102; A-10, C-22; item <c>0499</c>), read from the files alone: no process is started. Real worktrees are
/// <see cref="SpechtDiscoveryCommonDirectoryIntegrationTests"/>'s.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtDiscoveryCommonDirectoryUnitTests
{
    [Theory]
    [ClassData(typeof(GitCommonDirectories))]
    public void ARootInsideOrOutsideAClone_WhenItsCommonDirectoryIsFound_ShouldBeTheOneItsWorktreesShareOrNothing(
        string because, string root, string[] directories, string[] files, string? common)
    {
        // Given
        var fileSystem = new MockFileSystem();
        var here = fileSystem.Path.GetFullPath(".");
        fileSystem.AddDirectory(root);
        foreach (var directory in directories)
        {
            fileSystem.AddDirectory(directory);
        }

        foreach (var file in files.Select(static file => file.Split('|')))
        {
            fileSystem.AddFile(file[0], new MockFileData(file[1].Replace("{here}", here.TrimEnd('/', '\\'), StringComparison.Ordinal)));
        }

        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.CommonDirectoryOf(fileSystem.Path.GetFullPath(root));

        // Then
        (found is null ? null : fileSystem.Path.GetFullPath(found)).Should().Be(common is null ? null : fileSystem.Path.GetFullPath(common), because);
    }

    [Theory]
    [InlineData("linked/.git")]
    [InlineData("repo/.git/worktrees/linked/commondir")]
    public void AWorktreeWhosePointerCannotBeRead_WhenItsCommonDirectoryIsFound_ShouldBeNothing(string unreadable)
    {
        // Given
        var fileSystem = new MockFileSystem();
        fileSystem.AddDirectory("repo/.git/objects");
        fileSystem.AddFile("linked/.git", new MockFileData("gitdir: ../repo/.git/worktrees/linked\n"));
        fileSystem.AddFile("repo/.git/worktrees/linked/commondir", new MockFileData("../..\n"));
        fileSystem.GetFile(unreadable).AllowedFileShare = FileShare.None;
        var discovery = new SpechtDiscovery(fileSystem, new UnexpectedChildProcess());

        // When
        var found = discovery.CommonDirectoryOf(fileSystem.Path.GetFullPath("linked"));

        // Then
        found.Should().BeNull();
    }
}

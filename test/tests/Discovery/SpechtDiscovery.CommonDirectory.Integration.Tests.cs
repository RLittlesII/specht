using System.IO.Abstractions;
using AwesomeAssertions;
using Specht.Discovery;
using Specht.Tests.Shared;

namespace Specht.Tests.Discovery;

/// <summary>
/// The git common directory over the files git itself writes for a linked worktree and a clone (<c>0001-F19</c> B-081, B-086;
/// A-10; item <c>0499</c>). Git may spell a temporary directory by another path than the test does, so two directories are the
/// same when a file written in one is there in the other. A pointer that is no path is read here, since the mocked file system does
/// not refuse one.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class SpechtDiscoveryCommonDirectoryIntegrationTests
{
    [Fact]
    public void AWorktreeGitAddedAndACloneGitMade_WhenEachCommonDirectoryIsFound_ShouldBeSharedByTheWorktreesAndNotByTheClone()
    {
        // Given
        using var tree = new SpechtTree(["main"]);
        LocalGit.InitCommitted(tree.Root);
        LocalGit.Run(tree.Root, "worktree", "add", "--quiet", "../linked");
        LocalGit.Run(tree.Root, "clone", "--quiet", ".", "../clone");
        var discovery = new SpechtDiscovery(new FileSystem(), new UnexpectedChildProcess());

        // When
        var main = discovery.CommonDirectoryOf(tree.Root);
        var linked = discovery.CommonDirectoryOf(Path.GetFullPath(Path.Combine(tree.Root, "..", "linked", SpechtTree.ConfigurationFolder)));
        var clone = discovery.CommonDirectoryOf(Path.GetFullPath(Path.Combine(tree.Root, "..", "clone")));

        // Then
        main.Should().NotBeNull();
        linked.Should().NotBeNull();
        clone.Should().NotBeNull();
        File.WriteAllText(Path.Combine(main!, "shared"), string.Empty);
        File.Exists(Path.Combine(linked!, "shared")).Should().BeTrue();
        File.Exists(Path.Combine(clone!, "shared")).Should().BeFalse();
    }

    [Theory]
    [InlineData("gitdir: ../\0\n", "../..\n")]
    [InlineData("gitdir: ../main/.git/worktrees/linked\n", "../\0\n")]
    public void AWorktreeWhosePointerIsNoPath_WhenItsCommonDirectoryIsFound_ShouldBeNothing(string pointer, string common)
    {
        // Given
        using var tree = new SpechtTree(["main"]);
        tree.WriteRaw(".git/objects/kept", string.Empty);
        tree.WriteRaw(".git/worktrees/linked/commondir", common);
        tree.WriteRaw("../linked/.git", pointer);
        var discovery = new SpechtDiscovery(new FileSystem(), new UnexpectedChildProcess());

        // When
        var found = discovery.CommonDirectoryOf(Path.GetFullPath(Path.Combine(tree.Root, "..", "linked")));

        // Then
        found.Should().BeNull();
    }
}

using System.Globalization;
using AwesomeAssertions;
using Specht.Acceptance;
using Specht.Tests.Discovery;
using Specht.Tests.Shared;

namespace Specht.Tests.Mint;

/// <summary>
/// The built tool's <c>mint</c> command for a type opted in to <c>sequence</c> (<c>0001-F19</c> B-081, B-084 to B-086, B-103,
/// B-123, B-124; C-1, C-10, C-22, C-23; item <c>0499</c>), as processes over worktrees and clones git itself makes in a temporary
/// tree. Requests started together prove no two share a number; that the state is held while a request mints is
/// <c>SequenceStateStoreUnitTests</c>'s certain proof.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class MintCommandSequenceIntegrationTests
{
    [Fact]
    public async Task TwoWorktreesOfOneClone_WhenManyAdrNumbersAreRequestedInEachAtOnce_ShouldPrintEachNumberOnceWithNoGapAndReserveTheHighest()
    {
        // Given
        using var tree = new SpechtTree(["main"]);
        tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": { "strategy": "sequence" } } } }""");
        LocalGit.InitCommitted(tree.Root);
        LocalGit.Run(tree.Root, "worktree", "add", "--quiet", "../linked");
        string[] roots = [tree.Root, Path.GetFullPath(Path.Combine(tree.Root, "..", "linked"))];

        // When
        var requests = await Task.WhenAll(Enumerable.Range(0, 16).Select(
            request => Task.Run(() => AcceptanceTool.Launch(roots[request % 2], "mint", "adr", "--root", "."), TestContext.Current.CancellationToken)));

        // Then
        requests.Should().OnlyContain(static request => request.ExitCode == 0, string.Concat(requests.Select(static request => request.Stderr)));
        requests.Select(static request => request.Stdout.Trim())
            .Should().BeEquivalentTo(Enumerable.Range(1, 16).Select(static number => number.ToString("D4", CultureInfo.InvariantCulture)));
        File.ReadAllText(Path.Combine(tree.Root, ".git/specht/sequence/adr")).Trim().Should().Be("16");
    }

    [Fact]
    public void ANumberGivenInAWorktreeSinceRemoved_WhenRequestedInTheCloneAndInAnother_ShouldBeGivenAgainInTheOtherAlone()
    {
        // Given
        using var tree = new SpechtTree(["main"]);
        tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": { "strategy": "sequence" } } } }""");
        LocalGit.InitCommitted(tree.Root);
        LocalGit.Run(tree.Root, "worktree", "add", "--quiet", "../linked");
        LocalGit.Run(tree.Root, "clone", "--quiet", ".", "../clone");
        var (abandoned, abandonedStderr, _) = AcceptanceTool.Launch(Path.GetFullPath(Path.Combine(tree.Root, "..", "linked")), "mint", "adr", "--root", ".");
        LocalGit.Run(tree.Root, "worktree", "remove", "--force", "../linked");

        // When
        var (next, nextStderr, _) = AcceptanceTool.Launch(tree.Root, "mint", "adr", "--root", ".");
        var (other, otherStderr, _) = AcceptanceTool.Launch(Path.GetFullPath(Path.Combine(tree.Root, "..", "clone")), "mint", "adr", "--root", ".");

        // Then
        abandoned.Trim().Should().Be("0001", abandonedStderr);
        next.Trim().Should().Be("0002", nextStderr);
        other.Trim().Should().Be("0001", otherStderr);
    }

    [Fact]
    public void ALinkedWorktree_WhenAnAdrNumberIsRequested_ShouldWriteInTheSharedGitDirectoryAloneWhereGitTracksNothing()
    {
        // Given
        using var tree = new SpechtTree(["main"]);
        tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": { "strategy": "sequence" } } } }""");
        LocalGit.InitCommitted(tree.Root);
        LocalGit.Run(tree.Root, "worktree", "add", "--quiet", "../linked");
        var both = Path.GetFullPath(Path.Combine(tree.Root, ".."));
        var before = AcceptanceTool.Snapshot(both);

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(Path.Combine(both, "linked"), "mint", "adr", "--root", ".");

        // Then
        Stdout.Trim().Should().Be("0001", Stderr);
        var after = AcceptanceTool.Snapshot(both);
        after.Except(before).Select(static file => file.Key)
            .Should().Contain("main/.git/specht/sequence/adr")
            .And.OnlyContain(static path => path.StartsWith("main/.git/specht/sequence/", StringComparison.Ordinal));
        before.Keys.Except(after.Keys).Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(SequenceRequestFolds))]
    public void ASequenceRequestThatGivesNoNumber_WhenItEnds_ShouldPrintNothingSayWhyWithNoAbsolutePathAndExitAsThatReasonDoes(
        string mint, string type, string? feature, bool repository, string? state, int exit)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(SpechtTree.ManifestPath, $$"""{ "schemaVersion": "0.5.1", "ids": { "{{type}}": { "mint": {{mint}} } } }""");
        tree.WriteCoLocatedFeature("features/one", "0001", "F1");
        if (repository)
        {
            LocalGit.InitCommitted(tree.Root);
        }

        if (state is not null)
        {
            tree.WriteRaw(".git/specht/sequence/adr", state);
        }

        string[] named = feature is null ? [] : ["--feature", feature];

        // When
        var (Stdout, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, ["mint", type, .. named, "--root", "."]);

        // Then
        ExitCode.Should().Be(exit, Stderr);
        Stdout.Should().BeEmpty();
        Stderr.Should().StartWith("specht: ").And.NotContain(Path.GetFileName(tree.Root));
        var path = Path.Combine(tree.Root, ".git/specht/sequence/adr");
        (File.Exists(path) ? File.ReadAllText(path) : null).Should().Be(state);
    }
}

using AwesomeAssertions;

namespace Specht.Build.Tests;

/// <summary>The second check over a pull request's merge tree, computed by git (0055-F2 B-017, B-019, B-021, B-023, B-024, C-8).</summary>
[Trait("Tier", "Integration")]
public sealed class MergeTreeCheckIntegrationTests
{
    [Fact]
    public async Task ABranchThatMergesCleanlyWithMain_WhenRun_ShouldCheckOnceATreeOutsideTheRepositoryHoldingBothSides()
    {
        // Given
        using var repository = new MergeTreeRepository();
        await repository.Initialize();
        var trees = new List<string>();
        var holdsBothSides = false;
        var reports = new List<string>();
        var check = new MergeTreeCheck(repository.Root, tree =>
        {
            trees.Add(tree);
            holdsBothSides = File.Exists(Path.Combine(tree, "main.md"))
                && File.Exists(Path.Combine(tree, "docs", "branch.md"))
                && File.ReadAllText(Path.Combine(tree, "base.md")) == "main\n";
            return Task.FromResult(0);
        }, reports.Add);

        // When
        var result = await check.RunAsync("main", "branch");

        // Then
        result.Should().Be(0);
        trees.Should().ContainSingle();
        holdsBothSides.Should().BeTrue();
        Path.GetFullPath(trees[0]).Should().NotStartWith(repository.Root);
        reports.Should().BeEmpty();
    }

    [Fact]
    public async Task AMergeTree_WhenChecked_ShouldHandTheCheckerTheTreesTopSoEveryPathIsTheRepositoryPath()
    {
        // Given
        using var repository = new MergeTreeRepository();
        await repository.Initialize();
        var relative = string.Empty;
        var check = new MergeTreeCheck(repository.Root, tree =>
        {
            var file = Directory.GetFiles(tree, "branch.md", SearchOption.AllDirectories).Single();
            relative = Path.GetRelativePath(tree, file).Replace(Path.DirectorySeparatorChar, '/');
            return Task.FromResult(0);
        }, static _ => { });

        // When
        await check.RunAsync("main", "branch");

        // Then
        relative.Should().Be("docs/branch.md");
    }

    [Fact]
    public async Task AMergeTreeTheCheckerFails_WhenRun_ShouldReturnTheCheckersCodeUnchanged()
    {
        // Given
        using var repository = new MergeTreeRepository();
        await repository.Initialize();
        var check = new MergeTreeCheck(repository.Root, static _ => Task.FromResult(1), static _ => { });

        // When
        var result = await check.RunAsync("main", "branch");

        // Then
        result.Should().Be(1);
    }

    [Theory]
    [ClassData(typeof(UncomputableMerges))]
    public async Task AMergeThatCannotBeComputed_WhenRun_ShouldReportThatNoMergeTreeWasCheckedInPlaceOfAVerdict(string head)
    {
        // Given
        using var repository = new MergeTreeRepository();
        await repository.Initialize();
        var checks = 0;
        var reports = new List<string>();
        var check = new MergeTreeCheck(repository.Root, _ =>
        {
            checks++;
            return Task.FromResult(0);
        }, reports.Add);

        // When
        await check.RunAsync("main", head);

        // Then
        checks.Should().Be(0);
        reports.Should().ContainSingle().Which.Should().Contain("No merge tree was checked").And.NotContain("file=");
    }

    [Theory]
    [ClassData(typeof(UncomputableMerges))]
    public async Task AMergeThatCannotBeComputed_WhenRun_ShouldNotFail(string head)
    {
        // Given
        using var repository = new MergeTreeRepository();
        await repository.Initialize();
        var check = new MergeTreeCheck(repository.Root, static _ => Task.FromResult(1), static _ => { });

        // When
        var result = await check.RunAsync("main", head);

        // Then
        result.Should().Be(0);
    }

    [Theory]
    [ClassData(typeof(MergeTreeCheckOutcomes))]
    public async Task ACheckThatPassesFailsOrThrows_WhenRun_ShouldRemoveTheMergeTreeAndLeaveTheRepositoryUnchanged(int code, bool throws)
    {
        // Given
        using var repository = new MergeTreeRepository();
        await repository.Initialize();
        var head = await repository.Git("rev-parse", "HEAD");
        var worktrees = await repository.Git("worktree", "list", "--porcelain");
        var tree = string.Empty;
        var check = new MergeTreeCheck(repository.Root, held =>
        {
            tree = held;
            return throws ? throw new InvalidOperationException("synthetic checker failure") : Task.FromResult(code);
        }, static _ => { });

        // When
        var running = async () => await check.RunAsync("main", "branch");

        // Then
        if (throws)
        {
            await running.Should().ThrowAsync<InvalidOperationException>();
        }
        else
        {
            (await running()).Should().Be(code);
        }

        tree.Should().NotBeEmpty();
        Directory.Exists(tree).Should().BeFalse();
        (await repository.Git("worktree", "list", "--porcelain")).Should().Be(worktrees);
        (await repository.Git("rev-parse", "HEAD")).Should().Be(head);
        (await repository.Git("status", "--porcelain", "--untracked-files=all")).Should().BeEmpty();
    }
}

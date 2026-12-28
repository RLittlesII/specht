using AwesomeAssertions;
using Specht.Mcp.Features.Host;
using Specht.Mcp.Features.PinnedTool;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds what a call's root argument decides about the programs the host starts, over folders on disk and a scripted set of programs
/// (0132-F3 C-15, B-026, B-042, B-044 to B-047, B-050 to B-053, B-057): the bound comes before the first program, every program runs in the root the
/// call names, and the version is checked once for each root.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class SpechtToolRootIntegrationTests
{
    [Theory]
    [ClassData(typeof(RootsThatAreRefused))]
    public async Task ARefusedRoot_WhenTheToolRuns_ShouldStartNoProgramAndNameTheRootArgument(string argument)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        SpechtTool tool = new SpechtToolFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        var outcome = await tool.RunAsync(["--json"], argument, CancellationToken.None);

        // Then
        process.Requests.Should().BeEmpty();
        outcome.Should().BeOfType<ToolOutcome.Refused>().Which.Message.Should().Contain("root argument");
    }

    [Fact]
    public async Task ARootThatIsNoDirectory_WhenTheToolRuns_ShouldNotRepeatItsValue()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        SpechtTool tool = new SpechtToolFixture().WithRoot(tree.Root);

        // When
        var outcome = await tool.RunAsync(["--json"], "no-such-directory", CancellationToken.None);

        // Then
        outcome.Should().BeOfType<ToolOutcome.Refused>().Which.Message.Should().NotContain("no-such-directory").And.NotContain(tree.Root);
    }

    [Fact]
    public async Task ARootBeneathTheSessionRoot_WhenTheToolRuns_ShouldRunEveryProgramInIt()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        SpechtTool tool = new SpechtToolFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        await tool.RunAsync(["--json"], "alias", CancellationToken.None);

        // Then
        process.Requests.Should().HaveCount(3).And.OnlyContain(static request =>
            request.WorkingDirectory.EndsWith(Path.Combine(BoundedTreeFixture.Repository, "nested"), StringComparison.Ordinal));
    }

    [Theory]
    [ClassData(typeof(PinnedOrGlobalTools))]
    public async Task TwoRoots_WhenTheToolRunsInEachTwice_ShouldCheckTheVersionOnceInEach(bool pinned)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture().WithPinned(pinned);
        SpechtTool tool = new SpechtToolFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        foreach (var root in new[] { "nested", null, "nested", null })
        {
            await tool.RunAsync(["--json"], root, CancellationToken.None);
        }

        // Then
        process.VersionChecks.Select(static request => Path.GetFileName(request.WorkingDirectory))
            .Should()
            .Equal("nested", BoundedTreeFixture.Repository);
    }

    [Theory]
    [ClassData(typeof(PinnedOrGlobalTools))]
    public async Task TwoRootsWhoseToolsDifferUnderOneListedVersion_WhenTheToolRunsInEach_ShouldCheckEachAndRunOnlyTheOneThatPasses(bool pinned)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture().WithPinned(pinned);
        process.ReportsIn[BoundedTreeFixture.Repository] = pinned ? null : "0.7.0";
        SpechtTool tool = new SpechtToolFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        var nested = await tool.RunAsync(["--json"], "nested", CancellationToken.None);
        var session = await tool.RunAsync(["--json"], root: null, CancellationToken.None);

        // Then
        nested.Should().BeOfType<ToolOutcome.Ran>();
        session.Should().BeOfType<ToolOutcome.Refused>();
        process.Requests.Where(static request => request.Arguments[^1] == "--json")
            .Should()
            .ContainSingle()
            .Which.WorkingDirectory.Should()
            .EndWith("nested");
    }

    [Fact]
    public async Task ARootWhoseManifestsRunAnotherPackage_WhenItIsNamedThroughALink_ShouldBeRefusedWhileTheSessionRootsPinRuns()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        SpechtTool tool = new SpechtToolFixture()
            .WithProcess(process)
            .WithRoot(tree.Root)
            .WithManifests(
                new ScriptedManifestFilesFixture().WithFiles(
                    "nested/.config/dotnet-tools.json",
                    new ToolManifestFixture().WithOther("specht"),
                    BoundedTreeFixture.Repository + "/.config/dotnet-tools.json",
                    new ToolManifestFixture().WithPin()));

        // When
        var linked = await tool.RunAsync(["--json"], "alias", CancellationToken.None);
        var session = await tool.RunAsync(["--json"], root: null, CancellationToken.None);

        // Then
        linked.Should().BeOfType<ToolOutcome.Refused>();
        session.Should().BeOfType<ToolOutcome.Ran>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(".")]
    public async Task ASessionRootReachedThroughALink_WhenTheToolRuns_ShouldRunEveryProgramInTheLinksTarget(string? argument)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        var link = Path.Combine(Path.GetDirectoryName(tree.Root)!, "session-link");
        Directory.CreateSymbolicLink(link, tree.Root);
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);
        var resolved = Path.GetDirectoryName(session.Admit("nested"));
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        SpechtTool tool = new SpechtToolFixture().WithProcess(process).WithRoot(link);

        // When
        await tool.RunAsync(["--json"], argument, CancellationToken.None);

        // Then
        process.Requests.Should().HaveCount(3).And.OnlyContain(request => request.WorkingDirectory == resolved);
    }

    [Fact]
    public async Task TheSessionRootNamedAndNotNamed_WhenTheToolRuns_ShouldCheckTheVersionOnce()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        SpechtTool tool = new SpechtToolFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        await tool.RunAsync(["--json"], root: null, CancellationToken.None);
        await tool.RunAsync(["--json"], ".", CancellationToken.None);

        // Then
        process.VersionChecks.Should().ContainSingle();
    }

    [Fact]
    public async Task ACallThatNamedARoot_WhenTheNextNamesNone_ShouldRunEveryProgramInTheSessionRoot()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        SpechtTool tool = new SpechtToolFixture().WithProcess(process).WithRoot(tree.Root);
        await tool.RunAsync(["--json"], "nested", CancellationToken.None);
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);
        var resolved = Path.GetDirectoryName(session.Admit("nested"));

        // When
        await tool.RunAsync(["--json"], root: null, CancellationToken.None);

        // Then
        process.Requests.Skip(3).Should().HaveCount(3).And.OnlyContain(request => request.WorkingDirectory == resolved);
    }
}

using AwesomeAssertions;
using Specht.Acceptance;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Runs the built MCP against real packages and the real local tool lookup where the command <c>specht</c> is not, or may not be, the
/// pinned package's, and where the pinned program states a version other than its own (0132-F3 B-017, B-047, B-057 to B-061). Each fake
/// carries the label of its package, so a run of the other package is seen. Where one manifest lists both packages the pin is restored
/// before the other is listed: the .NET command refuses to restore two packages that supply one command together.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class McpHostPinnedPackageIntegrationTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Theory(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    [ClassData(typeof(OtherPackagesBesideThePin))]
    public void AnotherPackageThatSuppliesTheCommand_WhenCheckIsCalled_ShouldRunNoPackageAndFailPointingToHowToPin(string way)
    {
        // Given
        using var tree = new SpechtTree(["outer", "middle", "inner"]);
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithOtherBesideThePin(tree.Root, way);
        McpSessionStart start = new McpSessionFixture().WithRoot(tree.Root).WithTools(tools);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        var answer = session.CallTool(10, "check");
        session.Close();

        // Then
        tools.Runs.Should().BeEmpty();
        AcceptanceTool.McpFailure(answer).Should().Contain("not the pinned package's").And.Contain("docs/mcp.md#pin-the-tool");
    }

    [Fact(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    public void AManifestThatCannotBeReadNearerThanThePins_WhenCheckIsCalled_ShouldRunNoPackageAndFailPointingToHowToPin()
    {
        // Given
        using var tree = new SpechtTree(["outer", "inner"]);
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithPin(Path.GetDirectoryName(tree.Root)!).WithBrokenManifest(tree.Root);
        McpSessionStart start = new McpSessionFixture().WithRoot(tree.Root).WithTools(tools);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        var answer = session.CallTool(10, "check");
        session.Close();

        // Then
        tools.Runs.Should().BeEmpty();
        AcceptanceTool.McpFailure(answer).Should().Contain("cannot be read").And.Contain("docs/mcp.md#pin-the-tool");
    }

    [Fact(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    public void APinOlderThanTheMinimumWhoseProgramStatesANewerVersion_WhenCheckIsCalled_ShouldStartNoToolAndFail()
    {
        // Given
        using var tree = new SpechtTree();
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture()
            .WithPinThatStates(tree.Root, AcceptanceTool.FakeTools.OldVersion, AcceptanceTool.FakeTools.PinnedVersion);
        McpSessionStart start = new McpSessionFixture().WithRoot(tree.Root).WithTools(tools);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        var answer = session.CallTool(10, "check");
        session.Close();

        // Then
        tools.Runs.Should().BeEmpty();
        AcceptanceTool.McpFailure(answer).Should().Contain("docs/mcp.md#update-the-tool");
    }
}

using AwesomeAssertions;
using Specht.Acceptance;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Runs the built MCP as a process in an environment that does not turn the .NET command's telemetry off, and holds what each
/// <c>dotnet</c> it starts received (0132-F3 B-056).
/// </summary>
[Trait("Tier", "Integration")]
public sealed class McpHostTelemetryIntegrationTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Theory(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    [ClassData(typeof(SessionOptOuts))]
    public void ASessionWithNoTelemetryOptOut_WhenCheckIsCalled_ShouldStartEveryDotnetOptedOut(string? sessionOptOut)
    {
        // Given
        using var tree = new SpechtTree();
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithPin(tree.Root).WithWatchedDotnet(sessionOptOut);

        // When
        using var session = tools.StartSession(tree.Root);
        session.CallTool(10, "check");
        session.Close();

        // Then
        tools.DotnetRuns.Should().Equal(
            new AcceptanceTool.DotnetRun("1", "tool list"),
            new AcceptanceTool.DotnetRun("1", "tool run specht -- --version"),
            new AcceptanceTool.DotnetRun("1", "tool run specht -- --json"));
    }
}

using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Acceptance;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Runs the built MCP as a process against fake pinned <c>specht</c> tools and holds the bound on a call's <c>root</c> argument
/// (0132-F3 C-15, B-042, B-052 to B-055): a root the bound admits is answered for, and one it refuses fails the call, starts no tool, names
/// the argument and its bound and does not repeat its value. Each refused directory holds a manifest and inherits a restored pin, so a host
/// without the bound answers it, and a test fails for that and not for a missing tool.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class McpHostRootBoundIntegrationTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Theory(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    [ClassData(typeof(RootsWithinTheSessionRoot))]
    public void ARootArgumentWithinTheSessionRoot_WhenCheckIsCalled_ShouldAnswerForThatDirectory(string kind)
    {
        // Given
        using var tree = new SpechtTree([Holder, Repository]);
        var holder = Path.GetDirectoryName(tree.Root)!;
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithPin(holder);
        AcceptanceTool.FakeTools.WriteSpecifications(tree.Root);
        var (sessionRoot, argument) = Within(tree.Root, kind);
        McpSessionStart start = new McpSessionFixture().WithRoot(holder).WithTools(tools).WithArguments("--root", sessionRoot);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        var answer = session.CallTool(10, "check", new JsonObject { ["root"] = argument });
        session.Close();

        // Then
        AcceptanceTool.McpFailure(answer).Should().BeNull();
        AcceptanceTool.McpTextBlocks(answer)
            .Should()
            .Equal(AcceptanceTool.FakeTools.JsonOutput(AcceptanceTool.FakeTools.Pinned, tree.Root));
    }

    [Theory(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    [ClassData(typeof(RootsOutsideTheSessionRoot))]
    public void ARootArgumentOutsideTheSessionRoot_WhenCheckIsCalled_ShouldFailTheCall(string kind)
    {
        // Given
        using var tree = new SpechtTree([Holder, Repository]);
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithPin(Path.GetDirectoryName(tree.Root)!);
        var argument = Outside(tree.Root, kind);
        McpSessionStart start = new McpSessionFixture().WithRoot(tree.Root).WithTools(tools);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        var answer = session.CallTool(10, "check", new JsonObject { ["root"] = argument });
        session.Close();

        // Then
        AcceptanceTool.McpFailure(answer).Should().NotBeNull();
    }

    [Theory(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    [ClassData(typeof(RootsOutsideTheSessionRoot))]
    public void ARootArgumentOutsideTheSessionRoot_WhenCheckIsCalled_ShouldStartNoTool(string kind)
    {
        // Given
        using var tree = new SpechtTree([Holder, Repository]);
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithPin(Path.GetDirectoryName(tree.Root)!);
        var argument = Outside(tree.Root, kind);
        McpSessionStart start = new McpSessionFixture().WithRoot(tree.Root).WithTools(tools);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        session.CallTool(10, "check", new JsonObject { ["root"] = argument });
        session.Close();

        // Then
        tools.Runs.Should().BeEmpty();
    }

    [Theory(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    [ClassData(typeof(RootsOutsideTheSessionRoot))]
    public void ARootArgumentOutsideTheSessionRoot_WhenCheckIsCalled_ShouldNameTheArgumentAndItsBound(string kind)
    {
        // Given
        using var tree = new SpechtTree([Holder, Repository]);
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithPin(Path.GetDirectoryName(tree.Root)!);
        var argument = Outside(tree.Root, kind);
        McpSessionStart start = new McpSessionFixture().WithRoot(tree.Root).WithTools(tools);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        var answer = session.CallTool(10, "check", new JsonObject { ["root"] = argument });
        session.Close();

        // Then
        AcceptanceTool.McpFailure(answer)
            .Should()
            .NotBeNull()
            .And.Contain("root argument")
            .And.Contain("session root")
            .And.Contain("beneath");
    }

    [Theory(Skip = "The fake tools are shell scripts, which Windows does not run.", SkipWhen = nameof(IsWindows))]
    [ClassData(typeof(RootsOutsideTheSessionRoot))]
    public void ARootArgumentOutsideTheSessionRoot_WhenCheckIsCalled_ShouldNotRepeatTheValueItWasGiven(string kind)
    {
        // Given
        using var tree = new SpechtTree([Holder, Repository]);
        var holder = Path.GetDirectoryName(tree.Root)!;
        using AcceptanceTool.FakeTools tools = new FakeToolsFixture().WithPin(holder);
        var argument = Outside(tree.Root, kind);
        McpSessionStart start = new McpSessionFixture().WithRoot(tree.Root).WithTools(tools);

        // When
        using var session = AcceptanceTool.McpSession.Start(start.Root, start.Environment, start.Arguments);
        var answer = session.CallTool(10, "check", new JsonObject { ["root"] = argument });
        session.Close();

        // Then
        AcceptanceTool.McpFailure(answer)
            .Should()
            .NotBeNull()
            .And.NotContain(argument)
            .And.NotContain(holder);
    }

    /// <summary>
    /// Lays out an admitted root of <paramref name="kind"/> for a repository at <paramref name="repository"/>, under a holder that pins
    /// the tool, and gives the session root the server is named and the argument the call names.
    /// </summary>
    private static (string SessionRoot, string Argument) Within(string repository, string kind)
    {
        var holder = Path.GetDirectoryName(repository)!;
        switch (kind)
        {
            case RootsWithinTheSessionRoot.Relative:
                return (holder, Repository);
            case RootsWithinTheSessionRoot.LinkInside:
                Directory.CreateSymbolicLink(Path.Combine(holder, "alias"), repository);
                return (holder, "alias");
            case RootsWithinTheSessionRoot.LinkedSessionRoot:
                var link = Path.Combine(Path.GetDirectoryName(holder)!, Holder + "-link");
                Directory.CreateSymbolicLink(link, holder);
                return (link, repository);
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not an admitted root.");
        }
    }

    /// <summary>
    /// Lays out a refused root of <paramref name="kind"/> beside a repository at <paramref name="repository"/>, the session root: the
    /// sibling and the holder each get the repository's manifest and inherit the holder's pin, so a host without the bound answers them.
    /// </summary>
    private static string Outside(string repository, string kind)
    {
        var holder = Path.GetDirectoryName(repository)!;
        var sibling = Path.Combine(holder, Sibling);
        var manifest = Path.Combine(repository, SpechtTree.ManifestPath);
        foreach (var directory in new[] { holder, sibling })
        {
            Directory.CreateDirectory(Path.Combine(directory, SpechtTree.ConfigurationFolder));
            File.Copy(manifest, Path.Combine(directory, SpechtTree.ManifestPath));
        }

        switch (kind)
        {
            case RootsOutsideTheSessionRoot.SiblingByFullPath:
                return sibling;
            case RootsOutsideTheSessionRoot.SiblingByRelativePath:
                return "../" + Sibling;
            case RootsOutsideTheSessionRoot.Parent:
                return "..";
            case RootsOutsideTheSessionRoot.LinkOut:
                Directory.CreateSymbolicLink(Path.Combine(repository, "escape"), sibling);
                return "escape";
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not a refused root.");
        }
    }

    private const string Holder = "holder";

    private const string Repository = "repository";

    private const string Sibling = "repository-other";
}

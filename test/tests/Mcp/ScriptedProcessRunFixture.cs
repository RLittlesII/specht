using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds the scripted set of programs with one <c>specht</c> at the host's minimum version, pinned and restored until a test says it is the
/// global one, whose command answers as <see cref="ProcessResultFixture"/> does until a test says what it wrote.
/// </summary>
internal sealed class ScriptedProcessRunFixture : AutoFixtureBase<ScriptedProcessRunFixture>
{
    public ScriptedProcessRunFixture WithPinned(bool pinned) => With(ref _pinned, pinned);

    public ScriptedProcessRunFixture WithVerdict(ProcessResult? verdict) => With(ref _verdict, verdict);

    public static implicit operator ScriptedProcessRun(ScriptedProcessRunFixture fixture)
    {
        var process = ScriptedProcessRun.Tool(fixture._pinned, "0.7.1");
        process.Verdict = fixture._verdict;
        return process;
    }

    private bool _pinned = true;

    private ProcessResult? _verdict = new ProcessResultFixture();
}

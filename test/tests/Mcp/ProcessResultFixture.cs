using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds a <see cref="ProcessResult"/>: a run that ended <c>0</c>, wrote an empty JSON object on standard output and nothing on standard
/// error, until a test overrides what it asserts on.
/// </summary>
[AutoFixture(typeof(ProcessResult))]
internal sealed partial class ProcessResultFixture
{
    public ProcessResultFixture() => WithExitCode(0).WithStandardOutput("{}\n").WithStandardError(string.Empty);
}

using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>Builds the run of real programs, found on the path of the tests until a test supplies its own lookup.</summary>
internal sealed class SystemProcessRunFixture : AutoFixtureBase<SystemProcessRunFixture>
{
    public SystemProcessRunFixture WithPrograms(ProgramLookup programs) => With(ref _programs, programs);

    public static implicit operator SystemProcessRun(SystemProcessRunFixture fixture) => new(fixture._programs);

    private ProgramLookup _programs = new ProgramLookupFixture().WithPath(Environment.GetEnvironmentVariable("PATH")!);
}

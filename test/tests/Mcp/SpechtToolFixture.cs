using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds the tool that finds and runs <c>specht</c> over a scripted set of programs, local tool manifests and a root, until a test
/// supplies its own. The manifests pin what the programs list until a test names others. The root is a folder that exists, since the lookup
/// resolves its links.
/// </summary>
internal sealed class SpechtToolFixture : AutoFixtureBase<SpechtToolFixture>
{
    public SpechtToolFixture WithProcess(ScriptedProcessRun process) => With(ref _process, process);

    public SpechtToolFixture WithRoot(string root) => With(ref _root, root);

    public SpechtToolFixture WithManifests(ScriptedManifestFiles manifests) => With(ref _manifests, manifests);

    public static implicit operator SpechtTool(SpechtToolFixture fixture) =>
        new(
            fixture._process,
            new SessionRootFixture().WithValue(fixture._root),
            new ToolManifestsFixture().WithFiles(fixture._manifests ?? Manifests(fixture._process.ListedPin)));

    private static ScriptedManifestFiles Manifests(string? pin) =>
        pin is null
            ? new ScriptedManifestFilesFixture().WithFiles()
            : new ScriptedManifestFilesFixture().WithFiles(
                ".config/dotnet-tools.json",
                new ToolManifestFixture().WithTool("specht.tool", pin, "specht"));

    private ScriptedProcessRun _process = new();

    private string _root = ".";

    private ScriptedManifestFiles? _manifests;
}

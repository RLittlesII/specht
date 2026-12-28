using Rocket.Surgery.Extensions.Testing.AutoFixtures;

namespace Specht.Tests.Mcp;

/// <summary>Builds the registered tools of the reading slice over a scripted set of programs and a session root, until a test supplies its own.</summary>
internal sealed class RegisteredToolsFixture : AutoFixtureBase<RegisteredToolsFixture>
{
    public RegisteredToolsFixture WithProcess(ScriptedProcessRun process) => With(ref _process, process);

    public RegisteredToolsFixture WithRoot(string root) => With(ref _root, root);

    public static implicit operator RegisteredTools(RegisteredToolsFixture fixture) => new(fixture._process, new ScriptedManifestFilesFixture(), fixture._root);

    private ScriptedProcessRun _process = new ScriptedProcessRunFixture();

    private string _root = ".";
}

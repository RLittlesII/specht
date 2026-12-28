using Rocket.Surgery.Extensions.Testing.AutoFixtures;

namespace Specht.Tests.Mcp;

/// <summary>Builds what <c>dotnet tool list</c> writes: its two heading lines, then a row for each tool a test adds, in the order added.</summary>
internal sealed class ToolListingFixture : AutoFixtureBase<ToolListingFixture>
{
    public ToolListingFixture WithPin(string version = ScriptedProcessRun.Pin, string commands = "specht") =>
        WithTool("specht.tool", version, commands);

    public ToolListingFixture WithTool(string packageId, string version, string commands) =>
        With(ref _rows, [.. _rows, $"{packageId}      {version}      {commands}      <root>/.config/dotnet-tools.json"]);

    public static implicit operator string(ToolListingFixture fixture) =>
        string.Join('\n', ["Package Id      Version      Commands      Manifest", new string('-', 80), .. fixture._rows]) + "\n";

    private string[] _rows = [];
}

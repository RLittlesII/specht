using System.Text.Json.Nodes;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;

namespace Specht.Tests.Mcp;

/// <summary>Builds the text of a local tool manifest, which lists no tool until a test adds entries; they are written in the order added.</summary>
internal sealed class ToolManifestFixture : AutoFixtureBase<ToolManifestFixture>
{
    public const string OtherVersion = "9.9.9";

    public ToolManifestFixture WithPin(string packageId = "specht.tool", params string[] commands) =>
        WithTool(packageId, "98.76.54", commands.Length == 0 ? ["specht"] : commands);

    public ToolManifestFixture WithOther(params string[] commands) => WithTool("other.tool", OtherVersion, commands);

    public ToolManifestFixture WithTool(string packageId, string version, params string[] commands) =>
        With(ref _tools, [.. _tools, (packageId, version, commands)]);

    public ToolManifestFixture WithIsRoot() => With(ref _isRoot, true);

    public static implicit operator string(ToolManifestFixture fixture)
    {
        var tools = new JsonObject();
        foreach (var (packageId, version, commands) in fixture._tools)
        {
            tools[packageId] = new JsonObject
            {
                ["version"] = version,
                ["commands"] = new JsonArray([.. commands.Select(static command => JsonValue.Create(command))]),
            };
        }

        return new JsonObject { ["version"] = 1, ["isRoot"] = fixture._isRoot, ["tools"] = tools }.ToJsonString();
    }

    private (string PackageId, string Version, string[] Commands)[] _tools = [];

    private bool _isRoot;
}

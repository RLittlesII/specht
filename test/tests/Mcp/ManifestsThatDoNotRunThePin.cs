namespace Specht.Tests.Mcp;

/// <summary>A local tool manifest beside a listed pin under which no pinned <c>specht</c> runs: what it shows and its content.</summary>
public sealed class ManifestsThatDoNotRunThePin : TheoryData<string, string>
{
    public ManifestsThatDoNotRunThePin()
    {
        Add("another package with the command, before the pin", new ToolManifestFixture().WithOther("specht").WithPin());
        Add("the pin without the command", new ToolManifestFixture().WithPin("specht.tool", "foo"));
        Add("a manifest that cannot be read", ScriptedManifestFiles.Unreadable);
    }
}

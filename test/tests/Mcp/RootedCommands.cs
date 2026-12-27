namespace Specht.Tests.Mcp;

/// <summary>Each tool the host offers, the argument its call must carry beside the root, if any, and the arguments of the command it runs.</summary>
public sealed class RootedCommands : TheoryData<string, string?, string?, string[]>
{
    public RootedCommands()
    {
        Add("check", null, null, ["--json"]);
        Add("explain", "rule", "SPEC4004", ["--explain", "SPEC4004"]);
        Add("rules", null, null, ["rules", "--json"]);
        Add("manifest", null, null, ["manifest", "--json"]);
        Add("facts", null, null, ["facts", "--json"]);
        Add("facts", "path", "features", ["facts", "features", "--json"]);
        Add("trace", null, null, ["trace", "--json"]);
        Add("mint", "type", "adr", ["mint", "adr"]);
    }
}

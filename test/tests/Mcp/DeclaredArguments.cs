namespace Specht.Tests.Mcp;

/// <summary>Each tool of the reading slice, the arguments its declaration offers and the ones it requires.</summary>
public sealed class DeclaredArguments : TheoryData<string, string[], string[]>
{
    public DeclaredArguments()
    {
        Add("check", ["schemaSource", "strict", "root"], []);
        Add("explain", ["rule", "root"], ["rule"]);
        Add("rules", ["root"], []);
        Add("manifest", ["defaults", "root"], []);
        Add("facts", ["path", "root"], []);
        Add("trace", ["root"], []);
        Add("mint", ["type", "feature", "root"], ["type"]);
    }
}

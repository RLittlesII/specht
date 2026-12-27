namespace Specht.Tests.Mcp;

/// <summary>A tool, the name of an argument it takes and a value of it that starts with a dash.</summary>
public sealed class DashedArguments : TheoryData<string, string, string>
{
    public DashedArguments()
    {
        Add("explain", "rule", "--dashed-rule-value");
        Add("check", "schemaSource", "--dashed-source-value");
        Add("facts", "path", "--dashed-path-value");
        Add("check", "root", "--dashed-root-value");
        Add("trace", "root", "--dashed-root-value");
    }
}

namespace Specht.Analysis.Tests.Policy;

/// <summary>A <c>frontmatterSchemas</c> value that names no schema file, an invalid input (<c>0201-F6</c> B-017).</summary>
public sealed class UnusableNamedSchemas : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public UnusableNamedSchemas()
    {
        Add("null");
        Add("7");
        Add("true");
        Add("""{"file":"feature.schema.json"}""");
        Add("""["feature.schema.json"]""");
    }
}

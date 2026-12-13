namespace Specht.Analysis.Tests.Policy;

/// <summary>
/// A delivered specification's root-relative path under a directory a shipped manifest's <c>exclusions</c> names, or a
/// consumer might (<c>0201-F6</c> B-048).
/// </summary>
public sealed class SpecificationPaths : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public SpecificationPaths()
    {
        Add("drafts/.spec/README.md");
        Add("node_modules/package/.spec/README.md");
        Add("obj/.spec/README.md");
    }
}

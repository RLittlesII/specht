namespace Specht.Analysis.Tests.Policy;

/// <summary>
/// An <c>exclusions</c> entry and a delivered specification's root-relative path under a directory the entry names
/// (<c>0201-F6</c> B-041, B-042).
/// </summary>
public sealed class ExcludedSpecifications : TheoryData<string, string>
{
    /// <summary>Initializes the rows.</summary>
    public ExcludedSpecifications()
    {
        Add("drafts", "drafts/.spec/README.md");
        Add("drafts", "docs/drafts/.spec/README.md");
        Add("drafts", "docs/drafts/old/.spec/README.md");
        Add("/archive", "archive/.spec/README.md");
        Add("/archive", "archive/old/.spec/README.md");
        Add("/docs/archive", "docs/archive/.spec/README.md");
    }
}

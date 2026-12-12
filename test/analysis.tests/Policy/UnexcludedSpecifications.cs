namespace Specht.Analysis.Tests.Policy;

/// <summary>
/// An <c>exclusions</c> entry and a delivered specification's root-relative path under no directory the entry names
/// (<c>0201-F6</c> B-041, B-042).
/// </summary>
public sealed class UnexcludedSpecifications : TheoryData<string, string>
{
    /// <summary>Initializes the rows.</summary>
    public UnexcludedSpecifications()
    {
        Add("drafts", "drafts-old/.spec/README.md");
        Add("/archive", "docs/archive/.spec/README.md");
        Add("/archive", "archived/.spec/README.md");
        Add("/docs/archive", "archive/.spec/README.md");
    }
}

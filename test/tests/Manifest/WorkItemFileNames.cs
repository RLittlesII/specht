namespace Specht.Tests.Manifest;

/// <summary>
/// A work-item grammar, a file name, and the id the name claims through it, or null (<c>0101-F8</c> C-1, C-4, B-009;
/// § 7 "The id of a work item", item <c>0472</c>): the longest prefix the grammar matches whole, the same for a bare and an
/// anchored grammar, <c>118</c> and <c>0118</c> kept as written, and no id where no prefix matches, a match inside the name
/// included.
/// </summary>
public sealed class WorkItemFileNames : TheoryData<string, string, string?>
{
    /// <summary>Initializes one row per reading.</summary>
    public WorkItemFileNames()
    {
        Add(@"\d{4}", "0118-detect-an-id.yml", "0118");
        Add(@"^\d{4}$", "0118-detect-an-id.yml", "0118");
        Add(@"\d+", "0118-detect-an-id.yml", "0118");
        Add(@"\d+", "118-run-ci.yml", "118");
        Add(@"\d{4}", "x0118-detect-an-id.yml", null);
        Add(@"\d{4}", "notes.yml", null);
    }
}

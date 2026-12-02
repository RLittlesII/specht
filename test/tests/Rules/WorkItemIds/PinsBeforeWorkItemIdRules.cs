namespace Specht.Tests.Rules.WorkItemIds;

/// <summary>
/// A pin below schema <c>0.5.0</c>, the version that adds <c>SPEC5005</c> and <c>SPEC5006</c>, and how many rule ids its
/// vocabulary evaluates (<c>0101-F8</c> B-032, C-10): <c>0.1.0</c>, the pin B-032 names, and <c>0.4.0</c>, the last version
/// before the rules.
/// </summary>
public sealed class PinsBeforeWorkItemIdRules : TheoryData<string, int>
{
    /// <summary>Initializes the 0.1.0 and 0.4.0 rows.</summary>
    public PinsBeforeWorkItemIdRules()
    {
        Add("0.1.0", 21);
        Add("0.4.0", 29);
    }
}

namespace Specht.Tests.Rules.DuplicateIds;

/// <summary>
/// A pin below schema <c>0.5.0</c>, the version that adds <c>SPEC3003</c>, <c>SPEC3004</c> and <c>SPEC3005</c>, and how many
/// rule ids its vocabulary evaluates (<c>0101-F6</c> B-014, C-6; <c>0101-F7</c> B-025, C-11; <c>0001-F7</c> B-014):
/// <c>0.1.0</c>, the pin both claims name, and <c>0.4.0</c>, the last version before the rules.
/// </summary>
public sealed class PinsBeforeDuplicateIdRules : TheoryData<string, int>
{
    /// <summary>Initializes the 0.1.0 and 0.4.0 rows.</summary>
    public PinsBeforeDuplicateIdRules()
    {
        Add("0.1.0", 21);
        Add("0.4.0", 29);
    }
}

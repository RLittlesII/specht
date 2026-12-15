namespace Specht.Analysis.Tests.Policy;

public sealed class MappedClaimStatuses : TheoryData<string, string, bool>
{
    public MappedClaimStatuses()
    {
        Add("Proposed", "active", true);
        Add("Revised", "amended", true);
        Add("Retired", "withdrawn", false);
        Add("Replaced", "superseded", false);
    }
}

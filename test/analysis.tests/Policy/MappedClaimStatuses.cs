namespace Specht.Analysis.Tests.Policy;

public sealed class MappedClaimStatuses : TheoryData<string, string, string, bool>
{
    public MappedClaimStatuses()
    {
        Add("Proposed", "active", "Active", true);
        Add("Revised", "amended", "Amended", true);
        Add("Retired", "withdrawn", "Withdrawn", false);
        Add("Replaced", "superseded", "Superseded", false);
    }
}

namespace Specht.Analysis.Tests.Policy;

public sealed class UnrecognizedClaimStatuses : TheoryData<string>
{
    public UnrecognizedClaimStatuses()
    {
        Add("Draft");
        Add("Retired");
        Add("Actve");
        Add("active");
    }
}

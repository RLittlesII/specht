namespace Specht.Analysis.Tests.Policy;

public sealed class EmptyClaimStatusOmissions : TheoryData<bool>
{
    public EmptyClaimStatusOmissions()
    {
        Add(false);
        Add(true);
    }
}

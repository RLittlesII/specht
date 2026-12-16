namespace Specht.Analysis.Tests.Policy;

public sealed class AnnotatedClaimStatuses : TheoryData<string>
{
    public AnnotatedClaimStatuses()
    {
        Add("Active; see OQ-22");
        Add("Active (amended)");
        Add("Proposed (see OQ-22)");
        Add("proposed");
    }
}

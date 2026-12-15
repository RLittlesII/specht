namespace Specht.Analysis.Tests.Policy;

public sealed class NonObjectClaimStatusMappings : TheoryData<string>
{
    public NonObjectClaimStatusMappings()
    {
        Add("""["Proposed"]""");
        Add("\"Proposed\"");
        Add("true");
    }
}

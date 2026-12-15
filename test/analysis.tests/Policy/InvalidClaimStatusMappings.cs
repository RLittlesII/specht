namespace Specht.Analysis.Tests.Policy;

public sealed class InvalidClaimStatusMappings : TheoryData<string, string>
{
    public InvalidClaimStatusMappings()
    {
        Add("""{"":"active"}""", Spelling);
        Add("""{" ":"active"}""", Spelling);
        Add("""{" Proposed":"active"}""", Spelling);
        Add("""{"Proposed ":"active"}""", Spelling);
        Add("""{"Active":"active"}""", Repeated);
        Add("""{"Superseded":"withdrawn"}""", Repeated);
        Add("""{"Retracted":"withdrawn"}""", Repeated);
        Add("""{"Replaced":"active"}""", Repeated);
        Add("""{"Proposed":"retired"}""", State);
        Add("""{"Proposed":"Active"}""", State);
        Add("""{"Proposed":1}""", State);
    }

    private const string Spelling = "Records claimStatuses spellings must be nonempty with no surrounding whitespace.";
    private const string Repeated = "Records claimStatuses spellings must not repeat a built-in claim status or a configured marker.";
    private const string State = "Records claimStatuses values must be active, amended, withdrawn or superseded.";
}

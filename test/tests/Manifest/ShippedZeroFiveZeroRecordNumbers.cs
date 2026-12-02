namespace Specht.Tests.Manifest;

/// <summary>
/// A record type, a record number, and whether the <c>ids</c> record the shipped schema 0.5.0 manifest gives that type
/// admits it (<c>0101-F7</c> B-022, B-026; decision 0008): four digits, or a minted id, and no other run of digits.
/// </summary>
public sealed class ShippedZeroFiveZeroRecordNumbers : TheoryData<string, string, bool>
{
    /// <summary>Initializes the rows for the decision, adr and lesson records.</summary>
    public ShippedZeroFiveZeroRecordNumbers()
    {
        Add("decision", "0003", true);
        Add("decision", "7k2m9q", true);
        Add("decision", "003", false);
        Add("decision", "00030", false);
        Add("adr", "0003", true);
        Add("adr", "003", false);
        Add("adr", "00030", false);
        Add("lesson", "0003", true);
        Add("lesson", "003", false);
        Add("lesson", "00030", false);
    }
}

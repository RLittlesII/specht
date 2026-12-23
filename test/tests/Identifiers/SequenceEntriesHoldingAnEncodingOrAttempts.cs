namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest one of whose <c>ids</c> records names the sequence strategy beside an <c>encoding</c> or an
/// <c>attempts</c>, the type requested, the folder <c>--feature</c> names or none, and the opt-in the refusal names
/// (<c>0001-F19</c> B-093, C-21, C-25; A-15): the requested type's own record, with either setting; another type's record,
/// where the requested type is opted in to Nano ID, is not opted in, names no Feature, or names a folder that holds none; and
/// the <c>item</c> record's (C-26).
/// </summary>
public sealed class SequenceEntriesHoldingAnEncodingOrAttempts : TheoryData<string, string, string?, string>
{
    /// <summary>Initializes the requested-type, opted-in, not-opted-in, no-Feature, absent-Feature and item-record rows.</summary>
    public SequenceEntriesHoldingAnEncodingOrAttempts()
    {
        const string Encoding = """{ "strategy": "sequence", "sequence": { "start": 1, "width": 4 }, "encoding": "none" }""";
        const string Attempts = """{ "strategy": "sequence", "sequence": { "start": 1, "width": 4 }, "attempts": 8 }""";
        const string NanoId = """{ "strategy": "nanoid" }""";
        Add($$"""{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": {{Encoding}} } } }""", "adr", null, "ids.adr.mint");
        Add($$"""{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": {{Attempts}} } } }""", "adr", null, "ids.adr.mint");
        Add(
            $$"""{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": {{Encoding}} }, "lesson": { "mint": {{NanoId}} } } }""",
            "lesson",
            null,
            "ids.adr.mint");
        Add(
            $$"""{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": {{Attempts}} }, "lesson": { "mint": {{NanoId}} } } }""",
            "lesson",
            null,
            "ids.adr.mint");
        Add($$"""{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": {{Encoding}} } } }""", "lesson", null, "ids.adr.mint");
        Add(
            $$"""{ "schemaVersion": "0.5.1", "ids": { "scenario": { "mint": {{Attempts}} }, "claim": { "mint": {{NanoId}} } } }""",
            "claim",
            null,
            "ids.scenario.mint");
        Add(
            $$"""{ "schemaVersion": "0.5.1", "ids": { "scenario": { "mint": {{Attempts}} }, "claim": { "mint": {{NanoId}} } } }""",
            "claim",
            "absent",
            "ids.scenario.mint");
        Add(
            $$"""
            {
              "schemaVersion": "0.5.1",
              "ids": {
                "item": { "plain": "{id}", "id": "[0-9]{4}", "mint": {{Encoding}} },
                "lesson": { "mint": {{NanoId}} }
              }
            }
            """,
            "lesson",
            null,
            "ids.item.mint");
    }
}

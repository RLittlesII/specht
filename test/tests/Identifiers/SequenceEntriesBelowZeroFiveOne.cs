namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest pinned below schema <c>0.5.1</c> whose id settings name the sequence strategy for a type, the type requested,
/// the folder <c>--feature</c> names or none, and the opt-in the refusal names (<c>0001-F19</c> B-094, C-26; A-15). The settings
/// sit under the top-level <c>mint</c> key at <c>0.3.1</c> and in the type's <c>ids</c> record at <c>0.4.0</c> and
/// <c>0.5.0</c>, where a top-level <c>mint</c> is B-075's refusal. The requested type is the one that names the strategy, or
/// another: opted in to Nano ID, not opted in, naming no Feature, or naming a folder that holds none.
/// </summary>
public sealed class SequenceEntriesBelowZeroFiveOne : TheoryData<string, string, string?, string>
{
    /// <summary>Initializes one row per pin and requested type.</summary>
    public SequenceEntriesBelowZeroFiveOne()
    {
        const string Sequence = """{ "strategy": "sequence", "sequence": { "start": 1, "width": 4 } }""";
        const string NanoId = """{ "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 8 } }""";
        const string ZeroThreeOne = $$"""
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[0-9]{4}$", "lesson": "^[ab]{8}$", "claim": "^B-[ab]{8}$" },
              "mint": { "adr": {{Sequence}}, "lesson": {{NanoId}}, "claim": {{NanoId}} }
            }
            """;
        foreach (var (type, feature) in new (string, string?)[] { ("adr", null), ("lesson", null), ("decision", null), ("claim", null), ("claim", "absent") })
        {
            Add(ZeroThreeOne, type, feature, "mint.adr");
            foreach (var pin in new[] { "0.4.0", "0.5.0" })
            {
                Add(
                    $$"""
                    {
                      "schemaVersion": "{{pin}}",
                      "ids": { "adr": { "mint": {{Sequence}} }, "lesson": { "mint": {{NanoId}} }, "claim": { "mint": {{NanoId}} } }
                    }
                    """,
                    type,
                    feature,
                    "ids.adr.mint");
            }
        }
    }
}

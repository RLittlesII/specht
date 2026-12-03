namespace Specht.Tests.Manifest;

/// <summary>
/// A manifest's text at schema <c>0.5.0</c> and the line its top-level <c>workItemSequence</c> member begins on
/// (<c>0101-F8</c> B-017; § 7, item <c>0473</c>): written on one line; written indented; with a <c>workItemSequence</c>
/// nested in an earlier member, which is not the one; and with no sequence named, <c>0</c>.
/// </summary>
public sealed class WorkItemSequenceMembers : TheoryData<string, int>
{
    /// <summary>Initializes one row per manifest text.</summary>
    public WorkItemSequenceMembers()
    {
        Add(
            """{ "schemaVersion": "0.5.0", "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d{4}", "workItemSequence": ".issue/.sequence" }""",
            1);
        Add(
            """
            {
              "schemaVersion": "0.5.0",
              "workItemFiles": [
                "**/.issue/*.yml"
              ],
              "workItemGrammar": "\\d{4}",
              "workItemSequence": ".issue/.sequence"
            }
            """,
            7);
        Add(
            """
            {
              "$notes": {
                "workItemSequence": "elsewhere"
              },
              "schemaVersion": "0.5.0",
              "workItemFiles": ["**/.issue/*.yml"],
              "workItemGrammar": "\\d{4}",
              "workItemSequence": ".issue/.sequence"
            }
            """,
            8);
        Add("""{ "schemaVersion": "0.5.0", "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d{4}" }""", 0);
    }
}

namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest pinned to schema <c>0.5.1</c> whose <c>sequence</c> opt-in mints no id in a git repository, the type, the
/// Feature's folder or none, the ADR the tree holds or none, and what the refusal names (<c>0001-F19</c> B-091, B-092, B-125,
/// B-126; C-4; § 7): refused settings, a number the record's id does not admit, and a per-Feature type, which item <c>0500</c>
/// builds. An <c>item</c> record's settings and <c>id</c> refuse as an ADR's do, the <c>id</c>
/// ahead of a <c>workItemGrammar</c> the candidate fails too (B-068, B-131).
/// </summary>
public sealed class RefusedSequenceMints : TheoryData<string, string, string?, string?, string>
{
    /// <summary>Initializes one row per refusal.</summary>
    public RefusedSequenceMints()
    {
        foreach (var (settings, named) in new[]
        {
            ("""{ "start": 0 }""", "ids.adr.mint.sequence.start"),
            ("""{ "width": 0 }""", "ids.adr.mint.sequence.width"),
            ("""{ "width": 256 }""", "ids.adr.mint.sequence.width"),
            ("7", "ids.adr.mint.sequence"),
            ("""{ "width": 6 }""", "ids.adr.id"),
        })
        {
            Add(
                $$"""{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": { "strategy": "sequence", "sequence": {{settings}} } } } }""",
                "adr",
                null,
                null,
                named);
        }

        Add(
            """{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": { "strategy": "sequence" } } } }""",
            "adr",
            null,
            "9999-title.md",
            "ids.adr.id");
        foreach (var type in new[] { "decision", "claim", "constraint", "openQuestion", "scenario" })
        {
            Add(
                $$"""{ "schemaVersion": "0.5.1", "ids": { "{{type}}": { "mint": { "strategy": "sequence" } } } }""",
                type,
                "features/one",
                null,
                $"ids.{type}.mint");
        }

        foreach (var (settings, named) in new[]
        {
            ("""{ "start": 0 }""", "ids.item.mint.sequence.start"),
            ("""{ "width": 6 }""", "ids.item.id"),
        })
        {
            Add(
                $$"""
                {
                  "schemaVersion": "0.5.1",
                  "workItemFiles": ["**/.issue/*.yml"],
                  "workItemGrammar": "[0-9]+",
                  "ids": { "item": { "plain": "{id}", "id": "[0-9]{4}", "mint": { "strategy": "sequence", "sequence": {{settings}} } } }
                }
                """,
                "item",
                null,
                null,
                named);
        }

        Add(
            """
            {
              "schemaVersion": "0.5.1",
              "workItemFiles": ["**/.issue/*.yml"],
              "workItemGrammar": "[0-9]{4}",
              "ids": { "item": { "plain": "WI-{id}", "id": "[0-9]{6}", "mint": { "strategy": "sequence" } } }
            }
            """,
            "item",
            null,
            null,
            "ids.item.id");
    }
}

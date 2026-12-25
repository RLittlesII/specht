namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest its <c>item</c> record refuses for minting, the type requested, the folder <c>--feature</c>
/// names or none, and the key the refusal names (<c>0001-F19</c> B-075, B-128, B-130; A-13, A-15; § 7). Each manifest also opts
/// ADRs in to Nano ID, and is requested for an <c>item</c>, for an <c>item</c> in a folder that does not exist, for an
/// <c>adr</c>, for a <c>lesson</c>, which is not opted in, and for a <c>claim</c>, which is not opted in either. A <c>prefix</c> is
/// named ahead of another strategy and of undeclared work-item files, and another strategy ahead of undeclared work-item files.
/// </summary>
public sealed class ItemRecordsRefused : TheoryData<string, string, string?, string>
{
    /// <summary>Initializes one row per manifest and request.</summary>
    public ItemRecordsRefused()
    {
        foreach (var (files, mint, key) in new[]
        {
            (Files, """{ "strategy": "nanoid" }""", "ids.item.mint.strategy"),
            (Files, """{ "strategy": "snowflake" }""", "ids.item.mint.strategy"),
            (Files, """{ "strategy": "unknown" }""", "ids.item.mint.strategy"),
            (string.Empty, """{ "strategy": "nanoid" }""", "ids.item.mint.strategy"),
            (string.Empty, """{ "strategy": "sequence" }""", "workItemFiles"),
            (Files, """{ "strategy": "sequence", "prefix": "ITEM-" }""", "ids.item.mint.prefix"),
            (Files, """{ "strategy": "nanoid", "prefix": "ITEM-" }""", "ids.item.mint.prefix"),
            (string.Empty, """{ "strategy": "sequence", "prefix": "ITEM-" }""", "ids.item.mint.prefix"),
        })
        {
            var manifest =
                $$"""
                {
                  "schemaVersion": "0.5.1",
                  {{files}}
                  "ids": {
                    "item": { "plain": "{id}", "id": "[0-9]{4}", "mint": {{mint}} },
                    "adr": { "mint": { "strategy": "nanoid" } }
                  }
                }
                """;
            Add(manifest, "item", null, key);
            Add(manifest, "item", "absent", key);
            Add(manifest, "adr", null, key);
            Add(manifest, "lesson", null, key);
            Add(manifest, "claim", "absent", key);
        }
    }

    private const string Files = """
        "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "[0-9]{4}",
        """;
}

using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest its <c>item</c> record refuses for minting, the type requested, the folder <c>--feature</c>
/// names or none, and the key the refusal names (<c>0001-F19</c> B-075, B-128, B-130; A-13, A-15; § 7). Each manifest also opts
/// ADRs in to Nano ID, and is requested for an <c>item</c>, for an <c>item</c> in a folder that does not exist, for an
/// <c>adr</c>, for a <c>lesson</c>, which is not opted in, and for a <c>claim</c>, which is not opted in either. A <c>prefix</c> is
/// named ahead of another strategy and of undeclared work-item files, and another strategy ahead of undeclared work-item files.
/// An <c>item</c> opt-in with no work-item files declared refuses an <c>epic</c> request too, though <c>epic</c> is opted in to
/// <c>sequence</c> beside it (B-134; item <c>0513</c>).
/// </summary>
public sealed class ItemRecordsRefused : TheoryData<string, string, string?, string>
{
    /// <summary>Initializes one row per manifest and request.</summary>
    public ItemRecordsRefused()
    {
        foreach (var (declared, mint, key) in new[]
        {
            (true, """{ "strategy": "nanoid" }""", "ids.item.mint.strategy"),
            (true, """{ "strategy": "snowflake" }""", "ids.item.mint.strategy"),
            (true, """{ "strategy": "unknown" }""", "ids.item.mint.strategy"),
            (false, """{ "strategy": "nanoid" }""", "ids.item.mint.strategy"),
            (false, """{ "strategy": "sequence" }""", "workItemFiles"),
            (true, """{ "strategy": "sequence", "prefix": "ITEM-" }""", "ids.item.mint.prefix"),
            (true, """{ "strategy": "nanoid", "prefix": "ITEM-" }""", "ids.item.mint.prefix"),
            (false, """{ "strategy": "sequence", "prefix": "ITEM-" }""", "ids.item.mint.prefix"),
        })
        {
            var files = declared ? new WorkItemManifestFixture() : new WorkItemManifestFixture().WithNoWorkItemFiles();
            string manifest = files.WithItem(mint: mint).WithAdr("""{ "strategy": "nanoid" }""");

            Add(manifest, "item", null, key);
            Add(manifest, "item", "absent", key);
            Add(manifest, "adr", null, key);
            Add(manifest, "lesson", null, key);
            Add(manifest, "claim", "absent", key);
        }

        Add(
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithEpicGrammar("^[0-9]{4}$").WithItem().WithEpic(),
            "epic",
            null,
            "workItemFiles");
    }
}

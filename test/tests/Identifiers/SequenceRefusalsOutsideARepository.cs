using Specht.Identifiers;
using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest that opts a type in to <c>sequence</c>, the type, the folder <c>--feature</c> names or none, and the refusal the
/// request ends on where the root lies in no git repository (<c>0001-F19</c> B-102, B-103; A-15): the manifest, the opt-in and the
/// Feature are refused as they are inside one, and only then the missing repository, before the settings are read. An
/// <c>item</c> request is refused any Feature once <c>item</c> is opted in, whether or not the folder holds one, and is not opted
/// in by a record that names no strategy, Feature or none and with no work-item files declared (B-002, B-129, B-130; A-13); such a
/// record refuses no other type's request. A <c>feature</c> under <c>sequence</c> is refused for the manifest (B-113), and an
/// <c>epic</c> is refused a Feature (B-115) and then the missing repository; item <c>0512</c>.
/// </summary>
public sealed class SequenceRefusalsOutsideARepository : TheoryData<string, string, string?, Type>
{
    /// <summary>Initializes one row per refusal, in the order they are made.</summary>
    public SequenceRefusalsOutsideARepository()
    {
        const string Claim = """{ "schemaVersion": "0.5.1", "ids": { "claim": { "mint": { "strategy": "sequence" } } } }""";
        string sequenced = new WorkItemManifestFixture().WithNoWorkItemFiles().WithAdr();

        Add(
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithAdr("""{ "strategy": "sequence", "encoding": "none" }"""),
            "adr",
            null,
            typeof(IdRefusedException));
        Add(new WorkItemManifestFixture().WithSchemaVersion("0.5.0").WithNoWorkItemFiles().WithAdr(), "adr", null, typeof(IdRefusedException));
        Add(
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithAdr("""{ "strategy": "sequence", "prefix": "ADR-" }"""),
            "adr",
            null,
            typeof(IdRefusedException));
        Add(Claim, "adr", null, typeof(IdNotOptedInException));
        Add(Claim, "claim", null, typeof(IdFeatureNotNamedException));
        Add(Claim, "claim", "features/two", typeof(IdFeatureNotFoundException));
        Add(Claim, "claim", "features/one", typeof(IdRepositoryNotFoundException));
        Add(sequenced, "adr", null, typeof(IdRepositoryNotFoundException));
        Add(
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithAdr("""{ "strategy": "sequence", "sequence": { "start": 0 } }"""),
            "adr",
            null,
            typeof(IdRepositoryNotFoundException));
        Add(
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithAdr("""{ "strategy": "sequence", "sequence": { "width": 0 } }"""),
            "adr",
            null,
            typeof(IdRepositoryNotFoundException));
        Add(
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithAdr("""{ "strategy": "sequence", "sequence": 7 }"""),
            "adr",
            null,
            typeof(IdRepositoryNotFoundException));

        string epic = new IdSettingsManifestFixture().WithEntry("epic", WorkItemManifestFixture.Sequence).WithGrammar("epic", "^[0-9]{4}$");
        Add(new IdSettingsManifestFixture().WithEntry("feature", WorkItemManifestFixture.Sequence), "feature", null, typeof(IdRefusedException));
        Add(epic, "epic", "features/one", typeof(IdFeatureRefusedException));
        Add(epic, "epic", null, typeof(IdRepositoryNotFoundException));

        string item = new WorkItemManifestFixture().WithItem();
        Add(item, "item", null, typeof(IdRepositoryNotFoundException));
        Add(
            new WorkItemManifestFixture().WithItem(mint: """{ "strategy": "sequence", "sequence": { "start": 0 } }"""),
            "item",
            null,
            typeof(IdRepositoryNotFoundException));
        foreach (var folder in new[] { "features/one", "features/two", "absent" })
        {
            Add(item, "item", folder, typeof(IdFeatureRefusedException));
        }

        foreach (var folder in new[] { null, "features/one", "absent" })
        {
            Add(sequenced, "item", folder, typeof(IdNotOptedInException));
            foreach (var mint in new[] { "{}", """{ "sequence": { "start": 1 } }""", """{ "strategy": 7 }""", "7" })
            {
                Add(
                    new WorkItemManifestFixture().WithNoWorkItemFiles().WithItem(mint: mint).WithAdr(),
                    "item",
                    folder,
                    typeof(IdNotOptedInException));
            }
        }

        Add(
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithItem(mint: """{ "sequence": { "start": 1 } }""").WithAdr(),
            "adr",
            null,
            typeof(IdRepositoryNotFoundException));
    }
}

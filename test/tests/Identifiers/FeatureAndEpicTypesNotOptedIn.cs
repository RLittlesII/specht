using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest that opts the requested <c>feature</c> or <c>epic</c> type in to nothing, the type, and the
/// folder <c>--feature</c> names or none (<c>0001-F19</c> B-002, B-115; A-15; item <c>0512</c>): no record, a record that holds a
/// <c>plain</c> alone, and one whose <c>mint</c> names no strategy. The opt-in is read before <c>--feature</c> is refused.
/// </summary>
public sealed class FeatureAndEpicTypesNotOptedIn : TheoryData<string, string, string?>
{
    /// <summary>Initializes one row per type, manifest and folder.</summary>
    public FeatureAndEpicTypesNotOptedIn()
    {
        foreach (var type in new[] { "feature", "epic" })
        {
            foreach (var folder in new[] { null, "features/one", "absent" })
            {
                Add("""{ "schemaVersion": "0.5.1", "identifiers": { "epic": "^.+$" } }""", type, folder);
                Add($$"""{ "schemaVersion": "0.5.1", "ids": { "{{type}}": { "plain": "{id}" } } }""", type, folder);
                Add(new IdSettingsManifestFixture().WithEntry(type, """{ "nanoid": { "size": 8 } }""").WithGrammar("epic", "^.+$"), type, folder);
            }
        }
    }
}

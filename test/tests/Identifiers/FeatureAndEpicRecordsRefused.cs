using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest whose <c>feature</c> or <c>epic</c> record no id is minted under, the type requested, the
/// folder <c>--feature</c> names or none, and the key the refusal names (<c>0001-F19</c> B-075, B-093, B-113, B-114; A-15; item
/// <c>0512</c>): a <c>prefix</c> in either <c>mint</c>, an <c>encoding</c> or an <c>attempts</c> beside the sequence strategy in
/// the <c>epic</c> record, the sequence strategy in the <c>feature</c> record, and an <c>epic</c> opt-in with no
/// <c>identifiers.epic</c>. Each refuses its own type's request, an opted-in type's, one not opted in, and one for a folder that
/// holds no Feature.
/// </summary>
public sealed class FeatureAndEpicRecordsRefused : TheoryData<string, string, string?, string>
{
    /// <summary>Initializes one row per refused record and request.</summary>
    public FeatureAndEpicRecordsRefused()
    {
        foreach (var (type, mint, grammar, key) in new[]
        {
            ("feature", """{ "strategy": "nanoid", "prefix": "F" }""", "^.+$", "ids.feature.mint.prefix"),
            ("epic", """{ "strategy": "nanoid", "prefix": "E-" }""", "^.+$", "ids.epic.mint.prefix"),
            ("epic", """{ "strategy": "sequence", "encoding": "none" }""", "^.+$", "ids.epic.mint.encoding"),
            ("epic", """{ "strategy": "sequence", "attempts": 8 }""", "^.+$", "ids.epic.mint.attempts"),
            ("feature", """{ "strategy": "sequence" }""", "^.+$", "ids.feature.mint"),
            ("feature", """{ "strategy": "sequence", "sequence": { "start": 1, "width": 4 } }""", "^.+$", "ids.feature.mint"),
            ("epic", """{ "strategy": "nanoid" }""", null, "identifiers.epic"),
            ("epic", """{ "strategy": "snowflake" }""", null, "identifiers.epic"),
            ("epic", """{ "strategy": "sequence" }""", null, "identifiers.epic"),
        })
        {
            var fixture = new IdSettingsManifestFixture().WithEntry(type, mint).WithEntry("adr", """{ "strategy": "nanoid" }""");
            string manifest = grammar is null ? fixture : fixture.WithGrammar(type, grammar);
            Add(manifest, type, null, key);
            Add(manifest, type, "absent", key);
            Add(manifest, "adr", null, key);
            Add(manifest, "lesson", null, key);
            Add(manifest, "claim", "absent", key);
        }
    }
}

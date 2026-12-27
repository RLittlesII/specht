using Specht.Identifiers;
using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest pinned below schema <c>0.5.1</c> whose id settings name the encoding <c>base32-upper</c> for a type, the type
/// requested, the folder <c>--feature</c> names or none, and the setting the refusal names (<c>0001-F19</c> B-107, C-28; A-15).
/// The entry names Snowflake, Nano ID, a strategy that does not exist or none. The type requested is the entry's own, or
/// another: opted in to Nano ID, not opted in, naming no Feature, or naming a folder that holds none. The entry is each of
/// C-13's types' in turn and, below <c>0.4.0</c>, the epic, Feature or task one that names no strategy, which B-061 leaves
/// alone.
/// </summary>
public sealed class UpperCaseEntriesBelowZeroFiveOne : TheoryData<string, string, string?, string>
{
    /// <summary>Initializes the rows of each pin.</summary>
    public UpperCaseEntriesBelowZeroFiveOne()
    {
        foreach (var pin in new[] { "0.3.1", "0.4.0", "0.5.0" })
        {
            foreach (var entry in new[]
            {
                Snowflake,
                """{ "strategy": "nanoid", "encoding": "base32-upper" }""",
                """{ "strategy": "ulid", "encoding": "base32-upper" }""",
                NoStrategy,
            })
            {
                AddEntry(pin, "adr", entry, "adr");
                AddEntry(pin, "adr", entry, "lesson");
            }

            AddEntry(pin, "adr", Snowflake, "decision");
            AddEntry(pin, "adr", Snowflake, "claim");
            AddEntry(pin, "adr", Snowflake, "claim", "absent");
            AddEntry(pin, "lesson", Snowflake, "adr");
            foreach (var type in IdTypes.PerFeature)
            {
                AddEntry(pin, type, Snowflake, "lesson");
            }
        }

        foreach (var type in new[] { "epic", "feature", "task" })
        {
            AddEntry("0.3.1", type, NoStrategy, "lesson");
        }
    }

    private void AddEntry(string pin, string type, string entry, string requested, string? feature = null) =>
        Add(
            new IdSettingsManifestFixture()
                .WithSchemaVersion(pin)
                .WithEntry("lesson", NanoId)
                .WithEntry("claim", NanoId)
                .WithEntry(type, entry),
            requested,
            feature,
            pin == "0.3.1" ? $"mint.{type}.encoding" : $"ids.{type}.mint.encoding");

    private const string Snowflake = """{ "strategy": "snowflake", "encoding": "base32-upper" }""";

    private const string NoStrategy = """{ "encoding": "base32-upper" }""";

    private const string NanoId = """{ "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 8 } }""";
}

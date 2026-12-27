using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest pinned to schema <c>0.5.1</c> whose ADR record names the encoding <c>base32-upper</c>, beside Snowflake, Nano ID,
/// a strategy that does not exist or none, and whose lesson record mints eight characters of the alphabet <c>ab</c>
/// (<c>0001-F19</c> B-106, B-107; C-28).
/// </summary>
public sealed class UpperCaseEntriesAtZeroFiveOne : TheoryData<string>
{
    /// <summary>Initializes one row per strategy the ADR record names, and one for none.</summary>
    public UpperCaseEntriesAtZeroFiveOne()
    {
        foreach (var entry in new[]
        {
            """{ "strategy": "snowflake", "encoding": "base32-upper" }""",
            """{ "strategy": "nanoid", "encoding": "base32-upper" }""",
            """{ "strategy": "ulid", "encoding": "base32-upper" }""",
            """{ "encoding": "base32-upper" }""",
        })
        {
            Add(new IdSettingsManifestFixture()
                .WithEntry("adr", entry)
                .WithEntry("lesson", """{ "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 8 } }""", "[ab]{8}"));
        }
    }
}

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
        foreach (var strategy in new[] { "snowflake", "nanoid", "ulid", null })
        {
            Add(new IdSettingsManifestFixture()
                .WithUpperCaseEntry("adr", strategy)
                .WithEntry("lesson", """{ "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 8 } }""", "[ab]{8}"));
        }
    }
}

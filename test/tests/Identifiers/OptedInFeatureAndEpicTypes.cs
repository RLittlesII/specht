using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest that opts the <c>feature</c> or the <c>epic</c> type in, the type, and the id a request mints
/// when every draw is <c>0</c> at <see cref="FixedClock.CheckTime"/> (<c>0001-F19</c> B-109, B-111; <c>0001-F5</c> B-121; item
/// <c>0512</c>): Nano ID with no size, which draws eight characters, and Snowflake, each after the shipped <c>plain</c> and after
/// the record's own.
/// </summary>
public sealed class OptedInFeatureAndEpicTypes : TheoryData<string, string, string>
{
    /// <summary>Initializes one row per type, strategy and <c>plain</c>.</summary>
    public OptedInFeatureAndEpicTypes()
    {
        const string NanoId = """{ "strategy": "nanoid" }""";
        const string Snowflake = """{ "strategy": "snowflake" }""";
        foreach (var (type, plain, head) in new[]
        {
            ("feature", null, "F"),
            ("feature", "{id}", string.Empty),
            ("feature", "FEAT-{id}", "FEAT-"),
            ("epic", null, string.Empty),
            ("epic", "E-{id}", "E-"),
        })
        {
            Add(new IdSettingsManifestFixture().WithEntry(type, NanoId, plain: plain).WithGrammar(type, "^.+$"), type, head + "aaaaaaaa");
            Add(new IdSettingsManifestFixture().WithEntry(type, Snowflake, plain: plain).WithGrammar(type, "^.+$"), type, head + "033y1mp000000");
        }
    }
}

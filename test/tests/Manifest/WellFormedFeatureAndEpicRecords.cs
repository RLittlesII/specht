namespace Specht.Tests.Manifest;

/// <summary>
/// A schema <c>0.5.1</c> <c>ids</c> member, <c>feature</c> or <c>epic</c>, and a record of it the manifest may hold
/// (<c>0001-F5</c> B-083, B-120; item <c>0512</c>): empty, a <c>plain</c>, a <c>mint</c>, both, and either beside a <c>$</c>
/// annotation.
/// </summary>
public sealed class WellFormedFeatureAndEpicRecords : TheoryData<string, string>
{
    /// <summary>Initializes one row per type and record.</summary>
    public WellFormedFeatureAndEpicRecords()
    {
        foreach (var type in new[] { "feature", "epic" })
        {
            Add(type, "{}");
            Add(type, """{ "plain": "X-{id}" }""");
            Add(type, """{ "mint": { "strategy": "nanoid" } }""");
            Add(type, """{ "plain": "{id}", "mint": { "strategy": "snowflake" } }""");
            Add(type, """{ "$comment": "Ours.", "plain": "{id}" }""");
        }
    }
}

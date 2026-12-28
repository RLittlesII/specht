namespace Specht.Tests.Manifest;

/// <summary>
/// The <c>ids</c> key of a schema <c>0.5.1</c> manifest, a type, and the <c>plain</c> the effective document holds for it
/// (<c>0001-F5</c> B-121; item <c>0512</c>): the shipped one where the key, the record or the record's <c>plain</c> is missing, and
/// the record's own where it gives one.
/// </summary>
public sealed class FeatureAndEpicPlains : TheoryData<string, string, string>
{
    /// <summary>Initializes the missing-key, missing-record, missing-plain and own-plain rows of each type.</summary>
    public FeatureAndEpicPlains()
    {
        foreach (var (type, shipped) in new[] { ("feature", "F{id}"), ("epic", "{id}") })
        {
            Add("""{ "schemaVersion": "0.5.1" }""", type, shipped);
            Add("""{ "schemaVersion": "0.5.1", "ids": {} }""", type, shipped);
            Add($$"""{ "schemaVersion": "0.5.1", "ids": { "{{type}}": { "mint": { "strategy": "nanoid" } } } }""", type, shipped);
            Add($$"""{ "schemaVersion": "0.5.1", "ids": { "{{type}}": { "plain": "X-{id}" } } }""", type, "X-{id}");
        }
    }
}

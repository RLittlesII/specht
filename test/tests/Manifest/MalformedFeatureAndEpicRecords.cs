namespace Specht.Tests.Manifest;

/// <summary>
/// The <c>ids</c> member <c>feature</c> or <c>epic</c> with a value the manifest may not hold, and the member the rejection names
/// (<c>0001-F5</c> B-083, B-122; item <c>0512</c>): an <c>id</c>, a <c>form</c> or an unknown member, each well formed for another
/// type's record or beside a member the record may hold, and a value that is no record.
/// </summary>
public sealed class MalformedFeatureAndEpicRecords : TheoryData<string, string, string>
{
    /// <summary>Initializes one row per type and value.</summary>
    public MalformedFeatureAndEpicRecords()
    {
        foreach (var type in new[] { "feature", "epic" })
        {
            Add(type, """{ "id": "[0-9]+" }""", $"ids.{type}.id");
            Add(type, """{ "plain": "{id}", "id": "[0-9]+" }""", $"ids.{type}.id");
            Add(type, """{ "form": "{prefix}-{id}" }""", $"ids.{type}.form");
            Add(type, """{ "prefix": "X-" }""", $"ids.{type}.prefix");
            Add(type, """{ "mint": { "strategy": "nanoid" }, "size": 8 }""", $"ids.{type}.size");
            Add(type, "7", $"ids.{type}");
            Add(type, "[]", $"ids.{type}");
        }
    }
}

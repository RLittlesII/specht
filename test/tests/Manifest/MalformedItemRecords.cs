namespace Specht.Tests.Manifest;

/// <summary>
/// An <c>item</c> record a schema <c>0.5.1</c> manifest may not hold, the member at fault and the text the rejection names
/// (<c>0001-F5</c>): a member the record does not have (B-083), a <c>form</c> and a <c>plain</c> not ending with its only
/// <c>{id}</c> (B-084), and an <c>id</c> that does not compile (B-085).
/// </summary>
public sealed class MalformedItemRecords : TheoryData<string, string, string>
{
    /// <summary>Initializes the unknown-member, form, plain and id rows.</summary>
    public MalformedItemRecords()
    {
        Add("""{ "plain": "{id}", "id": "[0-9]{4}", "size": 6 }""", "ids.item.size", "size");
        Add("""{ "plain": "{id}", "id": "[0-9]{4}", "form": "{prefix}-{id}" }""", "ids.item.form", "{prefix}-{id}");
        Add("""{ "plain": "ITEM-", "id": "[0-9]{4}" }""", "ids.item.plain", "ITEM-");
        Add("""{ "plain": "{id}", "id": "[0-9" }""", "ids.item.id", "[0-9");
    }
}

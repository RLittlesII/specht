namespace Specht.Tests.Manifest;

/// <summary>
/// The members of a schema <c>0.5.1</c> manifest whose <c>ids</c> records it is the first to accept, or whose <c>mint</c> it
/// is the first to read: an <c>item</c> record of a <c>plain</c> and an <c>id</c>, alone, with a <c>mint</c>, and with an
/// annotation (<c>0001-F5</c> B-124), and an <c>adr</c> record whose <c>mint</c> names the sequence strategy
/// (<c>0001-F19</c> B-095).
/// </summary>
public sealed class AcceptedZeroFiveOneIdRecords : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public AcceptedZeroFiveOneIdRecords()
    {
        Add("""{ "ids": { "item": { "plain": "{id}", "id": "[0-9]{4}" } } }""");
        Add("""{ "ids": { "item": { "plain": "{id}", "id": "[0-9]{4}", "mint": { "strategy": "sequence", "sequence": { "start": 1, "width": 4 } } } } }""");
        Add("""{ "ids": { "item": { "plain": "ITEM-{id}", "id": "[0-9]{4}", "$comment": "the item record" } } }""");
        Add("""{ "ids": { "adr": { "mint": { "strategy": "sequence", "sequence": { "start": 1, "width": 4 } } } } }""");
    }
}

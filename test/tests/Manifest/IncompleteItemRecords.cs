namespace Specht.Tests.Manifest;

/// <summary>
/// An <c>item</c> record without its <c>plain</c>, its <c>id</c> or both, and whether it lacks each (<c>0001-F5</c> B-125):
/// no shipped record fills what it leaves out (B-097).
/// </summary>
public sealed class IncompleteItemRecords : TheoryData<string, bool, bool>
{
    /// <summary>Initializes the no-plain, no-id, only-an-opt-in and empty rows.</summary>
    public IncompleteItemRecords()
    {
        Add("""{ "id": "[0-9]{4}" }""", true, false);
        Add("""{ "plain": "{id}" }""", false, true);
        Add("""{ "mint": { "strategy": "sequence" } }""", true, true);
        Add("{}", true, true);
    }
}

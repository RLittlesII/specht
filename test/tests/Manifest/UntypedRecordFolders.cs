namespace Specht.Tests.Manifest;

/// <summary>
/// A record folder that is not a default of its list and states no record type, as a JSON entry (<c>0001-F5</c> B-110):
/// the key, the entry and the folder it names. A default of the other list is not a default of this one.
/// </summary>
public sealed class UntypedRecordFolders : TheoryData<string, string, string>
{
    /// <summary>Initializes a string entry and an object entry with no type in each list, and each list's name of the other's default.</summary>
    public UntypedRecordFolders()
    {
        Add("recordFolders", "\"rfcs\"", "rfcs");
        Add("recordFolders", """{ "name": "rfcs" }""", "rfcs");
        Add("recordFolders", "\".spec/adr\"", ".spec/adr");
        Add("rootRecordFolders", "\"docs/rfcs\"", "docs/rfcs");
        Add("rootRecordFolders", """{ "name": "docs/rfcs" }""", "docs/rfcs");
        Add("rootRecordFolders", "\"adr\"", "adr");
    }
}

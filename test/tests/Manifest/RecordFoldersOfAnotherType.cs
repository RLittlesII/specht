namespace Specht.Tests.Manifest;

/// <summary>
/// A record folder stating a record type other than <c>decision</c>, <c>adr</c> or <c>lesson</c> (<c>0001-F5</c> B-110):
/// the key, the folder and the type. A default folder states one too.
/// </summary>
public sealed class RecordFoldersOfAnotherType : TheoryData<string, string, string>
{
    /// <summary>Initializes an added and a default folder in each list.</summary>
    public RecordFoldersOfAnotherType()
    {
        Add("recordFolders", "rfcs", "rfc");
        Add("recordFolders", "adr", "lessons");
        Add("rootRecordFolders", "docs/rfcs", "rfc");
        Add("rootRecordFolders", ".spec/lessons", "record");
    }
}

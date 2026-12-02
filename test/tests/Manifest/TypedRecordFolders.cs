namespace Specht.Tests.Manifest;

/// <summary>
/// A record folder each list adds beyond its defaults, with the record type it states (<c>0001-F5</c> B-109): the key,
/// the folder and the type.
/// </summary>
public sealed class TypedRecordFolders : TheoryData<string, string, string>
{
    /// <summary>Initializes each of the three types, in each list.</summary>
    public TypedRecordFolders()
    {
        Add("recordFolders", "rfcs", "decision");
        Add("recordFolders", "architecture", "adr");
        Add("recordFolders", "postmortems", "lesson");
        Add("rootRecordFolders", "docs/rfcs", "decision");
        Add("rootRecordFolders", "docs/architecture", "adr");
        Add("rootRecordFolders", "docs/postmortems", "lesson");
    }
}

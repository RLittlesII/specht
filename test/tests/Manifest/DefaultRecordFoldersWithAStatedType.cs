namespace Specht.Tests.Manifest;

/// <summary>
/// A default record folder of each list declared with a record type other than its default (<c>0001-F5</c> B-118): the key,
/// the folder and the stated type.
/// </summary>
public sealed class DefaultRecordFoldersWithAStatedType : TheoryData<string, string, string>
{
    /// <summary>Initializes two defaults in each list.</summary>
    public DefaultRecordFoldersWithAStatedType()
    {
        Add("recordFolders", "adr", "decision");
        Add("recordFolders", "lessons", "adr");
        Add("rootRecordFolders", ".spec/adr", "decision");
        Add("rootRecordFolders", ".spec/lessons", "adr");
    }
}

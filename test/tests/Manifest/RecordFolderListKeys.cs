namespace Specht.Tests.Manifest;

/// <summary>The two record folder lists, each of which a schema <c>0.5.0</c> manifest may not declare empty (<c>0001-F5</c> B-104, B-111).</summary>
public sealed class RecordFolderListKeys : TheoryData<string>
{
    /// <summary>Initializes <c>recordFolders</c> and <c>rootRecordFolders</c>.</summary>
    public RecordFolderListKeys()
    {
        Add("recordFolders");
        Add("rootRecordFolders");
    }
}

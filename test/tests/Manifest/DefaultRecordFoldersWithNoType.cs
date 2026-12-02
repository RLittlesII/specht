namespace Specht.Tests.Manifest;

/// <summary>
/// A default record folder of each list declared with no record type, as a JSON entry, and the default type it keeps
/// (<c>0001-F5</c> B-117): the key, the entry, the folder and the type.
/// </summary>
public sealed class DefaultRecordFoldersWithNoType : TheoryData<string, string, string, string>
{
    /// <summary>Initializes the five defaults as string entries, and one as an object entry with no type.</summary>
    public DefaultRecordFoldersWithNoType()
    {
        Add("recordFolders", "\"decisions\"", "decisions", "decision");
        Add("recordFolders", "\"adr\"", "adr", "adr");
        Add("recordFolders", "\"lessons\"", "lessons", "lesson");
        Add("recordFolders", """{ "name": "lessons" }""", "lessons", "lesson");
        Add("rootRecordFolders", "\".spec/adr\"", ".spec/adr", "adr");
        Add("rootRecordFolders", "\".spec/lessons\"", ".spec/lessons", "lesson");
    }
}

namespace Specht.Tests.Manifest;

/// <summary>
/// Each record folder key under each shipped version below schema <c>0.5.0</c>, the first that reads them
/// (<c>0001-F5</c> B-106).
/// </summary>
public sealed class RecordFolderKeysUnderOlderPins : TheoryData<string, string>
{
    /// <summary>Initializes the three keys under 0.1.0, 0.2.0, 0.2.1, 0.3.0, 0.3.1 and 0.4.0.</summary>
    public RecordFolderKeysUnderOlderPins()
    {
        foreach (var pin in new[] { "0.1.0", "0.2.0", "0.2.1", "0.3.0", "0.3.1", "0.4.0" })
        {
            foreach (var key in new[] { "recordFolders", "rootRecordFolders", "recordFile" })
            {
                Add(pin, key);
            }
        }
    }
}

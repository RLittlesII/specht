namespace Specht.Tests.Manifest;

/// <summary>
/// Each work-item key under each shipped version below schema <c>0.5.0</c>, the first that reads them
/// (<c>0001-F5</c> B-106).
/// </summary>
public sealed class WorkItemKeysUnderOlderPins : TheoryData<string, string>
{
    /// <summary>Initializes the three keys under 0.1.0, 0.2.0, 0.2.1, 0.3.0, 0.3.1 and 0.4.0.</summary>
    public WorkItemKeysUnderOlderPins()
    {
        foreach (var pin in new[] { "0.1.0", "0.2.0", "0.2.1", "0.3.0", "0.3.1", "0.4.0" })
        {
            foreach (var key in new[] { "workItemFiles", "workItemGrammar", "workItemSequence" })
            {
                Add(pin, key);
            }
        }
    }
}

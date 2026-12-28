namespace Specht.Tests.Manifest;

/// <summary>
/// Each shipped version that reads <c>ids</c> below schema <c>0.5.1</c>, with the member <c>feature</c> and the member
/// <c>epic</c>, neither of which it admits (<c>0001-F5</c> B-083; item <c>0512</c>).
/// </summary>
public sealed class PinsReadingFeatureAndEpicRecordsNowhere : TheoryData<string, string>
{
    /// <summary>Initializes the 0.4.0 and 0.5.0 rows of each member.</summary>
    public PinsReadingFeatureAndEpicRecordsNowhere()
    {
        foreach (var pin in new[] { "0.4.0", "0.5.0" })
        {
            Add(pin, "feature");
            Add(pin, "epic");
        }
    }
}

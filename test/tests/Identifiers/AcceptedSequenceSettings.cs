namespace Specht.Tests.Identifiers;

/// <summary>
/// A <c>sequence</c> sub-object C-25 accepts, as JSON, and the start and the width it gives (<c>0001-F19</c> B-087 to B-090,
/// B-126): each member set, each absent or <c>null</c>, the sub-object itself <c>null</c>, both ends of the width, and a start
/// no integer type holds.
/// </summary>
public sealed class AcceptedSequenceSettings : TheoryData<string, string, int>
{
    /// <summary>Initializes one row per accepted shape.</summary>
    public AcceptedSequenceSettings()
    {
        Add("""{ "start": 100, "width": 6 }""", "100", 6);
        Add("""{ "width": 6 }""", "1", 6);
        Add("""{ "start": 100 }""", "100", 4);
        Add("{}", "1", 4);
        Add("null", "1", 4);
        Add("""{ "start": null, "width": null }""", "1", 4);
        Add("""{ "start": 1, "width": 1 }""", "1", 1);
        Add("""{ "width": 255 }""", "1", 255);
        Add("""{ "start": 100000000000000000000000000000 }""", "100000000000000000000000000000", 4);
    }
}

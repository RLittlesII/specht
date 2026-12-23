namespace Specht.Tests.Manifest;

/// <summary>Each shipped version that reads <c>ids</c> below schema <c>0.5.1</c>, the first that admits an <c>item</c> record (<c>0001-F5</c> B-083, A-9).</summary>
public sealed class PinsReadingIdsBeforeItem : TheoryData<string>
{
    /// <summary>Initializes the 0.4.0 and 0.5.0 rows.</summary>
    public PinsReadingIdsBeforeItem()
    {
        Add("0.4.0");
        Add("0.5.0");
    }
}

namespace Specht.Tests.Identifiers;

/// <summary>
/// A width, the number held and the next number as written (<c>0001-F19</c> B-089, B-090; C-25): padded to four and to six
/// digits, filling its width exactly, and written whole where it is wider.
/// </summary>
public sealed class SequenceWidths : TheoryData<int, string, string>
{
    /// <summary>Initializes one row per width.</summary>
    public SequenceWidths()
    {
        Add(4, "0037", "0038");
        Add(6, "000037", "000038");
        Add(4, "9998", "9999");
        Add(4, "9999", "10000");
        Add(1, "9", "10");
    }
}

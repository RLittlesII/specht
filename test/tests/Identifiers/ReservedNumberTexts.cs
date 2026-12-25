namespace Specht.Tests.Identifiers;

/// <summary>
/// Reservation state's text and the number it holds (<c>0001-F19</c> B-083, C-24): with and without its line end, with white
/// space at either end, with leading zeros, and longer than any integer type.
/// </summary>
public sealed class ReservedNumberTexts : TheoryData<string, string>
{
    /// <summary>Initializes one row per spelling.</summary>
    public ReservedNumberTexts()
    {
        Add("40\n", "40");
        Add("40", "40");
        Add(" \t40\r\n", "40");
        Add("0040\n", "40");
        Add("100000000000000000000000000000\n", "100000000000000000000000000000");
    }
}

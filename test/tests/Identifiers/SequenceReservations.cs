namespace Specht.Tests.Identifiers;

/// <summary>
/// The number reserved, the tree's highest id and the start, each as digits, or nothing for the first two, and the number
/// reserved next (<c>0001-F19</c> B-082 to B-084, B-087, B-088; C-24): the start where there is neither, one above the only one
/// there is, one above the greater whichever it is, and one past the longest integer type.
/// </summary>
public sealed class SequenceReservations : TheoryData<string?, string?, string, string>
{
    /// <summary>Initializes one row per combination.</summary>
    public SequenceReservations()
    {
        Add(null, null, "1", "1");
        Add(null, null, "100", "100");
        Add(null, "37", "1", "38");
        Add(null, "37", "100", "38");
        Add("40", null, "1", "41");
        Add("40", "37", "1", "41");
        Add("37", "40", "1", "41");
        Add("40", "40", "100", "41");
        Add("99999999999999999999999999999", "37", "1", "100000000000000000000000000000");
    }
}

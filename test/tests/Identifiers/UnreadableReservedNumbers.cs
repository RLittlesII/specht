namespace Specht.Tests.Identifiers;

/// <summary>
/// Reservation state that is there and holds no readable number (<c>0001-F19</c> B-123): nothing, white space, a sign, a
/// fraction, another base, words, digits that are not ASCII, and more than one number.
/// </summary>
public sealed class UnreadableReservedNumbers : TheoryData<string>
{
    /// <summary>Initializes one row per text.</summary>
    public UnreadableReservedNumbers()
    {
        Add(string.Empty);
        Add(" \n");
        Add("-3\n");
        Add("+3\n");
        Add("2.5\n");
        Add("0x28\n");
        Add("1e2\n");
        Add("forty\n");
        Add("\u0664\u0660\n");
        Add("4 0\n");
        Add("40\n41\n");
    }
}

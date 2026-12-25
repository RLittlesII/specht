namespace Specht.Tests.Identifiers;

/// <summary>
/// A type's head, the names the tree holds and the next number (<c>0001-F19</c> B-010, B-082; A-11): a number counts after the
/// head in any letter case, with nothing or no letter or digit after it, and the greatest counts whatever the order or the
/// zeros. A name without the head, with no digits, or with a letter after them counts for nothing.
/// </summary>
public sealed class NumbersHeld : TheoryData<string, string[], string>
{
    /// <summary>Initializes one row per kind of name.</summary>
    public NumbersHeld()
    {
        Add("", [], "0001");
        Add("", ["0037-title.md"], "0038");
        Add("", ["0037"], "0038");
        Add("", ["0037.md"], "0038");
        Add("", ["37_title.md"], "0038");
        Add("", ["0009-nine.md", "0010-ten.md", "0002-two.md"], "0011");
        Add("", ["0038abcd-title.md"], "0001");
        Add("", ["0037-title.md", "0038abcd-title.md"], "0038");
        Add("", ["README.md", "k3m9xq2t-title.md"], "0001");
        Add("ADR-", ["ADR-0037-title.md"], "0038");
        Add("ADR-", ["adr-0037-title.md"], "0038");
        Add("ADR-", ["0050-title.md", "ADR-0037-title.md"], "0038");
    }
}

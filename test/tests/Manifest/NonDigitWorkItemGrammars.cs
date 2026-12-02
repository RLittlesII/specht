namespace Specht.Tests.Manifest;

/// <summary>
/// Work-item id grammars that compile and are none of B-116's texts, so a sequence file beside them is rejected
/// (<c>0001-F5</c> B-115, B-116): a letter before the digits, a count with a leading zero or of zero, one anchor alone, a
/// star, a range, and a class of letters.
/// </summary>
public sealed class NonDigitWorkItemGrammars : TheoryData<string>
{
    /// <summary>Initializes the near misses.</summary>
    public NonDigitWorkItemGrammars()
    {
        Add(@"[A-Z]\d{4}");
        Add(@"\d{04}");
        Add(@"\d{0}");
        Add(@"^\d+");
        Add(@"\d+$");
        Add("[0-9]*");
        Add(@"\d{1,4}");
        Add("[a-z]{4}");
    }
}

namespace Specht.Tests.Manifest;

/// <summary>
/// An <c>identifiers.epic</c> grammar, the ids it is tried on and the ones it matches whole (<c>0001-F19</c> A-13;
/// <c>0101-F8</c> C-15): anchored, unanchored, where an id that only holds a match is none, and with alternatives, each of
/// which must match whole.
/// </summary>
public sealed class EpicGrammars : TheoryData<string, string[], string[]>
{
    /// <summary>Initializes the anchored, unanchored and alternative rows.</summary>
    public EpicGrammars()
    {
        Add("^[0-9]{4}$", ["0324", "00324", "0324-x"], ["0324"]);
        Add("[0-9]{4}", ["0324", "00324", "E0324", "0324-x"], ["0324"]);
        Add("[0-9]{4}|E-[0-9]+", ["0324", "E-7", "0324-x", "xE-7"], ["0324", "E-7"]);
    }
}

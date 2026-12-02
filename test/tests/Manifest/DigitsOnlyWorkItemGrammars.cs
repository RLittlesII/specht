namespace Specht.Tests.Manifest;

/// <summary>
/// The digits-only work-item id grammars a sequence file may sit beside: <c>\d+</c>, <c>[0-9]+</c>, <c>\d{n}</c> and
/// <c>[0-9]{n}</c>, bare or between <c>^</c> and <c>$</c> (<c>0001-F5</c> B-116).
/// </summary>
public sealed class DigitsOnlyWorkItemGrammars : TheoryData<string>
{
    /// <summary>Initializes the eight spellings, and an <c>n</c> of two digits.</summary>
    public DigitsOnlyWorkItemGrammars()
    {
        Add(@"\d+");
        Add("[0-9]+");
        Add(@"\d{4}");
        Add("[0-9]{4}");
        Add(@"^\d+$");
        Add("^[0-9]+$");
        Add(@"^\d{4}$");
        Add("^[0-9]{4}$");
        Add(@"\d{10}");
    }
}

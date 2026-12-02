namespace Specht.Tests.Manifest;

/// <summary>Work-item id grammars that do not compile (<c>0001-F5</c> B-014; § 7 "The work-item values at schema 0.5.0").</summary>
public sealed class UncompilableWorkItemGrammars : TheoryData<string>
{
    /// <summary>Initializes an unclosed class and an unclosed group.</summary>
    public UncompilableWorkItemGrammars()
    {
        Add("[0-9");
        Add(@"(\d+");
    }
}

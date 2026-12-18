namespace Specht.Analysis.Tests.TestEvidence;

internal sealed class ImplementingMemberDeclarations : TheoryData<string, string>
{
    public ImplementingMemberDeclarations()
    {
        Add("public int Count { get; set; }", "P:Production.Reader.Count");
        Add("public int Count;", "F:Production.Reader.Count");
        Add("public event System.EventHandler Changed;", "E:Production.Reader.Changed");
    }
}

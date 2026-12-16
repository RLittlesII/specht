namespace Specht.Analysis.Tests.Policy;

/// <summary>A <c>codeAnalysis</c> value that is present, empty or invalid, a selection (<c>0201-F6</c> B-054).</summary>
public sealed class PresentCodeAnalysisValues : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public PresentCodeAnalysisValues()
    {
        Add("{}");
        Add("null");
        Add("[]");
        Add("\"analysis\"");
        Add("""{"projects":[{"path":"test/tests.csproj","targetFrameworks":[]}]}""");
    }
}

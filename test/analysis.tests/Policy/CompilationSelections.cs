namespace Specht.Analysis.Tests.Policy;

/// <summary>
/// A compilation's project path and target framework against the default policy, which declares
/// <c>test/tests.csproj</c> for <c>net10.0</c> alone, and whether a <c>projects</c> entry selects it (<c>0201-F6</c> B-070, B-072).
/// </summary>
public sealed class CompilationSelections : TheoryData<string, string, bool>
{
    public CompilationSelections()
    {
        Add("src/other.csproj", "net10.0", false);
        Add("test/tests.csproj", "net11.0", false);
        Add("test/tests.csproj", "net10.0", true);
    }
}

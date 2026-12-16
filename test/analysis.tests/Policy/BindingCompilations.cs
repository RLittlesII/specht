namespace Specht.Analysis.Tests.Policy;

/// <summary>
/// A compilation holding a malformed explicit binding, the project path it compiles and whether the default policy selects it
/// (<c>0201-F6</c> B-074).
/// </summary>
public sealed class BindingCompilations : TheoryData<string, bool>
{
    public BindingCompilations()
    {
        Add("src/other.csproj", false);
        Add("test/tests.csproj", true);
    }
}

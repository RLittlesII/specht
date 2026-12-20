using Xunit;

namespace Specht.Tests.Evidence;

public sealed class ChangedCompilationOnlyInputs : TheoryData<string>
{
    public ChangedCompilationOnlyInputs()
    {
        Add("src/production/production.dll");
        Add("src/read/.spec/README.md");
    }
}

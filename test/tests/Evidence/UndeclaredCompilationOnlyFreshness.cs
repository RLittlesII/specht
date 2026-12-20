using Xunit;

namespace Specht.Tests.Evidence;

public sealed class UndeclaredCompilationOnlyFreshness : TheoryData<bool>
{
    public UndeclaredCompilationOnlyFreshness()
    {
        Add(false);
        Add(true);
    }
}

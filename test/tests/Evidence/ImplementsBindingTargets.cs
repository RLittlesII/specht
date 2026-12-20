using Xunit;

namespace Specht.Tests.Evidence;

public sealed class ImplementsBindingTargets : TheoryData<string>
{
    public ImplementsBindingTargets()
    {
        Add("T:Shared.Production");
        Add("M:Shared.Production.Run");
    }
}

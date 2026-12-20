using Specht.Tool.Features.Evidence.Contract;
using Xunit;

namespace Specht.Tests.Evidence;

public sealed class LinkSupplyStates : TheoryData<string, TestEvidenceDiscoveryState, bool>
{
    public LinkSupplyStates()
    {
        Add("implementation", TestEvidenceDiscoveryState.CompilationOnly, true);
        Add("test", TestEvidenceDiscoveryState.CompilationOnly, false);
        Add("test", TestEvidenceDiscoveryState.Complete, true);
        Add("test", TestEvidenceDiscoveryState.Deferred, true);
        Add("implementation", TestEvidenceDiscoveryState.Complete, true);
    }
}

using Specht.Tool.Features.Evidence.Contract;
using Xunit;

namespace Specht.Tests.Evidence;

public sealed class CompilationOnlyStates : TheoryData<TestEvidenceDiscoveryState, bool>
{
    public CompilationOnlyStates()
    {
        Add(TestEvidenceDiscoveryState.Complete, false);
        Add(TestEvidenceDiscoveryState.Deferred, false);
        Add(TestEvidenceDiscoveryState.Unavailable, false);
        Add(TestEvidenceDiscoveryState.UnsupportedContract, false);
        Add(TestEvidenceDiscoveryState.CompilationOnly, true);
    }
}

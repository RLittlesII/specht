using Specht.Tool.Features.Evidence.Contract;
using Xunit;

namespace Specht.Tests.Evidence;

public sealed class ReportedArtifactStates : TheoryData<TestEvidenceDiscoveryState, bool, bool>
{
    public ReportedArtifactStates()
    {
        Add(TestEvidenceDiscoveryState.CompilationOnly, false, false);
        Add(TestEvidenceDiscoveryState.CompilationOnly, true, true);
        Add(TestEvidenceDiscoveryState.Complete, false, true);
        Add(TestEvidenceDiscoveryState.Complete, true, true);
    }
}

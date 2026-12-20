using AwesomeAssertions;
using Specht.Tool.Features.Evidence;
using Specht.Tool.Features.Evidence.Contract;

namespace Specht.Tests.Evidence;

/// <summary>Required-link and outcome decisions under 0201-F5 B-003, B-004, B-008 to B-010, B-017 to B-020 and B-049, B-050, B-053 and B-054.</summary>
[Trait("Tier", "Unit")]
public sealed class EvidenceGateUnitTests
{
    [Theory]
    [InlineData(true, false, false, "exempt")]
    [InlineData(true, true, false, "exempt")]
    [InlineData(false, true, false, "satisfied")]
    [InlineData(false, false, true, "unavailable")]
    [InlineData(false, false, false, "missing")]
    public void LinkInputs_WhenEvaluated_ShouldRetainTheirIndependentState(bool exempt, bool satisfied, bool incomplete, string expected)
    {
        // Given

        // When
        var state = EvidenceGate.LinkState(exempt, satisfied, incomplete);

        // Then
        state.Should().Be(expected);
    }

    [Theory]
    [InlineData("passed", true)]
    [InlineData("failed", false)]
    [InlineData("skipped", false)]
    [InlineData("notRun", false)]
    [InlineData("aborted", false)]
    [InlineData(null, false)]
    public void AnExecutionOutcome_WhenEvaluated_ShouldPassOnlyIfPassed(string? outcome, bool expected)
    {
        // Given

        // When
        var passes = EvidenceGate.Passed(outcome);

        // Then
        passes.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(GatedCases))]
    public void AnOwnershipAndPlannedState_WhenEvaluated_ShouldGateOnlyAnOwnedCaseThatIsNotPlanned(bool? owned, bool planned, bool expected)
    {
        // Given

        // When
        var gated = EvidenceGate.Gated(owned, planned);

        // Then
        gated.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(PlannedLinkSets))]
    public void ScenarioLinkStatesOfOneCase_WhenEvaluated_ShouldBePlannedOnlyWhenEveryLinkIsPlanned(string[] linkStates, bool expected)
    {
        // Given

        // When
        var planned = EvidenceGate.Planned(linkStates);

        // Then
        planned.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(CompilationOnlyStates))]
    public void ADiscoveryState_WhenEvaluated_ShouldBeCompilationOnlyOnlyForTheCompilationOnlyState(TestEvidenceDiscoveryState state, bool expected)
    {
        // Given

        // When
        var compilationOnly = EvidenceGate.CompilationOnly(state);

        // Then
        compilationOnly.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(LinkSupplyStates))]
    public void ALinkKindAndDiscoveryState_WhenEvaluated_ShouldSupplyEveryLinkButATestLinkFromACompilationOnlyArtifact(string kind,
        TestEvidenceDiscoveryState state, bool expected)
    {
        // Given

        // When
        var supplies = EvidenceGate.SuppliesLink(kind, state);

        // Then
        supplies.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(ReportedArtifactStates))]
    public void ADiscoveryStateAndDeclaration_WhenEvaluated_ShouldLeaveUnreportedOnlyACompilationOnlyArtifactOfAnUndeclaredProject(
        TestEvidenceDiscoveryState state, bool projectDeclared, bool expected)
    {
        // Given

        // When
        var reported = EvidenceGate.Reported(state, projectDeclared);

        // Then
        reported.Should().Be(expected);
    }

    [Theory]
    [InlineData(false, false, false, false, 0)]
    [InlineData(false, false, false, true, 1)]
    [InlineData(false, false, true, true, 2)]
    [InlineData(false, true, true, true, 4)]
    [InlineData(true, true, true, true, 3)]
    public void OverlappingFailures_WhenFolded_ShouldUseDocumentedPrecedence(
        bool invalid, bool selectionMissing, bool incomplete, bool policyFailure, int expected)
    {
        // Given

        // When
        var code = EvidenceGate.ExitCode(invalid, selectionMissing, incomplete, policyFailure);

        // Then
        code.Should().Be(expected);
    }
}

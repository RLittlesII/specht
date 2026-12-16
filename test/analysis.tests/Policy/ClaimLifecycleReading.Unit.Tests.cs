using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Analysis.Bindings;
using Specht.Analysis.Policy;

namespace Specht.Analysis.Tests.Policy;

[Trait("Tier", "Unit")]
public sealed class ClaimLifecycleReadingUnitTests
{
    [Theory]
    [ClassData(typeof(UnrecognizedClaimStatuses))]
    public void UnrecognizedClaimStatus_WhenRead_ShouldLeaveAnalysisAvailableAndOnlyThatClaimIneligible(string status)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var index = inputs.FindIndex(static input => input.Kind == "feature");
        var rows = "| need/7 | A synthetic need | Agreement | " + status + " |\n| need/8 | Another need | Agreement | Active |";
        inputs[index] = inputs[index] with { Text = inputs[index].Text!.Replace("| need/7 | A synthetic need | Agreement | Active |", rows) };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
        var resolver = new BindingResolver(snapshot.Catalog!, snapshot.Policy!.Bindings);
        var unrecognized = resolver.Resolve(new ClaimReference(null, "cap:read", "need/7"));
        unrecognized.Status.Should().Be(BindingResolution.Resolved);
        unrecognized.IsEligible.Should().BeFalse();
        resolver.Resolve(new ClaimReference(null, "cap:read", "need/8")).IsEligible.Should().BeTrue();
    }

    [Theory]
    [ClassData(typeof(UnrecognizedFeatureLifecycles))]
    public void UnrecognizedFeatureLifecycle_WhenAClaimsTableRecordIsRead_ShouldLeaveAnalysisAvailableAndItsClaimsIneligible(string lifecycle)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var index = inputs.FindIndex(static input => input.Kind == "feature");
        inputs[index] = inputs[index] with { Text = inputs[index].Text!.Replace("spec_status: draft", "spec_status: " + lifecycle) };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
        var result = new BindingResolver(snapshot.Catalog!, snapshot.Policy!.Bindings).Resolve(new ClaimReference(null, "cap:read", "need/7"));
        result.Status.Should().Be(BindingResolution.Resolved);
        result.IsEligible.Should().BeFalse();
    }

    [Theory]
    [ClassData(typeof(MappedClaimStatuses))]
    public void MappedClaimStatus_WhenRead_ShouldReadTheCellAsItsMappedState(string spelling, string state, string builtIn, bool eligible)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["codeAnalysis"]!["records"]!["claimStatuses"] = new JsonObject { [spelling] = state };
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        var index = inputs.FindIndex(static input => input.Kind == "feature");
        inputs[index] = inputs[index] with { Text = inputs[index].Text!.Replace("| Agreement | Active |", "| Agreement | " + spelling + " |") };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
        var result = new BindingResolver(snapshot.Catalog!, snapshot.Policy!.Bindings).Resolve(new ClaimReference(null, "cap:read", "need/7"));
        result.Status.Should().Be(BindingResolution.Resolved);
        result.Target!.State.Should().Be(builtIn);
        result.IsEligible.Should().Be(eligible);
    }

    [Theory]
    [ClassData(typeof(AnnotatedClaimStatuses))]
    public void AnnotatedOrRecasedClaimStatus_WhenRead_ShouldCompareTheWholeTrimmedCellOrdinallyAndReadItAsUnrecognized(string status)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["codeAnalysis"]!["records"]!["claimStatuses"] = new JsonObject { ["Proposed"] = "active" };
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        var index = inputs.FindIndex(static input => input.Kind == "feature");
        inputs[index] = inputs[index] with { Text = inputs[index].Text!.Replace("| Agreement | Active |", "| Agreement | " + status + " |") };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
        var result = new BindingResolver(snapshot.Catalog!, snapshot.Policy!.Bindings).Resolve(new ClaimReference(null, "cap:read", "need/7"));
        result.Status.Should().Be(BindingResolution.Resolved);
        result.IsEligible.Should().BeFalse();
    }

    [Theory]
    [ClassData(typeof(EmptyClaimStatusOmissions))]
    public void EmptyClaimStatus_WhenRead_ShouldReadAnOmittedLifecycleUnderThePinnedOmissionPolicy(bool claimEligible)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["lifecycleOmissions"] = new JsonObject { ["feature"] = false, ["claim"] = claimEligible, ["adr"] = false };
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        var mappings = inputs.FindIndex(static input => input.Kind == "mappings");
        var fields = JsonNode.Parse(inputs[mappings].Text!)!;
        fields["/omissions"] = "/lifecycleOmissions";
        inputs[mappings] = inputs[mappings] with { Text = fields.ToJsonString() };
        var index = inputs.FindIndex(static input => input.Kind == "feature");
        inputs[index] = inputs[index] with { Text = inputs[index].Text!.Replace("| Agreement | Active |", "| Agreement |  |") };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
        var result = new BindingResolver(snapshot.Catalog!, snapshot.Policy!.Bindings).Resolve(new ClaimReference(null, "cap:read", "need/7"));
        result.Status.Should().Be(BindingResolution.Resolved);
        result.Target!.State.Should().BeNull();
        result.IsEligible.Should().Be(claimEligible);
    }

    [Theory]
    [ClassData(typeof(InvalidClaimStatusMappings))]
    public void RejectedClaimStatusMapping_WhenRead_ShouldFailAtTheConfigurationNamingTheFieldAndItsFault(string claimStatuses, string message)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["lifecycleMarkers"]!["withdrawn"] = "Retracted";
        configuration["lifecycleMarkers"]!["superseded"] = "Replaced";
        configuration["codeAnalysis"]!["records"]!["claimStatuses"] = JsonNode.Parse(claimStatuses);
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Failures.Should().Equal(new AnalysisInputFailure("config/consumer.json", message));
    }

    [Theory]
    [ClassData(typeof(NonObjectClaimStatusMappings))]
    public void ClaimStatusMappingThatIsNotAnObject_WhenRead_ShouldFailWithTheGenericInputFailure(string claimStatuses)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["codeAnalysis"]!["records"]!["claimStatuses"] = JsonNode.Parse(claimStatuses);
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Failures.Should().ContainSingle().Which.Message.Should()
            .Be("Required consumer input is missing, invalid or incompatible with its explicit mappings.");
    }
}

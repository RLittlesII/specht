using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Analysis.Policy;
using Specht.Analysis.Tests.Gherkin;

namespace Specht.Analysis.Tests.Policy;

[Trait("Tier", "Unit")]
public sealed class ManifestExclusionsUnitTests
{
    [Theory]
    [ClassData(typeof(ExcludedSpecifications))]
    public void ASpecificationUnderADirectoryAnExclusionNames_WhenRead_ShouldNotBeAnalysed(string entry, string path)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["exclusions"] = new JsonArray(entry);
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        inputs.Add(new AnalysisInputFixture().WithKind("feature").WithRelativePath(path).WithText(RejectedSpecification));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
        snapshot.Catalog!.Features.Select(static feature => feature.RelativePath).Should().Equal("src/read/.spec/README.md");
    }

    [Theory]
    [ClassData(typeof(UnexcludedSpecifications))]
    public void ASpecificationUnderNoDirectoryAnExclusionNames_WhenRead_ShouldBeAnalysed(string entry, string path)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["exclusions"] = new JsonArray(entry);
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        inputs.Add(new AnalysisInputFixture().WithKind("feature").WithRelativePath(path).WithText(RejectedSpecification));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Failures.Should().ContainSingle().Which.RelativePath.Should().Be(path);
    }

    [Fact]
    public void AnAdrUnderADirectoryAnExclusionNames_WhenRead_ShouldBeAnalysedAsDelivered()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["exclusions"] = new JsonArray("adr");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Catalog!.Adrs.Select(static adr => adr.RelativePath).Should().Equal(".spec/adr/0012.md");
    }

    [Fact]
    public void AScenarioUnderADirectoryAnExclusionNames_WhenRead_ShouldBeAnalysedAsDelivered()
    {
        // Given
        var inputs = new GherkinInputs().Merge("""{"exclusions":["features"]}""").Inputs;

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Catalog!.Features.Should().ContainSingle().Which.Claims.Select(static claim => claim.Id).Should().Equal("REQ-FIX-001");
    }

    [Fact]
    public void AClaimFileSetRecordUnderADirectoryAnExclusionNames_WhenRead_ShouldFailAtTheRecordPath()
    {
        // Given
        var inputs = new GherkinInputs()
            .Replace("feature", GherkinInputs.RecordPath, "---\nid: arithmetic\nspec_status: approved\n---\n# Arithmetic\n")
            .Merge("""
                {"exclusions":["/src/arithmetic"],
                 "codeAnalysis":{"records":{"claimFileSets":[
                  {"glob":".spec/features/arithmetic/*.feature","feature":"arithmetic","record":"src/arithmetic/.spec/README.md"}]}}}
                """).Inputs;

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Catalog.Should().BeNull();
        snapshot.Failures.Should().ContainSingle().Which.RelativePath.Should().Be(GherkinInputs.RecordPath);
    }

    [Fact]
    public void AClaimFileSetRecordUnderNoDirectoryAnExclusionNames_WhenRead_ShouldBeTheFeaturesRecord()
    {
        // Given
        var inputs = new GherkinInputs()
            .Replace("feature", GherkinInputs.RecordPath, "---\nid: arithmetic\nspec_status: approved\n---\n# Arithmetic\n")
            .Merge("""
                {"exclusions":["/src/other"],
                 "codeAnalysis":{"records":{"claimFileSets":[
                  {"glob":".spec/features/arithmetic/*.feature","feature":"arithmetic","record":"src/arithmetic/.spec/README.md"}]}}}
                """).Inputs;

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeTrue();
        var feature = snapshot.Catalog!.Features.Should().ContainSingle().Subject;
        feature.RelativePath.Should().Be(GherkinInputs.RecordPath);
        feature.State.Should().Be("approved");
    }

    [Theory]
    [ClassData(typeof(MalformedExclusions))]
    public void AnExclusionsValueThatIsNotAListOfDirectoryEntries_WhenRead_ShouldFailAtTheManifest(string value)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["exclusions"] = JsonNode.Parse(value);
        inputs[0] = inputs[0] with { RelativePath = ".specht/manifest.json", Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Catalog.Should().BeNull();
        var failure = snapshot.Failures.Should().ContainSingle().Subject;
        failure.RelativePath.Should().Be(".specht/manifest.json");
        failure.Message.Should().Be("Required consumer input is missing, invalid or incompatible with its explicit mappings.");
    }

    [Theory]
    [ClassData(typeof(SpecificationPaths))]
    public void ASpecificationUnderAnyDirectory_WhenTheManifestHasNoExclusionsKey_ShouldBeAnalysed(string path)
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        inputs.Add(new AnalysisInputFixture().WithKind("feature").WithRelativePath(path).WithText(RejectedSpecification));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Failures.Should().ContainSingle().Which.RelativePath.Should().Be(path);
    }

    [Fact]
    public void ASelectedFeatureUnderADirectoryAnExclusionNames_WhenRead_ShouldFailAsAMissingSelectedFeature()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["exclusions"] = new JsonArray("/src/read");
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Available.Should().BeFalse();
        snapshot.Catalog.Should().BeNull();
        var failure = snapshot.Failures.Should().ContainSingle().Subject;
        failure.RelativePath.Should().Be("config/consumer.json");
        failure.Message.Should().Be("Required consumer input is missing, invalid or incompatible with its explicit mappings.");
    }

    private const string RejectedSpecification = """
        ---
        id: cap:draft
        ---
        ## 3. Acceptance Criteria
        | ID | Claim | Source | Status |
        | --- | --- | --- | --- |
        | need/8 | A draft need | Agreement | Active |
        """;
}

using System.IO.Abstractions.TestingHelpers;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Model;
using Specht.Rules;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Tests.Rules.WorkItemIds;

/// <summary>
/// <c>SPEC5005</c> and <c>SPEC5006</c>, over a synthetic tree in an in-memory file system, read by the model reader and
/// evaluated by the composed rules (<c>0101-F8</c> B-001 to B-010, B-017 to B-034; § 7, items <c>0472</c> and <c>0473</c>):
/// every file claiming a work-item id another file also claims is an error naming the id and every claimant in ordinal
/// path order, an epic counting only where the epic grammar is declared; nothing else is a claimant; a task id stays
/// <c>SPEC5004</c>'s; a named sequence file that is missing, is not one id, or is behind the highest id present by number
/// is one error; both ids are errors by default and the rule settings disable them; and below <c>0.5.0</c> neither is
/// evaluated or counted. Unless a test says otherwise, the manifest pins <c>0.5.0</c> and excludes <c>obj</c> alone.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class WorkItemIdRulesUnitTests
{
    [Theory]
    [ClassData(typeof(ClaimedTwiceTrees))]
    public void WorkItemAndEpicTrees_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachClaimantOfAWorkItemIdAnotherFileAlsoClaims(
        string members, string[] paths, string[] texts, string[] expected)
    {
        // Given
        var tree = paths.Zip(texts, static (path, text) => (Path: path, Text: text)).ToArray();

        // When
        var violations = Evaluate(members, tree).Violations;

        // Then
        violations.Where(static violation => WorkItemIdRules.Contains(violation.RuleId))
            .Select(static violation =>
                $"{violation.Severity} {violation.RuleId} {violation.File}({violation.Line}) [{violation.Identifier}] {violation.Message} "
                + $"grammar={violation.Expected?["grammar"]?.GetValue<string>()} value={violation.Expected?["value"]?.GetValue<string>()} "
                + $"first={violation.Expected?["firstDeclaration"]?.GetValue<string>()}")
            .Should()
            .Equal(expected);
    }

    [Theory]
    [ClassData(typeof(SequenceTrees))]
    public void SequenceFileTrees_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnASequenceFileThatIsMissingNotOneIdOrBehindTheHighestIdPresent(
        string members, bool indented, string[] paths, string[] texts, string[] expected, string[] values)
    {
        // Given
        var tree = paths.Zip(texts, static (path, text) => (Path: path, Text: text)).ToArray();

        // When
        var findings = Evaluate(members, tree, indented).Violations.Where(static violation => violation.RuleId is "SPEC5006" or "SPEC046").ToArray();

        // Then
        findings.Select(static violation =>
                $"{violation.Severity} {violation.RuleId} {violation.File}({violation.Line}) [{violation.Identifier}] {violation.Message}")
            .Should()
            .Equal(expected);
        findings.Select(static violation => violation.Expected)
            .Should()
            .Equal(values.Select(static value => JsonNode.Parse(value)), static (actual, value) => JsonNode.DeepEquals(actual, value));
    }

    [Fact]
    public void ATaskIdTwoChildItemsCarry_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedReusedOnceBySpec5004AndByNoWorkItemIdRule()
    {
        // Given
        (string Path, string Text)[] tree =
        [
            ("src/a/.spec/README.md", "---\nid: F1\n---\n\n# Specification: F1\n"),
            ("src/a/.spec/0007-01-a.md", "---\nid: \"0007-01\"\nparent: \"F1\"\ntype: task\n---\n\n# Item\n"),
            ("src/a/.spec/0007-01-b.md", "---\nid: \"0007-01\"\nparent: \"F1\"\ntype: task\n---\n\n# Item\n"),
        ];

        // When
        var violations = Evaluate(ClaimedTwiceTrees.WorkItems, tree).Violations;

        // Then
        violations.Where(static violation => violation.RuleId == "SPEC5004" && violation.Message.Contains("is already used by", StringComparison.Ordinal))
            .Select(static violation => $"{violation.File} [{violation.Identifier}]")
            .Should().Equal("src/a/.spec/0007-01-b.md [0007-01]");
        violations.Should().NotContain(static violation => WorkItemIdRules.Contains(violation.RuleId));
    }

    [Fact]
    public void ADoubledWorkItemId_WhenTheManifestSetsBothWorkItemIdRulesOff_ShouldReportNoWorkItemIdFinding()
    {
        // Given
        (string Path, string Text)[] tree =
            [("a/.issue/0118-a.yml", string.Empty), ("b/.issue/0118-b.yml", string.Empty), (".issue/.sequence", "0117")];
        var members = JsonNode.Parse(SequenceTrees.Sequenced)!.AsObject();
        members["rules"] = new JsonObject { ["SPEC5005"] = "off", ["SPEC5006"] = "off" };

        // When
        var violations = Evaluate(members.ToJsonString(), tree).Violations;

        // Then
        violations.Should().NotContain(static violation => WorkItemIdRules.Contains(violation.RuleId));
    }

    [Theory]
    [ClassData(typeof(PinsBeforeWorkItemIdRules))]
    public void TwoTrackerFilesSharingAnId_WhenEvaluatedUnderAPinBelowZeroFiveZero_ShouldNeitherBeReportedNorCountTheWorkItemIdRules(
        string pin, int rulesEvaluated)
    {
        // Given
        (string Path, string Text)[] tree = [("a/.issue/0118-a.yml", string.Empty), ("b/.issue/0118-b.yml", string.Empty)];

        // When
        var report = Evaluate(new JsonObject { ["schemaVersion"] = pin }.ToJsonString(), tree);

        // Then
        report.Violations.Should().NotContain(static violation => WorkItemIdRules.Contains(violation.RuleId));
        report.RulesEvaluated.Should().Be(rulesEvaluated);
    }

    [Fact]
    public void TheShippedZeroFiveZeroManifest_WhenItsRuleLevelsAreRead_ShouldSetSpec5005AndSpec5006ToError()
    {
        // Given
        SemanticVersion.TryParse("0.5.0", out var pin).Should().BeTrue();

        // When
        var rules = JsonNode.Parse(EngineServices.Versions().Find(pin!)!.Manifest)!["rules"]!.AsObject();

        // Then
        rules.Where(static entry => entry.Key is "SPEC5005" or "SPEC5006")
            .Select(static entry => $"{entry.Key} {entry.Value!.GetValue<string>()}")
            .Should()
            .Equal("SPEC5005 error", "SPEC5006 error");
    }

    [Fact]
    public void AZeroFiveZeroManifestNamingNeitherWorkItemIdRule_WhenItsRuleEntriesAreRead_ShouldGiveBothErrorByDefaultAndInEffect()
    {
        // Given
        var parser = EngineServices.Parser();
        var reader = new RuleEntriesReader(EngineServices.Reader(new MockFileSystem()), parser, new SpechtDocumentParser(new FrontmatterReader()));
        var structure = parser.Parse("""{ "schemaVersion": "0.5.0" }""");

        // When
        var entries = reader.Read(structure);

        // Then
        entries.Where(static entry => entry.Id is "SPEC5005" or "SPEC5006")
            .Select(static entry => $"{entry.Id} {entry.DefaultSeverity} {entry.EffectiveLevel}")
            .Should()
            .Equal("SPEC5005 Error Error", "SPEC5006 Error Error");
    }

    private static SpechtReport Evaluate(string members, (string Path, string Text)[] files, bool indented = false)
    {
        var manifest = JsonNode.Parse(members)!.AsObject();
        manifest["schemaVersion"] ??= "0.5.0";
        manifest["exclusions"] = new JsonArray("obj");

        var fileSystem = new MockFileSystem(
            files.Append((Path: SpechtTree.ManifestPath, Text: manifest.ToJsonString(indented ? Indented : null)))
                .ToDictionary(
                    static file => Path.Combine(["repo", .. file.Path.Split('/')]),
                    static file => new MockFileData(file.Text)));
        var model = EngineServices.Reader(fileSystem).Read(fileSystem.Path.GetFullPath("repo"), null);
        return new SpechtEvaluator(EngineServices.Rules(), new SpechtViolationOrder()).Evaluate(model);
    }

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    private static readonly string[] WorkItemIdRules = ["SPEC5005", "SPEC5006", "SPEC045", "SPEC046"];
}

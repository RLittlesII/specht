using System.IO.Abstractions.TestingHelpers;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Evaluation;
using Specht.Model;
using Specht.Tests.Rules.DuplicateIds;
using Specht.Tests.Shared;

namespace Specht.Tests.Rules.RecordNumbers;

/// <summary>
/// <c>SPEC3005</c> over a synthetic tree in an in-memory file system, read by the model reader and evaluated by the
/// composed rules (<c>0101-F7</c> B-001 to B-028; § 7, item <c>0469</c>): every record file whose number another record
/// file in the same record folder opens with is an error at line 0 naming the number and every claimant in ordinal path
/// order; the number is read from the file name alone; the manifest's rule settings disable the rule; and below
/// <c>0.5.0</c> it is neither evaluated nor counted. Unless a test says otherwise, the manifest pins <c>0.5.0</c> and
/// excludes <c>obj</c> and <c>/.spec</c>.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class DuplicateRecordNumberRuleUnitTests
{
    [Theory]
    [ClassData(typeof(ClaimedRecordNumbers))]
    public void RecordFolders_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRecordFileWhoseNumberAnotherRecordFileInItsFolderOpensWith(
        string members, string[] files, string[] expected)
    {
        // Given
        var tree = files.Select(static path => (Path: path, Text: Content(path))).ToArray();

        // When
        var violations = Evaluate(members, tree).Violations;

        // Then
        violations.Where(static violation => RecordNumberRule.Contains(violation.RuleId))
            .Select(static violation =>
                $"{violation.Severity} {violation.RuleId} {violation.File}({violation.Line}) [{violation.Identifier}] {violation.Message} "
                + $"grammar={violation.Expected?["grammar"]?.GetValue<string>()} value={violation.Expected?["value"]?.GetValue<string>()} "
                + $"first={violation.Expected?["firstDeclaration"]?.GetValue<string>()}")
            .Should()
            .Equal(expected);
    }

    [Fact]
    public void TwoRecordsWhoseTitlesStateOneNumber_WhenTheirFileNamesOpenWithTwoNumbers_ShouldReportNoRecordNumberFinding()
    {
        // Given
        (string Path, string Text)[] tree =
        [
            ("src/a/.spec/README.md", Content("README.md")),
            ("src/a/.spec/decisions/0003-first-call.md", "---\ntitle: \"Decision 0003\"\n---\n\n# Decision 0003\n"),
            ("src/a/.spec/decisions/0004-second-call.md", "---\ntitle: \"Decision 0003\"\n---\n\n# Decision 0003\n"),
            ("src/a/.spec/decisions/0005-third-call.md", "# Record\n"),
            ("src/a/.spec/decisions/0005-fourth-call.md", "# Record\n"),
        ];

        // When
        var violations = Evaluate("{}", tree).Violations;

        // Then
        violations.Where(static violation => RecordNumberRule.Contains(violation.RuleId))
            .Select(static violation => $"{violation.File} [{violation.Identifier}]")
            .Should()
            .Equal("src/a/.spec/decisions/0005-fourth-call.md [0005]", "src/a/.spec/decisions/0005-third-call.md [0005]");
    }

    [Fact]
    public void ARecordNumberClaimedTwice_WhenTheManifestSetsTheRecordNumberRuleOff_ShouldReportNoRecordNumberFinding()
    {
        // Given
        (string Path, string Text)[] tree =
        [
            ("src/a/.spec/README.md", Content("README.md")),
            ("src/a/.spec/decisions/0003-first-call.md", "# Record\n"),
            ("src/a/.spec/decisions/0003-second-call.md", "# Record\n"),
        ];

        // When
        var report = Evaluate("""{ "rules": { "SPEC3005": "off" } }""", tree);

        // Then
        report.Violations.Should().NotContain(static violation => RecordNumberRule.Contains(violation.RuleId));
    }

    [Theory]
    [ClassData(typeof(PinsBeforeDuplicateIdRules))]
    public void ARecordNumberClaimedTwice_WhenEvaluatedUnderAPinBelowZeroFiveZero_ShouldNeitherBeReportedNorCountTheRecordNumberRule(
        string pin, int rulesEvaluated)
    {
        // Given
        (string Path, string Text)[] tree =
        [
            ("src/a/.spec/README.md", Content("README.md")),
            ("src/a/.spec/decisions/0003-first-call.md", "# Record\n"),
            ("src/a/.spec/decisions/0003-second-call.md", "# Record\n"),
        ];

        // When
        var report = Evaluate(new JsonObject { ["schemaVersion"] = pin }.ToJsonString(), tree);

        // Then
        report.Violations.Should().NotContain(static violation => RecordNumberRule.Contains(violation.RuleId));
        report.RulesEvaluated.Should().Be(rulesEvaluated);
    }

    private static string Content(string path) =>
        path.EndsWith("README.md", StringComparison.Ordinal) || path.EndsWith("spec.md", StringComparison.Ordinal)
        || path.EndsWith("specification.md", StringComparison.Ordinal)
            ? "---\nid: F1\n---\n"
            : "# Record\n";

    private static SpechtReport Evaluate(string members, (string Path, string Text)[] files)
    {
        var manifest = JsonNode.Parse(members)!.AsObject();
        manifest["schemaVersion"] ??= "0.5.0";
        manifest["exclusions"] ??= new JsonArray("obj", "/.spec");

        var fileSystem = new MockFileSystem(
            files.Append((Path: SpechtTree.ManifestPath, Text: manifest.ToJsonString()))
                .ToDictionary(
                    static file => Path.Combine(["repo", .. file.Path.Split('/')]),
                    static file => new MockFileData(file.Text)));
        var model = EngineServices.Reader(fileSystem).Read(fileSystem.Path.GetFullPath("repo"), null);
        return new SpechtEvaluator(EngineServices.Rules(), new SpechtViolationOrder()).Evaluate(model);
    }

    private static readonly string[] RecordNumberRule = ["SPEC3005", "SPEC092"];
}

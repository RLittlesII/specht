using System.IO.Abstractions.TestingHelpers;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Evaluation;
using Specht.Model;
using Specht.Rules.DuplicateIds;
using Specht.Tests.Shared;

namespace Specht.Tests.Rules.DuplicateIds;

/// <summary>
/// <c>SPEC3003</c> and <c>SPEC3004</c> over a synthetic tree in an in-memory file system, read by the model reader and
/// evaluated by the composed rules (<c>0101-F6</c> B-001 to B-015; § 7, item <c>0468</c>): a § 4 row whose first cell
/// repeats an earlier row's constraint id, and a § 11 row whose first cell repeats an earlier row's open-question id, is
/// an error on its own line naming the id and the first row's line; nothing else is a declaration; a claim id stays
/// <c>SPEC4003</c>'s; the manifest's rule settings disable both; and below <c>0.5.0</c> neither is evaluated or counted.
/// Unless a test says otherwise, the manifest pins <c>0.5.0</c> and excludes <c>obj</c> alone.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class DuplicateIdRulesUnitTests
{
    [Theory]
    [ClassData(typeof(DuplicateRowIdTables))]
    public void ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable(
        string[] specifications, string[] expected)
    {
        // Given
        var tree = specifications.Select(static (text, index) => (Path: $"src/{(char) ('a' + index)}/.spec/README.md", Text: text)).ToArray();

        // When
        var violations = Evaluate("{}", tree).Violations;

        // Then
        violations.Where(static violation => DuplicateIdRules.Contains(violation.RuleId))
            .Select(static violation =>
                $"{violation.Severity} {violation.RuleId} {violation.File}({violation.Line}) [{violation.Identifier}] {violation.Message} "
                + $"grammar={violation.Expected?["grammar"]?.GetValue<string>()} first={violation.Expected?["firstDeclarationLine"]?.GetValue<int>()}")
            .Should()
            .Equal(expected);
    }

    [Fact]
    public void AClaimIdDeclaredTwice_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedOnceBySpec4003AndByNoDuplicateIdRule()
    {
        // Given
        (string Path, string Text)[] tree =
        [
            (
                "src/a/.spec/README.md",
                "---\nid: F1\n---\n\n## 3. Acceptance Criteria\n\n| ID | Claim | Source | Status |\n| -- | ----- | ------ | ------ |\n"
                + "| B-001 | It holds. | brd | Active |\n| B-002 | It holds. | brd | Active |\n| B-002 | It holds. | brd | Active |\n"),
        ];

        // When
        var violations = Evaluate("{}", tree).Violations;

        // Then
        violations.Where(static violation => violation.RuleId == "SPEC4003").Select(static violation => violation.Identifier)
            .Should().Equal("B-002");
        violations.Should().NotContain(static violation => DuplicateIdRules.Contains(violation.RuleId));
    }

    [Fact]
    public void DoubledConstraintAndOpenQuestionIds_WhenTheManifestSetsBothDuplicateIdRulesOff_ShouldReportNoDuplicateIdFinding()
    {
        // Given
        (string Path, string Text)[] tree =
        [
            (
                "src/a/.spec/README.md",
                "---\nid: F1\n---\n\n## 4. Constraints\n\n| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n"
                + "| C-2 | Must hold. | Nothing |\n| C-2 | Must hold. | Nothing |\n\n"
                + "## 11. Open Questions\n\n| ID | Question | Blocks | Resolution |\n| -- | -------- | ------ | ---------- |\n"
                + "| OQ-2 | Which? | Nothing | Open |\n| OQ-2 | Which? | Nothing | Open |\n"),
        ];

        // When
        var violations = Evaluate("""{ "rules": { "SPEC3003": "off", "SPEC3004": "off" } }""", tree).Violations;

        // Then
        violations.Should().NotContain(static violation => DuplicateIdRules.Contains(violation.RuleId));
    }

    [Theory]
    [ClassData(typeof(PinsBeforeDuplicateIdRules))]
    public void ADoubledConstraintId_WhenEvaluatedUnderAPinBelowZeroFiveZero_ShouldNeitherBeReportedNorCountTheDuplicateIdRules(
        string pin, int rulesEvaluated)
    {
        // Given
        (string Path, string Text)[] tree =
        [
            (
                "src/a/.spec/README.md",
                "---\nid: F1\n---\n\n## 4. Constraints\n\n| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n"
                + "| C-1 | Must hold. | Nothing |\n| C-2 | Must hold. | Nothing |\n| C-2 | Must hold. | Nothing |\n"),
        ];

        // When
        var report = Evaluate(new JsonObject { ["schemaVersion"] = pin }.ToJsonString(), tree);

        // Then
        report.Violations.Should().NotContain(static violation => DuplicateIdRules.Contains(violation.RuleId));
        report.RulesEvaluated.Should().Be(rulesEvaluated);
    }

    [Fact]
    public void ADoubledConstraintIdUnderARetitledConstraintsRole_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedInTheSectionTheRoleNamesCitedByItsReference()
    {
        // Given
        var sections = EngineServices.Parser().Parse(new JsonObject { ["schemaVersion"] = "0.5.0" }.ToJsonString()).Sections;
        var members = new JsonObject
        {
            ["sections"] = new JsonArray(sections.Select(static title => (JsonNode?) (title == "4. Constraints" ? "Limits" : title)).ToArray()),
            ["roles"] = new JsonObject { ["constraints"] = "Limits" },
        };
        (string Path, string Text)[] tree =
        [
            (
                "src/a/.spec/README.md",
                "---\nid: F1\n---\n\n## Limits\n\n| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n"
                + "| C-2 | Must hold. | Nothing |\n| C-2 | Must hold. | Nothing |\n"),
        ];

        // When
        var violations = Evaluate(members.ToJsonString(), tree).Violations;

        // Then
        violations.Where(static violation => DuplicateIdRules.Contains(violation.RuleId))
            .Select(static violation => $"{violation.RuleId} {violation.File}({violation.Line}) {violation.Message}")
            .Should()
            .Equal("SPEC3003 src/a/.spec/README.md(10) constraint 'C-2' is declared twice in ## Limits (also at line 9)");
    }

    [Fact]
    public void TheSharedCheck_WhenTheModelIsReadUnderAPinThatDeclaresNoIdRecords_ShouldReportNothing()
    {
        // Given
        (string Path, string Text)[] tree =
        [
            (
                "src/a/.spec/README.md",
                "---\nid: F1\n---\n\n## 4. Constraints\n\n| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n"
                + "| C-2 | Must hold. | Nothing |\n| C-2 | Must hold. | Nothing |\n"),
        ];
        var model = Read("""{ "schemaVersion": "0.1.0" }""", tree);

        // When
        var findings = new DuplicateRowIdCheck().Evaluate(model, "constraints", "constraint", "constraint");

        // Then
        model.Schemas.Structure.Ids.Should().BeNull();
        findings.Should().BeEmpty();
    }

    [Fact]
    public void ADoubledConstraintIdInASpecificationWithNoOpenQuestionsSection_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedBySpec3003Alone()
    {
        // Given
        (string Path, string Text)[] tree =
        [
            (
                "src/a/.spec/README.md",
                "---\nid: F1\n---\n\n## 4. Constraints\n\n| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n"
                + "| C-2 | Must hold. | Nothing |\n| C-2 | Must hold. | Nothing |\n"),
        ];

        // When
        var violations = Evaluate("{}", tree).Violations;

        // Then
        violations.Where(static violation => DuplicateIdRules.Contains(violation.RuleId))
            .Select(static violation => $"{violation.RuleId} {violation.Line} {violation.Identifier}")
            .Should()
            .Equal("SPEC3003 10 C-2");
    }

    private static SpechtReport Evaluate(string members, (string Path, string Text)[] files) =>
        new SpechtEvaluator(EngineServices.Rules(), new SpechtViolationOrder()).Evaluate(Read(members, files));

    private static SpechtModel Read(string members, (string Path, string Text)[] files)
    {
        var manifest = JsonNode.Parse(members)!.AsObject();
        manifest["schemaVersion"] ??= "0.5.0";
        manifest["exclusions"] = new JsonArray("obj");

        var fileSystem = new MockFileSystem(
            files.Append((Path: SpechtTree.ManifestPath, Text: manifest.ToJsonString()))
                .ToDictionary(
                    static file => Path.Combine(["repo", .. file.Path.Split('/')]),
                    static file => new MockFileData(file.Text)));
        return EngineServices.Reader(fileSystem).Read(fileSystem.Path.GetFullPath("repo"), null);
    }

    private static readonly string[] DuplicateIdRules = ["SPEC3003", "SPEC3004", "SPEC090", "SPEC091"];
}

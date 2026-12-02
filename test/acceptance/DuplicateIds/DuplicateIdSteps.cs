using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Evaluation;
using Specht.Model;
using Specht.Tests.Shared;

namespace Specht.Acceptance.DuplicateIds;

/// <summary>
/// Steps for <c>src/specht/Rules/DuplicateIds/.spec/in-specification-id-uniqueness.feature</c> (<c>0101-F6</c>), bound
/// for item <c>0468</c>, B-001 to B-015. A root is a synthetic tree whose manifest, the default copy, is pinned to
/// <c>0.5.0</c> in memory and written when the check runs; the constraints and open-questions roles are left to the
/// parser's default fill. A specification is one co-located Feature, <c>F1</c> at <c>src/sample</c>, the canonical
/// sections with § 3, § 4 or § 11 replaced by the rows a step names; a second specification is <c>F2</c> at
/// <c>src/other</c>. "The check runs" is the engine's check over the root, and a duplicate-id finding is a violation
/// reported under <c>SPEC3003</c> or <c>SPEC3004</c>, or under the keys <c>SPEC090</c> and <c>SPEC091</c> a pin below
/// <c>0.3.0</c> would report them by. A row is located by the line of the specification file whose first cell holds the
/// id. A withdrawn row carries the manifest's <c>withdrawn</c> marker at the start of its constraint text.
/// </summary>
[Binding]
[Scope(Feature = "In-specification id uniqueness")]
public sealed class DuplicateIdSteps
{
    [Given("a repository whose manifest pins schema version 0.5.0, which carries the duplicate-id rules")]
    public void GivenARepositoryWhoseManifestPinsSchemaVersion050()
    {
        _tree = new SpechtTree();
        Manifest = JsonNode.Parse(File.ReadAllText(ManifestPath))!.AsObject();
        Manifest["schemaVersion"] = "0.5.0";
    }

    [Given("^a specification whose constraints are (.+)$")]
    public void GivenASpecificationWhoseConstraintsAre(string ids) =>
        _constraints = [.. Ids(ids).Select(static id => $"| {id} | Must hold. | Nothing |")];

    [Given("^a specification whose open questions are (.+)$")]
    public void GivenASpecificationWhoseOpenQuestionsAre(string ids) => _questions = [.. Ids(ids).Select(static id => $"| {id} | Which? | Nothing | Open |")];

    [Given("^whose open questions are (.+)$")]
    public void GivenWhoseOpenQuestionsAre(string ids) => GivenASpecificationWhoseOpenQuestionsAre(ids);

    [Given("^the first (\\S+) row carries the withdrawn marker the manifest declares$")]
    public void GivenTheFirstRowCarriesTheWithdrawnMarkerTheManifestDeclares(string id)
    {
        var marker = EngineServices.Parser().Parse(Manifest.ToJsonString()).Markers["withdrawn"];
        var index = Constraints.FindIndex(row => row.StartsWith($"| {id} |", StringComparison.Ordinal));
        index.Should().BeGreaterThanOrEqualTo(0);
        Constraints[index] = $"| {id} | {marker} 2026-12-01: was slow. | Nothing |";
    }

    [Given("^the (\\S+) row cites (\\S+) in its text$")]
    public void GivenTheRowCitesInItsText(string id, string cited)
    {
        var index = Constraints.FindIndex(row => row.StartsWith($"| {id} |", StringComparison.Ordinal));
        index.Should().BeGreaterThanOrEqualTo(0);
        Constraints[index] = $"| {id} | Holds with {cited}. | {cited} alone |";
    }

    [Given("^a paragraph of the specification cites (\\S+)$")]
    public void GivenAParagraphOfTheSpecificationCites(string cited) => _paragraph = $"{cited} is cited here, outside the table.\n";

    [Given("a specification whose constraint rows are numbered 3 and 3, with no constraint id")]
    public void GivenASpecificationWhoseConstraintRowsAreNumbered3And3() =>
        _constraints = ["| 3 | Must hold. | Nothing |", "| 3 | Must hold. | Nothing |"];

    [Given("^a specification whose claims are (.+)$")]
    public void GivenASpecificationWhoseClaimsAre(string ids) => _claims = [.. Ids(ids).Select(static id => $"| {id} | It holds. | brd | Active |")];

    [Given("^two specifications that each declare the constraint (\\S+) once$")]
    public void GivenTwoSpecificationsThatEachDeclareTheConstraintOnce(string id)
    {
        _constraints = [$"| {id} | Must hold. | Nothing |"];
        _second = true;
    }

    [Given("^a specification whose (constraints|open questions) section holds no table$")]
    public void GivenASpecificationWhoseSectionHoldsNoTable(string section)
    {
        if (section == "constraints")
        {
            _constraintsProse = true;
        }
        else
        {
            _questionsProse = true;
        }
    }

    [Given("the manifest sets no severity for the duplicate-id rules")]
    public void GivenTheManifestSetsNoSeverityForTheDuplicateIdRules()
    {
        if (Manifest["rules"] is JsonObject rules)
        {
            rules.Remove("SPEC3003");
            rules.Remove("SPEC3004");
        }
    }

    [Given("the manifest disables the duplicate-id rules")]
    public void GivenTheManifestDisablesTheDuplicateIdRules() =>
        Manifest["rules"] = new JsonObject { ["SPEC3003"] = "off", ["SPEC3004"] = "off" };

    [Given("the manifest pins schema version 0.1.0 instead")]
    public void GivenTheManifestPinsSchemaVersion010Instead() => Manifest = new JsonObject { ["schemaVersion"] = "0.1.0" };

    [When("the check runs")]
    public void WhenTheCheckRuns()
    {
        File.WriteAllText(ManifestPath, Manifest.ToJsonString());
        _path = Tree.WriteCoLocatedFeature("src/sample", "0001", "F1", sections: Sections());
        if (_second)
        {
            Tree.WriteCoLocatedFeature("src/other", "0001", "F2", sections: Sections());
        }

        Report = Tree.Run();
    }

    [Then("^a duplicate-id finding names (\\S+) as a constraint declared twice$")]
    public void ThenADuplicateIdFindingNamesAsAConstraintDeclaredTwice(string id) => ThenNamed(id, "SPEC3003", "constraint");

    [Then("^a duplicate-id finding names (\\S+) as an open question declared twice$")]
    public void ThenADuplicateIdFindingNamesAsAnOpenQuestionDeclaredTwice(string id) => ThenNamed(id, "SPEC3004", "open question");

    [Then("two duplicate-id findings are reported, one on each row after the first")]
    public void ThenTwoDuplicateIdFindingsAreReportedOneOnEachRowAfterTheFirst()
    {
        var id = Constraints[0].Split('|')[1].Trim();
        var lines = Lines(id);
        Findings().Select(static finding => (finding.File, finding.Line)).Should().Equal(lines.Skip(1).Select(line => (Relative, line)));
        lines.Should().HaveCount(3);
    }

    [Then("^one duplicate-id finding is reported, on the second (\\S+) row$")]
    public void ThenOneDuplicateIdFindingIsReportedOnTheSecondRow(string id) =>
        Findings().Select(static finding => (finding.File, finding.Line)).Should().Equal((Relative, Lines(id)[1]));

    [Then("^a duplicate-id finding is reported on the second (\\S+) row$")]
    public void ThenADuplicateIdFindingIsReportedOnTheSecondRow(string id) =>
        Findings().Select(static finding => (finding.File, finding.Line, finding.Identifier)).Should().Contain((Relative, Lines(id)[1], id));

    [Then("^the duplicate-id finding names (\\S+) and the line of the first row that declares it$")]
    public void ThenTheDuplicateIdFindingNamesAndTheLineOfTheFirstRowThatDeclaresIt(string id)
    {
        var finding = Findings().Should().ContainSingle().Subject;
        finding.Identifier.Should().Be(id);
        finding.Message.Should().Contain($"'{id}'").And.Contain($"(also at line {Lines(id)[0]})");
    }

    [Then("no duplicate-id finding is reported")]
    public void ThenNoDuplicateIdFindingIsReported() => Findings().Should().BeEmpty();

    [Then("^(SPEC[0-9]{4}) reports (\\S+) once$")]
    public void ThenReportsOnce(string ruleId, string id) =>
        Report.Violations.Where(violation => violation.RuleId == ruleId && violation.Identifier == id).Should().ContainSingle();

    [Then("the duplicate-id finding is reported as an error")]
    public void ThenTheDuplicateIdFindingIsReportedAsAnError() =>
        Findings().Should().ContainSingle().Which.Severity.Should().Be(SpechtSeverity.Error);

    [AfterScenario]
    public void DeleteTree() => _tree?.Dispose();

    private SpechtTree Tree => _tree ?? throw new InvalidOperationException("No repository root was prepared.");

    private SpechtReport Report { get => field ?? throw new InvalidOperationException("The check did not run."); set; }

    private JsonObject Manifest { get => field ?? throw new InvalidOperationException("No manifest was read."); set; }

    private List<string> Constraints => _constraints ?? throw new InvalidOperationException("No constraint rows were written.");

    private string ManifestPath => Path.Combine(Tree.Root, SpechtTree.ManifestPath);

    private string Relative => Path.GetRelativePath(Tree.Root, _path!).Replace('\\', '/');

    private static string[] Ids(string list) => list.Replace(" and ", ", ", StringComparison.Ordinal).Split(", ");

    private static string Rows(IEnumerable<string> rows) => string.Concat(rows.Select(static row => row + "\n"));

    private void ThenNamed(string id, string ruleId, string noun) =>
        Findings().Should().Contain(finding => finding.RuleId == ruleId
            && finding.Identifier == id
            && finding.Message.StartsWith($"{noun} '{id}' is declared twice", StringComparison.Ordinal));

    private List<SpechtViolation> Findings() =>
        [.. Report.Violations.Where(static violation => violation.RuleId is "SPEC3003" or "SPEC3004" or "SPEC090" or "SPEC091")];

    private List<int> Lines(string id) =>
        [.. File.ReadAllLines(_path!)
            .Select(static (text, index) => (Text: text, Line: index + 1))
            .Where(line => line.Text.StartsWith($"| {id} |", StringComparison.Ordinal))
            .Select(static line => line.Line)];

    private List<string> Sections()
    {
        var sections = SpechtTree.Sections.ToList();
        if (_claims is not null)
        {
            sections = [.. SpechtTree.SectionsWith(
                "3. Acceptance Criteria",
                "## 3. Acceptance Criteria\n\n| ID | Claim | Source | Status |\n| -- | ----- | ------ | ------ |\n" + Rows(_claims))];
        }

        if (_constraints is not null || _constraintsProse)
        {
            var body = _constraintsProse
                ? "Prose, and no table.\n"
                : "| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n" + Rows(_constraints!) + (_paragraph is null ? "" : "\n" + _paragraph);
            sections[sections.FindIndex(static section => section.StartsWith("## 4. Constraints\n", StringComparison.Ordinal))] =
                $"## 4. Constraints\n\n{body}";
        }

        if (_questions is not null || _questionsProse)
        {
            var body = _questionsProse
                ? "Prose, and no table.\n"
                : "| ID | Question | Blocks | Resolution |\n| -- | -------- | ------ | ---------- |\n" + Rows(_questions!);
            sections[sections.FindIndex(static section => section.StartsWith("## 11. Open Questions\n", StringComparison.Ordinal))] =
                $"## 11. Open Questions\n\n{body}";
        }

        return sections;
    }

    private SpechtTree? _tree;

    private string? _path;

    private List<string>? _constraints;

    private List<string>? _questions;

    private List<string>? _claims;

    private string? _paragraph;

    private bool _second;

    private bool _constraintsProse;

    private bool _questionsProse;
}

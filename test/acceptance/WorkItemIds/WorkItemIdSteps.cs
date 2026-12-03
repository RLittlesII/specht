using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Evaluation;
using Specht.Model;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Acceptance.WorkItemIds;

/// <summary>
/// Steps for <c>src/specht/Rules/WorkItemIds/.spec/work-item-id-allocation.feature</c> (<c>0101-F8</c>), bound for item
/// <c>0472</c> and <c>0473</c>: B-001 to B-010 and B-017 to B-035. A root is a synthetic tree whose manifest, the default
/// copy, is pinned to <c>0.5.0</c> in memory and written indented when the check runs; it declares the
/// work-item files <c>**/.issue/*.yml</c> with the grammar <c>\d{4}</c> and names <c>.issue/.sequence</c>. A work item is an
/// empty file named for its id: in one folder, <c>.issue/</c>; each in its own folder, <c>src/a/.issue/</c>,
/// <c>src/b/.issue/</c> and so on. An epic is the tree's <c>epics/&lt;id&gt;-epic/epic.md</c>. "The check runs" is the
/// engine's check over the root, and a claimed-twice finding is a violation reported under <c>SPEC5005</c>, or the key
/// <c>SPEC045</c>; a sequence finding is one under <c>SPEC5006</c>, or the key <c>SPEC046</c>; a work-item id finding is
/// either. The sequence file is written at <c>.issue/.sequence</c>.
/// </summary>
[Binding]
[Scope(Feature = "Work-item id allocation")]
public sealed class WorkItemIdSteps
{
    [Given("a repository whose manifest pins schema version 0.5.0, which carries the work-item id rules")]
    public void GivenARepositoryWhoseManifestPinsSchemaVersion050()
    {
        _tree = new SpechtTree();
        Manifest = JsonNode.Parse(File.ReadAllText(ManifestPath))!.AsObject();
        Manifest["schemaVersion"] = "0.5.0";
    }

    [Given("the manifest declares the repository's work-item files and names its sequence file")]
    public void GivenTheManifestDeclaresTheRepositorysWorkItemFilesAndNamesItsSequenceFile()
    {
        Manifest["workItemFiles"] = new JsonArray("**/.issue/*.yml");
        Manifest["workItemGrammar"] = @"\d{4}";
        Manifest["workItemSequence"] = ".issue/.sequence";
    }

    [Given("^two work items numbered (\\d+) that sit in (one folder|different folders)$")]
    public void GivenTwoWorkItemsNumberedThatSitIn(string id, string placement)
    {
        if (placement == "one folder")
        {
            WriteWorkItem($".issue/{id}-a.yml");
            WriteWorkItem($".issue/{id}-b.yml");
        }
        else
        {
            WriteWorkItem($"src/a/.issue/{id}-a.yml");
            WriteWorkItem($"src/b/.issue/{id}-b.yml");
        }
    }

    [Given("^a branch and its base each added a different work item numbered (\\d+)$")]
    public void GivenABranchAndItsBaseEachAddedADifferentWorkItemNumbered(string id) => BranchId = id;

    [Given("the tree being checked is the merge of the two")]
    public void GivenTheTreeBeingCheckedIsTheMergeOfTheTwo()
    {
        WriteWorkItem($".issue/{BranchId}-from-the-base.yml");
        WriteWorkItem($".issue/{BranchId}-from-the-branch.yml");
    }

    [Given("the tree being checked is the branch's own, which holds one of them")]
    public void GivenTheTreeBeingCheckedIsTheBranchsOwnWhichHoldsOneOfThem() => WriteWorkItem($".issue/{BranchId}-from-the-branch.yml");

    [Given("^(two|three) work items numbered (\\d+), each in its own folder$")]
    public void GivenWorkItemsNumberedEachInItsOwnFolder(string count, string id)
    {
        foreach (var folder in "abc"[..Count(count)])
        {
            WriteWorkItem($"src/{folder}/.issue/{id}-{folder}.yml");
        }
    }

    [Given("^work items numbered ((?:\\d+, )*\\d+ and \\d+)$")]
    public void GivenWorkItemsNumbered(string ids)
    {
        foreach (var id in ids.Replace(" and ", ", ", StringComparison.Ordinal).Split(", "))
        {
            WriteWorkItem($".issue/{id}-item.yml");
        }
    }

    [Given("^a work item numbered (\\d+)$")]
    public void GivenAWorkItemNumbered(string id) => WriteWorkItem($".issue/{id}-item.yml");

    [Given("a copy of that work item under a folder the manifest excludes")]
    public void GivenACopyOfThatWorkItemUnderAFolderTheManifestExcludes()
    {
        Manifest["exclusions"]!.AsArray().Select(static node => node!.GetValue<string>()).Should().Contain("obj");
        Tree.WriteRaw($"obj/{WorkItems.Should().ContainSingle().Subject}", string.Empty);
    }

    [Given("^a work item numbered (\\d+) under a folder the manifest excludes$")]
    public void GivenAWorkItemNumberedUnderAFolderTheManifestExcludes(string id)
    {
        Manifest["exclusions"]!.AsArray().Select(static node => node!.GetValue<string>()).Should().Contain("obj");
        Tree.WriteRaw($"obj/.issue/{id}-item.yml", string.Empty);
    }

    [Given("^work items numbered (\\d+) and (\\d+), and none numbered (\\d+)$")]
    public void GivenWorkItemsNumberedAndNoneNumbered(string first, string second, string skipped)
    {
        WriteWorkItem($".issue/{first}-item.yml");
        WriteWorkItem($".issue/{second}-item.yml");
        WorkItems.Should().NotContain(path => path.Contains(skipped, StringComparison.Ordinal));
    }

    [Given("^work items numbered (\\d+) and (\\d+), and the sequence file holds (\\d+)$")]
    public void GivenWorkItemsNumberedAndTheSequenceFileHolds(string first, string second, string held)
    {
        WriteWorkItem($".issue/{first}-item.yml");
        WriteWorkItem($".issue/{second}-item.yml");
        Tree.WriteRaw(SequencePath, held);
    }

    [Given("^two work items numbered (\\d+)$")]
    public void GivenTwoWorkItemsNumbered(string id)
    {
        WriteHighest(id, $"src/b/.issue/{id}-b.yml");
        WriteHighest(id, $"src/a/.issue/{id}-a.yml");
    }

    [Given("^work items numbered (\\d+) and (\\d+), under a manifest whose ids may be written either way$")]
    public void GivenWorkItemsNumberedUnderAManifestWhoseIdsMayBeWrittenEitherWay(string first, string second)
    {
        Manifest["workItemGrammar"] = @"\d+";
        WriteHighest(first, $".issue/{first}-item.yml");
        WriteHighest(second, $".issue/{second}-item.yml");
    }

    [Given("no work item and no epic")]
    public void GivenNoWorkItemAndNoEpic()
    {
        WorkItems.Should().BeEmpty();
        _epic.Should().BeNull();
    }

    [Given("^the sequence file holds (\\d+)(?:, reserving the numbers between)?$")]
    public void GivenTheSequenceFileHolds(string id) => Tree.WriteRaw(SequencePath, id);

    [Given("^the sequence file holds (nothing|two ids|text that is not a work-item id)$")]
    public void GivenTheSequenceFileHoldsContent(string content) =>
        Tree.WriteRaw(SequencePath, content switch
        {
            "nothing" => string.Empty,
            "two ids" => "0117\n0118",
            _ => "next",
        });

    [Given("^the sequence file holds two ids, both lower than (\\d+)$")]
    public void GivenTheSequenceFileHoldsTwoIdsBothLowerThan(string id)
    {
        int.Parse("0117", CultureInfo.InvariantCulture).Should().BeLessThan(int.Parse(id, CultureInfo.InvariantCulture));
        Tree.WriteRaw(SequencePath, "0116\n0117");
    }

    [Given("no file is where the manifest says the sequence file is")]
    public void GivenNoFileIsWhereTheManifestSaysTheSequenceFileIs()
    {
        Manifest["workItemSequence"]!.GetValue<string>().Should().Be(SequencePath);
        File.Exists(Path.Combine(Tree.Root, SequencePath)).Should().BeFalse();
    }

    [Given("the manifest names no sequence file instead")]
    public void GivenTheManifestNamesNoSequenceFileInstead() => Manifest.Remove("workItemSequence");

    [Given("the manifest says the repository has epics")]
    public void GivenTheManifestSaysTheRepositoryHasEpics() => Identifiers["epic"] = "^[0-9]{4}$";

    [Given("the manifest does not say the repository has epics")]
    public void GivenTheManifestDoesNotSayTheRepositoryHasEpics() => Identifiers.Remove("epic");

    [Given("the manifest's epic ids may begin with a letter")]
    public void GivenTheManifestsEpicIdsMayBeginWithALetter() => Identifiers["epic"] = "^[A-Z]?[0-9]{4}$";

    [Given("^an epic(?: file)? numbered ([A-Z]?\\d+)$")]
    public void GivenAnEpicNumbered(string id)
    {
        Tree.WriteEpic(id);
        _epic = $"epics/{id}-epic/epic.md";
    }

    [Given("the manifest's work-item ids may be written with or without leading zeros")]
    public void GivenTheManifestsWorkItemIdsMayBeWrittenWithOrWithoutLeadingZeros() => Manifest["workItemGrammar"] = @"\d+";

    [Given("^two child items beside a specification that carry the task id (\\S+)$")]
    public void GivenTwoChildItemsBesideASpecificationThatCarryTheTaskId(string id)
    {
        var specification = Tree.WriteCoLocatedFeature("src/sample", "0001", "F1");
        Tree.WriteItem(specification, id, "F1", slug: "first");
        Tree.WriteItem(specification, id, "F1", slug: "second");
    }

    [Given("the manifest declares no work-item files and names no sequence file instead")]
    public void GivenTheManifestDeclaresNoWorkItemFilesAndNamesNoSequenceFileInstead()
    {
        Manifest.Remove("workItemFiles");
        Manifest.Remove("workItemGrammar");
        Manifest.Remove("workItemSequence");
    }

    [Given("^two tracker files numbered (\\d+) that the manifest declares nothing about$")]
    public void GivenTwoTrackerFilesNumberedThatTheManifestDeclaresNothingAbout(string id)
    {
        Tree.WriteRaw($".issue/{id}-a.yml", string.Empty);
        Tree.WriteRaw($".issue/{id}-b.yml", string.Empty);
    }

    [Given("^two tracker files numbered (\\d+), each in its own folder$")]
    public void GivenTwoTrackerFilesNumberedEachInItsOwnFolder(string id)
    {
        Tree.WriteRaw($"src/a/.issue/{id}-a.yml", string.Empty);
        Tree.WriteRaw($"src/b/.issue/{id}-b.yml", string.Empty);
    }

    [Given("the tree holds no work-item file, the repository's work items being kept in a hosted tracker")]
    public void GivenTheTreeHoldsNoWorkItemFile() => WorkItems.Should().BeEmpty();

    [Given("the manifest sets no severity for the work-item id rules")]
    public void GivenTheManifestSetsNoSeverityForTheWorkItemIdRules()
    {
        if (Manifest["rules"] is JsonObject rules)
        {
            rules.Remove("SPEC5005");
            rules.Remove("SPEC5006");
        }
    }

    [Given("the manifest disables the work-item id rules")]
    public void GivenTheManifestDisablesTheWorkItemIdRules() =>
        Manifest["rules"] = new JsonObject { ["SPEC5005"] = "off", ["SPEC5006"] = "off" };

    [Given("the manifest pins schema version 0.1.0 instead, and declares no work-item files and names no sequence file")]
    public void GivenTheManifestPinsSchemaVersion010Instead() => Manifest = new JsonObject { ["schemaVersion"] = "0.1.0" };

    [When("the check runs")]
    public void WhenTheCheckRuns()
    {
        _manifestText = Manifest.ToJsonString(Indented);
        File.WriteAllText(ManifestPath, _manifestText);
        Report = Tree.Run();
    }

    [When("the manifest the tool ships for that schema version is read")]
    public void WhenTheManifestTheToolShipsForThatSchemaVersionIsRead()
    {
        SemanticVersion.TryParse(Manifest["schemaVersion"]!.GetValue<string>(), out var pin).Should().BeTrue();
        _shipped = JsonNode.Parse(EngineServices.Versions().Find(pin!)!.Manifest)!.AsObject();
    }

    [Then("^a claimed-twice finding names (\\d+)$")]
    public void ThenAClaimedTwiceFindingNames(string id) =>
        ClaimedTwice().Should().Contain(finding => finding.Identifier == id && finding.Message.Contains($"'{id}'", StringComparison.Ordinal));

    [Then("^(two|three) claimed-twice findings are reported, one on each of those work items$")]
    public void ThenClaimedTwiceFindingsAreReportedOneOnEachOfThoseWorkItems(string count)
    {
        WorkItems.Should().HaveCount(Count(count));
        ClaimedTwice().Select(static finding => finding.File).Should().BeEquivalentTo(WorkItems);
    }

    [Then("^each claimed-twice finding names (\\d+) and the paths of all three work items$")]
    public void ThenEachClaimedTwiceFindingNamesAndThePathsOfAllThreeWorkItems(string id)
    {
        WorkItems.Should().HaveCount(3);
        ClaimedTwice().Should().NotBeEmpty().And.AllSatisfy(finding =>
        {
            finding.Identifier.Should().Be(id);
            finding.Message.Should().Contain($"'{id}'");
            foreach (var path in WorkItems)
            {
                finding.Message.Should().Contain(path);
            }
        });
    }

    [Then("each claimed-twice finding names the three paths in the same order, sorted by path")]
    public void ThenEachClaimedTwiceFindingNamesTheThreePathsInTheSameOrderSortedByPath()
    {
        var sorted = string.Join(", ", WorkItems.Order(StringComparer.Ordinal));
        WorkItems.Should().HaveCount(3);
        ClaimedTwice().Should().HaveCount(3).And.AllSatisfy(finding => finding.Message.Should().Contain(sorted));
    }

    [Then("every path named by the claimed-twice findings starts at the repository root and is written with forward slashes")]
    public void ThenEveryPathNamedByTheClaimedTwiceFindingsStartsAtTheRepositoryRootAndIsWrittenWithForwardSlashes() =>
        ClaimedTwice().Should().NotBeEmpty().And.AllSatisfy(finding =>
        {
            finding.File.Should().BeOneOf(WorkItems);
            finding.Message.Should().NotContain("\\").And.NotContain(Tree.Root);
            foreach (var path in WorkItems)
            {
                finding.Message.Should().Contain(path);
            }
        });

    [Then("no claimed-twice finding is reported")]
    public void ThenNoClaimedTwiceFindingIsReported() => ClaimedTwice().Should().BeEmpty();

    [Then("^a claimed-twice finding names (\\d+), the work item and the epic$")]
    public void ThenAClaimedTwiceFindingNamesTheWorkItemAndTheEpic(string id)
    {
        var epic = _epic ?? throw new InvalidOperationException("No epic was written.");
        var workItem = WorkItems.Should().ContainSingle().Subject;
        ClaimedTwice().Should().Contain(finding => finding.Identifier == id
            && finding.Message.Contains($"'{id}'", StringComparison.Ordinal)
            && finding.Message.Contains(workItem, StringComparison.Ordinal)
            && finding.Message.Contains(epic, StringComparison.Ordinal));
    }

    [Then("a sequence finding on the manifest line that names the sequence file says the sequence file is missing")]
    public void ThenASequenceFindingOnTheManifestLineThatNamesTheSequenceFileSaysTheSequenceFileIsMissing()
    {
        var text = _manifestText ?? throw new InvalidOperationException("No manifest was written.");
        var line = Array.FindIndex(text.Split('\n'), static line => line.TrimStart().StartsWith("\"workItemSequence\":", StringComparison.Ordinal)) + 1;
        line.Should().BePositive();
        var finding = Sequence().Should().ContainSingle().Subject;
        finding.File.Should().Be(SpechtTree.ManifestPath);
        finding.Line.Should().Be(line);
        finding.Message.Should().EndWith("is missing");
    }

    [Then("the missing-sequence-file finding names the path the manifest gives the sequence file")]
    public void ThenTheMissingSequenceFileFindingNamesThePathTheManifestGivesTheSequenceFile() =>
        Sequence().Should().ContainSingle(static finding => finding.Message.EndsWith("is missing", StringComparison.Ordinal))
            .Which.Message.Should().Contain($"'{Manifest["workItemSequence"]!.GetValue<string>()}'");

    [Then("a sequence finding on the sequence file says it does not hold one work-item id")]
    public void ThenASequenceFindingOnTheSequenceFileSaysItDoesNotHoldOneWorkItemId() =>
        Sequence().Should().ContainSingle(static finding => finding.File == SequencePath)
            .Which.Message.Should().Contain("does not hold exactly one work-item id");

    [Then("a sequence finding on the sequence file says it is behind")]
    public void ThenASequenceFindingOnTheSequenceFileSaysItIsBehind() =>
        Sequence().Should().ContainSingle(static finding => finding.File == SequencePath)
            .Which.Message.Should().Contain("behind the highest id present");

    [Then("^the sequence finding names (\\d+), (\\d+) and the work item numbered (\\d+)$")]
    public void ThenTheSequenceFindingNamesAndTheWorkItemNumbered(string held, string highest, string id)
    {
        var workItem = WorkItems.Should().ContainSingle(path => path.StartsWith($".issue/{id}-", StringComparison.Ordinal)).Subject;
        var finding = Sequence().Should().ContainSingle().Subject;
        finding.Identifier.Should().Be(held);
        finding.Message.Should().Contain($"'{held}'").And.Contain($"'{highest}'").And.Contain(workItem);
    }

    [Then("^the sequence finding names (\\d+) and both of those work items, each by its id and its path, sorted by path$")]
    public void ThenTheSequenceFindingNamesAndBothOfThoseWorkItemsEachByItsIdAndItsPathSortedByPath(string held)
    {
        Highest.Should().HaveCount(2);
        var named = string.Join(
            ", ",
            Highest.OrderBy(static entry => entry.Path, StringComparer.Ordinal).Select(static entry => $"'{entry.Id}' ({entry.Path})"));
        var finding = Sequence().Should().ContainSingle().Subject;
        finding.Message.Should().Contain($"'{held}'").And.EndWith(named);
    }

    [Then("every path named by the sequence finding starts at the repository root and is written with forward slashes")]
    public void ThenEveryPathNamedByTheSequenceFindingStartsAtTheRepositoryRootAndIsWrittenWithForwardSlashes()
    {
        var finding = Sequence().Should().ContainSingle().Subject;
        finding.File.Should().Be(SequencePath);
        finding.Message.Should().NotContain("\\").And.NotContain(Tree.Root).And.Contain(".issue/0118-item.yml");
    }

    [Then("no sequence finding is reported")]
    public void ThenNoSequenceFindingIsReported() => Sequence().Should().BeEmpty();

    [Then("^no finding is reported about (\\d+)$")]
    public void ThenNoFindingIsReportedAbout(string id) =>
        Report.Violations.Should().NotContain(violation => violation.Identifier == id || violation.Message.Contains(id, StringComparison.Ordinal));

    [Then("one sequence finding is reported")]
    public void ThenOneSequenceFindingIsReported() => Sequence().Should().ContainSingle();

    [Then("the claimed-twice findings and the sequence finding are reported as errors")]
    public void ThenTheClaimedTwiceFindingsAndTheSequenceFindingAreReportedAsErrors()
    {
        ClaimedTwice().Should().NotBeEmpty().And.AllSatisfy(static finding => finding.Severity.Should().Be(SpechtSeverity.Error));
        Sequence().Should().ContainSingle().Which.Severity.Should().Be(SpechtSeverity.Error);
    }

    [Then("^SPEC5004 reports that (\\S+) is used twice$")]
    public void ThenSpec5004ReportsThatIsUsedTwice(string id) =>
        Report.Violations.Where(violation => violation.RuleId == "SPEC5004"
                && violation.Identifier == id
                && violation.Message.Contains("is already used by", StringComparison.Ordinal))
            .Should()
            .ContainSingle();

    [Then("no work-item id finding is reported")]
    public void ThenNoWorkItemIdFindingIsReported() =>
        Report.Violations.Should().NotContain(static violation => WorkItemIdRules.Contains(violation.RuleId));

    [Then("no SPEC5005 or SPEC5006 finding is reported")]
    public void ThenNoSpec5005OrSpec5006FindingIsReported() => ThenNoWorkItemIdFindingIsReported();

    [Then("the check makes no network call")]
    public void ThenTheCheckMakesNoNetworkCall()
    {
        Report.Should().NotBeNull();
        EngineAssembly.CheckNetworkReferencesIn(EngineAssembly.Built).Should().BeEmpty();
    }

    [Then("it declares no work-item files and names no sequence file")]
    public void ThenItDeclaresNoWorkItemFilesAndNamesNoSequenceFile()
    {
        var shipped = _shipped ?? throw new InvalidOperationException("The shipped manifest was not read.");
        shipped.ContainsKey("workItemFiles").Should().BeFalse();
        shipped.ContainsKey("workItemGrammar").Should().BeFalse();
        shipped.ContainsKey("workItemSequence").Should().BeFalse();
    }

    [AfterScenario]
    public void DeleteTree() => _tree?.Dispose();

    private SpechtTree Tree => _tree ?? throw new InvalidOperationException("No repository root was prepared.");

    private SpechtReport Report { get => field ?? throw new InvalidOperationException("The check did not run."); set; }

    private JsonObject Manifest { get => field ?? throw new InvalidOperationException("No manifest was read."); set; }

    private JsonObject Identifiers => Manifest["identifiers"] as JsonObject ?? (JsonObject) (Manifest["identifiers"] = new JsonObject());

    private string BranchId { get => field ?? throw new InvalidOperationException("No branch id was named."); set; }

    private string ManifestPath => Path.Combine(Tree.Root, SpechtTree.ManifestPath);

    private List<string> WorkItems { get; } = [];

    private List<(string Id, string Path)> Highest { get; } = [];

    private static int Count(string count) => count == "two" ? 2 : 3;

    private void WriteWorkItem(string relativePath)
    {
        Tree.WriteRaw(relativePath, string.Empty);
        WorkItems.Add(relativePath);
    }

    private void WriteHighest(string id, string relativePath)
    {
        WriteWorkItem(relativePath);
        Highest.Add((id, relativePath));
    }

    private List<SpechtViolation> Sequence() =>
        [.. Report.Violations.Where(static violation => violation.RuleId is "SPEC5006" or "SPEC046")];

    private List<SpechtViolation> ClaimedTwice() =>
        [.. Report.Violations.Where(static violation => violation.RuleId is "SPEC5005" or "SPEC045")];

    private const string SequencePath = ".issue/.sequence";

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    private static readonly string[] WorkItemIdRules = ["SPEC5005", "SPEC5006", "SPEC045", "SPEC046"];

    private SpechtTree? _tree;

    private string? _epic;

    private JsonObject? _shipped;

    private string? _manifestText;
}

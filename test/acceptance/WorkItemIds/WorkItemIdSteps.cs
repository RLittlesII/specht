using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Evaluation;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Acceptance.WorkItemIds;

/// <summary>
/// Steps for <c>src/specht/Rules/WorkItemIds/.spec/work-item-id-allocation.feature</c> (<c>0101-F8</c>), bound for item
/// <c>0472</c>: B-001 to B-010, B-027, B-029 and B-031 to B-033's claimed-twice half. A root is a synthetic tree whose
/// manifest, the default copy, is pinned to <c>0.5.0</c> in memory and written when the check runs; it declares the
/// work-item files <c>**/.issue/*.yml</c> with the grammar <c>\d{4}</c> and names <c>.issue/.sequence</c>. A work item is an
/// empty file named for its id: in one folder, <c>.issue/</c>; each in its own folder, <c>src/a/.issue/</c>,
/// <c>src/b/.issue/</c> and so on. An epic is the tree's <c>epics/&lt;id&gt;-epic/epic.md</c>. "The check runs" is the
/// engine's check over the root, and a claimed-twice finding is a violation reported under <c>SPEC5005</c>, or the key
/// <c>SPEC045</c>; a work-item id finding is one under <c>SPEC5005</c> or <c>SPEC5006</c>, or their keys. The sequence
/// file's steps are item <c>0473</c>'s and stay unbound, so a scenario that states one is ignored until then.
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

    [Given("the manifest says the repository has epics")]
    public void GivenTheManifestSaysTheRepositoryHasEpics() => Identifiers["epic"] = "^[0-9]{4}$";

    [Given("the manifest does not say the repository has epics")]
    public void GivenTheManifestDoesNotSayTheRepositoryHasEpics() => Identifiers.Remove("epic");

    [Given("^an epic(?: file)? numbered (\\d+)$")]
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
        File.WriteAllText(ManifestPath, Manifest.ToJsonString());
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

    private static int Count(string count) => count == "two" ? 2 : 3;

    private void WriteWorkItem(string relativePath)
    {
        Tree.WriteRaw(relativePath, string.Empty);
        WorkItems.Add(relativePath);
    }

    private List<SpechtViolation> ClaimedTwice() =>
        [.. Report.Violations.Where(static violation => violation.RuleId is "SPEC5005" or "SPEC045")];

    private static readonly string[] WorkItemIdRules = ["SPEC5005", "SPEC5006", "SPEC045", "SPEC046"];

    private SpechtTree? _tree;

    private string? _epic;

    private JsonObject? _shipped;
}

using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Evaluation;
using Specht.Model;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Acceptance.RecordNumbers;

/// <summary>
/// Steps for <c>src/specht/Rules/RecordNumbers/.spec/record-number-uniqueness.feature</c> (<c>0101-F7</c>), bound for
/// item <c>0469</c>, B-001 to B-028. A root is a synthetic tree whose manifest, the default copy with no record values,
/// is pinned to <c>0.5.0</c> in memory and written when the check runs. "A Feature" is one co-located Feature, <c>F1</c>
/// at <c>src/sample</c>, and "another Feature" is <c>F2</c> at <c>src/other</c>; the epics layout's Feature sits at
/// <c>epics/0001-epic/F1-feature</c>, a declared layout's at <c>docs/guide/specification.md</c>, and an excluded copy
/// under <c>copies</c>. A record numbered <c>n</c> is a file named <c>n-first-call.md</c>, then <c>n-second-call.md</c>
/// and <c>n-third-call.md</c>. A merged tree is written as one tree holding both records; no git history is read
/// (C-10). "The check runs" is the engine's check over the root, and a record number finding is a violation reported
/// under <c>SPEC3005</c>, or under its key <c>SPEC092</c>.
/// </summary>
[Binding]
[Scope(Feature = "Record number uniqueness")]
public sealed class RecordNumberSteps
{
    [Given("a repository whose manifest pins schema version 0.5.0, which carries the record number rule")]
    public void GivenARepositoryWhoseManifestPinsSchemaVersion050()
    {
        _tree = new SpechtTree();
        Manifest = JsonNode.Parse(File.ReadAllText(ManifestPath))!.AsObject();
        Manifest["schemaVersion"] = "0.5.0";
    }

    [Given("the manifest declares nothing about records")]
    public void GivenTheManifestDeclaresNothingAboutRecords()
    {
        Manifest.Remove("recordFolders");
        Manifest.Remove("rootRecordFolders");
        Manifest.Remove("recordFile");
        Manifest.Remove("ids");
    }

    [Given(@"^a Feature whose (decisions|adr|lessons) folder holds (two|three) records numbered (\S+)$")]
    public void GivenAFeatureWhoseFolderHoldsRecordsNumbered(string folder, string count, string number)
    {
        _features.Add(Sample);
        Records($"{SampleSpec}/{folder}", number, Count(count));
    }

    [Given(@"^a Feature whose decisions folder holds records numbered ((?:\S+, )*\S+ and \S+)$")]
    public void GivenAFeatureWhoseDecisionsFolderHoldsRecordsNumbered(string numbers)
    {
        _features.Add(Sample);
        _folder = $"{SampleSpec}/decisions";
        _claimants.Clear();
        foreach (var number in numbers.Replace(" and ", ", ", StringComparison.Ordinal).Split(", "))
        {
            Add($"{_folder}/{number}-record.md");
        }
    }

    [Given("a Feature whose decisions folder holds records numbered 0001 and 0003, and none numbered 0002")]
    public void GivenAFeatureWhoseDecisionsFolderSkipsANumber() => GivenAFeatureWhoseDecisionsFolderHoldsRecordsNumbered("0001 and 0003");

    [Given(@"^a Feature whose decisions folder holds a record numbered (\S+)$")]
    public void GivenAFeatureWhoseDecisionsFolderHoldsARecordNumbered(string number)
    {
        _features.Add(Sample);
        Records($"{SampleSpec}/decisions", number, 1);
    }

    [Given(@"^a Feature whose decisions folder holds a record named (\S+)$")]
    public void GivenAFeatureWhoseDecisionsFolderHoldsARecordNamed(string name)
    {
        _features.Add(Sample);
        _folder = $"{SampleSpec}/decisions";
        _claimants.Clear();
        Add($"{_folder}/{name}");
    }

    [Given(@"^a Feature whose decisions folder holds files named (\S+) and (\S+)$")]
    public void GivenAFeatureWhoseDecisionsFolderHoldsFilesNamed(string one, string another)
    {
        _features.Add(Sample);
        _folder = $"{SampleSpec}/decisions";
        _claimants.Clear();
        Add($"{_folder}/{one}");
        Add($"{_folder}/{another}");
    }

    [Given(@"^a file named (\S+) in that folder$")]
    public void GivenAFileNamedInThatFolder(string name) => _files[$"{_folder}/{name}"] = "# Not a record\n";

    [Given(@"^a subfolder of that decisions folder holds a file named as a record numbered (\S+)$")]
    public void GivenASubfolderOfThatDecisionsFolderHoldsAFileNamedAsARecordNumbered(string number) =>
        _files[$"{_folder}/old/{number}-second-call.md"] = Record;

    [Given(@"^a branch and its base each added a different decision record numbered (\S+) to one Feature$")]
    public void GivenABranchAndItsBaseEachAddedADifferentDecisionRecordNumbered(string number)
    {
        _features.Add(Sample);
        _folder = $"{SampleSpec}/decisions";
        _base = $"{_folder}/{number}-base-call.md";
        _branch = $"{_folder}/{number}-branch-call.md";
    }

    [Given("the tree being checked is the merge of the two")]
    public void GivenTheTreeBeingCheckedIsTheMergeOfTheTwo()
    {
        _claimants.Clear();
        Add(_base!);
        Add(_branch!);
    }

    [Given("the tree being checked is the branch's own, which holds one of them")]
    public void GivenTheTreeBeingCheckedIsTheBranchsOwn()
    {
        _claimants.Clear();
        Add(_branch!);
    }

    [Given(@"^a record numbered (\S+) in (.+)$")]
    public void GivenARecordNumberedIn(string number, string folder)
    {
        var path = folder switch
        {
            "one Feature's decisions folder" => Feature(Sample, $"{SampleSpec}/decisions"),
            "another Feature's decisions folder" => Feature(Other, "src/other/.spec/decisions"),
            "a Feature's ADR folder" => Feature(Sample, $"{SampleSpec}/adr"),
            "the same Feature's lessons folder" => Feature(Sample, $"{SampleSpec}/lessons"),
            "the repository-wide ADR folder" => ".spec/adr",
            "the repository-wide lessons folder" => ".spec/lessons",
            _ => throw new ArgumentOutOfRangeException(nameof(folder), folder, "No such folder is bound."),
        };
        _files[$"{path}/{number}-record.md"] = Record;
    }

    [Given("the manifest's decision ids may be written with or without leading zeros instead")]
    public void GivenTheManifestsDecisionIdsMayBeWrittenWithOrWithoutLeadingZeros() =>
        Manifest["ids"] = new JsonObject { ["decision"] = new JsonObject { ["id"] = "[0-9]+" } };

    [Given("the manifest's decision ids are three digits instead")]
    public void GivenTheManifestsDecisionIdsAreThreeDigits() =>
        Manifest["ids"] = new JsonObject { ["decision"] = new JsonObject { ["id"] = "[0-9]{3}" } };

    [Given(@"^the titles of both records say they are decision (\S+)$")]
    public void GivenTheTitlesOfBothRecordsSayTheyAreDecision(string number)
    {
        foreach (var claimant in _claimants)
        {
            _files[claimant] = $"---\ntitle: \"Decision {number}\"\n---\n\n# Decision {number}\n";
        }
    }

    [Given(@"^a Feature specified in (.+) whose decisions folder holds two records numbered (\S+)$")]
    public void GivenAFeatureSpecifiedInLayoutWhoseDecisionsFolderHoldsTwoRecordsNumbered(string layout, string number)
    {
        var directory = layout switch
        {
            "the features layout" => Feature(Sample, SampleSpec),
            "the epics layout" => Feature(Epics, "epics/0001-epic/F1-feature"),
            "a layout the manifest declares" => Feature(Documentation, "docs/guide"),
            _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "No such layout is bound."),
        };
        if (layout == "a layout the manifest declares")
        {
            Manifest["layouts"] = new JsonArray(
                new JsonObject { ["name"] = "epics", ["glob"] = "epics/**/spec.md", ["identity"] = new JsonObject { ["epic"] = 1, ["feature"] = 2 } },
                new JsonObject { ["name"] = "features", ["glob"] = "**/.spec/README.md" },
                new JsonObject { ["name"] = "documentation", ["glob"] = "docs/**/specification.md" });
        }

        Records($"{directory}/decisions", number, 2);
    }

    [Given("a folder named adr that sits beside no specification and is not a repository-wide record folder")]
    public void GivenAFolderNamedAdrThatSitsBesideNoSpecification() => _folder = "docs/adr";

    [Given(@"^that folder holds two (?:records|files named as records) numbered (\S+)$")]
    public void GivenThatFolderHoldsTwoRecordsNumbered(string number) => Records(_folder!, number, 2);

    [Given("a copy of a Feature under a folder the manifest excludes")]
    public void GivenACopyOfAFeatureUnderAFolderTheManifestExcludes()
    {
        _features.Add(Copy);
        Exclusions.Add("copies");
    }

    [Given(@"^the copy's decisions folder holds two records numbered (\S+)$")]
    public void GivenTheCopysDecisionsFolderHoldsTwoRecordsNumbered(string number) => Records("copies/src/sample/.spec/decisions", number, 2);

    [Given("the manifest excludes the folder the repository-wide ADR folder sits in")]
    public void GivenTheManifestExcludesTheFolderTheRepositoryWideAdrFolderSitsIn()
    {
        if (!Exclusions.Any(static exclusion => exclusion?.GetValue<string>() == "/.spec"))
        {
            Exclusions.Add("/.spec");
        }
    }

    [Given(@"^the repository-wide (ADR|adr|lessons) folder holds two records numbered (\S+)$")]
    public void GivenTheRepositoryWideFolderHoldsTwoRecordsNumbered(string folder, string number) =>
        Records(folder == "lessons" ? ".spec/lessons" : ".spec/adr", number, 2);

    [Given("a Feature with no decisions folder")]
    public void GivenAFeatureWithNoDecisionsFolder() => _features.Add(Sample);

    [Given("a repository with no repository-wide lessons folder")]
    public void GivenARepositoryWithNoRepositoryWideLessonsFolder() => _features.Add(Sample);

    [Given(@"^the manifest also names (a folder named rfcs beside a specification|the repository-wide folder docs/adr) as a record folder$")]
    public void GivenTheManifestAlsoNamesAsARecordFolder(string folder)
    {
        if (folder == "the repository-wide folder docs/adr")
        {
            Manifest["rootRecordFolders"] = new JsonArray(".spec/adr", ".spec/lessons", new JsonObject { ["name"] = "docs/adr", ["type"] = "adr" });
            _folder = "docs/adr";
        }
        else
        {
            Manifest["recordFolders"] = new JsonArray("decisions", "adr", "lessons", new JsonObject { ["name"] = "rfcs", ["type"] = "decision" });
            _folder = Feature(Sample, $"{SampleSpec}/rfcs");
        }
    }

    [Given("the manifest declares that a record is named with a record number, a hyphen, any text and a text-file extension")]
    public void GivenTheManifestDeclaresATextFileRecordShape() => Manifest["recordFile"] = "{id}-*.txt";

    [Given("the manifest sets no severity for the record number rule")]
    public void GivenTheManifestSetsNoSeverityForTheRecordNumberRule()
    {
        if (Manifest["rules"] is JsonObject rules)
        {
            rules.Remove("SPEC3005");
        }
    }

    [Given("the manifest disables the record number rule")]
    public void GivenTheManifestDisablesTheRecordNumberRule() => Manifest["rules"] = new JsonObject { ["SPEC3005"] = "off" };

    [Given("the manifest pins schema version 0.1.0 instead")]
    public void GivenTheManifestPinsSchemaVersion010Instead() => Manifest = new JsonObject { ["schemaVersion"] = "0.1.0" };

    [When("the check runs")]
    public void WhenTheCheckRuns()
    {
        File.WriteAllText(ManifestPath, Manifest.ToJsonString());
        foreach (var feature in _features)
        {
            _ = feature switch
            {
                Sample => Tree.WriteCoLocatedFeature("src/sample", "0001", "F1"),
                Other => Tree.WriteCoLocatedFeature("src/other", "0001", "F2"),
                Epics => Tree.WriteFeature("0001", "F1"),
                Documentation => Tree.WriteSpecification("docs/guide/specification.md", "0001", "F1"),
                _ => Tree.WriteSpecification("copies/src/sample/.spec/README.md", "0001", "F1"),
            };
        }

        foreach (var (path, content) in _files)
        {
            Tree.WriteRaw(path, content);
        }

        Report = Tree.Run();
    }

    [When("the manifest the tool ships for that schema version is read")]
    public void WhenTheManifestTheToolShipsForThatSchemaVersionIsRead() =>
        _shipped = JsonNode.Parse(EngineServices.Versions().Find(new SemanticVersion(0, 5, 0))!.Manifest)!.AsObject();

    [Then(@"^a claimed-twice finding names (\S+)$")]
    public void ThenAClaimedTwiceFindingNames(string number) =>
        Findings().Should().Contain(finding => finding.Identifier == number
            && finding.Message.StartsWith($"record number '{number}' is claimed by ", StringComparison.Ordinal));

    [Then(@"^a claimed-twice finding names (\S+) and both files$")]
    public void ThenAClaimedTwiceFindingNamesAndBothFiles(string number)
    {
        _claimants.Should().HaveCount(2);
        Findings().Should().Contain(finding => finding.Identifier == number
            && finding.Message.StartsWith($"record number '{number}' is claimed by ", StringComparison.Ordinal)
            && _claimants.All(claimant => finding.Message.Contains(claimant, StringComparison.Ordinal)));
    }

    [Then(@"^(two|three) claimed-twice findings are reported, one on each of those records$")]
    public void ThenClaimedTwiceFindingsAreReportedOneOnEachOfThoseRecords(string count)
    {
        _claimants.Should().HaveCount(Count(count));
        Findings().Select(static finding => finding.File).Should().BeEquivalentTo(_claimants);
    }

    [Then(@"^each claimed-twice finding names (\S+) and the paths of all three records$")]
    public void ThenEachClaimedTwiceFindingNamesAndThePathsOfAllThreeRecords(string number)
    {
        _claimants.Should().HaveCount(3);
        Findings().Should().HaveCount(3).And.AllSatisfy(finding =>
        {
            finding.Identifier.Should().Be(number);
            finding.Message.Should().Contain($"'{number}'");
            foreach (var claimant in _claimants)
            {
                finding.Message.Should().Contain(claimant);
            }
        });
    }

    [Then("each claimed-twice finding names the three paths in the same order, sorted by path")]
    public void ThenEachClaimedTwiceFindingNamesTheThreePathsInTheSameOrderSortedByPath()
    {
        var sorted = string.Join(", ", _claimants.Order(StringComparer.Ordinal));
        Findings().Should().HaveCount(3).And.AllSatisfy(finding => finding.Message.Should().Contain($"({sorted})"));
    }

    [Then("every path the claimed-twice findings name starts at the repository root and is written with forward slashes")]
    public void ThenEveryPathTheClaimedTwiceFindingsNameIsRootRelative()
    {
        var named = string.Join(", ", _claimants.Order(StringComparer.Ordinal));
        Findings().Should().NotBeEmpty().And.AllSatisfy(finding =>
        {
            finding.File.Should().BeOneOf(_claimants);
            finding.Message.Should().Contain($"({named})");
            finding.Message.Should().NotContain("\\").And.NotContain(Tree.Root.Replace('\\', '/'));
        });
    }

    [Then("no claimed-twice finding is reported")]
    public void ThenNoClaimedTwiceFindingIsReported() => Findings().Should().BeEmpty();

    [Then("no record number finding is reported")]
    public void ThenNoRecordNumberFindingIsReported() => Findings().Should().BeEmpty();

    [Then("the claimed-twice findings are reported as errors")]
    public void ThenTheClaimedTwiceFindingsAreReportedAsErrors() =>
        Findings().Should().NotBeEmpty().And.AllSatisfy(static finding => finding.Severity.Should().Be(SpechtSeverity.Error));

    [Then("it names the three record folders beside a specification, the two repository-wide record folders and the record file shape")]
    public void ThenItNamesTheRecordFoldersAndTheRecordFileShape()
    {
        var shipped = _shipped ?? throw new InvalidOperationException("The shipped manifest was not read.");
        shipped["recordFolders"]!.AsArray().Select(static entry => entry!.GetValue<string>()).Should().Equal("decisions", "adr", "lessons");
        shipped["rootRecordFolders"]!.AsArray().Select(static entry => entry!.GetValue<string>()).Should().Equal(".spec/adr", ".spec/lessons");
        shipped["recordFile"]!.GetValue<string>().Should().Be("{id}-*.md");
    }

    [AfterScenario]
    public void DeleteTree() => _tree?.Dispose();

    private SpechtTree Tree => _tree ?? throw new InvalidOperationException("No repository root was prepared.");

    private SpechtReport Report { get => field ?? throw new InvalidOperationException("The check did not run."); set; }

    private JsonObject Manifest { get => field ?? throw new InvalidOperationException("No manifest was read."); set; }

    private JsonArray Exclusions => Manifest["exclusions"] as JsonArray ?? (JsonArray) (Manifest["exclusions"] = new JsonArray())!;

    private string ManifestPath => Path.Combine(Tree.Root, SpechtTree.ManifestPath);

    private static int Count(string count) => count == "three" ? 3 : 2;

    private string Feature(string feature, string folder)
    {
        _features.Add(feature);
        return folder;
    }

    private void Records(string folder, string number, int count)
    {
        _folder = folder;
        _claimants.Clear();
        foreach (var ordinal in Ordinals.Take(count))
        {
            Add($"{folder}/{number}-{ordinal}-call.md");
        }
    }

    private void Add(string path)
    {
        _files[path] = Record;
        _claimants.Add(path);
    }

    private List<SpechtViolation> Findings() => [.. Report.Violations.Where(static violation => violation.RuleId is "SPEC3005" or "SPEC092")];

    private const string Record = "# Record\n";

    private const string Sample = "sample";

    private const string Other = "other";

    private const string Epics = "epics";

    private const string Documentation = "documentation";

    private const string Copy = "copy";

    private const string SampleSpec = "src/sample/.spec";

    private static readonly string[] Ordinals = ["first", "second", "third"];

    private readonly HashSet<string> _features = new(StringComparer.Ordinal);

    private readonly Dictionary<string, string> _files = new(StringComparer.Ordinal);

    private readonly List<string> _claimants = [];

    private SpechtTree? _tree;

    private string? _folder;

    private string? _base;

    private string? _branch;

    private JsonObject? _shipped;
}

using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Manifest;

/// <summary>
/// The work-item values at schema 0.5.0 (<c>0001-F5</c> B-106 to B-108, B-112 to B-116, B-119; item <c>0470</c>). The three
/// top-level keys <c>workItemFiles</c>, <c>workItemGrammar</c> and <c>workItemSequence</c> are written into the default
/// manifest in memory; "work-item files" are the glob <c>**/.issue/*.yml</c> and their id grammar <c>\d{4}</c> unless a step
/// names another, and "a sequence file" is <c>.issue/.sequence</c>. "The rejection names the work-item values" names the key
/// whose fault the scenario arranged. No work-item file is discovered yet (item <c>0471</c>), so "the work-item files are
/// read" loads the manifest and a file's id is matched against the grammar the engine compiled.
/// </summary>
public sealed partial class ManifestSteps
{
    [Given("the manifest declares no work-item files and names no sequence file")]
    public void GivenTheManifestDeclaresNoWorkItemFilesAndNamesNoSequenceFile()
    {
        Manifest.Remove(WorkItemFiles);
        Manifest.Remove(WorkItemGrammar);
        Manifest.Remove(WorkItemSequence);
    }

    [Given("the manifest declares work-item files with their id grammar and names no sequence file")]
    public void GivenTheManifestDeclaresWorkItemFilesWithTheirIdGrammarAndNamesNoSequenceFile() => DeclareWorkItems(DigitsGrammar);

    [Given("the manifest declares its work-item files")]
    public void GivenTheManifestDeclaresItsWorkItemFiles()
    {
        DeclareWorkItems(DigitsGrammar);
        _declaredKeys.Add(WorkItemFiles);
        _declaredKeys.Add(WorkItemGrammar);
    }

    [Given("the manifest declares work-item files and not a work-item id grammar")]
    public void GivenTheManifestDeclaresWorkItemFilesAndNotAWorkItemIdGrammar()
    {
        Manifest[WorkItemFiles] = new JsonArray(WorkItemGlob);
        _workItemKey = WorkItemFiles;
    }

    [Given("the manifest declares a work-item id grammar and not work-item files")]
    public void GivenTheManifestDeclaresAWorkItemIdGrammarAndNotWorkItemFiles()
    {
        Manifest[WorkItemGrammar] = DigitsGrammar;
        _workItemKey = WorkItemGrammar;
    }

    [Given("the manifest names a sequence file and declares no work-item files")]
    public void GivenTheManifestNamesASequenceFileAndDeclaresNoWorkItemFiles()
    {
        Manifest[WorkItemSequence] = SequencePath;
        _workItemKey = WorkItemSequence;
    }

    [Given("the manifest's list of work-item files is empty")]
    public void GivenTheManifestsListOfWorkItemFilesIsEmpty()
    {
        Manifest[WorkItemFiles] = new JsonArray();
        Manifest[WorkItemGrammar] = DigitsGrammar;
        _workItemKey = WorkItemFiles;
    }

    [Given("the manifest names the sequence file by an absolute path")]
    public void GivenTheManifestNamesTheSequenceFileByAnAbsolutePath()
    {
        DeclareWorkItems(DigitsGrammar);
        Manifest[WorkItemSequence] = "/.issue/.sequence";
    }

    [Given("the manifest names the sequence file by a path that leaves the repository")]
    public void GivenTheManifestNamesTheSequenceFileByAPathThatLeavesTheRepository()
    {
        DeclareWorkItems(DigitsGrammar);
        Manifest[WorkItemSequence] = "../.issue/.sequence";
    }

    [Given("the manifest declares work-item files whose ids are a letter and four digits")]
    public void GivenTheManifestDeclaresWorkItemFilesWhoseIdsAreALetterAndFourDigits() => DeclareWorkItems(@"[A-Z]\d{4}");

    [Given("^the manifest declares work-item files whose id grammar is `(.+)`$")]
    public void GivenTheManifestDeclaresWorkItemFilesWhoseIdGrammarIs(string grammar) => DeclareWorkItems(grammar);

    [Given("the manifest names a sequence file")]
    public void GivenTheManifestNamesASequenceFile()
    {
        Manifest[WorkItemSequence] = SequencePath;
        _workItemKey = WorkItemSequence;
    }

    [Given("a work-item file whose id is four Arabic-Indic digits")]
    public void GivenAWorkItemFileWhoseIdIsFourArabicIndicDigits() => _workItemId = "٠٤٧٠";

    [When("the work-item files are read")]
    public void WhenTheWorkItemFilesAreRead() => WhenTheManifestIsLoaded();

    [Then("it declares no work-item files and names no sequence file")]
    public void ThenItDeclaresNoWorkItemFilesAndNamesNoSequenceFile() => Structure.WorkItems.Should().BeNull();

    [Then("the rejection names the work-item values")]
    public void ThenTheRejectionNamesTheWorkItemValues() =>
        (_rejection ?? throw new InvalidOperationException("The manifest was accepted.")).Message.Should()
            .Contain(_workItemKey ?? throw new InvalidOperationException("No work-item value was arranged at fault."));

    [Then("the rejection names the sequence file")]
    public void ThenTheRejectionNamesTheSequenceFile() =>
        (_rejection ?? throw new InvalidOperationException("The manifest was accepted.")).Message.Should().Contain(WorkItemSequence);

    [Then("the standard error carries only the rejection naming that key")]
    public void ThenTheStandardErrorCarriesOnlyTheRejectionNamingThatKey()
    {
        _declaredKeys.Should().NotBeEmpty();
        var rejection = OnlyRejection();
        foreach (var key in _declaredKeys)
        {
            rejection.Should().Contain($"'{key}'");
        }
    }

    [Then("that file's id does not match the work-item id grammar")]
    public void ThenThatFilesIdDoesNotMatchTheWorkItemIdGrammar() =>
        Structure.WorkItems!.Expression.IsMatch(_workItemId ?? throw new InvalidOperationException("No work-item file was named.")).Should().BeFalse();

    private void DeclareWorkItems(string grammar)
    {
        Manifest[WorkItemFiles] = new JsonArray(WorkItemGlob);
        Manifest[WorkItemGrammar] = grammar;
    }

    private const string WorkItemFiles = "workItemFiles";
    private const string WorkItemGrammar = "workItemGrammar";
    private const string WorkItemSequence = "workItemSequence";
    private const string WorkItemGlob = "**/.issue/*.yml";
    private const string DigitsGrammar = @"\d{4}";
    private const string SequencePath = ".issue/.sequence";

    private readonly List<string> _declaredKeys = [];
    private string? _workItemKey;
    private string? _workItemId;
}

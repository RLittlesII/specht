using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Manifest;

namespace Specht.Acceptance.Manifest;

/// <summary>
/// The record folder values at schema 0.5.0 (<c>0001-F5</c> B-103 to B-106, B-109 to B-111, B-117, B-118; item
/// <c>0466</c>). The three top-level keys <c>recordFolders</c>, <c>rootRecordFolders</c> and <c>recordFile</c> are written
/// into the default manifest in memory; "adds" declares the shipped record folders and the named one after them. "The
/// rejection names the record folder list" names <c>recordFolders</c>, and "the repository-wide record folder list"
/// <c>rootRecordFolders</c>. Nothing finds a record folder yet (item <c>0467</c>), so the record folders are read from the
/// structure the engine parsed.
/// </summary>
public sealed partial class ManifestSteps
{
    [Given("the manifest names no record folders and no record file shape")]
    public void GivenTheManifestNamesNoRecordFoldersAndNoRecordFileShape()
    {
        Manifest.Remove(RecordFolders);
        Manifest.Remove(RootRecordFolders);
        Manifest.Remove(RecordFile);
    }

    [Given("the manifest's list of record folder names is empty")]
    public void GivenTheManifestsListOfRecordFolderNamesIsEmpty() => Manifest[RecordFolders] = new JsonArray();

    [Given("the manifest's list of repository-wide record folders is empty")]
    public void GivenTheManifestsListOfRepositoryWideRecordFoldersIsEmpty() => Manifest[RootRecordFolders] = new JsonArray();

    [Given("^the manifest names (an absolute path|a path that leaves the repository) as a repository-wide record folder$")]
    public void GivenTheManifestNamesAsARepositoryWideRecordFolder(string path) =>
        Manifest[RootRecordFolders] = new JsonArray(
            new JsonObject { ["name"] = path == "an absolute path" ? "/.spec/adr" : "../.spec/adr", ["type"] = "adr" });

    [Given("the manifest declares its record folders")]
    public void GivenTheManifestDeclaresItsRecordFolders()
    {
        Manifest[RecordFolders] = new JsonArray("decisions", "adr", "lessons");
        Manifest[RootRecordFolders] = new JsonArray(".spec/adr", ".spec/lessons");
        _declaredKeys.Add(RecordFolders);
        _declaredKeys.Add(RootRecordFolders);
    }

    [Given("the manifest adds the record folder {string} with the record type {string}")]
    public void GivenTheManifestAddsTheRecordFolderWithTheRecordType(string folder, string type) =>
        Manifest[RecordFolders] = new JsonArray("decisions", "adr", "lessons", new JsonObject { ["name"] = folder, ["type"] = type });

    [Given("the manifest adds the record folder {string} with no record type")]
    public void GivenTheManifestAddsTheRecordFolderWithNoRecordType(string folder) =>
        Manifest[RecordFolders] = new JsonArray("decisions", "adr", "lessons", folder);

    [Given("the manifest declares the record folders {string} and {string}, {string} with the record type {string}")]
    public void GivenTheManifestDeclaresTheRecordFoldersAndWithTheRecordType(string first, string second, string typed, string type)
    {
        typed.Should().Be(second);
        Manifest[RecordFolders] = new JsonArray(first, new JsonObject { ["name"] = second, ["type"] = type });
    }

    [Given("the manifest declares the record folder {string} with the record type {string}")]
    public void GivenTheManifestDeclaresTheRecordFolderWithTheRecordType(string folder, string type) =>
        Manifest[RecordFolders] = new JsonArray(new JsonObject { ["name"] = folder, ["type"] = type });

    [Then("the record folders beside a specification are {string}, {string} and {string}")]
    public void ThenTheRecordFoldersBesideASpecificationAre(string first, string second, string third) =>
        Folders.Names.Select(static folder => folder.Path).Should().Equal(first, second, third);

    [Then("the repository-wide record folders are {string} and {string}")]
    public void ThenTheRepositoryWideRecordFoldersAre(string first, string second) =>
        Folders.Roots.Select(static folder => folder.Path).Should().Equal(first, second);

    [Then("a record file is named with a record number, a hyphen, any text and {string}")]
    public void ThenARecordFileIsNamedWithARecordNumberAHyphenAnyTextAnd(string extension) =>
        Folders.File.Should().Be("{id}-*" + extension);

    [Then("the record folder {string} has the record type {string}")]
    public void ThenTheRecordFolderHasTheRecordType(string folder, string type) =>
        Folders.Names.Should().ContainSingle(entry => entry.Path == folder).Which.Type.Should().Be(type);

    [Then("the rejection names the record folder list")]
    public void ThenTheRejectionNamesTheRecordFolderList() =>
        (_rejection ?? throw new InvalidOperationException("The manifest was accepted.")).Message.Should().Contain(RecordFolders);

    [Then("the rejection names the repository-wide record folder list")]
    public void ThenTheRejectionNamesTheRepositoryWideRecordFolderList() =>
        (_rejection ?? throw new InvalidOperationException("The manifest was accepted.")).Message.Should().Contain(RootRecordFolders);

    private SpechtRecordFolders Folders => Structure.RecordFolders ?? throw new InvalidOperationException("The manifest holds no record folders.");

    private const string RecordFolders = "recordFolders";
    private const string RootRecordFolders = "rootRecordFolders";
    private const string RecordFile = "recordFile";
}

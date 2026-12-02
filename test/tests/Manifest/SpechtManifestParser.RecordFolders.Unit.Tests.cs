using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Manifest;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Tests.Manifest;

/// <summary>
/// The record folder values at schema <c>0.5.0</c>, read in memory (<c>0001-F5</c> B-103 to B-106, B-109 to B-111, B-117,
/// B-118; § 7 "The record folder values at schema 0.5.0"): <c>recordFolders</c>, <c>rootRecordFolders</c> and
/// <c>recordFile</c> are read into <see cref="SpechtStructure.RecordFolders"/> from <c>0.5.0</c>, each left out reading the
/// shipped default, and each fault is rejected naming the key.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtManifestParserRecordFoldersUnitTests
{
    [Fact]
    public void AManifestNamingNoRecordValues_WhenParsedAtSchema050_ShouldHoldTheShippedRecordFoldersAndFileShape()
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = "0.5.0" };

        // When
        var structure = EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        structure.RecordFolders.Should().NotBeNull();
        structure.RecordFolders!.Names.Select(static folder => folder.Path).Should().Equal("decisions", "adr", "lessons");
        structure.RecordFolders.Roots.Select(static folder => folder.Path).Should().Equal(".spec/adr", ".spec/lessons");
        structure.RecordFolders.File.Should().Be("{id}-*.md");
    }

    [Fact]
    public void TheShippedZeroFiveZeroDefaultManifest_WhenRead_ShouldCarryTheThreeRecordKeysWithTheirDefaults()
    {
        // Given
        SemanticVersion.TryParse("0.5.0", out var pin).Should().BeTrue();

        // When
        var shipped = JsonNode.Parse(EngineServices.Versions().Find(pin!)!.Manifest)!.AsObject();

        // Then
        shipped["recordFolders"]!.AsArray().Select(static entry => entry!.GetValue<string>()).Should().Equal("decisions", "adr", "lessons");
        shipped["rootRecordFolders"]!.AsArray().Select(static entry => entry!.GetValue<string>()).Should().Equal(".spec/adr", ".spec/lessons");
        shipped["recordFile"]!.GetValue<string>().Should().Be("{id}-*.md");
    }

    [Theory]
    [ClassData(typeof(ShippedPinsBelowZeroFiveZero))]
    public void AShippedDefaultManifestBelowZeroFiveZero_WhenRead_ShouldCarryNoRecordKey(string version)
    {
        // Given
        SemanticVersion.TryParse(version, out var pin).Should().BeTrue();

        // When
        var shipped = JsonNode.Parse(EngineServices.Versions().Find(pin!)!.Manifest)!.AsObject();

        // Then
        shipped.Select(static entry => entry.Key).Should()
            .NotContain(static key => key == "recordFolders" || key == "rootRecordFolders" || key == "recordFile");
    }

    [Fact]
    public void ARecordFileShape_WhenDeclaredAtSchema050_ShouldBeHeld()
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = "0.5.0", ["recordFile"] = "{id}.md" };

        // When
        var structure = EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        structure.RecordFolders!.File.Should().Be("{id}.md");
    }

    [Theory]
    [ClassData(typeof(TypedRecordFolders))]
    public void AnAddedRecordFolderWithARecordType_WhenParsedAtSchema050_ShouldHoldItWithThatType(string key, string folder, string type)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            [key] = new JsonArray(new JsonObject { ["name"] = folder, ["type"] = type }),
        };

        // When
        var folders = EngineServices.Parser().Parse(manifest.ToJsonString()).RecordFolders!;

        // Then
        (key == "recordFolders" ? folders.Names : folders.Roots).Should().Contain(new SpechtRecordFolder(folder, type));
    }

    [Theory]
    [ClassData(typeof(RecordFolderListKeys))]
    public void AnEmptyRecordFolderList_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKey(string key)
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = "0.5.0", [key] = new JsonArray() };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain($"the list '{key}' is empty");
    }

    [Theory]
    [ClassData(typeof(RootRecordFoldersOutsideTheRoot))]
    public void ARepositoryWideRecordFolderOutsideTheRoot_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKeyAndThePath(string path, string fault)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["rootRecordFolders"] = new JsonArray(new JsonObject { ["name"] = path, ["type"] = "adr" }),
        };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain($"rootRecordFolders '{path}' {fault}");
    }

    [Theory]
    [ClassData(typeof(RootRecordFoldersInsideTheRoot))]
    public void ARepositoryWideRecordFolderThatStaysInsideTheRoot_WhenParsedAtSchema050_ShouldBeAccepted(string path)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["rootRecordFolders"] = new JsonArray(new JsonObject { ["name"] = path, ["type"] = "adr" }),
        };

        // When
        var folders = EngineServices.Parser().Parse(manifest.ToJsonString()).RecordFolders!;

        // Then
        folders.Roots.Should().Contain(new SpechtRecordFolder(path, "adr"));
    }

    [Theory]
    [ClassData(typeof(UntypedRecordFolders))]
    public void ARecordFolderThatIsNotADefaultAndStatesNoType_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKeyAndTheFolder(
        string key,
        string entry,
        string folder)
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = "0.5.0", [key] = new JsonArray(JsonNode.Parse(entry)) };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should()
            .Contain($"the record folder '{folder}' in {key} declares no record type");
    }

    [Theory]
    [ClassData(typeof(RecordFoldersOfAnotherType))]
    public void ARecordFolderStatingATypeOutsideTheThree_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKeyTheFolderAndTheType(
        string key,
        string folder,
        string type)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            [key] = new JsonArray(new JsonObject { ["name"] = folder, ["type"] = type }),
        };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should()
            .Contain($"the record folder '{folder}' in {key} declares the record type '{type}', which is not 'decision', 'adr' or 'lesson'");
    }

    [Theory]
    [ClassData(typeof(DefaultRecordFoldersWithNoType))]
    public void ADefaultRecordFolderDeclaredWithNoType_WhenParsedAtSchema050_ShouldKeepItsDefaultType(
        string key,
        string entry,
        string folder,
        string type)
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = "0.5.0", [key] = new JsonArray(JsonNode.Parse(entry)) };

        // When
        var folders = EngineServices.Parser().Parse(manifest.ToJsonString()).RecordFolders!;

        // Then
        (key == "recordFolders" ? folders.Names : folders.Roots).Should().Contain(new SpechtRecordFolder(folder, type));
    }

    [Theory]
    [ClassData(typeof(DefaultRecordFoldersWithAStatedType))]
    public void ADefaultRecordFolderDeclaredWithARecordType_WhenParsedAtSchema050_ShouldTakeTheStatedType(string key, string folder, string type)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            [key] = new JsonArray(new JsonObject { ["name"] = folder, ["type"] = type }),
        };

        // When
        var folders = EngineServices.Parser().Parse(manifest.ToJsonString()).RecordFolders!;

        // Then
        (key == "recordFolders" ? folders.Names : folders.Roots).Should().ContainSingle(entry => entry.Path == folder)
            .Which.Type.Should().Be(type);
    }

    [Theory]
    [ClassData(typeof(RecordFolderKeysUnderOlderPins))]
    public void ARecordFolderKeyUnderAPinBelowZeroFiveZero_WhenParsed_ShouldBeRejectedAsAKeyTheEngineDoesNotKnow(string pin, string key)
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = pin, [key] = key == "recordFile" ? "{id}-*.md" : new JsonArray("decisions") };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain($"does not know the key '{key}'");
    }
}

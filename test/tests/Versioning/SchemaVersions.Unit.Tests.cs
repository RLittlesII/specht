using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Json.Schema;
using Specht.Manifest;
using Specht.Model;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Tests.Versioning;

/// <summary>
/// The schema version set (<c>0001-F7</c> B-003, B-004, B-014, B-022, B-023, B-055, B-127, B-151, B-152, B-154; C-6): the embedded set names its
/// versions as <c>major.minor.patch</c> and holds <c>0.1.0</c>, a set given its versions out of order holds them ascending
/// by major, then minor, then patch, each frontmatter schema sits in its own slot, each version names the templates the
/// tool ships for it, version 0.1.0's epic schema accepts a
/// non-empty title and description and rejects an empty one, version 0.1.0's vocabulary is the twenty-one rule ids,
/// versions 0.2.0 and 0.2.1 name each rule by its three-digit id and 0.3.0 by its four-digit id, 0.3.0 pairs each
/// rule key with the four-digit id ADR-0029's map gives it, 0.4.0 pairs the missing-scenario rule's key with SPEC4008 and the
/// status rule's with SPEC4010 (<c>0001-F12</c> B-011 to B-017, decision 0005), a version's patch neighbour names every rule the lower holds by
/// the lower's id (B-154), a pin
/// selects exactly the version it names although a later patch and a later minor are held, and selecting a version the set
/// does not hold is a rejected manifest naming the pin and the set.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SchemaVersionsUnitTests
{
    /// <summary>Gets each frontmatter schema's file name and the slot of a version that carries it.</summary>
    public static TheoryData<string, Func<SchemaVersion, string>> Slots =>
        new()
        {
            { "feature.schema.json", static version => version.FeatureSchema },
            { "task.schema.json", static version => version.ItemSchema },
            { "epic.schema.json", static version => version.EpicSchema },
        };

    /// <summary>Gets an epic's title and description, and the frontmatter locations version 0.1.0 rejects (B-022, B-023).</summary>
    public static TheoryData<string, string, string, string[]> EpicTitles =>
        new()
        {
            { "a non-empty title and description are accepted", "A synthetic epic", "An epic built for the check", [] },
            { "an empty title is rejected", string.Empty, "An epic built for the check", ["/title"] },
            { "an empty description is rejected", "A synthetic epic", string.Empty, ["/description"] },
        };

    [Fact]
    public void TheEmbeddedSet_WhenEnumerated_ShouldHoldVersionZeroOneZeroAndAscendByPrecedence()
    {
        // Given
        var embedded = EngineServices.Versions();

        // When
        var numbers = embedded.Versions.Select(static version => version.Number).ToList();

        // Then
        numbers.Should().Contain(new SemanticVersion(0, 1, 0)).And.BeInAscendingOrder().And.OnlyHaveUniqueItems();
    }

    [Fact]
    public void ShippedResources_WhenTheirFoldersAreRead_ShouldNameTheirSemanticVersionInEveryTree()
    {
        // Given
        var assemblies = new[] { typeof(SchemaVersions).Assembly, typeof(Tool.ExitCodes).Assembly };
        var versions = EngineServices.Versions().Versions.Select(static version => $"v{version.Number}").ToList();

        // When
        var names = assemblies.SelectMany(static assembly => assembly.GetManifestResourceNames())
            .Where(static name => name.StartsWith("schema/", StringComparison.Ordinal)
                                  || name.StartsWith("templates/", StringComparison.Ordinal)
                                  || name.StartsWith("manifest/", StringComparison.Ordinal)
                                  || name.StartsWith("rules/", StringComparison.Ordinal))
            .ToList();

        // Then
        names.Should().NotBeEmpty().And.AllSatisfy(name => versions.Should().Contain(name.Split('/')[1]));
        foreach (var tree in new[] { "schema", "templates", "manifest", "rules" })
        {
            names.Where(name => name.StartsWith($"{tree}/", StringComparison.Ordinal))
                .Select(static name => name.Split('/')[1]).Distinct().Should().BeEquivalentTo(versions);
        }
    }

    [Fact]
    public void VersionsGivenOutOfOrder_WhenEnumerated_ShouldAscendByMajorThenMinorThenPatch()
    {
        // Given
        var versions = new SchemaVersions(
        [
            new SchemaVersionFixture().WithNumber(new SemanticVersion(1, 0, 0)),
            new SchemaVersionFixture().WithNumber(new SemanticVersion(0, 10, 0)),
            new SchemaVersionFixture().WithNumber(new SemanticVersion(0, 9, 1)),
            new SchemaVersionFixture().WithNumber(new SemanticVersion(0, 9, 0)),
        ]);

        // When
        var numbers = versions.Versions.Select(static version => version.Number);

        // Then
        numbers.Should().Equal(
            new SemanticVersion(0, 9, 0),
            new SemanticVersion(0, 9, 1),
            new SemanticVersion(0, 10, 0),
            new SemanticVersion(1, 0, 0));
    }

    [Theory]
    [MemberData(nameof(Slots))]
    public void EachEmbeddedVersion_WhenItsSlotIsRead_ShouldHoldThatFilesSchemaForThatVersion(string file, Func<SchemaVersion, string> slot)
    {
        // Given
        var versions = EngineServices.Versions().Versions;

        // When
        var ids = versions
            .Select(version => (Folder: version.Number, Id: JsonNode.Parse(slot(version))!["$id"]!.GetValue<string>()))
            .ToList();

        // Then
        ids.Should().NotBeEmpty().And.AllSatisfy(pair =>
            pair.Id.Should().Be($"https://github.com/rlittlesii/specht/schema/v{pair.Folder}/frontmatter/{file}"));
    }

    [Fact]
    public void EachEmbeddedVersion_WhenItsTemplatesAreRead_ShouldNameExactlyTheTemplateFilesTheToolShipsForThatVersion()
    {
        // Given
        var shipped = typeof(Tool.ExitCodes).Assembly.GetManifestResourceNames()
            .Where(static name => name.StartsWith("templates/", StringComparison.Ordinal))
            .Select(static name => name.Split('/'))
            .ToLookup(static parts => parts[1], static parts => parts[2]);

        // When
        var versions = EngineServices.Versions().Versions;

        // Then
        versions.Should().NotBeEmpty().And.AllSatisfy(version =>
            version.Templates.Should().NotBeEmpty().And.BeEquivalentTo(shipped[$"v{version.Number}"], "version {0}", version.Number));
    }

    [Fact]
    public void EmbeddedVersionZeroOneZero_WhenItsVocabularyIsRead_ShouldNameExactlyItsTwentyOneRuleIds()
    {
        // Given
        var embedded = EngineServices.Versions();

        // When
        var ids = embedded.Find(new SemanticVersion(0, 1, 0))!.RuleIds;

        // Then
        ids.Should().BeEquivalentTo(
            "SPEC001", "SPEC002", "SPEC003", "SPEC004", "SPEC010", "SPEC011", "SPEC012", "SPEC013", "SPEC020", "SPEC021", "SPEC030",
            "SPEC031", "SPEC040", "SPEC041", "SPEC043", "SPEC044", "SPEC050", "SPEC051", "SPEC052", "SPEC060", "SPEC061");
    }

    [Theory]
    [ClassData(typeof(ShippedVocabularies))]
    public void AnEmbeddedVersion_WhenItsVocabularyIsRead_ShouldNameEachRuleByThatVersionsId(string version, string[] expected)
    {
        // Given
        var embedded = EngineServices.Versions();
        SemanticVersion.TryParse(version, out var number).Should().BeTrue();

        // When
        var ids = embedded.Find(number)!.RuleIds;

        // Then
        ids.Should().BeEquivalentTo(expected);
    }

    [Theory]
    [ClassData(typeof(ShippedPatchNeighbours))]
    public void AShippedVersionsPatchNeighbour_WhenItsRulesAreNamed_ShouldNameEveryRuleTheLowerHoldsByTheLowersId(string lower, string higher)
    {
        // Given
        var embedded = EngineServices.Versions();
        SemanticVersion.TryParse(lower, out var lowerNumber).Should().BeTrue();
        SemanticVersion.TryParse(higher, out var higherNumber).Should().BeTrue();
        var held = embedded.Find(lowerNumber)!;

        // When
        var neighbour = embedded.Find(higherNumber);

        // Then
        neighbour.Should().NotBeNull("the tool ships {0}", higher);
        neighbour!.RuleNames.Should().Contain(held.RuleNames);
    }

    [Theory]
    [ClassData(typeof(ZeroThreeZeroRuleNames))]
    public void ARuleKey_WhenNamedUnderVersionZeroThreeZero_ShouldTakeTheFourDigitIdTheMapPairsItWith(string key, string expected)
    {
        // Given
        var version = EngineServices.Versions().Find(new SemanticVersion(0, 3, 0))!;

        // When
        var id = version.RuleId(key);

        // Then
        id.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(ZeroFourZeroRuleNames))]
    public void ARuleKeyEnteringVersionZeroFourZero_WhenNamedUnderIt_ShouldTakeTheFourDigitIdTheMapPairsItWith(string key, string expected)
    {
        // Given
        var version = EngineServices.Versions().Find(new SemanticVersion(0, 4, 0))!;

        // When
        var id = version.RuleId(key);

        // Then
        id.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(ZeroFiveZeroRuleNames))]
    public void ARuleKeyEnteringVersionZeroFiveZero_WhenNamedUnderIt_ShouldTakeTheFourDigitIdTheMapPairsItWith(string key, string expected)
    {
        // Given
        var version = EngineServices.Versions().Find(new SemanticVersion(0, 5, 0))!;

        // When
        var id = version.RuleId(key);

        // Then
        id.Should().Be(expected);
    }

    [Theory]
    [MemberData(nameof(EpicTitles))]
    public void EmbeddedVersionZeroOneZerosEpicSchema_WhenAnEpicCarriesATitleAndADescription_ShouldRejectOnlyAnEmptyOne(
        string because,
        string title,
        string description,
        string[] expected)
    {
        // Given
        var schemas = new SpechtSchemaCompiler().Compile(
            EngineServices.Versions().Find(new SemanticVersion(0, 1, 0))!,
            EngineServices.Parser().Parse("""{ "schemaVersion": "0.1.0" }"""),
            SpechtSchemaSource.Embedded);
        var epic = new JsonObject
        {
            ["id"] = "0001",
            ["type"] = "epic",
            ["status"] = "ready",
            ["priority"] = "med",
            ["milestone"] = null,
            ["children"] = new JsonArray(),
            ["created"] = "2026-10-07",
            ["updated"] = "2026-10-07",
            ["github_issue"] = null,
            ["title"] = title,
            ["description"] = description,
        };

        // When
        using var instance = JsonDocument.Parse(epic.ToJsonString());
        var result = schemas.Epic.Evaluate(instance.RootElement, schemas.EvaluationOptions);

        // Then
        (result.Details ?? [])
            .Where(static detail => !detail.IsValid && detail.Errors is { Count: > 0 })
            .Select(static detail => detail.InstanceLocation.ToString())
            .Where(static location => location.Length > 0)
            .Distinct()
            .Should()
            .BeEquivalentTo(expected, because);
        result.IsValid.Should().Be(expected.Length == 0, because);
    }

    [Fact]
    public void AVersionHeldBesideALaterPatchAndALaterMinor_WhenSelected_ShouldBeExactlyTheVersionNamed()
    {
        // Given
        SchemaVersion pinned = new SchemaVersionFixture().WithNumber(new SemanticVersion(0, 2, 0));
        SchemaVersion laterPatch = new SchemaVersionFixture().WithNumber(new SemanticVersion(0, 2, 1));
        SchemaVersion laterMinor = new SchemaVersionFixture().WithNumber(new SemanticVersion(0, 3, 0));
        var versions = new SchemaVersions([laterMinor, laterPatch, pinned]);

        // When
        var selected = versions.Find(new SemanticVersion(0, 2, 0))!;

        // Then
        selected.Should().BeSameAs(pinned);
    }

    [Fact]
    public void AVersionTheSetDoesNotHold_WhenLookedUp_ShouldReturnNoVersion()
    {
        // Given
        var versions = new SchemaVersions(Array.Empty<SchemaVersion>());

        // When
        var found = versions.Find(new SemanticVersion(7, 0, 0));

        // Then
        found.Should().BeNull();
    }

    [Fact]
    public void AVersionTheSetDoesNotHold_WhenSelected_ShouldRejectTheManifestNamingThePinnedVersionAndEveryShippedVersion()
    {
        // Given
        var versions = new SchemaVersions([new SchemaVersionFixture(), new SchemaVersionFixture().WithNumber(new SemanticVersion(0, 2, 0))]);

        // When
        var parser = new SpechtManifestParser(versions);
        var structure = parser.Parse("""{"schemaVersion":"7.0.0"}""");
        var select = () => parser.PinnedVersion(structure);

        // Then
        var message = select.Should().ThrowExactly<SpechtManifestException>().Which.Message;
        message.Should().Be(".specht/manifest.json: schemaVersion 7.0.0 is not shipped; this tool ships 0.1.0, 0.2.0.");
        foreach (var named in new[] { "7.0.0", "0.1.0", "0.2.0" })
        {
            message.Should().MatchRegex($@"(?<![\w.]){Regex.Escape(named)}(?!\.?\w)", "the message names version {0}", named);
        }
    }
}

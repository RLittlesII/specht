using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AwesomeAssertions;
using Reqnroll;
using Specht.Tests.Shared;
using Specht.Tool;
using Specht.Versioning;

namespace Specht.Acceptance.Identifiers;

/// <summary>
/// Steps for Feature and epic ids at schema 0.5.1 (<c>0001-F19</c> B-109 to B-118, B-133, and the 0.5.1 rows of B-018, B-061,
/// B-075 and B-093; item <c>0512</c>). A type is opted in by its <c>ids</c> record's <c>mint</c>, and the id it prints is
/// matched whole by the type's <c>identifiers</c> grammar, which the shipped one admits no drawn id under (B-112). So a step
/// that opts a type in widens the grammar the manifest declares for it to the lower-case base32 a draw holds, and writes none
/// where the manifest declares none (B-114).
/// </summary>
/// <remarks>
/// Where a request is refused for the manifest, or for a grammar the candidate does not match, the step checks that the parser
/// accepts the manifest and holds the setting at fault, which the reason on standard error names: a refusal of the record itself
/// would print nothing and end in the same code. "The id that would be minted first" is the id the same request mints before the
/// tree holds it, drawn as B-034's steps draw, and what holds it is written after. A longer id is that one and a character more.
/// </remarks>
public sealed partial class IdGenerationSteps
{
    [Given("^a record for (epic ids|Feature ids|task ids) opts it in to Nano ID$")]
    public void GivenARecordForATypeOptsItInToNanoId(string type) => OptInByRecord(TypeOf(type), NanoIdEntry());

    [Given("^a manifest pinned to schema (0\\.5\\.1) with the shipped Feature and epic grammars$")]
    public void GivenAManifestPinnedToSchemaWithTheShippedFeatureAndEpicGrammars(string version)
    {
        GivenAManifestPinnedToSchema(version);
        SemanticVersion.TryParse(version, out var pin).Should().BeTrue();
        var shipped = JsonNode.Parse(EngineServices.Versions().Find(pin!)!.Manifest)!["identifiers"]!;
        var manifest = ReadManifest();
        manifest["identifiers"]!["feature"] = shipped["feature"]!.DeepClone();
        manifest["identifiers"]!["epic"] = shipped["epic"]!.DeepClone();
        WriteManifest(manifest);
    }

    [Given("^a manifest pinned to schema (0\\.5\\.1) that declares no epic grammar$")]
    public void GivenAManifestPinnedToSchemaThatDeclaresNoEpicGrammar(string version)
    {
        GivenAManifestPinnedToSchema(version);
        var manifest = ReadManifest();
        manifest["identifiers"]!.AsObject().Remove("epic");
        WriteManifest(manifest);
    }

    [Given("^its only record for (Feature ids|epic ids) opts it in to (Nano ID|Snowflake) with no settings$")]
    public void GivenItsOnlyRecordForATypeOptsItInWithNoSettings(string type, string strategy)
    {
        var manifest = ReadManifest();
        manifest["ids"] = new JsonObject
        {
            [TypeOf(type)] = new JsonObject { ["mint"] = new JsonObject { ["strategy"] = strategy == "Nano ID" ? "nanoid" : "snowflake" } },
        };
        WriteManifest(manifest);
        RefusedFor($"identifiers.{TypeOf(type)}");
    }

    [Given("^the draw holds a letter before its last character$")]
    public void GivenTheDrawHoldsALetterBeforeItsLastCharacter() => Fixed.Draws = GuardDraws;

    [Given("^it holds (a Feature|an epic) record whose opt-in names a prefix$")]
    public void GivenItHoldsARecordWhoseOptInNamesAPrefix(string words)
    {
        var type = TypeOf(words);
        var entry = NanoIdEntry();
        entry["prefix"] = "F";
        OptInByRecord(type, entry);
        RefusedFor($"ids.{type}.mint.prefix");
    }

    [Given("^it opts epic ids in to the sequence strategy with (the encoding \"none\"|a number of attempts of 8)$")]
    public void GivenItOptsEpicIdsInToTheSequenceStrategyWith(string setting)
    {
        var encoding = setting.StartsWith("the encoding", StringComparison.Ordinal);
        var entry = SequenceEntry();
        entry[encoding ? "encoding" : "attempts"] = encoding ? JsonValue.Create("none") : JsonValue.Create(8);
        Record("epic", record => record["mint"] = entry);
        RefusedFor(encoding ? "ids.epic.mint.encoding" : "ids.epic.mint.attempts");
    }

    [Given("^it opts Feature ids in to the sequence strategy$")]
    public void GivenItOptsFeatureIdsInToTheSequenceStrategy()
    {
        Record("feature", static record => record["mint"] = SequenceEntry());
        RefusedFor("ids.feature.mint");
    }

    [Given("^it opts (Feature ids|epic ids) in to (Nano ID|Snowflake) with the plain text \"([^\"]*)\"$")]
    public void GivenItOptsATypeInWithThePlainText(string type, string strategy, string plain)
    {
        OptInByRecord(TypeOf(type), strategy == "Nano ID" ? NanoIdEntry() : new JsonObject { ["strategy"] = "snowflake" });
        Record(TypeOf(type), record => record["plain"] = plain);
    }

    [Given("^it opts (Feature ids|epic ids) in to Nano ID with the plain text \"([^\"]*)\" and a size of (\\d+)$")]
    public void GivenItOptsATypeInToNanoIdWithThePlainTextAndASizeOf(string type, string plain, int size)
    {
        var entry = NanoIdEntry();
        entry["nanoid"]!["size"] = size;
        OptInByRecord(TypeOf(type), entry);
        Record(TypeOf(type), record => record["plain"] = plain);
    }

    [Given("^it opts (Feature ids|epic ids) in to Nano ID with no (plain text|size)$")]
    public void GivenItOptsATypeInToNanoIdWithNo(string type, string setting)
    {
        var entry = NanoIdEntry();
        if (setting == "size")
        {
            entry["nanoid"]!.AsObject().Remove("size");
        }

        OptInByRecord(TypeOf(type), entry);
    }

    [Given("^its (Feature|epic) grammar admits \"([^\"]*)\" followed by lower-case base32$")]
    public void GivenItsGrammarAdmitsAHeadFollowedByLowerCaseBase32(string kind, string head) =>
        ReadIdsBy(TypeOf(kind), $"^{Regex.Escape(head)}[{Base32}]+$");

    [Given("^its (Feature|epic) grammar admits any text$")]
    public void GivenItsGrammarAdmitsAnyText(string kind) => ReadIdsBy(TypeOf(kind), "^.+$");

    [Given(
        "^its (Feature|epic) grammar admits (F and 7|6) characters of lower-case base32(?: with no (?:F|E-)|) alone$")]
    public void GivenItsGrammarAdmitsAloneAShapeTheDrawIsNot(string kind, string shape)
    {
        ReadIdsBy(TypeOf(kind), shape == "6" ? $"^[{Base32}]{{6}}$" : $"^F[{Base32}]{{7}}$");
        RefusedFor($"identifiers.{TypeOf(kind)}");
    }

    [Given("^(a Feature of one epic among several|a Feature of no epic|a Feature named only where the manifest lists its Gherkin files)"
        + " already has the Feature id that would be minted first$")]
    public async Task GivenAHolderAlreadyHasTheFeatureIdThatWouldBeMintedFirst(string holder)
    {
        _heldId = await FirstWholeId("feature");
        switch (holder)
        {
            case "a Feature of one epic among several":
                Tree.WriteCoLocatedFeature(Feature, "0001", "F1");
                Tree.WriteCoLocatedFeature("features/two", "0002", _heldId);
                break;
            case "a Feature of no epic":
                Tree.WriteRaw("features/two/.spec/README.md", $"---\nid: \"{_heldId}\"\n---\n# Specification: {_heldId}\n");
                break;
            default:
                ListGherkinFilesOf("0001", _heldId);
                break;
        }
    }

    [Given("^(an epic|a Feature whose epic has no file of its own|the manifest's list of a Feature's Gherkin files)"
        + " already names the epic id that would be minted first$")]
    public async Task GivenAHolderAlreadyNamesTheEpicIdThatWouldBeMintedFirst(string holder)
    {
        _heldId = await FirstWholeId("epic");
        switch (holder)
        {
            case "an epic":
                Tree.WriteEpic(_heldId);
                break;
            case "a Feature whose epic has no file of its own":
                Tree.WriteCoLocatedFeature(Feature, _heldId, "F1");
                break;
            default:
                ListGherkinFilesOf(_heldId, "F1");
                break;
        }
    }

    [Given("^a work item already has the epic id that would be minted first$")]
    public async Task GivenAWorkItemAlreadyHasTheEpicIdThatWouldBeMintedFirst()
    {
        _heldId = await FirstWholeId("epic");
        WriteWorkItem(_heldId);
    }

    [Given("^(a Feature|an epic|a work item) already has a longer id that begins with (the Feature id|the epic id) that would be minted first$")]
    public async Task GivenAHolderAlreadyHasALongerIdThatBeginsWithTheIdThatWouldBeMintedFirst(string holder, string id)
    {
        _firstId = await FirstWholeId(TypeOf(id));
        var longer = $"{_firstId}0";
        switch (holder)
        {
            case "a Feature":
                Tree.WriteCoLocatedFeature(Feature, "0001", longer);
                break;
            case "an epic":
                Tree.WriteEpic(longer);
                break;
            default:
                WriteWorkItem(longer);
                break;
        }
    }

    [Then("^the minted id is one (?:no Feature in the tree has|the tree names no epic with|no work item has)$")]
    public void ThenTheMintedIdIsOneNothingInTheTreeHolds() =>
        Minted().Should().NotBeEquivalentTo(_heldId ?? throw new InvalidOperationException("Nothing in the tree holds an id."));

    [Then("^the minted id is the first that would be minted$")]
    public void ThenTheMintedIdIsTheFirstThatWouldBeMinted() =>
        Minted().Should().Be(_firstId ?? throw new InvalidOperationException("No id was minted before the tree held one."));

    private static JsonObject NanoIdEntry() =>
        new() { ["strategy"] = "nanoid", ["nanoid"] = new JsonObject { ["alphabet"] = Base32, ["size"] = 8 } };

    private void OptInByRecord(string type, JsonObject entry)
    {
        Record(type, record => record["mint"] = entry);
        if (type != "task" && ReadManifest()["identifiers"]?[type] is not null)
        {
            ReadIdsBy(type, $"^F?[{Base32}]+$");
        }
    }

    private void ReadIdsBy(string type, string grammar)
    {
        var manifest = ReadManifest();
        manifest["identifiers"]![type] = grammar;
        WriteManifest(manifest);
    }

    private async Task<string> FirstWholeId(string type)
    {
        Fixed.Draws = GuardDraws;
        var (_, (stdout, stderr, exitCode)) = await InProcess(type, Fixed, null);
        exitCode.Should().Be(ExitCodes.Success, stderr);

        return stdout.TrimEnd('\n').TrimEnd('\r');
    }

    private void ListGherkinFilesOf(string epic, string feature)
    {
        var manifest = ReadManifest();
        manifest["claim"] = new JsonObject
        {
            ["source"] = "gherkin",
            ["files"] = new JsonArray(new JsonObject { ["glob"] = "claims/*.feature", ["epic"] = epic, ["feature"] = feature }),
        };
        WriteManifest(manifest);
    }

    private void WriteWorkItem(string id)
    {
        var manifest = ReadManifest();
        manifest["workItemFiles"] = new JsonArray("**/.issue/*.yml");
        manifest["workItemGrammar"] = $"[{Base32}]+";
        WriteManifest(manifest);
        Tree.WriteRaw($".issue/{id}-held.yml", "title: Held\n");
    }

    private string? _heldId;

    private string? _firstId;
}

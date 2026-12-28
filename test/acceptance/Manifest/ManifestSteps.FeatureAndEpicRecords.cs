using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Reqnroll;
using Specht.Tests.Shared;

namespace Specht.Acceptance.Manifest;

/// <summary>
/// The <c>feature</c> and <c>epic</c> records in <c>ids</c> at schema 0.5.1 (<c>0001-F5</c> B-083, B-120 to B-123; C-30; item
/// <c>0512</c>). A record is written as the members a step names and nothing else: an opt-in to minting names Nano ID, and a
/// member the record may not hold is written beside no other. "The plain text of" a type is the one the effective document
/// holds, which is where <c>0001-F19</c> reads it. The tree of B-123 holds a specification whose id is <c>f1</c> and an epic
/// whose id is <c>01</c>, and the check reports both, so a record that reached either grammar would change the report.
/// </summary>
public sealed partial class ManifestSteps
{
    [Given("^the manifest gives (Feature IDs|epic IDs) a record of (.+)$")]
    [Given("^the manifest's ids key gives (Feature IDs|epic IDs) a record of (an opt-in to minting)$")]
    public void GivenTheManifestGivesATypeARecordOf(string type, string members)
    {
        var record = new JsonObject();
        if (members.Contains("a plain text", StringComparison.Ordinal))
        {
            record["plain"] = "X-{id}";
        }

        if (members.Contains("an opt-in to minting", StringComparison.Ordinal))
        {
            record["mint"] = NanoIdOptIn();
        }

        if (Regex.Match(members, "a \"(.*)\" annotation$") is { Success: true } annotation)
        {
            record[annotation.Groups[1].Value] = "An annotation the engine ignores.";
        }

        Ids()[TypesNamed(type).Single()] = record;
    }

    [Given("^the manifest's ids key holds no record for (Feature IDs|epic IDs)$")]
    public void GivenTheManifestsIdsKeyHoldsNoRecordFor(string type) => Ids().Remove(TypesNamed(type).Single());

    [Given("^the manifest's ids key gives (Feature IDs|epic IDs) a record with (an id pattern|a form|a prefix)$")]
    public void GivenTheManifestsIdsKeyGivesATypeARecordWith(string type, string member) =>
        Ids()[TypesNamed(type).Single()] = member switch
        {
            "an id pattern" => new JsonObject { ["id"] = "[0-9]+" },
            "a form" => new JsonObject { ["form"] = "{prefix}-{id}" },
            _ => new JsonObject { ["prefix"] = "E-" },
        };

    [Given("the manifest gives Feature and epic IDs records of their own")]
    public void GivenTheManifestGivesFeatureAndEpicIdsRecordsOfTheirOwn()
    {
        Ids()["feature"] = new JsonObject { ["plain"] = "FEATURE-{id}" };
        Ids()["epic"] = new JsonObject { ["plain"] = "EPIC-{id}" };
    }

    [Given("^it opts (Feature and epic|epic) IDs in to minting$")]
    public void GivenItOptsFeatureOrEpicIdsInToMinting(string types)
    {
        foreach (var type in TypesNamed(types))
        {
            IdsRecord(type)["mint"] = NanoIdOptIn();
        }
    }

    [Given("a tree with one malformed Feature ID and one malformed epic ID")]
    public void GivenATreeWithOneMalformedFeatureIdAndOneMalformedEpicId()
    {
        Tree.WriteEpic("0001");
        _malformed = [Relative(Tree.WriteCoLocatedFeature("src/malformed", "0001", "f1")), "epics/01-epic/epic.md"];
        Tree.WriteEpic("01");
    }

    [Given("a Feature that belongs to no epic")]
    public void GivenAFeatureThatBelongsToNoEpic() => WriteEpicLess("src/one", "F1");

    [Then("^the plain text of (Feature IDs|epic IDs) is \"([^\"]*)\"$")]
    public void ThenThePlainTextOfATypeIs(string type, string plain)
    {
        var record = EngineServices.Parser().ParseDocument(Manifest.ToJsonString()).Document["ids"]![TypesNamed(type).Single()];
        record.Should().NotBeNull("the effective document holds the record");
        record!["plain"]!.GetValue<string>().Should().Be(plain);
    }

    [Then("^the rejection names the (feature|epic) (member|record's id|record's form|record's prefix)$")]
    public void ThenTheRejectionNamesTheFeatureOrEpicMember(string type, string member) =>
        _rejection!.Message.Should().Contain(member == "member" ? $"ids.{type}" : $"ids.{type}.{member["record's ".Length..]}");

    [Then("the report equals the report for the same tree with the opt-in removed")]
    public void ThenTheReportEqualsTheReportForTheSameTreeWithTheOptInRemoved()
    {
        _rejection.Should().BeNull();
        var withOptIn = _report!.Violations;
        Ids().Remove("epic").Should().BeTrue("the record holds the opt-in alone");

        WhenTheCheckRuns();

        _rejection.Should().BeNull();
        _report!.Violations.Should().Equal(withOptIn);
    }

    private static JsonObject NanoIdOptIn() => new() { ["strategy"] = "nanoid" };

    private IReadOnlyList<string> _malformed = [];
}

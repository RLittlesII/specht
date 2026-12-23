using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Manifest;

/// <summary>
/// The <c>item</c> record in <c>ids</c> at schema 0.5.1 (<c>0001-F5</c> B-083, B-084, B-124 to B-126; <c>0001-F19</c> C-26; item
/// <c>0498</c>). A record is written as the members a step names and nothing else: the plain text is <c>{id}</c>, the id
/// pattern four digits, and an opt-in to minting names the sequence strategy. The tree of B-126 holds the work items
/// <c>0470</c> and <c>012</c>, and a sequence file at <c>1</c> the manifest names, so the check reports the highest work item it
/// reads and the report shows which of the two that is.
/// </summary>
public sealed partial class ManifestSteps
{
    [Given("^the manifest gives work-item IDs a record of (.+)$")]
    public void GivenTheManifestGivesWorkItemIdsARecordOf(string members)
    {
        var record = new JsonObject();
        if (members.Contains("a plain text", StringComparison.Ordinal))
        {
            record["plain"] = "{id}";
        }

        if (members.Contains("an id pattern", StringComparison.Ordinal))
        {
            record["id"] = "[0-9]{4}";
        }

        if (members.Contains("an opt-in to minting", StringComparison.Ordinal))
        {
            record["mint"] = SequenceOptIn();
        }

        if (Regex.Match(members, "a \"(.*)\" annotation$") is { Success: true } annotation)
        {
            record[annotation.Groups[1].Value] = "An annotation the engine ignores.";
        }

        if (Regex.Match(members, "the form \"(.*)\"$") is { Success: true } form)
        {
            record["form"] = form.Groups[1].Value;
        }

        Ids()["item"] = record;
    }

    [Given("the manifest gives work-item IDs a record whose id pattern admits three digits alone")]
    public void GivenTheManifestGivesWorkItemIdsARecordWhoseIdPatternAdmitsThreeDigitsAlone() =>
        Ids()["item"] = new JsonObject { ["plain"] = "{id}", ["id"] = "[0-9]{3}" };

    [Given("it opts work-item IDs in to minting")]
    public void GivenItOptsWorkItemIdsInToMinting() => IdsRecord("item")["mint"] = SequenceOptIn();

    [Given("a tree with one work item whose id is four digits and one whose id is three")]
    public void GivenATreeWithOneWorkItemWhoseIdIsFourDigitsAndOneWhoseIdIsThree()
    {
        Tree.WriteRaw(".issue/0470-four-digits.yml", string.Empty);
        Tree.WriteRaw(".issue/012-three-digits.yml", string.Empty);
        Tree.WriteRaw(SequencePath, "1");
        Manifest[WorkItemSequence] = SequencePath;
    }

    [Then("^the rejection names (the item record's plain text|the item record's id pattern|the item record's plain text and id pattern)$")]
    public void ThenTheRejectionNamesWhatTheItemRecordLacks(string missing)
    {
        if (missing.Contains("plain text", StringComparison.Ordinal))
        {
            _rejection!.Message.Should().Contain("ids.item.plain");
        }

        if (missing.Contains("id pattern", StringComparison.Ordinal))
        {
            _rejection!.Message.Should().Contain("ids.item.id");
        }
    }

    [Then("the report equals the report for the same tree with that record removed")]
    public void ThenTheReportEqualsTheReportForTheSameTreeWithThatRecordRemoved()
    {
        _rejection.Should().BeNull();
        var withRecord = _report!.Violations;
        withRecord.Should().Contain(static violation => violation.File.EndsWith(".issue/.sequence", StringComparison.Ordinal));
        Ids().Remove("item");

        WhenTheCheckRuns();

        _rejection.Should().BeNull();
        _report!.Violations.Should().Equal(withRecord);
    }

    private static JsonObject SequenceOptIn() =>
        new() { ["strategy"] = "sequence", ["sequence"] = new JsonObject { ["start"] = 1, ["width"] = 4 } };
}

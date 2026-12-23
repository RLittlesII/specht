using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Manifest;
using Specht.Tests.Shared;

namespace Specht.Tests.Manifest;

/// <summary>
/// What schema <c>0.5.1</c> reads under <c>ids</c> that no lower version does, read in memory over the shipped catalog
/// (<c>0001-F5</c> B-083, B-084, B-097, B-124 to B-126; <c>0001-F19</c> B-095; item <c>0498</c>): the <c>item</c> record is
/// accepted with its own <c>plain</c> and <c>id</c>, refused below <c>0.5.1</c>, refused for a <c>form</c>, an unknown member
/// or a <c>plain</c> or an <c>id</c> it lacks, filled from no shipped record, and leaves the check's work-item grammar as
/// <c>workItemGrammar</c> gives it; a member that is no id type is refused with <c>item</c> listed among those that are; a
/// <c>mint</c> naming the sequence strategy is no fault. An accepted manifest is read with its effective document. A
/// rejection names a member at fault as <c>ids.item.&lt;member&gt;</c>.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtManifestParserItemRecordUnitTests
{
    [Theory]
    [ClassData(typeof(AcceptedZeroFiveOneIdRecords))]
    public void AZeroFiveOneManifestWhoseIdsRecordsAreWellFormed_WhenParsed_ShouldNotBeRejected(string members)
    {
        // Given
        var manifest = JsonNode.Parse(members)!.AsObject();
        manifest["schemaVersion"] = "0.5.1";

        // When
        var parse = () => EngineServices.Parser().ParseDocument(manifest.ToJsonString());

        // Then
        parse.Should().NotThrow();
    }

    [Theory]
    [ClassData(typeof(PinsReadingIdsBeforeItem))]
    public void APinBelowZeroFiveOneHoldingAnItemRecord_WhenParsed_ShouldBeRejectedNamingTheMember(string pin)
    {
        // Given
        var manifest = $$"""{ "schemaVersion": "{{pin}}", "ids": { "item": { "plain": "{id}", "id": "[0-9]{4}" } } }""";

        // When
        var parse = () => EngineServices.Parser().Parse(manifest);

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain("ids.item");
    }

    [Fact]
    public void AZeroFiveOneManifestHoldingAnIdsMemberThatIsNoIdType_WhenParsed_ShouldBeRejectedNamingTheMemberAndListingItem()
    {
        // Given
        const string Manifest = """{ "schemaVersion": "0.5.1", "ids": { "chapter": { "plain": "{id}", "id": "[0-9]{4}" } } }""";

        // When
        var parse = static () => EngineServices.Parser().Parse(Manifest);

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain("ids.chapter").And.Contain("'item'");
    }

    [Theory]
    [ClassData(typeof(MalformedItemRecords))]
    public void AnItemRecordHoldingAMemberThatIsRefused_WhenParsed_ShouldBeRejectedNamingTheMemberAndTheText(string record, string member, string text)
    {
        // Given
        var manifest = $$"""{ "schemaVersion": "0.5.1", "ids": { "item": {{record}} } }""";

        // When
        var parse = () => EngineServices.Parser().Parse(manifest);

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain(member).And.Contain(text);
    }

    [Theory]
    [ClassData(typeof(IncompleteItemRecords))]
    public void AnItemRecordWithoutItsPlainOrItsId_WhenParsed_ShouldBeRejectedNamingEachItLacks(string record, bool lacksPlain, bool lacksId)
    {
        // Given
        var manifest = $$"""{ "schemaVersion": "0.5.1", "ids": { "item": {{record}} } }""";

        // When
        var parse = () => EngineServices.Parser().Parse(manifest);

        // Then
        var message = parse.Should().ThrowExactly<SpechtManifestException>().Which.Message;
        (message.Contains("ids.item.plain", StringComparison.Ordinal), message.Contains("ids.item.id", StringComparison.Ordinal))
            .Should().Be((lacksPlain, lacksId), message);
    }

    [Fact]
    public void AZeroFiveOneManifestWithNoItemRecord_WhenParsed_ShouldReadNoItemRecordFromADefault()
    {
        // Given
        const string Manifest = """{ "schemaVersion": "0.5.1", "ids": {} }""";

        // When
        var ids = EngineServices.Parser().ParseDocument(Manifest).Document["ids"]!.AsObject();

        // Then
        ids.Should().ContainKey("adr").And.NotContainKey("item");
    }

    [Fact]
    public void AnItemRecordWhoseIdAdmitsOtherIdsThanTheWorkItemGrammar_WhenParsed_ShouldLeaveThatGrammarReadingTheWorkItems()
    {
        // Given
        const string Manifest = """
            {
              "schemaVersion": "0.5.1",
              "workItemFiles": ["**/.issue/*.yml"],
              "workItemGrammar": "\\d{4}",
              "ids": { "item": { "plain": "{id}", "id": "[0-9]{3}" } }
            }
            """;

        // When
        var grammar = EngineServices.Parser().Parse(Manifest).WorkItems!.Expression;

        // Then
        (grammar.IsMatch("0470"), grammar.IsMatch("470")).Should().Be((true, false));
    }
}

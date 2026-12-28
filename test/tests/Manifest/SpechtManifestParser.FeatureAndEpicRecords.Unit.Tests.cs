using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Manifest;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Tests.Manifest;

/// <summary>
/// The <c>feature</c> and <c>epic</c> records schema <c>0.5.1</c> reads under <c>ids</c>, read in memory over the shipped catalog
/// (<c>0001-F5</c> B-083, B-120 to B-123; C-10, C-30; item <c>0512</c>): each holds a <c>plain</c>, a <c>mint</c> and
/// annotations, and nothing else; the effective document fills a missing <c>plain</c> from the shipped record; and neither
/// changes what the check reads, so an <c>epic</c> record declares no epic. The shipped version holds both with no
/// <c>mint</c>, and keeps the grammars and frontmatter schemas of <c>0.5.0</c>, each schema's <c>$id</c> aside, which names its
/// version. <c>task</c> stays no id type.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtManifestParserFeatureAndEpicRecordsUnitTests
{
    [Theory]
    [ClassData(typeof(WellFormedFeatureAndEpicRecords))]
    public void AZeroFiveOneManifestHoldingAFeatureOrEpicRecord_WhenParsed_ShouldNotBeRejected(string type, string record)
    {
        // Given
        var manifest = $$"""{ "schemaVersion": "0.5.1", "ids": { "{{type}}": {{record}} } }""";

        // When
        var parse = () => EngineServices.Parser().ParseDocument(manifest);

        // Then
        parse.Should().NotThrow();
    }

    [Theory]
    [ClassData(typeof(MalformedFeatureAndEpicRecords))]
    public void AFeatureOrEpicRecordHoldingWhatItMayNot_WhenParsed_ShouldBeRejectedNamingTheMember(string type, string record, string member)
    {
        // Given
        var manifest = $$"""{ "schemaVersion": "0.5.1", "ids": { "{{type}}": {{record}} } }""";

        // When
        var parse = () => EngineServices.Parser().Parse(manifest);

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message
            .Should().Contain(member).And.NotContain($"ids.{type} is not an id type");
    }

    [Theory]
    [ClassData(typeof(PinsReadingFeatureAndEpicRecordsNowhere))]
    public void APinBelowZeroFiveOneHoldingAFeatureOrEpicRecord_WhenParsed_ShouldBeRejectedNamingTheMember(string pin, string type)
    {
        // Given
        var manifest = $$"""{ "schemaVersion": "{{pin}}", "ids": { "{{type}}": { "plain": "{id}" } } }""";

        // When
        var parse = () => EngineServices.Parser().Parse(manifest);

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain($"ids.{type}");
    }

    [Fact]
    public void AZeroFiveOneManifestHoldingATaskRecord_WhenParsed_ShouldBeRejectedNamingTheMember()
    {
        // Given
        const string Manifest = """{ "schemaVersion": "0.5.1", "ids": { "task": { "plain": "{id}" } } }""";

        // When
        var parse = static () => EngineServices.Parser().Parse(Manifest);

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain("ids.task");
    }

    [Theory]
    [ClassData(typeof(FeatureAndEpicPlains))]
    public void AZeroFiveOneManifest_WhenParsed_ShouldHoldTheFeatureAndEpicPlainItGivesOrTheShippedOne(string manifest, string type, string expected)
    {
        // Given
        var parser = EngineServices.Parser();

        // When
        var record = parser.ParseDocument(manifest).Document["ids"]![type];

        // Then
        record.Should().NotBeNull();
        record!["plain"]!.GetValue<string>().Should().Be(expected);
    }

    [Fact]
    public void AManifestWithAnEpicRecordAndNoEpicGrammar_WhenParsed_ShouldDeclareNoEpicGrammar()
    {
        // Given
        const string Manifest = """
            { "schemaVersion": "0.5.1", "identifiers": {}, "ids": { "epic": { "plain": "{id}", "mint": { "strategy": "nanoid" } } } }
            """;

        // When
        var document = EngineServices.Parser().ParseDocument(Manifest);

        // Then
        document.Document["identifiers"]!.AsObject().Should().NotContainKey("epic");
        document.Structure.DeclaresEpicGrammar.Should().BeFalse();
    }

    [Fact]
    public void TheShippedZeroFiveOneManifest_WhenItsIdRecordsAreRead_ShouldHoldTheFeatureAndEpicPlainsAndOptNoTypeIn()
    {
        // Given
        var version = EngineServices.Versions().Find(new SemanticVersion(0, 5, 1))!;

        // When
        var ids = JsonNode.Parse(version.Manifest)!["ids"]!.AsObject();

        // Then
        ids.Select(static record => (record.Key, record.Value!.ToJsonString()))
            .Should().Contain([("feature", """{"plain":"F{id}"}"""), ("epic", """{"plain":"{id}"}""")]);
        ids.Should().AllSatisfy(static record => record.Value!.AsObject().Should().NotContainKey("mint"));
    }

    [Fact]
    public void TheShippedZeroFiveOneVersion_WhenComparedWithZeroFiveZero_ShouldKeepItsIdentifiersAndItsFrontmatterSchemasButTheirIds()
    {
        // Given
        var versions = new[] { new SemanticVersion(0, 5, 0), new SemanticVersion(0, 5, 1) }
            .Select(static number => EngineServices.Versions().Find(number)!);

        // When
        var kept = versions
            .Select(static version => new[] { version.FeatureSchema, version.ItemSchema, version.EpicSchema }
                .Select(static schema => JsonNode.Parse(schema)!.AsObject().Where(static member => member.Key != "$id"))
                .Append(JsonNode.Parse(version.Manifest)!["identifiers"]!.AsObject())
                .Select(static members => string.Join('\n', members.Select(static member => $"{member.Key}: {member.Value?.ToJsonString()}")))
                .ToList())
            .ToList();

        // Then
        kept[1].Should().Equal(kept[0]);
    }
}

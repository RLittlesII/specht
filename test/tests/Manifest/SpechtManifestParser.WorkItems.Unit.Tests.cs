using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Manifest;
using Specht.Tests.Shared;
using Specht.Versioning;

namespace Specht.Tests.Manifest;

/// <summary>
/// The work-item values at schema <c>0.5.0</c>, read in memory (<c>0001-F5</c> B-106 to B-108, B-112 to B-116, B-119, B-014;
/// § 7 "The work-item values at schema 0.5.0"): <c>workItemFiles</c>, <c>workItemGrammar</c> and <c>workItemSequence</c>
/// are read into <see cref="SpechtStructure.WorkItems"/> from <c>0.5.0</c>, never filled when left out, and each fault is
/// rejected naming the key; the line <c>workItemSequence</c> is written on is kept for its finding (<c>0101-F8</c> B-017).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtManifestParserWorkItemsUnitTests
{
    [Fact]
    public void AManifestDeclaringNoWorkItemValues_WhenParsedAtSchema050_ShouldHoldNoWorkItems()
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = "0.5.0" };

        // When
        var structure = EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        structure.WorkItems.Should().BeNull();
    }

    [Fact]
    public void TheShippedZeroFiveZeroDefaultManifest_WhenRead_ShouldCarryNoWorkItemKey()
    {
        // Given
        SemanticVersion.TryParse("0.5.0", out var pin).Should().BeTrue();

        // When
        var shipped = JsonNode.Parse(EngineServices.Versions().Find(pin!)!.Manifest)!.AsObject();

        // Then
        shipped.Select(static entry => entry.Key).Should().NotContain(static key => key.StartsWith("workItem", StringComparison.Ordinal));
    }

    [Fact]
    public void WorkItemFilesWithTheirGrammarAndNoSequence_WhenParsedAtSchema050_ShouldHoldThemWithNoSequence()
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml", "docs/items/*.yml"),
            ["workItemGrammar"] = @"\d{4}",
        };

        // When
        var structure = EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        structure.WorkItems.Should().NotBeNull();
        structure.WorkItems!.Files.Should().Equal("**/.issue/*.yml", "docs/items/*.yml");
        structure.WorkItems.Grammar.Should().Be(@"\d{4}");
        structure.WorkItems.Sequence.Should().BeNull();
    }

    [Fact]
    public void WorkItemFilesWithTheirGrammarAndASequence_WhenParsedAtSchema050_ShouldHoldTheSequence()
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml"),
            ["workItemGrammar"] = @"\d{4}",
            ["workItemSequence"] = ".issue/.sequence",
        };

        // When
        var structure = EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        structure.WorkItems!.Sequence.Should().Be(".issue/.sequence");
    }

    [Theory]
    [ClassData(typeof(WorkItemSequenceMembers))]
    public void AManifestText_WhenParsedAtSchema050_ShouldRecordTheLineItsTopLevelWorkItemSequenceMemberBeginsOnOrZeroWithNone(string text, int line)
    {
        // When
        var workItems = EngineServices.Parser().Parse(text).WorkItems;

        // Then
        workItems!.SequenceLine.Should().Be(line);
    }

    [Theory]
    [ClassData(typeof(UnpairedWorkItemValues))]
    public void AWorkItemValueWithoutTheValueItNeeds_WhenParsedAtSchema050_ShouldBeRejectedNamingBothKeys(string values, string expected)
    {
        // Given
        var manifest = JsonNode.Parse(values)!.AsObject();
        manifest["schemaVersion"] = "0.5.0";

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain(expected);
    }

    [Fact]
    public void AnEmptyListOfWorkItemFiles_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKey()
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray(),
            ["workItemGrammar"] = @"\d{4}",
        };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain("the list 'workItemFiles' is empty");
    }

    [Theory]
    [ClassData(typeof(SequencePathsOutsideTheRoot))]
    public void ASequencePathOutsideTheRoot_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKeyAndThePath(string path, string fault)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml"),
            ["workItemGrammar"] = @"\d{4}",
            ["workItemSequence"] = path,
        };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain($"workItemSequence '{path}' {fault}");
    }

    [Theory]
    [ClassData(typeof(SequencePathsInsideTheRoot))]
    public void ASequencePathThatStaysInsideTheRoot_WhenParsedAtSchema050_ShouldBeAccepted(string path)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml"),
            ["workItemGrammar"] = @"\d{4}",
            ["workItemSequence"] = path,
        };

        // When
        var structure = EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        structure.WorkItems!.Sequence.Should().Be(path);
    }

    [Theory]
    [ClassData(typeof(NonDigitWorkItemGrammars))]
    public void ASequenceBesideAGrammarOutsideTheDigitsOnlySet_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKeys(string grammar)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml"),
            ["workItemGrammar"] = grammar,
            ["workItemSequence"] = ".issue/.sequence",
        };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain(
            $@"workItemSequence needs a digits-only workItemGrammar; '{grammar}' is none of \d+, [0-9]+, \d{{n}} and [0-9]{{n}}, bare or between ^ and $");
    }

    [Theory]
    [ClassData(typeof(DigitsOnlyWorkItemGrammars))]
    public void ASequenceBesideADigitsOnlyGrammar_WhenParsedAtSchema050_ShouldBeAccepted(string grammar)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml"),
            ["workItemGrammar"] = grammar,
            ["workItemSequence"] = ".issue/.sequence",
        };

        // When
        var structure = EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        structure.WorkItems!.Grammar.Should().Be(grammar);
        structure.WorkItems.Sequence.Should().Be(".issue/.sequence");
    }

    [Fact]
    public void AWorkItemGrammarUsingBackslashD_WhenParsedAtSchema050_ShouldMatchAsciiDigitsAndNoOthers()
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml"),
            ["workItemGrammar"] = @"^\d{4}$",
        };

        // When
        var expression = EngineServices.Parser().Parse(manifest.ToJsonString()).WorkItems!.Expression;

        // Then
        expression.IsMatch("0470").Should().BeTrue();
        expression.IsMatch("٠٤٧٠").Should().BeFalse();
    }

    [Theory]
    [ClassData(typeof(UncompilableWorkItemGrammars))]
    public void AWorkItemGrammarThatDoesNotCompile_WhenParsedAtSchema050_ShouldBeRejectedNamingTheKey(string grammar)
    {
        // Given
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["workItemFiles"] = new JsonArray("**/.issue/*.yml"),
            ["workItemGrammar"] = grammar,
        };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should()
            .Contain($"the work-item grammar '{grammar}' in workItemGrammar does not compile");
    }

    [Theory]
    [ClassData(typeof(WorkItemKeysUnderOlderPins))]
    public void AWorkItemKeyUnderAPinBelowZeroFiveZero_WhenParsed_ShouldBeRejectedAsAKeyTheEngineDoesNotKnow(string pin, string key)
    {
        // Given
        var manifest = new JsonObject { ["schemaVersion"] = pin, [key] = key == "workItemFiles" ? new JsonArray("**/.issue/*.yml") : "x" };

        // When
        var parse = () => EngineServices.Parser().Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain($"does not know the key '{key}'");
    }
}

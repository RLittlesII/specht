using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Identifiers;
using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// How <see cref="Minter"/> mints Feature and epic ids at schema <c>0.5.1</c>, over an in-memory tree (<c>0001-F19</c> B-018,
/// B-075, B-093, B-109 to B-118, B-133; A-13 to A-15; item <c>0512</c>): the head of the record's <c>plain</c> and the draw,
/// matched whole, head included, by the type's <c>identifiers</c> grammar, and compared whole, in any letter case, with the ids
/// the tree holds. A manifest that names a setting neither type takes refuses every type's request before anything is drawn. An
/// <c>epic</c> under the sequence strategy is refused and reserves nothing until item <c>0513</c> mints it (§ 10).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class MinterFeatureAndEpicIdsUnitTests
{
    [Theory]
    [ClassData(typeof(OptedInFeatureAndEpicTypes))]
    public void AnOptedInFeatureOrEpicType_WhenMinted_ShouldBeTheRecordsHeadAndTheDraw(string text, string type, string expected)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        Minter minter = new MinterFixture();

        // When
        var id = minter.Mint(manifest, type, ".", null);

        // Then
        id.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(FeatureAndEpicTypesNotOptedIn))]
    public void AFeatureOrEpicTypeNotOptedIn_WhenMinted_ShouldBeRefusedAsNotOptedInWhateverFeatureIsNamed(string text, string type, string? feature)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        Minter minter = new MinterFixture();

        // When
        var mint = () => minter.Mint(manifest, type, ".", feature);

        // Then
        mint.Should().ThrowExactly<IdNotOptedInException>();
    }

    [Theory]
    [ClassData(typeof(FeatureAndEpicRecordsRefused))]
    public void AFeatureOrEpicRecordNoIdIsMintedUnder_WhenAnyTypeIsMinted_ShouldBeRefusedNamingTheKeyWithNoIdDrawn(
        string text, string type, string? feature, string key)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        var random = new FixedRandomSource(0);
        Minter minter = new MinterFixture().WithRandomSource(random);

        // When
        var mint = () => minter.Mint(manifest, type, ".", feature);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage($"*{key}*");
        random.Bounds.Should().BeEmpty();
    }

    [Fact]
    public void AnEpicTypeOptedInToTheSequenceStrategy_WhenMintedInAClone_ShouldBeRefusedAndReserveNothing()
    {
        // Given
        var files = new MockFileSystem();
        files.AddDirectory("repo/.git/objects");
        var before = files.AllNodes.ToList();
        var manifest = EngineServices.Parser().ParseDocument(
            new IdSettingsManifestFixture().WithEntry("epic", """{ "strategy": "sequence" }""").WithGrammar("epic", "^[0-9]{4}$"));
        Minter minter = new MinterFixture().WithFileSystem(files).WithStateFileSystem(files);

        // When
        var mint = () => minter.Mint(manifest, "epic", files.Path.GetFullPath("repo"), null);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage("*ids.epic.mint*");
        files.AllNodes.Should().BeEquivalentTo(before);
    }

    [Theory]
    [InlineData("feature", "features/one")]
    [InlineData("feature", "absent")]
    [InlineData("epic", "features/one")]
    [InlineData("epic", "absent")]
    public void AnOptedInFeatureOrEpicType_WhenMintedForAFeature_ShouldBeRefusedTheFeature(string type, string folder)
    {
        // Given
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/features/one/.spec/README.md"] = new("---\nid: \"F1\"\n---\n# Specification: F1\n"),
        });
        var manifest = EngineServices.Parser().ParseDocument(
            new IdSettingsManifestFixture().WithEntry(type, """{ "strategy": "nanoid" }""").WithGrammar(type, "^.+$"));
        Minter minter = new MinterFixture().WithFileSystem(files);

        // When
        var mint = () => minter.Mint(manifest, type, files.Path.GetFullPath("repo"), folder);

        // Then
        mint.Should().ThrowExactly<IdFeatureRefusedException>();
    }

    [Theory]
    [ClassData(typeof(FeatureAndEpicGrammarsNotMatchingTheDraw))]
    public void AGrammarThatDoesNotMatchTheWholeId_WhenAFeatureOrEpicIdIsMinted_ShouldBeRefusedNamingTheGrammar(
        string type, string grammar, string? plain)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(
            new IdSettingsManifestFixture().WithEntry(type, Letters, plain: plain).WithGrammar(type, grammar));
        Minter minter = new MinterFixture();

        // When
        var mint = () => minter.Mint(manifest, type, ".", null);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage($"*identifiers.{type}*");
    }

    [Theory]
    [ClassData(typeof(FeatureAndEpicGrammarsMatchingTheDrawWhole))]
    public void AGrammarThatMatchesTheWholeIdWithNoAnchor_WhenAFeatureOrEpicIdIsMinted_ShouldMintIt(string type, string grammar, string expected)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(
            new IdSettingsManifestFixture().WithEntry(type, Letters).WithGrammar(type, grammar));
        Minter minter = new MinterFixture();

        // When
        var id = minter.Mint(manifest, type, ".", null);

        // Then
        id.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(FeatureAndEpicFirstCandidatesHeld))]
    [ClassData(typeof(FeatureAndEpicFirstCandidatesNotHeld))]
    public void ATreeHoldingTheFirstCandidateOrALongerId_WhenAFeatureOrEpicIdIsMinted_ShouldPassOverTheHeldCandidateAlone(
        string text, string type, string path, string content, string expected)
    {
        // Given
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.specht/manifest.json"] = new(text),
            [$"repo/{path}"] = new(content),
        });
        Minter minter = new MinterFixture()
            .WithRandomSource(new FixedRandomSource(0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1))
            .WithFileSystem(files);

        // When
        var id = minter.Mint(EngineServices.Parser().ParseDocument(text), type, files.Path.GetFullPath("repo"), null);

        // Then
        id.Should().Be(expected);
    }

    private const string Letters = """{ "strategy": "nanoid", "nanoid": { "alphabet": "abcdefghijklmnopqrstuvwxyz" } }""";
}

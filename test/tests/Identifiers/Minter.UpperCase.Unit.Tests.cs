using System.IO.Abstractions.TestingHelpers;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Specht.Identifiers;
using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// Which id settings naming the encoding <c>base32-upper</c> <see cref="Minter"/> mints from (<c>0001-F19</c> B-104 to B-108;
/// A-15, C-28; item <c>0511</c>). Below schema <c>0.5.1</c> an entry that names it refuses a request for every type, whatever
/// strategy it names, before the opt-in and the Feature are read and before anything is drawn. From <c>0.5.1</c> it refuses no
/// other type's request, and a Snowflake type whose record admits upper-case base32 is minted. No shipped record admits it, so
/// one that holds an opt-in alone is refused for its <c>id</c>.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class MinterUpperCaseUnitTests
{
    [Theory]
    [ClassData(typeof(UpperCaseEntriesBelowZeroFiveOne))]
    public void AnUpperCaseEntryBelowZeroFiveOne_WhenAnyTypeIsMinted_ShouldBeRefusedNamingItsEncodingWithNoIdDrawn(
        string text, string type, string? feature, string key)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        var random = new FixedRandomSource(0);
        Minter minter = new MinterFixture().WithRandomSource(random);

        // When
        var mint = () => minter.Mint(manifest, type, ".", feature);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage($"*'{key}'*");
        random.Bounds.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(UpperCaseEntriesAtZeroFiveOne))]
    public void AnUpperCaseEntryAtZeroFiveOne_WhenAnotherOptedInTypeIsMinted_ShouldMintThatTypesId(string text)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        Minter minter = new MinterFixture();

        // When
        var id = minter.Mint(manifest, "lesson", ".", null);

        // Then
        id.Should().Be("aaaaaaaa");
    }

    [Fact]
    public void ARecordThatAdmitsUpperCaseBase32_WhenItsSnowflakeIsMintedAtZeroFiveOne_ShouldWriteTheNumberInUpperCaseAfterTheRecordsHead()
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(
            new IdSettingsManifestFixture().WithEntry("adr", SnowflakeInUpperCase, "[0-9A-HJKMNP-TV-Z]{13}", "adr-{id}"));
        Minter minter = new MinterFixture();

        // When
        var id = minter.Mint(manifest, "adr", ".", null);

        // Then
        id.Should().Be("adr-033Y1MP000000");
    }

    [Theory]
    [ClassData(typeof(ShippedRecordTypes))]
    public void AShippedRecordOptedInToUpperCaseSnowflake_WhenItsDrawHoldsALetter_ShouldBeRefusedNamingTheRecordsId(string type, string? feature)
    {
        // Given
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/features/one/.spec/README.md"] = new("# Specification: F1\n"),
        });
        var manifest = EngineServices.Parser().ParseDocument(new IdSettingsManifestFixture().WithEntry(type, SnowflakeInUpperCase));
        Minter minter = new MinterFixture().WithFileSystem(files);

        // When
        var mint = () => minter.Mint(manifest, type, files.Path.GetFullPath("repo"), feature);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage($"*'ids.{type}.id'*");
    }

    [Theory]
    [ClassData(typeof(ShippedSchemaVersions))]
    public void AShippedManifest_WhenItsIdRecordsAreRead_ShouldNeitherNameNorAdmitUpperCaseBase32(string number)
    {
        // Given
        var text = EngineServices.Versions().Versions.Single(version => version.Number.ToString() == number).Manifest;

        // When
        var records = JsonNode.Parse(text)!["ids"] as JsonObject ?? [];

        // Then
        text.Should().NotContain("base32-upper");
        records.Where(static record => Regex.IsMatch("033Y1MP000000", $"^(?:{record.Value!["id"]!.GetValue<string>()})$"))
            .Should().BeEmpty();
    }

    private const string SnowflakeInUpperCase = """{ "strategy": "snowflake", "encoding": "base32-upper" }""";
}

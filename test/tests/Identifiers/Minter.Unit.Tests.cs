using System.IO.Abstractions.TestingHelpers;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Discovery;
using Specht.Identifiers;
using Specht.Manifest;
using Specht.Model;
using Specht.Tests.Discovery;
using Specht.Tests.Mint;
using Specht.Tests.Shared;
using Specht.Tree;

namespace Specht.Tests.Identifiers;

/// <summary>
/// The minting pipeline beneath <c>0001-F19</c> B-008 and C-3 (C-12; ADR-0033; item <c>0414</c>): <see cref="Minter"/>
/// reads the requested type's entry under the manifest's top-level <c>mint</c> key and builds the Nano ID strategy from that
/// entry's own <c>nanoid</c> sub-object and the type alone, absent or not, and returns one id. An entry that names no prefix
/// mints an id that is the part after the type's prefix alone. A prefix the entry names starts the id (B-009, item
/// <c>0417</c>), and the guard compares the id in that form, the candidate of A-5, with the names the tree holds (B-038). It
/// mints no id for a Nano ID entry with the encoding <c>base32</c> (B-033). It mints no id for a type <c>mint</c> does not name
/// (B-001), an entry naming no strategy (B-047), a strategy other than <c>nanoid</c> or <c>snowflake</c> (B-048), or any
/// request of a manifest whose <c>mint</c> names a type <c>identifiers</c> holds no grammar for (B-043): it refuses, and
/// draws nothing. The refusal of a type not opted in, or of an entry naming no strategy, is an
/// <see cref="IdNotOptedInException"/>, which the B-043 refusal is not, so the command can give it its own exit (B-002). A
/// <c>mint</c> member that opts no C-13 type in, one naming no such type or one naming no strategy, is outside the B-043
/// check, so it leaves a request for an opted-in type to mint its id (B-003). A Snowflake entry is minted from its own
/// <c>snowflake</c> sub-object and the clock, in base32 when it names no encoding (B-007, B-056; C-3, item <c>0419</c>), and
/// a Snowflake entry whose first candidate the tree holds gives no id when the clock reads earlier at the guard's next draw
/// (B-029). A candidate the type's <c>identifiers</c> grammar does not match, prefix included, gives no id, and the guard
/// draws no other, even for a first candidate the tree holds (B-011, B-012; item <c>0420</c>). A per-Feature type the manifest
/// opts in gives no id without a Feature (B-057, B-058) or for a folder that holds none (B-059, B-060), and neither refusal
/// pre-empts B-002's or B-043's; its first candidate, held in the Feature's place for the type, is drawn again (B-010, B-040
/// to B-042; item <c>0418</c>). A manifest opting in an <c>epic</c>, <c>feature</c> or <c>task</c> type gives no id for any
/// request, refused as neither a type not opted in nor a Feature named or found, and draws nothing (B-061); a request for one
/// of the three the manifest does not opt in is refused as not opted in (B-018, B-002; item <c>0421</c>). A request naming a
/// <c>mint</c> member that is none of the ten types is refused as not opted in (B-079, B-080; item <c>0440</c>). Each manifest is
/// written in memory, the draws come from a <see cref="FixedRandomSource"/> and the time from a <see cref="FixedClock"/>. Each
/// is handed to the minter as the effective document beside the structure a manifest pinned to schema <c>0.3.1</c> parses to,
/// or the structure the tree's own manifest reads to where the test writes one, so the structure's <c>Ids</c> is null and every
/// request takes the path below schema <c>0.4.0</c> (item <c>0437</c>).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class MinterUnitTests
{
    [Fact]
    public void TwoTypesOptedInWithDifferentNanoIdSettings_WhenEachIsMinted_ShouldMintEachWithItsOwnSizeAndAlphabet()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[ab]{2}$", "lesson": "^[wxyz]{5}$" },
              "mint": {
                "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 2 } },
                "lesson": { "strategy": "nanoid", "nanoid": { "alphabet": "wxyz", "size": 5 } }
              }
            }
            """)!.AsObject();
        var minter = new Minter(
            new FixedRandomSource(1),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var adr = minter.Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);
        var lesson = minter.Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "lesson", ".", null);

        // Then
        adr.Should().Be("bb");
        lesson.Should().Be("xxxxx");
    }

    [Theory]
    [ClassData(typeof(NanoIdSubObjects))]
    public void ANanoIdEntryWithAlphabetsAndSizesOutsideItsNanoIdSubObject_WhenMinted_ShouldReadOnlyTheNanoIdSubObject(string? nanoid, string expected)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[0-9a-z]+$" },
              "mint": {
                "adr": {
                  "strategy": "nanoid",
                  "alphabet": "wxyz",
                  "size": 5,
                  "snowflake": {
                    "epoch": "2026-01-01",
                    "datacenterBits": 5,
                    "workerBits": 5,
                    "sequenceBits": 12,
                    "datacenter": 1,
                    "worker": 2,
                    "sequenceStart": 0,
                    "alphabet": "pq",
                    "size": 7
                  }
                }
              }
            }
            """)!.AsObject();
        if (nanoid is not null)
        {
            manifest["mint"]!["adr"]!["nanoid"] = JsonNode.Parse(nanoid);
        }

        var minter = new Minter(
            new FixedRandomSource(1, 0),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var id = minter.Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        id.Should().Be(expected);
    }

    [Theory]
    [ClassData(typeof(TypesNotOptedIn))]
    public void ATypeTheManifestDoesNotOptIn_WhenMinted_ShouldBeRefusedWithNoIdDrawn(string? mint)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[ab]{2}$", "lesson": "^[ab]{2}$" }
            }
            """)!.AsObject();
        if (mint is not null)
        {
            manifest["mint"] = JsonNode.Parse(mint);
        }

        var random = new FixedRandomSource(0);

        // When
        var mintAdr = () => new Minter(
            random, new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()), new FixedClock(FixedClock.CheckTime), new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        mintAdr.Should().Throw<IdRefusedException>();
        random.Bounds.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(TypesNotOptedIn))]
    public void ATypeTheManifestDoesNotOptIn_WhenMinted_ShouldBeRefusedAsNotOptedIn(string? mint)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[ab]{2}$", "lesson": "^[ab]{2}$" }
            }
            """)!.AsObject();
        if (mint is not null)
        {
            manifest["mint"] = JsonNode.Parse(mint);
        }

        // When
        var mintAdr = () => new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        mintAdr.Should().Throw<IdNotOptedInException>();
    }

    [Theory]
    [ClassData(typeof(EntriesNamingNoStrategy))]
    public void AnEntryNamingNoStrategy_WhenMinted_ShouldBeRefusedWithNoIdDrawn(string entry)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[ab]{2}$" }
            }
            """)!.AsObject();
        manifest["mint"] = new JsonObject { ["adr"] = JsonNode.Parse(entry) };
        var random = new FixedRandomSource(0);

        // When
        var mintAdr = () => new Minter(
            random, new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()), new FixedClock(FixedClock.CheckTime), new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        mintAdr.Should().Throw<IdNotOptedInException>();
        random.Bounds.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(UnknownStrategies))]
    public void AnEntryNamingAStrategyOtherThanNanoIdOrSnowflake_WhenMinted_ShouldBeRefusedWithNoIdDrawn(string strategy)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[ab]{2}$" },
              "mint": { "adr": { "nanoid": { "alphabet": "ab", "size": 2 } } }
            }
            """)!.AsObject();
        manifest["mint"]!["adr"]!["strategy"] = strategy;
        var random = new FixedRandomSource(0);

        // When
        var mintAdr = () => new Minter(
            random, new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()), new FixedClock(FixedClock.CheckTime), new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        mintAdr.Should().Throw<IdRefusedException>();
        random.Bounds.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(ManifestsOptingInATypeWithNoGrammar))]
    public void AManifestOptingInATypeWithNoGrammar_WhenAnyTypeIsMinted_ShouldBeRefusedWithNoIdDrawn(string manifest, string type)
    {
        // Given
        var document = JsonNode.Parse(manifest)!.AsObject();
        var random = new FixedRandomSource(0);

        // When
        var mint = () => new Minter(
            random,
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), document), type, ".", null);

        // Then
        mint.Should().Throw<IdRefusedException>().Which.Should().NotBeOfType<IdNotOptedInException>();
        random.Bounds.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(MintMembersOptingNoTypeIn))]
    public void AMintMemberOptingNoTypeInWithNoGrammar_WhenAnOptedInTypeIsMinted_ShouldMintItsId(string member)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^z{3}$" },
              "mint": { "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """)!.AsObject();
        foreach (var (name, entry) in JsonNode.Parse(member)!.AsObject())
        {
            manifest["mint"]![name] = entry?.DeepClone();
        }

        // When
        var id = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        id.Should().Be("zzz");
    }

    [Theory]
    [ClassData(typeof(NotMintedTypesOptedIn))]
    [ClassData(typeof(RequestsBesideANotMintedTypeOptedIn))]
    public void AManifestOptingInAnEpicFeatureOrTaskType_WhenAnyTypeIsMinted_ShouldBeRefusedWithNoIdDrawn(string manifest, string type)
    {
        // Given
        var document = JsonNode.Parse(manifest)!.AsObject();
        var random = new FixedRandomSource(0);

        // When
        var mint = () => new Minter(
            random,
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), document), type, ".", null);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>();
        random.Bounds.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(NotMintedTypesLeftOut))]
    public void AnEpicFeatureOrTaskTypeTheManifestDoesNotOptIn_WhenMinted_ShouldBeRefusedAsNotOptedInWithNoIdDrawn(string manifest, string type)
    {
        // Given
        var document = JsonNode.Parse(manifest)!.AsObject();
        var random = new FixedRandomSource(0);

        // When
        var mint = () => new Minter(
            random,
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), document), type, ".", null);

        // Then
        mint.Should().Throw<IdNotOptedInException>();
        random.Bounds.Should().BeEmpty();
    }

    [Fact]
    public void AnEntryNamingAPrefix_WhenMinted_ShouldMintAnIdStartingWithThatPrefix()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^ADR-[ab]{2}$" },
              "mint": { "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 2 }, "prefix": "ADR-" } }
            }
            """)!.AsObject();
        var minter = new Minter(
            new FixedRandomSource(1),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var id = minter.Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        id.Should().Be("ADR-bb");
    }

    [Fact]
    public void AnEntryNamingAPrefixAndAHeldNameStartingWithThePrefixedFirstCandidate_WhenMinted_ShouldMintTheNextCandidateWithThatPrefix()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^ADR-[xy]$" },
              "mint": { "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "xy", "size": 1 }, "prefix": "ADR-" } }
            }
            """)!.AsObject();
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.spec/adr/ADR-x-held.md"] = new("# Held\n"),
        });
        var minter = new Minter(
            new FixedRandomSource(0, 1), new HeldIds(
                new SpechtDiscovery(files, new UnexpectedChildProcess()),
                new SpechtTreeStore(files),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()), new FixedClock(FixedClock.CheckTime), new SequenceStateStore(new MockFileSystem()));

        // When
        var id = minter.Mint(
            new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", files.Path.GetFullPath("repo"), null);

        // Then
        id.Should().Be("ADR-y");
    }

    [Fact]
    public void ANanoIdEntryWithTheEncodingBase32_WhenMinted_ShouldBeRefusedWithNoIdDrawn()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[0-9a-z]+$" },
              "mint": { "adr": { "strategy": "nanoid", "nanoid": { "size": 8 }, "encoding": "base32" } }
            }
            """)!.AsObject();
        var random = new FixedRandomSource(0);

        // When
        var mintAdr = () => new Minter(
            random, new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()), new FixedClock(FixedClock.CheckTime), new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        mintAdr.Should().Throw<IdRefusedException>();
        random.Bounds.Should().BeEmpty();
    }

    [Fact]
    public void ASnowflakeEntryNamingNoEncodingWithSettingsOutsideItsSnowflakeSubObject_WhenMinted_ShouldMintFromTheSubObjectAndTheClockInBase32()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[0-9a-z]+$" },
              "mint": {
                "adr": {
                  "strategy": "snowflake",
                  "epoch": "2025-01-01",
                  "datacenter": 7,
                  "nanoid": { "epoch": "2024-01-01", "worker": 5, "sequenceStart": 9 },
                  "snowflake": { "datacenter": 0, "worker": 0, "sequenceStart": 0 }
                }
              }
            }
            """)!.AsObject();
        var minter = new Minter(
            new FixedRandomSource(1),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var id = minter.Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        id.Should().Be("033y1mp000000");
    }

    [Fact]
    public void ASnowflakeEntryWhoseFirstCandidateIsHeldAndAClockReadingEarlierAtTheNextDraw_WhenMinted_ShouldBeRefused()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[0-9a-z]+$" },
              "mint": { "adr": { "strategy": "snowflake", "snowflake": { "datacenter": 0, "worker": 0, "sequenceStart": 0 } } }
            }
            """)!.AsObject();
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.spec/adr/033y1mp000000-held.md"] = new("# Held\n"),
        });
        var clock = new FixedClock(FixedClock.CheckTime, FixedClock.CheckTime.AddMilliseconds(-1));
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(files, new UnexpectedChildProcess()),
                new SpechtTreeStore(files),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            clock, new SequenceStateStore(new MockFileSystem()));

        // When
        var mint = () => minter.Mint(
            new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", files.Path.GetFullPath("repo"), null);

        // Then
        mint.Should().Throw<IdRefusedException>();
    }

    [Fact]
    public void AnEntryNamingAPrefixItsGrammarDoesNotAdmit_WhenMinted_ShouldBeRefusedWithOneCandidateDrawn()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^[ab]$" },
              "mint": { "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 1 }, "prefix": "ADR-" } }
            }
            """)!.AsObject();
        var random = new FixedRandomSource(0);

        // When
        var mintAdr = () => new Minter(
            random, new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()), new FixedClock(FixedClock.CheckTime), new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", ".", null);

        // Then
        mintAdr.Should().Throw<IdRefusedException>();
        random.Bounds.Should().HaveCount(1);
    }

    [Fact]
    public void AHeldFirstCandidateItsGrammarRejectsAndAFreeSecondItAdmits_WhenMinted_ShouldBeRefusedWithNoSecondCandidateDrawn()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^b$" },
              "mint": { "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 1 } } }
            }
            """)!.AsObject();
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.spec/adr/a-held.md"] = new("# Held\n"),
        });
        var random = new FixedRandomSource(0, 1);
        var minter = new Minter(
            random,
            new HeldIds(
                new SpechtDiscovery(files, new UnexpectedChildProcess()),
                new SpechtTreeStore(files),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var mintAdr = () => minter.Mint(
            new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "adr", files.Path.GetFullPath("repo"), null);

        // Then
        mintAdr.Should().Throw<IdRefusedException>();
        random.Bounds.Should().HaveCount(1);
    }

    [Theory]
    [ClassData(typeof(PerFeatureTypes))]
    public void APerFeatureTypeOptedIn_WhenMintedWithoutAFeature_ShouldBeRefusedAsNamingNoFeature(string type)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "@type@": "^(?:[A-Z]+-)?[ab]{2}$" },
              "mint": { "@type@": { "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 2 } } }
            }
            """.Replace("@type@", type, StringComparison.Ordinal))!.AsObject();
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var mint = () => minter.Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), type, ".", null);

        // Then
        mint.Should().Throw<IdFeatureNotNamedException>();
    }

    [Theory]
    [ClassData(typeof(FoldersHoldingNoFeature))]
    public void APerFeatureTypeOptedIn_WhenMintedForAFolderHoldingNoFeature_ShouldBeRefusedAsFindingNoFeature(string folder)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "claim": "^B-[ab]{2}$" },
              "mint": { "claim": { "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 2 } } }
            }
            """)!.AsObject();
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.specht/manifest.json"] = new("""{ "schemaVersion": "0.3.1" }"""),
            ["repo/features/one/.spec/README.md"] = new("# Specification: F1\n"),
            ["repo/features/two/notes.md"] = new("# Notes\n"),
            ["repo/epics/0002-epic/F1-feature/spec.md"] = new("# Specification: F1\n"),
        });
        var root = files.Path.GetFullPath("repo");
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(files, new UnexpectedChildProcess()),
                new SpechtTreeStore(files),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var mint = () => minter.Mint(new SpechtManifestDocument(EngineServices.Manifest(files, root), manifest), "claim", root, folder);

        // Then
        mint.Should().Throw<IdFeatureNotFoundException>();
    }

    [Theory]
    [ClassData(typeof(ManifestsRefusedBeforeTheFeature))]
    public void AManifestRefusingThePerFeatureType_WhenMintedWithoutAFeatureOrForAFolderHoldingNone_ShouldBeRefusedForTheManifestAndNotTheFeature(
        string manifest, string type, string? feature)
    {
        // Given
        var document = JsonNode.Parse(manifest)!.AsObject();
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var mint = () => minter.Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), document), type, ".", feature);

        // Then
        mint.Should().Throw<IdRefusedException>()
            .Which.Should().NotBeOfType<IdFeatureNotNamedException>()
            .And.NotBeOfType<IdFeatureNotFoundException>();
    }

    [Theory]
    [ClassData(typeof(PerFeatureFirstCandidatesHeld))]
    public void APerFeatureTypesFirstCandidateHeldInItsFeaturesPlace_WhenMintedForThatFeature_ShouldMintTheNextCandidate(string type, string expected)
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "@type@": "^(?:[A-Z]+-)?[xy]$" },
              "mint": { "@type@": { "strategy": "nanoid", "nanoid": { "alphabet": "xy", "size": 1 } } }
            }
            """.Replace("@type@", type, StringComparison.Ordinal))!.AsObject();
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.specht/manifest.json"] = new("""{ "schemaVersion": "0.3.1" }"""),
            ["repo/features/one/.spec/README.md"] = new(
                "# Specification: F1\n\n## 3. Acceptance Criteria\n\n| ID | Claim |\n| -- | ----- |\n| B-x | Held. |\n\n"
                + "## 4. Constraints\n\n| ID | Constraint |\n| -- | ---------- |\n| C-x | Held. |\n\n"
                + "## 11. Open Questions\n\n| ID | Question |\n| -- | -------- |\n| OQ-x | Held? |\n"),
            ["repo/features/one/.spec/decisions/x-held.md"] = new("# Held\n"),
            ["repo/features/one/.spec/one.feature"] = new("Feature: it\n\n  @S-x\n  Scenario: It is held\n    Given a thing\n"),
        });
        var root = files.Path.GetFullPath("repo");
        var minter = new Minter(
            new FixedRandomSource(0, 1),
            new HeldIds(
                new SpechtDiscovery(files, new UnexpectedChildProcess()),
                new SpechtTreeStore(files),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var id = minter.Mint(new SpechtManifestDocument(EngineServices.Manifest(files, root), manifest), type, root, "features/one");

        // Then
        id.Should().Be(expected);
    }

    [Fact]
    public void AMintMemberNamingNoIdType_WhenThatNameIsMinted_ShouldBeRefusedAsNotOptedIn()
    {
        // Given
        var manifest = JsonNode.Parse(
            """
            {
              "schemaVersion": "0.3.1",
              "mint": { "widget": { "strategy": "nanoid", "nanoid": { "size": 6 } } }
            }
            """)!.AsObject();

        // When
        var mintWidget = () => new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()))
            .Mint(new SpechtManifestDocument(EngineServices.Parser().Parse(ManifestBelowIds), manifest), "widget", ".", null);

        // Then
        mintWidget.Should().Throw<IdNotOptedInException>();
    }

    private const string ManifestBelowIds = """{ "schemaVersion": "0.3.1" }""";
}

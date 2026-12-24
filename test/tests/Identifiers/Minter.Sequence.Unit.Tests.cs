using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Discovery;
using Specht.Identifiers;
using Specht.Model;
using Specht.Tests.Discovery;
using Specht.Tests.Shared;
using Specht.Tree;

namespace Specht.Tests.Identifiers;

/// <summary>
/// Which id settings naming the sequence strategy <see cref="Minter"/> refuses (<c>0001-F19</c> B-093, B-094; A-15, C-21, C-25,
/// C-26; item <c>0498</c>). An entry that holds an <c>encoding</c> or an <c>attempts</c> beside the strategy, at schema
/// <c>0.5.1</c>, and any entry that names it under a lower pin, refuse a request for every type, the one that names it or
/// another, before anything is drawn. The refusal is <see cref="IdRefusedException"/> itself, the one a request ends on as an
/// invalid manifest, and names the entry at fault. An entry <c>0.5.1</c> accepts refuses no other type's request. What such an
/// entry mints for its own type is item <c>0499</c>'s.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class MinterSequenceUnitTests
{
    [Theory]
    [ClassData(typeof(SequenceEntriesHoldingAnEncodingOrAttempts))]
    [ClassData(typeof(SequenceEntriesBelowZeroFiveOne))]
    public void ASequenceEntryItsPinOrItsOtherSettingsRefuse_WhenAnyTypeIsMinted_ShouldBeRefusedNamingThatEntryWithNoIdDrawn(
        string text, string type, string? feature, string key)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        var random = new FixedRandomSource(0);
        var minter = new Minter(
            random,
            new HeldIds(
                new SpechtDiscovery(new MockFileSystem(), new UnexpectedChildProcess()),
                new SpechtTreeStore(new MockFileSystem()),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var mint = () => minter.Mint(manifest, type, ".", feature);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage($"*{key}*");
        random.Bounds.Should().BeEmpty();
    }

    [Fact]
    public void ASequenceEntryZeroFiveOneAccepts_WhenAnotherOptedInTypeIsMinted_ShouldMintThatTypesId()
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(
            """
            {
              "schemaVersion": "0.5.1",
              "ids": {
                "adr": { "mint": { "strategy": "sequence", "sequence": { "start": 1, "width": 4 } } },
                "lesson": { "mint": { "strategy": "nanoid", "nanoid": { "alphabet": "ab", "size": 8 } } }
              }
            }
            """);
        var fileSystem = new MockFileSystem();
        fileSystem.AddDirectory("repo");
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(fileSystem, new UnexpectedChildProcess()),
                new SpechtTreeStore(fileSystem),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(new MockFileSystem()));

        // When
        var id = minter.Mint(manifest, "lesson", "repo", null);

        // Then
        id.Should().Be("aaaaaaaa");
    }
}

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
/// invalid manifest, and names the entry at fault. An entry <c>0.5.1</c> accepts refuses no other type's request, and writes no
/// reservation state for it.
/// <para>
/// What an accepted entry mints for its own type (B-010, B-017, B-048, B-082 to B-084, B-087 to B-092, B-102, B-103, B-125,
/// B-126; C-4, C-22, C-24, C-25; item <c>0499</c>) is over a <see cref="MockFileSystem"/> clone and with git absent from the path:
/// the number follows the tree and the state, a refused one writes no state, and a root in no repository is refused after the
/// manifest, the opt-in and the Feature.
/// </para>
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
        fileSystem.AddDirectory("repo/.git/objects");
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(fileSystem, new AbsentGit()),
                new SpechtTreeStore(fileSystem),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(fileSystem));

        // When
        var id = minter.Mint(manifest, "lesson", "repo", null);

        // Then
        id.Should().Be("aaaaaaaa");
        fileSystem.AllFiles.Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(SequenceMints))]
    public void ATypeOptedInToSequence_WhenMintedInAClone_ShouldGiveTheNumberAboveTheTreesAndTheStatesAndReserveIt(
        string text, string type, string[] files, string id, string reserved)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        var fileSystem = new MockFileSystem();
        fileSystem.AddDirectory("repo/.git/objects");
        foreach (var file in files.Select(static file => file.Split('|')))
        {
            fileSystem.AddFile(file[0], new MockFileData(file[1]));
        }

        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(fileSystem, new AbsentGit()),
                new SpechtTreeStore(fileSystem),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(fileSystem));

        // When
        var minted = minter.Mint(manifest, type, fileSystem.Path.GetFullPath("repo"), null);

        // Then
        minted.Should().Be(id);
        fileSystem.File.ReadAllText($"repo/.git/specht/sequence/{type}").Trim().Should().Be(reserved);
    }

    [Theory]
    [ClassData(typeof(RefusedSequenceMints))]
    public void ASequenceEntryThatMintsNoId_WhenMintedInAClone_ShouldBeRefusedNamingWhyWithNoStateWrittenAndNoAbsolutePath(
        string text, string type, string? feature, string? held, string named)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/features/one/.spec/README.md"] = new("# Specification: F1\n"),
        });
        fileSystem.AddDirectory("repo/.git/objects");
        if (held is not null)
        {
            fileSystem.AddFile($"repo/.spec/adr/{held}", new MockFileData("# Held\n"));
        }

        var root = fileSystem.Path.GetFullPath("repo");
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(fileSystem, new AbsentGit()),
                new SpechtTreeStore(fileSystem),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(fileSystem));

        // When
        var mint = () => minter.Mint(manifest, type, root, feature);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage($"*{named}*").Which.Message.Should().NotContain(root);
        fileSystem.File.Exists($"repo/.git/specht/sequence/{type}").Should().BeFalse();
    }

    [Theory]
    [ClassData(typeof(SequenceRefusalsOutsideARepository))]
    public void ARootInNoGitRepository_WhenATypeIsMinted_ShouldBeRefusedAfterTheManifestTheOptInAndTheFeatureAndBeforeTheSettings(
        string text, string type, string? feature, Type refusal)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/features/one/.spec/README.md"] = new("# Specification: F1\n"),
            ["repo/features/two/notes.md"] = new("# Notes\n"),
        });
        var root = fileSystem.Path.GetFullPath("repo");
        var before = fileSystem.AllFiles.ToArray();
        var minter = new Minter(
            new FixedRandomSource(0),
            new HeldIds(
                new SpechtDiscovery(fileSystem, new UnexpectedChildProcess()),
                new SpechtTreeStore(fileSystem),
                new SpechtDocumentParser(new FrontmatterReader()),
                new FeatureTagParser()),
            new FixedClock(FixedClock.CheckTime),
            new SequenceStateStore(fileSystem));

        // When
        var refused = minter.Invoking(minting => minting.Mint(manifest, type, root, feature)).Should().Throw<IdRefusedException>().Which;

        // Then
        refused.Should().BeOfType(refusal);
        refused.Message.Should().NotContain(root);
        fileSystem.AllFiles.Should().BeEquivalentTo(before);
    }
}

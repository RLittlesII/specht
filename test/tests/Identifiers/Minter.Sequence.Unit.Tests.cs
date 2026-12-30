using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Identifiers;
using Specht.Tests.Discovery;
using Specht.Tests.Shared;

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
/// <para>
/// An <c>item</c> record that names another strategy (B-128) or opts in with no work-item files declared (B-130) refuses every
/// request, as A-15 orders it, and after a <c>prefix</c> any record names (B-075); § 7 orders the three. An <c>item</c> id numbers
/// the work items and epics together (B-100, B-101), and a candidate <c>workItemGrammar</c> does not read back whole is refused
/// with nothing reserved (B-131, B-132; item <c>0501</c>).
/// </para>
/// <para>
/// An <c>epic</c> is numbered in that same sequence and state, each type by its own record (B-119 to B-122, B-134, B-135; A-13,
/// C-27), and a candidate <c>identifiers.epic</c> does not match whole is refused with nothing reserved (B-110, C-4; item
/// <c>0513</c>).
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
        Minter minter = new MinterFixture().WithRandomSource(random);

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
        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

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

        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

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
        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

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
        Minter minter = new MinterFixture().WithFileSystem(fileSystem).WithStateFileSystem(fileSystem);

        // When
        var refused = minter.Invoking(minting => minting.Mint(manifest, type, root, feature)).Should().Throw<IdRefusedException>().Which;

        // Then
        refused.Should().BeOfType(refusal);
        refused.Message.Should().NotContain(root);
        fileSystem.AllFiles.Should().BeEquivalentTo(before);
    }

    [Theory]
    [ClassData(typeof(ItemRecordsRefused))]
    public void AnItemRecordTheManifestIsRefusedFor_WhenAnyTypeIsMinted_ShouldBeRefusedNamingItsFaultBeforeTheOptInTheFeatureAndTheRepository(
        string text, string type, string? feature, string key)
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(text);
        var fileSystem = new MockFileSystem();
        fileSystem.AddDirectory("repo");
        var random = new FixedRandomSource(0);
        Minter minter = new MinterFixture()
            .WithRandomSource(random)
            .WithFileSystem(fileSystem)
            .WithStateFileSystem(fileSystem);

        // When
        var mint = () => minter.Mint(manifest, type, fileSystem.Path.GetFullPath("repo"), feature);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage($"*{key}*");
        random.Bounds.Should().BeEmpty();
    }

    [Fact]
    public void AnItemIdMintedAndNotFiled_WhenAnotherIsMinted_ShouldGiveTheNextNumberAndWriteNoFileInTheTree()
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(
            new WorkItemManifestFixture().WithWorkItemSequence(".issue/.sequence").WithItem());
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.issue/0497-title.yml"] = new("title: Held\n"),
            ["repo/.issue/.sequence"] = new("0497\n"),
        });
        fileSystem.AddDirectory("repo/.git/objects");
        var root = fileSystem.Path.GetFullPath("repo");
        var state = fileSystem.Path.GetFullPath("repo/.git/specht/sequence");
        var before = fileSystem.AllFiles.ToDictionary(static path => path, fileSystem.File.ReadAllText);
        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

        // When
        string[] minted = [minter.Mint(manifest, "item", root, null), minter.Mint(manifest, "item", root, null)];

        // Then
        minted.Should().Equal("0498", "0499");
        fileSystem.AllFiles.Where(path => !path.StartsWith(state, StringComparison.Ordinal))
            .ToDictionary(static path => path, fileSystem.File.ReadAllText)
            .Should().BeEquivalentTo(before);
    }

    [Theory]
    [ClassData(typeof(UnreadItemCandidates))]
    public void AnItemCandidateTheWorkItemGrammarDoesNotReadBackWhole_WhenMinted_ShouldBeRefusedNamingBothSettingsWithTheStateUnchanged(
        string plain, string id, int width, string? highest, string? reserved, string candidate)
    {
        // Given
        const string State = "repo/.git/specht/sequence/item";
        var manifest = EngineServices.Parser().ParseDocument(
            new WorkItemManifestFixture().WithItem(plain, id, $$"""{ "strategy": "sequence", "sequence": { "width": {{width}} } }"""));
        var fileSystem = new MockFileSystem();
        fileSystem.AddDirectory("repo/.git/objects");
        if (highest is not null)
        {
            fileSystem.AddFile($"repo/.issue/{highest}-title.yml", new MockFileData("title: Held\n"));
        }

        if (reserved is not null)
        {
            fileSystem.AddFile(State, new MockFileData(reserved));
        }

        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

        // When
        var mint = () => minter.Mint(manifest, "item", fileSystem.Path.GetFullPath("repo"), null);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().Which.Message
            .Should().ContainAll("ids.item", "workItemGrammar", candidate, "[0-9]{4}");
        (fileSystem.File.Exists(State) ? fileSystem.File.ReadAllText(State) : null).Should().Be(reserved);
    }

    [Theory]
    [ClassData(typeof(SharedSequenceMints))]
    public void AnEpicTypeOptedInToSequence_WhenAnEpicOrAnItemIsMinted_ShouldGiveTheNumberAboveBothTypesAndReserveItInTheirOneState(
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

        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

        // When
        var minted = minter.Mint(manifest, type, fileSystem.Path.GetFullPath("repo"), null);

        // Then
        minted.Should().Be(id);
        fileSystem.File.ReadAllText("repo/.git/specht/sequence/item").Trim().Should().Be(reserved);
        fileSystem.File.Exists("repo/.git/specht/sequence/epic").Should().BeFalse();
    }

    [Fact]
    public void AnItemAnEpicAndAnItemMintedAndNotFiled_WhenMintedInTurn_ShouldTakeConsecutiveNumbers()
    {
        // Given
        var manifest = EngineServices.Parser().ParseDocument(
            new WorkItemManifestFixture().WithEpicGrammar("^[0-9]{4}$").WithItem().WithEpic());
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.issue/0497-title.yml"] = new("title: Held\n"),
        });
        fileSystem.AddDirectory("repo/.git/objects");
        var root = fileSystem.Path.GetFullPath("repo");
        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

        // When
        string[] minted =
        [
            minter.Mint(manifest, "item", root, null),
            minter.Mint(manifest, "epic", root, null),
            minter.Mint(manifest, "item", root, null),
        ];

        // Then
        minted.Should().Equal("0498", "0499", "0500");
    }

    [Theory]
    [InlineData("^[0-9]{4}$", 4, "9999\n")]
    [InlineData("[0-9]{4}", 4, "9999\n")]
    [InlineData("^[0-9]{4}$", 6, null)]
    public void AnEpicCandidateItsGrammarDoesNotMatchWhole_WhenMinted_ShouldBeRefusedNamingTheGrammarWithTheStateUnchanged(
        string grammar, int width, string? reserved)
    {
        // Given
        const string State = "repo/.git/specht/sequence/item";
        var manifest = EngineServices.Parser().ParseDocument(
            new WorkItemManifestFixture()
                .WithEpicGrammar(grammar)
                .WithEpic(mint: $$"""{ "strategy": "sequence", "sequence": { "width": {{width}} } }"""));
        var fileSystem = new MockFileSystem();
        fileSystem.AddDirectory("repo/.git/objects");
        if (reserved is not null)
        {
            fileSystem.AddFile(State, new MockFileData(reserved));
        }

        Minter minter = new MinterFixture()
            .WithFileSystem(fileSystem)
            .WithChildProcess(new AbsentGit())
            .WithStateFileSystem(fileSystem);

        // When
        var mint = () => minter.Mint(manifest, "epic", fileSystem.Path.GetFullPath("repo"), null);

        // Then
        mint.Should().ThrowExactly<IdRefusedException>().WithMessage("*identifiers.epic*");
        (fileSystem.File.Exists(State) ? fileSystem.File.ReadAllText(State) : null).Should().Be(reserved);
    }
}

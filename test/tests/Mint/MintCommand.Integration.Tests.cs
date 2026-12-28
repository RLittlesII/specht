using System.Text.RegularExpressions;
using AwesomeAssertions;
using Specht.Acceptance;
using Specht.Tests.Identifiers;
using Specht.Tests.Manifest;
using Specht.Tests.Shared;

namespace Specht.Tests.Mint;

/// <summary>
/// The built tool's <c>mint</c> command as a process (<c>0001-F19</c> A-2, item <c>0415</c>): <c>specht mint &lt;type&gt;
/// [--feature &lt;dir&gt;] [--root &lt;dir&gt;]</c> over a synthetic root whose manifest the test writes whole. An opted-in type
/// draws from a one-character alphabet, so the id a request mints is known before it is made and no random source is
/// replaced. A type not opted in, or whose entry names no strategy, exits <c>4</c>, as something named on the command line
/// that is not found (B-002, the owner's selections on OQ-11), and a refusal exits exactly <c>3</c> where the claim names the invalid manifest (B-015, B-043).
/// A per-Feature type the manifest opts in exits <c>2</c> without <c>--feature</c> (B-057, B-058) and <c>4</c> for a folder that
/// holds no Feature's <c>.spec/</c>, a legacy <c>epics/</c> Feature folder among them (B-059, B-060; item <c>0418</c>), writing
/// nothing on standard output. A manifest opting in an <c>epic</c>, <c>feature</c> or <c>task</c> type exits <c>3</c> on any
/// request (B-061), and a request for one of the three writes nothing on standard output, opted in or not (B-018; item
/// <c>0421</c>). Under schema <c>0.3.1</c>, a request naming a <c>mint</c> member that is none of the ten types writes nothing on
/// standard output and exits <c>4</c> (B-079, B-080; item <c>0440</c>). The command's help names, for <c>--feature</c>, every
/// type a request is refused it for (B-016, B-115, B-129; item <c>0512</c>).
/// </summary>
[Trait("Tier", "Integration")]
public sealed class MintCommandIntegrationTests
{
    [Theory]
    [ClassData(typeof(TypesNotOptedInRequests))]
    public void ATypeTheManifestDoesNotOptIn_WhenRequested_ShouldWriteNothingOnStandardOutput(string manifest)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(SpechtTree.ManifestPath, manifest);

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, "mint", "adr", "--root", ".");

        // Then
        Stdout.Should().BeEmpty(Stderr);
    }

    [Theory]
    [ClassData(typeof(TypesNotOptedInRequests))]
    [ClassData(typeof(EntriesNamingNoStrategyRequests))]
    public void ATypeTheManifestDoesNotOptIn_WhenRequested_ShouldExitAsForSomethingNamedOnTheCommandLineThatIsNotFound(string manifest)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(SpechtTree.ManifestPath, manifest);

        // When
        var (_, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", "adr", "--root", ".");

        // Then
        ExitCode.Should().Be(4, Stderr);
    }

    [Theory]
    [ClassData(typeof(OptedInRepositoryWideTypes))]
    public void AnOptedInType_WhenRequested_ShouldWriteOneLineHoldingOnlyTheMintedId(string type)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "@type@": "^z{3}$" },
              "mint": { "@type@": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """.Replace("@type@", type, StringComparison.Ordinal));

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, "mint", type, "--root", ".");

        // Then
        Stdout.Should().MatchRegex(@"\Azzz(\r?\n)?\z", Stderr);
    }

    [Theory]
    [ClassData(typeof(OptedInRepositoryWideTypes))]
    public void AnOptedInType_WhenItsIdIsPrinted_ShouldExitZero(string type)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "@type@": "^z{3}$" },
              "mint": { "@type@": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """.Replace("@type@", type, StringComparison.Ordinal));

        // When
        var (Stdout, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", type, "--root", ".");

        // Then
        Stdout.Should().Contain("zzz", Stderr);
        ExitCode.Should().Be(0, Stderr);
    }

    [Theory]
    [ClassData(typeof(PinsBeforeMint))]
    public void IdSettingsUnderAPinBeforeZeroThreeOne_WhenRequested_ShouldExitAsAnInvalidManifest(string pin)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(SpechtTree.ManifestPath, """{"schemaVersion":"@pin@","identifiers":{"adr":"^z{3}$"}}""".Replace("@pin@", pin, StringComparison.Ordinal));
        var withoutSettings = AcceptanceTool.Launch(tree.Root, "--root", ".");
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "@pin@",
              "identifiers": { "adr": "^z{3}$" },
              "mint": { "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """.Replace("@pin@", pin, StringComparison.Ordinal));

        // When
        var (_, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", "adr", "--root", ".");

        // Then
        withoutSettings.ExitCode.Should().NotBe(3, withoutSettings.Stderr);
        ExitCode.Should().Be(3, Stderr);
    }

    [Theory]
    [ClassData(typeof(FoldersNamedForRepositoryWideTypes))]
    public void ARepositoryWideTypeRequestedForAFeature_WhenRequested_ShouldWriteNothingOnStandardOutput(string type, string folder)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteCoLocatedFeature("features/one", "0001", "F1");
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "@type@": "^z{3}$" },
              "mint": { "@type@": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """.Replace("@type@", type, StringComparison.Ordinal));

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, "mint", type, "--feature", folder, "--root", ".");

        // Then
        Stdout.Should().BeEmpty(Stderr);
    }

    [Theory]
    [ClassData(typeof(ManifestsOptingInATypeWithNoGrammar))]
    public void AManifestOptingInATypeWithNoGrammar_WhenRequested_ShouldExitAsAnInvalidManifest(string manifest, string type)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(SpechtTree.ManifestPath, manifest);

        // When
        var (_, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", type, "--root", ".");

        // Then
        ExitCode.Should().Be(3, Stderr);
    }

    [Theory]
    [ClassData(typeof(NotMintedTypesOptedIn))]
    [ClassData(typeof(RequestsBesideANotMintedTypeOptedIn))]
    public void AManifestOptingInAnEpicFeatureOrTaskType_WhenAnyTypeIsRequested_ShouldExitAsAnInvalidManifest(string manifest, string type)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(SpechtTree.ManifestPath, manifest);

        // When
        var (_, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", type, "--root", ".");

        // Then
        ExitCode.Should().Be(3, Stderr);
    }

    [Theory]
    [ClassData(typeof(NotMintedTypesOptedIn))]
    [ClassData(typeof(NotMintedTypesLeftOut))]
    public void AnEpicFeatureOrTaskId_WhenRequested_ShouldWriteNothingOnStandardOutput(string manifest, string type)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(SpechtTree.ManifestPath, manifest);

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, "mint", type, "--root", ".");

        // Then
        Stdout.Should().BeEmpty(Stderr);
    }

    [Theory]
    [ClassData(typeof(RefusedRequests))]
    public void ARefusedRequestUnderAnAbsoluteRoot_WhenRequested_ShouldNameNoAbsolutePath(string manifest, string type, string? feature)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteCoLocatedFeature("features/one", "0001", "F1");
        tree.WriteRaw(SpechtTree.ManifestPath, manifest);
        string[] arguments = feature is null
            ? ["mint", type, "--root", tree.Root]
            : ["mint", type, "--feature", feature, "--root", tree.Root];

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, arguments);

        // Then
        Stdout.Should().NotContain(tree.Root);
        Stderr.Should().NotContain(tree.Root);
    }

    [Theory]
    [ClassData(typeof(PerFeatureTypes))]
    public void APerFeatureTypeRequestedWithoutAFeature_WhenRequested_ShouldWriteNothingOnStandardOutput(string type)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteCoLocatedFeature("features/one", "0001", "F1");
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "@type@": "^(?:[A-Z]+-)?z{3}$" },
              "mint": { "@type@": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """.Replace("@type@", type, StringComparison.Ordinal));

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, "mint", type, "--root", ".");

        // Then
        Stdout.Should().BeEmpty(Stderr);
    }

    [Theory]
    [ClassData(typeof(PerFeatureTypes))]
    public void APerFeatureTypeRequestedWithoutAFeature_WhenRequested_ShouldExitAsAUsageFailure(string type)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteCoLocatedFeature("features/one", "0001", "F1");
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "@type@": "^(?:[A-Z]+-)?z{3}$" },
              "mint": { "@type@": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """.Replace("@type@", type, StringComparison.Ordinal));

        // When
        var (_, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", type, "--root", ".");

        // Then
        ExitCode.Should().Be(2, Stderr);
    }

    [Theory]
    [ClassData(typeof(FoldersHoldingNoFeature))]
    public void APerFeatureTypeRequestedForAFolderHoldingNoFeature_WhenRequested_ShouldWriteNothingOnStandardOutput(string folder)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteCoLocatedFeature("features/one", "0001", "F1");
        tree.WriteRaw("features/two/notes.md", "# Notes\n");
        tree.WriteFeature("0002", "F1");
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "claim": "^B-z{3}$" },
              "mint": { "claim": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """);

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, "mint", "claim", "--feature", folder, "--root", ".");

        // Then
        Stdout.Should().BeEmpty(Stderr);
    }

    [Theory]
    [ClassData(typeof(FoldersHoldingNoFeature))]
    public void APerFeatureTypeRequestedForAFolderHoldingNoFeature_WhenRequested_ShouldExitAsForSomethingNamedOnTheCommandLineThatIsNotFound(string folder)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteCoLocatedFeature("features/one", "0001", "F1");
        tree.WriteRaw("features/two/notes.md", "# Notes\n");
        tree.WriteFeature("0002", "F1");
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "claim": "^B-z{3}$" },
              "mint": { "claim": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } } }
            }
            """);

        // When
        var (_, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", "claim", "--feature", folder, "--root", ".");

        // Then
        ExitCode.Should().Be(4, Stderr);
    }

    [Fact]
    public void AMintMemberNamingNoIdType_WhenThatNameIsRequested_ShouldWriteNothingOnStandardOutput()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "mint": { "widget": { "strategy": "nanoid", "nanoid": { "size": 6 } } }
            }
            """);

        // When
        var (Stdout, Stderr, _) = AcceptanceTool.Launch(tree.Root, "mint", "widget", "--root", ".");

        // Then
        Stdout.Should().BeEmpty(Stderr);
    }

    [Fact]
    public void AMintMemberNamingNoIdType_WhenThatNameIsRequested_ShouldExitAsForSomethingNamedOnTheCommandLineThatIsNotFound()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw(
            SpechtTree.ManifestPath,
            """
            {
              "schemaVersion": "0.3.1",
              "mint": { "widget": { "strategy": "nanoid", "nanoid": { "size": 6 } } }
            }
            """);

        // When
        var (_, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", "widget", "--root", ".");

        // Then
        ExitCode.Should().Be(4, Stderr);
    }

    [Fact]
    public void TheMintHelp_WhenRequested_ShouldNameEveryTypeThatIsRefusedAFeature()
    {
        // Given
        using var tree = new SpechtTree();

        // When
        var (Stdout, Stderr, ExitCode) = AcceptanceTool.Launch(tree.Root, "mint", "--help");

        // Then
        ExitCode.Should().Be(0, Stderr);
        Regex.Replace(Stdout, @"\s+", " ")
            .Should().MatchRegex(@"[Rr]efused for (?=[^.]*\badr\b)(?=[^.]*\blesson\b)(?=[^.]*\bitem\b)(?=[^.]*\bfeature\b)(?=[^.]*\bepic\b)");
    }
}

using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Identifiers;

namespace Specht.Tests.Identifiers;

/// <summary>
/// Where the reservation state is kept and how it is given to one request at a time (<c>0001-F19</c> B-081, B-083 to B-085,
/// B-124, B-127; C-22 to C-24; ADR-0038; item <c>0499</c>), over a <see cref="MockFileSystem"/>, which refuses a second open of a
/// file held under <see cref="FileShare.None"/> as Windows does. What needs a real file system is
/// <see cref="SequenceStateStoreIntegrationTests"/>'s.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SequenceStateStoreUnitTests
{
    [Fact]
    public void NoReservationState_WhenANumberIsReserved_ShouldGiveTheIdAndWriteTheNumberInTheTypesOwnFileUnderTheCommonDirectory()
    {
        // Given
        var files = new MockFileSystem();
        var common = files.Path.GetFullPath("clone/.git");
        files.AddDirectory(common);
        var before = files.AllFiles.ToArray();
        var store = new SequenceStateStore(files);

        // When
        var id = store.Reserve(common, "adr", static state => $"ADR-{state.Reserve(37, 1)}");

        // Then
        id.Should().Be("ADR-38");
        files.File.ReadAllText("clone/.git/specht/sequence/adr").Trim().Should().Be("38");
        files.AllFiles.Except(before).Should().OnlyContain(path => path.StartsWith(files.Path.Combine(common, "specht", "sequence"), StringComparison.Ordinal));
        files.File.Exists("clone/.git/specht/sequence/lesson").Should().BeFalse();
    }

    [Fact]
    public void ANumberAnotherRequestReserved_WhenTheNextIsReserved_ShouldHandTheMintThatNumberAndReplaceIt()
    {
        // Given
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["clone/.git/specht/sequence/adr"] = new("40\n"),
            ["clone/.git/specht/sequence/lesson"] = new("7\n"),
        });
        var store = new SequenceStateStore(files);

        // When
        var id = store.Reserve(files.Path.GetFullPath("clone/.git"), "adr", static state => $"{state.Reserve(37, 1)}");

        // Then
        id.Should().Be("41");
        files.File.ReadAllText("clone/.git/specht/sequence/adr").Trim().Should().Be("41");
        files.File.ReadAllText("clone/.git/specht/sequence/lesson").Should().Be("7\n");
    }

    [Fact]
    public void AMintThatRefusesTheNumberItReserved_WhenANumberIsReserved_ShouldPassTheRefusalThroughAndLeaveTheStateAsItWas()
    {
        // Given
        var files = new MockFileSystem(new Dictionary<string, MockFileData> { ["clone/.git/specht/sequence/adr"] = new("40\n") });
        var store = new SequenceStateStore(files);

        // When
        var reserve = () => store.Reserve(files.Path.GetFullPath("clone/.git"), "adr", static state =>
        {
            state.Reserve(null, 1);
            throw new IdRefusedException("refused by the grammar");
        });

        // Then
        reserve.Should().ThrowExactly<IdRefusedException>().WithMessage("refused by the grammar");
        files.File.ReadAllText("clone/.git/specht/sequence/adr").Should().Be("40\n");
    }

    [Fact]
    public void ATemporaryFileAnInterruptedRequestLeft_WhenANumberIsReserved_ShouldFollowTheStateAndNotThatFile()
    {
        // Given
        var files = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["clone/.git/specht/sequence/adr"] = new("40\n"),
            ["clone/.git/specht/sequence/adr.tmp"] = new("99999999 cut sho"),
        });
        var store = new SequenceStateStore(files);

        // When
        var id = store.Reserve(files.Path.GetFullPath("clone/.git"), "adr", static state => $"{state.Reserve(null, 1)}");

        // Then
        id.Should().Be("41");
        files.File.ReadAllText("clone/.git/specht/sequence/adr").Trim().Should().Be("41");
    }

    [Fact]
    public void AnotherRequestHoldingTheState_WhenANumberIsReservedMeanwhile_ShouldBeRefusedWithNothingReservedAndNoAbsolutePath()
    {
        // Given
        var files = new MockFileSystem(new Dictionary<string, MockFileData> { ["clone/.git/specht/sequence/adr"] = new("40\n") });
        var common = files.Path.GetFullPath("clone/.git");
        using var held = files.FileStream.New(
            files.Path.Combine(common, "specht", "sequence", "adr.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var minted = false;

        // When
        var reserve = () => new SequenceStateStore(files, tries: 2, interval: 0).Reserve(common, "adr", _ =>
        {
            minted = true;
            return "0041";
        });

        // Then
        reserve.Should().ThrowExactly<IdRefusedException>().WithMessage("*specht/sequence/adr*")
            .Which.Message.Should().NotContain(common);
        minted.Should().BeFalse();
        files.File.ReadAllText("clone/.git/specht/sequence/adr").Should().Be("40\n");
    }

    [Fact]
    public void ARequestStillMinting_WhenAnotherReservesForThatTypeAndForAnother_ShouldBeRefusedForThatTypeAlone()
    {
        // Given
        var files = new MockFileSystem();
        var common = files.Path.GetFullPath("clone/.git");
        files.AddDirectory(common);
        var other = new SequenceStateStore(files, tries: 2, interval: 0);
        var refused = false;

        // When
        var id = new SequenceStateStore(files).Reserve(common, "adr", state =>
        {
            var meanwhile = () => other.Reserve(common, "adr", static again => $"{again.Reserve(null, 1)}");
            meanwhile.Should().ThrowExactly<IdRefusedException>();
            refused = true;
            other.Reserve(common, "lesson", static lesson => $"{lesson.Reserve(null, 7)}").Should().Be("7");
            return $"{state.Reserve(null, 1)}";
        });

        // Then
        refused.Should().BeTrue();
        id.Should().Be("1");
        other.Reserve(common, "adr", static state => $"{state.Reserve(null, 1)}").Should().Be("2");
    }
}

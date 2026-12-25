using System.IO.Abstractions;
using AwesomeAssertions;
using Specht.Identifiers;
using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// The reservation state on a real file system (<c>0001-F19</c> B-081, B-123, B-124, B-127; C-22 to C-24; item <c>0499</c>):
/// what the operating system refuses, which a mock does not, and a request that waits for another to let go of the state. The
/// common directory is a folder of a temporary tree in no repository.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class SequenceStateStoreIntegrationTests
{
    [Theory]
    [ClassData(typeof(UnopenableSequenceStates))]
    public void ReservationStateThatCannotBeOpened_WhenANumberIsReserved_ShouldBeRefusedNamingTheStateWithNoAbsolutePath(
        string obstacle, bool directory)
    {
        // Given
        using var tree = new SpechtTree();
        if (directory)
        {
            Directory.CreateDirectory(Path.Combine(tree.Root, "common", obstacle));
        }
        else
        {
            tree.WriteRaw($"common/{obstacle}", "in the way");
        }

        var store = new SequenceStateStore(new FileSystem());

        // When
        var reserve = () => store.Reserve(Path.Combine(tree.Root, "common"), "adr", static state => $"{state.Reserve(null, 1)}");

        // Then
        reserve.Should().ThrowExactly<IdRefusedException>().WithMessage("*specht/sequence/adr*")
            .Which.Message.Should().NotContain(tree.Root);
    }

    [Fact]
    public void ReservationStateThatCannotBeReplaced_WhenANumberIsReserved_ShouldBeRefusedWithTheOldNumberStillReserved()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteRaw("common/specht/sequence/adr", "40\n");
        Directory.CreateDirectory(Path.Combine(tree.Root, "common/specht/sequence/adr.tmp"));
        var store = new SequenceStateStore(new FileSystem());

        // When
        var reserve = () => store.Reserve(Path.Combine(tree.Root, "common"), "adr", static state => $"{state.Reserve(null, 1)}");

        // Then
        reserve.Should().ThrowExactly<IdRefusedException>().WithMessage("*specht/sequence/adr*")
            .Which.Message.Should().NotContain(tree.Root);
        File.ReadAllText(Path.Combine(tree.Root, "common/specht/sequence/adr")).Should().Be("40\n");
    }

    [Fact]
    public async Task ARequestThatAsksWhileAnotherIsMinting_WhenTheOtherEnds_ShouldBeGivenTheNumberAfterTheOthers()
    {
        // Given
        using var tree = new SpechtTree();
        var common = Directory.CreateDirectory(Path.Combine(tree.Root, "common")).FullName;
        using var asking = new ManualResetEventSlim();
        Task<string>? waiting = null;

        // When
        var first = new SequenceStateStore(new FileSystem()).Reserve(common, "adr", state =>
        {
            waiting = Task.Run(
                () =>
                {
                    asking.Set();
                    return new SequenceStateStore(new FileSystem()).Reserve(common, "adr", static next => $"{next.Reserve(null, 1)}");
                },
                TestContext.Current.CancellationToken);
            asking.Wait(TestContext.Current.CancellationToken);
            return $"{state.Reserve(null, 1)}";
        });

        // Then
        first.Should().Be("1");
        (await waiting!).Should().Be("2");
    }
}

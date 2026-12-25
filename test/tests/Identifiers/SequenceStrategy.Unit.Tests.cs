using System.Numerics;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Identifiers;

namespace Specht.Tests.Identifiers;

/// <summary>
/// The sequence strategy (<c>0001-F19</c> B-010, B-082, B-083, B-087, B-089, B-090; A-11, C-3, C-24, C-25; item <c>0499</c>): the
/// highest number among the held names, one reservation from the state, and the digits padded to the width, without the head,
/// which the formatting decorator writes.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SequenceStrategyUnitTests
{
    [Theory]
    [ClassData(typeof(NumbersHeld))]
    public void NamesTheTreeHolds_WhenTheNextNumberIsDrawn_ShouldBeOneAboveTheHighestNumberAmongThem(string head, string[] held, string next)
    {
        // Given
        var strategy = new SequenceStrategy(new SequenceSettings(null, "ids.adr.mint"), new SequenceState(null, "adr"), head, held);

        // When
        var number = strategy.Next();

        // Then
        number.Should().Be(next);
    }

    [Theory]
    [ClassData(typeof(SequenceWidths))]
    public void AWidth_WhenTheNextNumberIsDrawn_ShouldPadItToThatManyDigitsAndNeverCutIt(int width, string held, string next)
    {
        // Given
        var settings = new SequenceSettings(new JsonObject { ["width"] = width }, "ids.adr.mint");
        var strategy = new SequenceStrategy(settings, new SequenceState(null, "adr"), string.Empty, [held + "-title.md"]);

        // When
        var number = strategy.Next();

        // Then
        number.Should().Be(next);
    }

    [Fact]
    public void AStartAndNoNumberHeldOrReserved_WhenTheNextNumberIsDrawn_ShouldBeThatStart()
    {
        // Given
        var settings = new SequenceSettings(new JsonObject { ["start"] = 100 }, "ids.adr.mint");
        var strategy = new SequenceStrategy(settings, new SequenceState(null, "adr"), string.Empty, []);

        // When
        var number = strategy.Next();

        // Then
        number.Should().Be("0100");
    }

    [Fact]
    public void ANumberReservedAboveTheHighestHeld_WhenTheNextNumberIsDrawn_ShouldFollowTheReservedNumberAndReserveItInTheState()
    {
        // Given
        var state = new SequenceState("40\n", "adr");
        var strategy = new SequenceStrategy(new SequenceSettings(null, "ids.adr.mint"), state, string.Empty, ["0037-title.md"]);

        // When
        var number = strategy.Next();

        // Then
        number.Should().Be("0041");
        state.Reserved.Should().Be(new BigInteger(41));
    }
}

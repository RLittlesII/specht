using System.Globalization;
using System.Numerics;
using AwesomeAssertions;
using Specht.Identifiers;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A type's reservation state (<c>0001-F19</c> B-082 to B-084, B-087, B-088, B-123; A-10, C-23, C-24; item <c>0499</c>): the
/// number its text holds, the refusal of text that holds none, and the next number, which the state then holds and gives back as
/// text. No file is read or written here.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SequenceStateUnitTests
{
    [Fact]
    public void NoState_WhenRead_ShouldHoldNoReservedNumber()
    {
        // Given
        const string? Text = null;

        // When
        var state = new SequenceState(Text, "adr");

        // Then
        state.Reserved.Should().BeNull();
    }

    [Theory]
    [ClassData(typeof(ReservedNumberTexts))]
    public void TextHoldingAWholeNumber_WhenRead_ShouldHoldThatNumberAsReserved(string text, string reserved)
    {
        // Given
        var number = BigInteger.Parse(reserved, CultureInfo.InvariantCulture);

        // When
        var state = new SequenceState(text, "adr");

        // Then
        state.Reserved.Should().Be(number);
    }

    [Theory]
    [ClassData(typeof(UnreadableReservedNumbers))]
    public void TextHoldingNoWholeNumber_WhenRead_ShouldBeRefusedNamingTheType(string text)
    {
        // Given
        const string Type = "adr";

        // When
        var read = () => new SequenceState(text, Type);

        // Then
        read.Should().ThrowExactly<IdRefusedException>().WithMessage($"*{Type}*");
    }

    [Theory]
    [ClassData(typeof(SequenceReservations))]
    public void ANumberReservedAndAHighestIdHeld_WhenTheNextIsReserved_ShouldBeOneAboveTheGreaterOrTheStartAndBecomeTheStatesText(
        string? reserved, string? highest, string start, string next)
    {
        // Given
        var state = new SequenceState(reserved, "adr");
        BigInteger? held = highest is null ? null : BigInteger.Parse(highest, CultureInfo.InvariantCulture);

        // When
        var number = state.Reserve(held, BigInteger.Parse(start, CultureInfo.InvariantCulture));

        // Then
        number.Should().Be(BigInteger.Parse(next, CultureInfo.InvariantCulture));
        state.Reserved.Should().Be(number);
        state.Text.Should().MatchRegex($@"\A{next}\r?\n\z");
    }
}

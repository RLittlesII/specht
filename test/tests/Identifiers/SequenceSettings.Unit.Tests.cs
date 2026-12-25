using System.Globalization;
using System.Numerics;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Identifiers;

namespace Specht.Tests.Identifiers;

/// <summary>
/// The sequence strategy's settings (<c>0001-F19</c> B-087 to B-092, B-125, B-126; C-25; item <c>0499</c>): a start and a width
/// read from the JSON as digits alone, a start of 1 and a width of 4 where none is given, and a refusal that names the setting
/// for anything else.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SequenceSettingsUnitTests
{
    [Theory]
    [ClassData(typeof(AcceptedSequenceSettings))]
    public void SequenceSettingsOfAnAcceptedShape_WhenRead_ShouldGiveTheStartAndTheWidthOrTheirDefaults(string json, string start, int width)
    {
        // Given
        var node = JsonNode.Parse(json);

        // When
        var settings = new SequenceSettings(node, "ids.adr.mint");

        // Then
        settings.Start.Should().Be(BigInteger.Parse(start, CultureInfo.InvariantCulture));
        settings.Width.Should().Be(width);
    }

    [Theory]
    [ClassData(typeof(RefusedSequenceSettings))]
    public void SequenceSettingsOfAnotherShape_WhenRead_ShouldBeRefusedNamingTheSetting(string json, string setting)
    {
        // Given
        var node = JsonNode.Parse(json);

        // When
        var read = () => new SequenceSettings(node, "ids.adr.mint");

        // Then
        read.Should().ThrowExactly<IdRefusedException>().WithMessage($"*'{setting}'*");
    }
}

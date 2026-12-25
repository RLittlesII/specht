using System.Globalization;
using System.Numerics;
using System.Text.Json.Nodes;

namespace Specht.Identifiers;

/// <summary>The sequence strategy's own settings, each absent one filled with its default (<c>0001-F19</c> C-25).</summary>
/// <implements epic="0001" feature="F19" claim="B-087" />
/// <implements epic="0001" feature="F19" claim="B-089" />
public sealed class SequenceSettings
{
    /// <summary>Initializes a new instance of the <see cref="SequenceSettings"/> class from a type's <c>sequence</c> sub-object.</summary>
    /// <param name="settings">The sub-object, or nothing when the entry names none.</param>
    /// <param name="key">The setting the entry is read from, <c>ids.&lt;type&gt;.mint</c>, which a refusal names.</param>
    /// <exception cref="IdRefusedException">The sub-object is not an object, or its <c>start</c> or <c>width</c> is refused.</exception>
    /// <implements epic="0001" feature="F19" claim="B-088" />
    /// <implements epic="0001" feature="F19" claim="B-090" />
    /// <implements epic="0001" feature="F19" claim="B-091" />
    /// <implements epic="0001" feature="F19" claim="B-092" />
    /// <implements epic="0001" feature="F19" claim="B-125" />
    /// <implements epic="0001" feature="F19" claim="B-126" />
    public SequenceSettings(JsonNode? settings, string key)
    {
        if (settings is not null and not JsonObject)
        {
            throw new IdRefusedException($"'{key}.sequence' is not an object.");
        }

        Start = Digits(settings?["start"]) switch
        {
            null => BigInteger.One,
            { IsZero: false } number => number,
            _ => throw new IdRefusedException($"'{key}.sequence.start' is not a whole number above zero, written in digits alone."),
        };

        var width = Digits(settings?["width"]) ?? DefaultWidth;
        Width = width >= 1 && width <= MaxWidth
            ? (int) width
            : throw new IdRefusedException($"'{key}.sequence.width' is not a whole number from 1 to {MaxWidth}, written in digits alone.");
    }

    /// <summary>Gets the number a type with no held id and no reservation state begins at.</summary>
    /// <implements epic="0001" feature="F19" claim="B-087" />
    /// <implements epic="0001" feature="F19" claim="B-088" />
    public BigInteger Start { get; }

    /// <summary>Gets the number of digits a number is padded to.</summary>
    /// <implements epic="0001" feature="F19" claim="B-089" />
    /// <implements epic="0001" feature="F19" claim="B-090" />
    public int Width { get; }

    /// <summary>The number a member's JSON text spells in digits alone, zero for any other text, or nothing for an absent member.</summary>
    /// <implements epic="0001" feature="F19" claim="B-091" />
    /// <implements epic="0001" feature="F19" claim="B-092" />
    private static BigInteger? Digits(JsonNode? member) =>
        member is null ? null
        : member.ToJsonString() is var text && text.All(char.IsAsciiDigit) ? BigInteger.Parse(text, NumberStyles.None, CultureInfo.InvariantCulture)
        : BigInteger.Zero;

    private const int DefaultWidth = 4;
    private const int MaxWidth = 255;
}

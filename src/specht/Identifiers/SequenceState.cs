using System.Globalization;
using System.Numerics;

namespace Specht.Identifiers;

/// <summary>A type's reservation state: the last number reserved for it in the clone (<c>0001-F19</c> A-10, C-24).</summary>
/// <implements epic="0001" feature="F19" claim="B-082" />
/// <implements epic="0001" feature="F19" claim="B-083" />
/// <implements epic="0001" feature="F19" claim="B-123" />
public sealed class SequenceState
{
    /// <summary>Initializes a new instance of the <see cref="SequenceState"/> class from the text its file holds.</summary>
    /// <param name="text">The text, or nothing when the type has no reservation state.</param>
    /// <param name="type">The id type, which a refusal names.</param>
    /// <exception cref="IdRefusedException">The text, less white space at either end, is not one or more ASCII digits.</exception>
    /// <implements epic="0001" feature="F19" claim="B-083" />
    /// <implements epic="0001" feature="F19" claim="B-123" />
    public SequenceState(string? text, string type)
    {
        if (text is null)
        {
            return;
        }

        var digits = text.Trim();
        Reserved = digits.Length > 0 && digits.All(char.IsAsciiDigit)
            ? BigInteger.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture)
            : throw new IdRefusedException(
                $"'specht/sequence/{type}' in the clone's git common directory holds no whole number, so the next '{type}' number is not known.");
    }

    /// <summary>Gets the last number reserved, or nothing while none is.</summary>
    /// <implements epic="0001" feature="F19" claim="B-083" />
    /// <implements epic="0001" feature="F19" claim="B-084" />
    public BigInteger? Reserved { get; private set; }

    /// <summary>Gets the text its file holds once written: <see cref="Reserved"/> in decimal digits and a line end.</summary>
    /// <implements epic="0001" feature="F19" claim="B-084" />
    public string Text => Reserved?.ToString(CultureInfo.InvariantCulture) + "\n";

    /// <summary>Reserves the next number, which <see cref="Reserved"/> then holds.</summary>
    /// <param name="highest">The tree's highest id of the type, or nothing when it holds none.</param>
    /// <param name="start">The number to begin at when there is neither a highest id nor a number reserved.</param>
    /// <returns>One above the greater of the two, or <paramref name="start"/>.</returns>
    /// <implements epic="0001" feature="F19" claim="B-082" />
    /// <implements epic="0001" feature="F19" claim="B-083" />
    /// <implements epic="0001" feature="F19" claim="B-084" />
    /// <implements epic="0001" feature="F19" claim="B-087" />
    public BigInteger Reserve(BigInteger? highest, BigInteger start)
    {
        var number = (highest, Reserved) is (null, null) ? start : BigInteger.Max(highest ?? 0, Reserved ?? 0) + 1;
        Reserved = number;
        return number;
    }
}

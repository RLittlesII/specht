using System.Globalization;
using System.Numerics;

namespace Specht.Identifiers;

/// <summary>
/// The sequence strategy: the number one above the greater of the reservation state and the highest number held, in decimal
/// digits padded to the type's width (<c>0001-F19</c> C-3, C-24, C-25).
/// </summary>
/// <implements epic="0001" feature="F19" claim="B-010" />
/// <implements epic="0001" feature="F19" claim="B-082" />
/// <implements epic="0001" feature="F19" claim="B-089" />
public sealed class SequenceStrategy : IIdStrategy
{
    /// <summary>Initializes a new instance of the <see cref="SequenceStrategy"/> class, reading the highest number held.</summary>
    /// <param name="settings">The type's sequence settings.</param>
    /// <param name="state">The type's reservation state, which each draw reserves from.</param>
    /// <param name="head">The type's head, which a held name starts with in any letter case.</param>
    /// <param name="held">The names the tree holds for the type.</param>
    /// <implements epic="0001" feature="F19" claim="B-010" />
    /// <implements epic="0001" feature="F19" claim="B-082" />
    public SequenceStrategy(SequenceSettings settings, SequenceState state, string head, IReadOnlyList<string> held)
    {
        _settings = settings;
        _state = state;
        _highest = held.Select(name => NumberOf(name, head)).Max();
    }

    /// <inheritdoc />
    /// <implements epic="0001" feature="F19" claim="B-010" />
    /// <implements epic="0001" feature="F19" claim="B-082" />
    /// <implements epic="0001" feature="F19" claim="B-083" />
    /// <implements epic="0001" feature="F19" claim="B-087" />
    /// <implements epic="0001" feature="F19" claim="B-089" />
    /// <implements epic="0001" feature="F19" claim="B-090" />
    public string Next() =>
        _state.Reserve(_highest, _settings.Start).ToString(CultureInfo.InvariantCulture).PadLeft(_settings.Width, '0');

    /// <summary>The number a held name carries after the head, or nothing where a letter or no digit follows (<c>0001-F19</c> A-11).</summary>
    /// <implements epic="0001" feature="F19" claim="B-082" />
    private static BigInteger? NumberOf(string name, string head)
    {
        if (!name.StartsWith(head, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var digits = string.Concat(name.Skip(head.Length).TakeWhile(char.IsAsciiDigit));
        var end = head.Length + digits.Length;
        return digits.Length == 0 || (end < name.Length && char.IsLetterOrDigit(name[end]))
            ? null
            : BigInteger.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
    }

    private readonly SequenceSettings _settings;
    private readonly SequenceState _state;
    private readonly BigInteger? _highest;
}

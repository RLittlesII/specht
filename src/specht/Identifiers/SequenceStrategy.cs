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
    public SequenceStrategy(SequenceSettings settings, SequenceState state, string head, IReadOnlyList<string> held) =>
        throw new NotSupportedException();

    /// <inheritdoc />
    /// <implements epic="0001" feature="F19" claim="B-010" />
    /// <implements epic="0001" feature="F19" claim="B-082" />
    /// <implements epic="0001" feature="F19" claim="B-083" />
    /// <implements epic="0001" feature="F19" claim="B-087" />
    /// <implements epic="0001" feature="F19" claim="B-089" />
    /// <implements epic="0001" feature="F19" claim="B-090" />
    public string Next() => throw new NotSupportedException();
}

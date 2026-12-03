using System.Text.RegularExpressions;

namespace Specht.Manifest;

/// <summary>
/// The work-item values a manifest pinned to schema 0.5.0 or later declares, never filled from a default
/// (<c>0001-F5</c> B-107; decision 0030).
/// </summary>
/// <param name="Files">The work-item file globs, <c>workItemFiles</c>.</param>
/// <param name="Grammar">The work-item id grammar, <c>workItemGrammar</c>.</param>
/// <param name="Sequence">The root-relative sequence file path, <c>workItemSequence</c>, or null when none is named.</param>
/// <implements epic="0001" feature="F5" claim="B-107" />
public sealed record SpechtWorkItems(IReadOnlyList<string> Files, string Grammar, string? Sequence)
{
    /// <summary>The options the grammar is compiled with, so that <c>\d</c> means <c>[0-9]</c> (B-119; decision 0029).</summary>
    public const RegexOptions GrammarOptions = RegexOptions.ECMAScript;

    /// <summary>The grammar compiled with <see cref="GrammarOptions"/>.</summary>
    /// <implements epic="0001" feature="F5" claim="B-119" />
    public Regex Expression { get; } = new(Grammar, GrammarOptions);

    /// <summary>The 1-based manifest line the top-level <c>workItemSequence</c> member begins on, or <c>0</c> when none is named.</summary>
    /// <implements epic="0101" feature="F8" claim="B-017" />
    public int SequenceLine { get; init; }

    /// <summary>The work-item id a file name claims: the longest prefix the grammar matches whole, or null when none does.</summary>
    /// <param name="fileName">The file name, the last segment of a work-item path.</param>
    /// <returns>The id, or null.</returns>
    /// <implements epic="0101" feature="F8" claim="B-001" />
    public string? IdOf(string fileName)
    {
        for (var length = fileName.Length; length > 0; length--)
        {
            var prefix = fileName[..length];
            if (_whole.IsMatch(prefix))
            {
                return prefix;
            }
        }

        return null;
    }

    private readonly Regex _whole = new($"^(?:{Grammar})$", GrammarOptions);
}

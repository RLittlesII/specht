namespace Specht.Identifiers;

/// <summary>
/// The two scopes ADR-0033 gives the first slice's types (<c>0001-F19</c> C-13): repository-wide ids, numbered once for the
/// tree, and per-Feature ids, numbered within the Feature <c>--feature</c> names (A-7).
/// </summary>
/// <implements epic="0001" feature="F19" claim="B-016" />
/// <implements epic="0001" feature="F19" claim="B-020" />
/// <implements epic="0001" feature="F19" claim="B-021" />
public static class IdTypes
{
    /// <summary>The work-item type, whose <c>ids</c> record schema 0.5.1 admits and no shipped record fills (C-26): repository-wide,
    /// and numbered by the sequence strategy alone, in one sequence with the epics (<c>0001-F19</c> B-100, B-128).</summary>
    /// <implements epic="0001" feature="F5" claim="B-083" />
    /// <implements epic="0001" feature="F5" claim="B-124" />
    /// <implements epic="0001" feature="F19" claim="B-100" />
    public const string Item = "item";

    /// <summary>The Feature type, whose <c>ids</c> record schema 0.5.1 admits: unique in the tree, and matched whole by its
    /// <c>identifiers</c> grammar (<c>0001-F19</c> C-29).</summary>
    /// <implements epic="0001" feature="F5" claim="B-083" />
    /// <implements epic="0001" feature="F5" claim="B-120" />
    /// <implements epic="0001" feature="F19" claim="B-109" />
    public const string Feature = "feature";

    /// <summary>The epic type, whose <c>ids</c> record schema 0.5.1 admits: unique in the tree, matched whole by its
    /// <c>identifiers</c> grammar (<c>0001-F19</c> C-29), and numbered by the sequence strategy in one sequence with the work items
    /// (C-27).</summary>
    /// <implements epic="0001" feature="F5" claim="B-083" />
    /// <implements epic="0001" feature="F5" claim="B-120" />
    /// <implements epic="0001" feature="F19" claim="B-109" />
    public const string Epic = "epic";

    /// <summary>Gets the repository-wide types, <c>adr</c> and <c>lesson</c>.</summary>
    /// <implements epic="0001" feature="F19" claim="B-016" />
    /// <implements epic="0001" feature="F19" claim="B-020" />
    public static IReadOnlyList<string> RepositoryWide { get; } = ["adr", "lesson"];

    /// <summary>Gets the per-Feature types, <c>decision</c>, <c>claim</c>, <c>constraint</c>, <c>openQuestion</c> and <c>scenario</c>.</summary>
    /// <implements epic="0001" feature="F19" claim="B-021" />
    /// <implements epic="0001" feature="F19" claim="B-058" />
    public static IReadOnlyList<string> PerFeature { get; } = ["decision", "claim", "constraint", "openQuestion", "scenario"];
}

using Specht.Model;

namespace Specht.Rules.DuplicateIds;

/// <summary>SPEC090, public SPEC3003 from schema 0.5.0 - no constraint id is declared twice in a specification's constraints table.</summary>
/// <param name="check">The duplicate-row check SPEC3003 shares with SPEC3004.</param>
/// <implements epic="0101" feature="F6" claim="B-001" />
public sealed class DuplicateConstraintIdRule(DuplicateRowIdCheck check) : ISpechtRule
{
    /// <inheritdoc />
    public string Id => "SPEC090";

    /// <inheritdoc />
    /// <implements epic="0101" feature="F6" claim="B-001" />
    /// <implements epic="0101" feature="F6" claim="B-012" />
    /// <implements epic="0101" feature="F6" claim="B-013" />
    /// <implements epic="0101" feature="F6" claim="B-014" />
    public IEnumerable<SpechtFinding> Evaluate(SpechtModel model) =>
        check.Evaluate(model, "constraints", "constraint", "constraint");
}

using Specht.Model;

namespace Specht.Rules.DuplicateIds;

/// <summary>SPEC091, public SPEC3004 from schema 0.5.0 - no open-question id is declared twice in a specification's open-questions table.</summary>
/// <param name="check">The duplicate-row check SPEC3004 shares with SPEC3003.</param>
/// <implements epic="0101" feature="F6" claim="B-002" />
public sealed class DuplicateOpenQuestionIdRule(DuplicateRowIdCheck check) : ISpechtRule
{
    /// <inheritdoc />
    public string Id => "SPEC091";

    /// <inheritdoc />
    /// <implements epic="0101" feature="F6" claim="B-002" />
    /// <implements epic="0101" feature="F6" claim="B-012" />
    /// <implements epic="0101" feature="F6" claim="B-013" />
    /// <implements epic="0101" feature="F6" claim="B-014" />
    public IEnumerable<SpechtFinding> Evaluate(SpechtModel model) =>
        check.Evaluate(model, "openQuestions", "openQuestion", "open question");
}

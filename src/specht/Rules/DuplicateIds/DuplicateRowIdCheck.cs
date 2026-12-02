using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Specht.Model;

namespace Specht.Rules.DuplicateIds;

/// <summary>
/// Finds each row of one role's table whose first cell repeats an id an earlier row of that table declares, the check
/// SPEC3003 and SPEC3004 share (ADR-0010 § "One rule per id").
/// </summary>
/// <implements epic="0101" feature="F6" claim="B-001" />
/// <implements epic="0101" feature="F6" claim="B-002" />
public sealed class DuplicateRowIdCheck
{
    /// <summary>
    /// Walks the section <paramref name="role"/> names in each Feature, in model order and then row order, and reports
    /// every row after the first whose trimmed first cell matches the <paramref name="idType"/> grammar whole and
    /// repeats an earlier row's, by ordinal comparison.
    /// </summary>
    /// <param name="model">The model the rule evaluates.</param>
    /// <param name="role">The section role whose table declares the ids.</param>
    /// <param name="idType">The <c>ids</c> record whose grammar a declaration matches.</param>
    /// <param name="noun">What the message calls one id.</param>
    /// <returns>The findings.</returns>
    /// <implements epic="0101" feature="F6" claim="B-001" />
    /// <implements epic="0101" feature="F6" claim="B-002" />
    /// <implements epic="0101" feature="F6" claim="B-003" />
    /// <implements epic="0101" feature="F6" claim="B-004" />
    /// <implements epic="0101" feature="F6" claim="B-005" />
    /// <implements epic="0101" feature="F6" claim="B-006" />
    /// <implements epic="0101" feature="F6" claim="B-007" />
    /// <implements epic="0101" feature="F6" claim="B-008" />
    /// <implements epic="0101" feature="F6" claim="B-009" />
    /// <implements epic="0101" feature="F6" claim="B-010" />
    /// <implements epic="0101" feature="F6" claim="B-011" />
    /// <implements epic="0101" feature="F6" claim="B-015" />
    public IEnumerable<SpechtFinding> Evaluate(SpechtModel model, string role, string idType, string noun)
    {
        var structure = model.Schemas.Structure;
        if (structure.Ids is null)
        {
            yield break;
        }

        var pattern = structure.Ids[idType].Grammar(null);
        var grammar = new Regex(pattern, RegexOptions.CultureInvariant);
        var title = structure.Roles[role];
        var reference = structure.SectionReference(role);

        foreach (var feature in model.Features)
        {
            var section = feature.Document.Section(title);
            if (section is null)
            {
                continue;
            }

            var declared = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var index = 0; index < section.Rows.Count; index++)
            {
                var row = section.Rows[index];
                var id = row.Count == 0 ? string.Empty : row[0].Trim();
                if (id.Length == 0 || !grammar.IsMatch(id))
                {
                    continue;
                }

                var line = section.RowLines[index];
                if (declared.TryAdd(id, line))
                {
                    continue;
                }

                var first = declared[id];
                yield return new SpechtFinding(
                    feature.RelativePath,
                    line,
                    id,
                    $"{noun} '{id}' is declared twice in {reference} (also at line {first})")
                {
                    Expected = new JsonObject { ["grammar"] = pattern, ["firstDeclarationLine"] = first },
                };
            }
        }
    }
}

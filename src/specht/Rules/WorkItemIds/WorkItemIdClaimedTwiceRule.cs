using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Specht.Model;

namespace Specht.Rules.WorkItemIds;

/// <summary>SPEC045, public SPEC5005 from schema 0.5.0 - no work-item id is claimed by two files.</summary>
/// <implements epic="0101" feature="F8" claim="B-001" />
public sealed class WorkItemIdClaimedTwiceRule : ISpechtRule
{
    /// <inheritdoc />
    public string Id => "SPEC045";

    /// <inheritdoc />
    /// <implements epic="0101" feature="F8" claim="B-001" />
    /// <implements epic="0101" feature="F8" claim="B-002" />
    /// <implements epic="0101" feature="F8" claim="B-003" />
    /// <implements epic="0101" feature="F8" claim="B-004" />
    /// <implements epic="0101" feature="F8" claim="B-005" />
    /// <implements epic="0101" feature="F8" claim="B-006" />
    /// <implements epic="0101" feature="F8" claim="B-007" />
    /// <implements epic="0101" feature="F8" claim="B-008" />
    /// <implements epic="0101" feature="F8" claim="B-009" />
    /// <implements epic="0101" feature="F8" claim="B-010" />
    /// <implements epic="0101" feature="F8" claim="B-027" />
    /// <implements epic="0101" feature="F8" claim="B-033" />
    public IEnumerable<SpechtFinding> Evaluate(SpechtModel model)
    {
        var workItems = model.Schemas.Structure.WorkItems;
        if (workItems is null)
        {
            yield break;
        }

        var claimants = model.WorkItemFiles
            .Select(path => new Claimant(workItems.IdOf(path[(path.LastIndexOf('/') + 1)..]), path, 0, true))
            .Concat(EpicClaimants(model))
            .Where(static claimant => claimant.Id is not null);

        var groups = claimants
            .GroupBy(static claimant => claimant.Id!, StringComparer.Ordinal)
            .Where(static group => group.Count() > 1 && group.Any(static claimant => claimant.WorkItem));

        foreach (var group in groups)
        {
            var ordered = group.OrderBy(static claimant => claimant.Path, StringComparer.Ordinal).ToList();
            var paths = string.Join(", ", ordered.Select(static claimant => claimant.Path));

            foreach (var claimant in ordered)
            {
                yield return new SpechtFinding(
                    claimant.Path,
                    claimant.Line,
                    group.Key,
                    $"work-item id '{group.Key}' is claimed by {ordered.Count} files ({paths}) - an id names one item")
                {
                    Expected = new JsonObject
                    {
                        ["grammar"] = workItems.Grammar,
                        ["value"] = group.Key,
                        ["firstDeclaration"] = ordered[0].Path,
                    },
                };
            }
        }
    }

    /// <implements epic="0101" feature="F8" claim="B-008" />
    /// <implements epic="0101" feature="F8" claim="B-033" />
    private static IEnumerable<Claimant> EpicClaimants(SpechtModel model)
    {
        if (model.Epics.Count == 0)
        {
            yield break;
        }

        var grammar = new Regex($"^(?:{model.Schemas.Structure.Identifiers["epic"]})$", RegexOptions.CultureInvariant);
        foreach (var epic in model.Epics)
        {
            if (epic.Id is { } id && grammar.IsMatch(id))
            {
                yield return new Claimant(id, epic.RelativePath, epic.Frontmatter.LineOf("id"), false);
            }
        }
    }

    /// <implements epic="0101" feature="F8" claim="B-002" />
    private sealed record Claimant(string? Id, string Path, int Line, bool WorkItem);
}

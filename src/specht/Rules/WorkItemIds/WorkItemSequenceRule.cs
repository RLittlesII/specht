using System.Globalization;
using System.Numerics;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Specht.Manifest;
using Specht.Model;

namespace Specht.Rules.WorkItemIds;

/// <summary>SPEC046, public SPEC5006 from schema 0.5.0 - the sequence file is there, holds one id, and is not behind.</summary>
/// <implements epic="0101" feature="F8" claim="B-017" />
public sealed class WorkItemSequenceRule : ISpechtRule
{
    /// <inheritdoc />
    public string Id => "SPEC046";

    /// <inheritdoc />
    /// <implements epic="0101" feature="F8" claim="B-005" />
    /// <implements epic="0101" feature="F8" claim="B-007" />
    /// <implements epic="0101" feature="F8" claim="B-017" />
    /// <implements epic="0101" feature="F8" claim="B-018" />
    /// <implements epic="0101" feature="F8" claim="B-019" />
    /// <implements epic="0101" feature="F8" claim="B-020" />
    /// <implements epic="0101" feature="F8" claim="B-021" />
    /// <implements epic="0101" feature="F8" claim="B-022" />
    /// <implements epic="0101" feature="F8" claim="B-023" />
    /// <implements epic="0101" feature="F8" claim="B-024" />
    /// <implements epic="0101" feature="F8" claim="B-025" />
    /// <implements epic="0101" feature="F8" claim="B-026" />
    /// <implements epic="0101" feature="F8" claim="B-028" />
    /// <implements epic="0101" feature="F8" claim="B-033" />
    /// <implements epic="0101" feature="F8" claim="B-034" />
    public IEnumerable<SpechtFinding> Evaluate(SpechtModel model)
    {
        var workItems = model.Schemas.Structure.WorkItems;
        if (workItems?.Sequence is not { } named)
        {
            yield break;
        }

        if (model.WorkItemSequence is not { } file)
        {
            yield return new SpechtFinding(
                SpechtManifestStore.RelativePath,
                workItems.SequenceLine,
                null,
                $"the sequence file '{named}' that workItemSequence names is missing")
            {
                Expected = new JsonObject { ["workItemSequence"] = named },
            };
            yield break;
        }

        var held = file.Text.Trim();
        if (!string.Equals(workItems.IdOf(held), held, StringComparison.Ordinal))
        {
            yield return new SpechtFinding(
                file.RelativePath,
                0,
                null,
                $"the sequence file does not hold exactly one work-item id matching '{workItems.Grammar}'")
            {
                Expected = new JsonObject { ["grammar"] = workItems.Grammar },
            };
            yield break;
        }

        var claimants = Claimants(model, workItems).ToList();
        if (claimants.Count == 0 || Number(held) is not { } number)
        {
            yield break;
        }

        var highest = claimants.Max(static claimant => claimant.Number);
        if (number >= highest)
        {
            yield break;
        }

        var top = claimants
            .Where(claimant => claimant.Number == highest)
            .OrderBy(static claimant => claimant.Path, StringComparer.Ordinal)
            .ToList();
        var listed = string.Join(", ", top.Select(static claimant => $"'{claimant.Id}' ({claimant.Path})"));

        yield return new SpechtFinding(
            file.RelativePath,
            0,
            held,
            $"the sequence file holds '{held}', behind the highest id present: {listed}")
        {
            Expected = new JsonObject
            {
                ["grammar"] = workItems.Grammar,
                ["value"] = held,
                ["highest"] = new JsonArray([.. top.Select(static claimant => (JsonNode) new JsonObject { ["id"] = claimant.Id, ["path"] = claimant.Path })]),
            },
        };
    }

    /// <implements epic="0101" feature="F8" claim="B-021" />
    /// <implements epic="0101" feature="F8" claim="B-026" />
    /// <implements epic="0101" feature="F8" claim="B-033" />
    /// <implements epic="0101" feature="F8" claim="B-035" />
    private static IEnumerable<Claimant> Claimants(SpechtModel model, SpechtWorkItems workItems)
    {
        foreach (var path in model.WorkItemFiles)
        {
            if (workItems.IdOf(path[(path.LastIndexOf('/') + 1)..]) is { } id && Number(id) is { } number)
            {
                yield return new Claimant(id, path, number);
            }
        }

        if (model.Epics.Count == 0)
        {
            yield break;
        }

        var grammar = new Regex($"^(?:{model.Schemas.Structure.Identifiers["epic"]})$", RegexOptions.CultureInvariant);
        foreach (var epic in model.Epics)
        {
            if (epic.Id is { } id && grammar.IsMatch(id) && Number(id) is { } number)
            {
                yield return new Claimant(id, epic.RelativePath, number);
            }
        }
    }

    /// <implements epic="0101" feature="F8" claim="B-024" />
    /// <implements epic="0101" feature="F8" claim="B-035" />
    private static BigInteger? Number(string id) =>
        BigInteger.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <implements epic="0101" feature="F8" claim="B-020" />
    private sealed record Claimant(string Id, string Path, BigInteger Number);
}

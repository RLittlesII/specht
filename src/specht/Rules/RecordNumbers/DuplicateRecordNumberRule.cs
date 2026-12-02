using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Specht.Discovery;
using Specht.Manifest;
using Specht.Model;

namespace Specht.Rules.RecordNumbers;

/// <summary>SPEC092, public SPEC3005 from schema 0.5.0 - no record number is claimed by two files in one record folder.</summary>
/// <implements epic="0101" feature="F7" claim="B-001" />
public sealed class DuplicateRecordNumberRule : ISpechtRule
{
    /// <inheritdoc />
    public string Id => "SPEC092";

    /// <inheritdoc />
    /// <implements epic="0101" feature="F7" claim="B-001" />
    /// <implements epic="0101" feature="F7" claim="B-002" />
    /// <implements epic="0101" feature="F7" claim="B-003" />
    /// <implements epic="0101" feature="F7" claim="B-004" />
    /// <implements epic="0101" feature="F7" claim="B-005" />
    /// <implements epic="0101" feature="F7" claim="B-006" />
    /// <implements epic="0101" feature="F7" claim="B-007" />
    /// <implements epic="0101" feature="F7" claim="B-008" />
    /// <implements epic="0101" feature="F7" claim="B-010" />
    /// <implements epic="0101" feature="F7" claim="B-011" />
    /// <implements epic="0101" feature="F7" claim="B-012" />
    /// <implements epic="0101" feature="F7" claim="B-020" />
    /// <implements epic="0101" feature="F7" claim="B-023" />
    /// <implements epic="0101" feature="F7" claim="B-026" />
    /// <implements epic="0101" feature="F7" claim="B-027" />
    /// <implements epic="0101" feature="F7" claim="B-028" />
    public IEnumerable<SpechtFinding> Evaluate(SpechtModel model)
    {
        var structure = model.Schemas.Structure;
        foreach (var folder in model.RecordFolders)
        {
            var record = structure.Ids![folder.Type];
            var pattern = SpechtDiscovery.Pattern(structure.RecordFolders!.File).Replace(
                Regex.Escape(SpechtIdRecord.IdPlaceholder),
                "(" + Regex.Escape(record.Head(null)) + "(?:" + record.Id + "))",
                StringComparison.Ordinal);
            var groups = folder.Files
                .Select(path => (Path: path, Number: Regex.Match(path[(path.LastIndexOf('/') + 1)..], pattern, RegexOptions.CultureInvariant).Groups[1]))
                .Where(static claim => claim.Number.Success)
                .GroupBy(static claim => claim.Number.Value, static claim => claim.Path, StringComparer.Ordinal)
                .Where(static group => group.Skip(1).Any());

            foreach (var group in groups)
            {
                var paths = group.Order(StringComparer.Ordinal).ToList();
                var named = string.Join(", ", paths);
                foreach (var path in paths)
                {
                    yield return new SpechtFinding(
                        path,
                        0,
                        group.Key,
                        $"record number '{group.Key}' is claimed by {paths.Count} files ({named}) - a number names one record in its folder")
                    {
                        Expected = new JsonObject
                        {
                            ["grammar"] = record.Grammar(null),
                            ["value"] = group.Key,
                            ["firstDeclaration"] = paths[0],
                        },
                    };
                }
            }
        }
    }
}

using System.Globalization;
using System.Text;
using Specht.Manifest;
using Specht.Resources;

namespace Specht.Tree;

/// <summary>
/// Generates the clean specification tree a benchmark measures over, in memory (<c>0109-F1</c> B-015, B-016; decisions 0004
/// and 0005).
/// </summary>
/// <param name="resources">The engine's embedded resources, holding the shipped default manifest.</param>
/// <param name="parser">The manifest parser that names the frontmatter schemas and resolves the pinned version.</param>
/// <implements epic="0109" feature="F1" claim="B-016" />
public sealed class SpechtTreeGenerator(SpechtResources resources, SpechtManifestParser parser)
{
    /// <summary>Generates the tree that holds <paramref name="specifications"/> specifications.</summary>
    /// <param name="specifications">How many specifications the tree holds.</param>
    /// <returns>
    /// The shipped default manifest, the pinned version's three frontmatter schemas under the manifest's names, the
    /// test file, the work-item sequence file when the manifest names one, then each specification and its Gherkin file in
    /// index order; the same files with the same contents for the same size.
    /// </returns>
    /// <implements epic="0109" feature="F1" claim="B-015" />
    /// <implements epic="0109" feature="F1" claim="B-016" />
    public SpechtTree Generate(int specifications)
    {
        var structure = parser.Parse(resources.DefaultManifest);
        var version = parser.PinnedVersion(structure);
        var names = structure.FrontmatterSchemas;
        var schema = SpechtManifestStore.FrontmatterSchemaFolder + "/";

        List<SpechtTreeFile> files =
        [
            new(SpechtManifestStore.RelativePath, resources.DefaultManifestBytes.ToArray()),
            Text(schema + names["feature"], version.FeatureSchema),
            Text(schema + names["task"], version.ItemSchema),
            Text(schema + names["epic"], version.EpicSchema),
            Text(TestFile, Tests()),
        ];

        if (structure.WorkItems?.Sequence is { } sequence)
        {
            files.Add(Text(sequence, LastId + "\n"));
        }

        for (var index = 1; index <= specifications; index++)
        {
            var number = index.ToString("D4", CultureInfo.InvariantCulture);
            var directory = $"features/feature-{number}/.spec/";

            files.Add(Text(directory + "README.md", Specification(index, number)));
            files.Add(Text(directory + $"feature-{number}.feature", Scenarios(number)));
        }

        return new SpechtTree(files);
    }

    /// <implements epic="0109" feature="F1" claim="B-016" />
    private static SpechtTreeFile Text(string relativePath, string text) => new(relativePath, Utf8.GetBytes(text));

    /// <implements epic="0109" feature="F1" claim="B-016" />
    private static string Specification(int index, string number)
    {
        var claims = Enumerable.Range(1, Claims).Select(Claim).ToList();

        string[] lines =
        [
            "---",
            $"title: \"Specification: Generated feature {number}\"",
            $"description: \"Specification {number} of a generated benchmark tree\"",
            "type: feature",
            $"id: \"F{index.ToString(CultureInfo.InvariantCulture)}\"",
            $"epic: \"{Epic}\"",
            "spec_status: approved",
            "status: done",
            "priority: med",
            "value: 0",
            "risk: 0",
            "rank: 0",
            "scored_by: null",
            "scored_on: null",
            "domain: \"Benchmarking\"",
            "author: \"spec-author\"",
            "milestone: null",
            "children: []",
            "depends_on: []",
            "blocks: []",
            "spikes: []",
            $"created: \"{Date}\"",
            $"updated: \"{Date}\"",
            "github_issue: null",
            "synced_at: null",
            "---",
            string.Empty,
            $"# Specification: Generated feature {number}",
            string.Empty,
            "## 1. Business Goal",
            string.Empty,
            $"Generated feature {number} removes one failure state for the operator.",
            string.Empty,
            "## 2. User Needs",
            string.Empty,
            "| # | Persona | Need | Pain Point Today |",
            "| - | ------- | ---- | ---------------- |",
            "| 1 | Operator | An output for every input | Has none |",
            string.Empty,
            "## 3. Acceptance Criteria",
            string.Empty,
            "| ID | Claim | Source | Status |",
            "| -- | ----- | ------ | ------ |",
            .. claims.Select(static claim => $"| B-{claim} | Given input {claim}, this Feature produces output {claim}. | generated | Active |"),
            string.Empty,
            "## 4. Constraints",
            string.Empty,
            "| ID | Constraint | Rules Out |",
            "| -- | ---------- | --------- |",
            "| C-1 | An output is a function of its input alone. | An output that reads a clock |",
            string.Empty,
            "## 5. Out of Scope",
            string.Empty,
            "| # | Item | Exclusion Reason |",
            "| - | ---- | ---------------- |",
            "| 1 | Any other input | Owned by a sibling Feature |",
            string.Empty,
            "## 6. Concern Separation",
            string.Empty,
            "| # | Concern | Classification |",
            "| - | ------- | -------------- |",
            "| 1 | Producing an output | Business |",
            string.Empty,
            "## 7. Technical Design",
            string.Empty,
            "One function maps an input to its output.",
            string.Empty,
            "## 8. Testing Strategy",
            string.Empty,
            "Each claim has one scenario and one test.",
            string.Empty,
            "## 9. Traceability Matrix",
            string.Empty,
            "| Claim ID | Scenario | Test | Status |",
            "| -------- | -------- | ---- | ------ |",
            .. claims.Select(static claim => $"| B-{claim} | Input {claim} produces output {claim} | `GeneratedTests.Input{claim}` | Covered |"),
            string.Empty,
            "## 10. Lessons / Spec Deltas",
            string.Empty,
            "None.",
            string.Empty,
            "## 11. Open Questions",
            string.Empty,
            "None.",
            string.Empty,
            "## 12. Sign-off",
            string.Empty,
            "| Section | Status | Reviewer | Note |",
            "| ------- | ------ | -------- | ---- |",
            "| 1-5 | \U0001F7E2 | spec-reviewer | Approved. |",
            string.Empty,
            "## Tasks",
            string.Empty,
            "None.",
            string.Empty,
            "## Scoring",
            string.Empty,
            "| Field | Value | Basis |",
            "| ----- | ----- | ----- |",
            "| value | 0 | Not yet scored |",
            "| risk | 0 | Not yet scored |",
            string.Empty,
        ];

        return string.Join('\n', lines);
    }

    /// <implements epic="0109" feature="F1" claim="B-016" />
    private static string Scenarios(string number)
    {
        string[] lines =
        [
            $"Feature: Generated feature {number}",
            .. Enumerable.Range(1, Claims).Select(Claim).SelectMany(static claim => new[]
            {
                string.Empty,
                $"  @B-{claim}",
                $"  Scenario: Input {claim} produces output {claim}",
                $"    Given input {claim}",
                "    When this Feature runs",
                $"    Then it produces output {claim}",
            }),
            string.Empty,
        ];

        return string.Join('\n', lines);
    }

    /// <implements epic="0109" feature="F1" claim="B-016" />
    private static string Tests()
    {
        string[] lines =
        [
            "public class GeneratedTests",
            "{",
            .. Enumerable.Range(1, Claims).Select(Claim).Select(static claim => $"    public void Input{claim}() {{ }}"),
            "}",
            string.Empty,
        ];

        return string.Join('\n', lines);
    }

    /// <implements epic="0109" feature="F1" claim="B-016" />
    private static string Claim(int claim) => claim.ToString("D3", CultureInfo.InvariantCulture);

    private const int Claims = 3;
    private const string Epic = "0001";
    private const string LastId = "0000";
    private const string Date = "2026-01-01";
    private const string TestFile = "test/GeneratedTests.cs";

    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);
}

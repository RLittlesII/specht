namespace Specht.Tests.Rules.DuplicateIds;

/// <summary>
/// The text of each specification, written in turn to <c>src/a/.spec/README.md</c> and <c>src/b/.spec/README.md</c>, and
/// each duplicate-id finding the check should report under schema <c>0.5.0</c>, as
/// <c>severity rule path(line) [id] message grammar=… first=…</c> (<c>0101-F6</c> B-001 to B-007, B-009 to B-012, B-015;
/// § 7, item <c>0468</c>): a constraint id and an open-question id declared twice; one id on three rows; a withdrawn row's
/// id taken again; an id cited outside a first cell; repeated first cells that are no id; one id in two specifications;
/// sections holding no table; every id declared once; and ids that differ only by leading zeros.
/// </summary>
public sealed class DuplicateRowIdTables : TheoryData<string[], string[]>
{
    /// <summary>Initializes one row per case of § 7's table that one specification tree states.</summary>
    public DuplicateRowIdTables()
    {
        var doubledConstraint = Specification(Constraints("C-1", "C-2", "C-2"), Questions("OQ-1"));
        Add([doubledConstraint], [Finding(doubledConstraint, "C-2", 2)]);

        var doubledQuestion = Specification(Constraints("C-1"), Questions("OQ-1", "OQ-2", "OQ-2"));
        Add([doubledQuestion], [Finding(doubledQuestion, "OQ-2", 2)]);

        var tripled = Specification(Constraints("C-1", "C-1", "C-1"), Questions("OQ-1"));
        Add([tripled], [Finding(tripled, "C-1", 2), Finding(tripled, "C-1", 3)]);

        var withdrawn = Specification(
            ConstraintHeader + "| C-1 | Must hold. | Nothing |\n| C-2 | Withdrawn 2026-12-01: was slow. | Nothing |\n| C-2 | Must be fast. | Slow things |\n",
            Questions("OQ-1"));
        Add([withdrawn], [Finding(withdrawn, "C-2", 2)]);

        Add(
            [
                Specification(
                    ConstraintHeader + "| C-1 | Must hold. | Nothing |\n| C-2 | Holds with C-1. | C-1 alone |\n\nC-1 is cited here, outside the table.\n",
                    Questions("OQ-1")),
            ],
            []);

        Add([Specification(Constraints("3", "3", "", ""), Questions("OQ-1"))], []);
        Add([Specification(Constraints("C-1"), Questions("OQ-1")), Specification(Constraints("C-1"), Questions("OQ-1"))], []);
        Add([Specification("Prose, and no table.\n", Questions("OQ-1"))], []);
        Add([Specification(Constraints("C-1"), "Prose, and no table.\n")], []);
        Add([Specification(Constraints("C-1", "C-2", "C-3"), Questions("OQ-1", "OQ-2"))], []);
        Add([Specification(Constraints("C-1", "C-01"), Questions("OQ-1"))], []);
    }

    /// <summary>The path the first specification of a row is written to.</summary>
    public const string FirstPath = "src/a/.spec/README.md";

    private static string Specification(string constraints, string openQuestions) =>
        "---\nid: F1\n---\n\n# Specification: F1\n\n"
        + "## 3. Acceptance Criteria\n\n| ID | Claim | Source | Status |\n| -- | ----- | ------ | ------ |\n| B-001 | It holds. | brd | Active |\n\n"
        + $"## 4. Constraints\n\n{constraints}\n"
        + $"## 11. Open Questions\n\n{openQuestions}";

    private static string Constraints(params string[] ids) =>
        ConstraintHeader + string.Concat(ids.Select(static id => $"| {id} | Must hold. | Nothing |\n"));

    private static string Questions(params string[] ids) =>
        "| ID | Question | Blocks | Resolution |\n| -- | -------- | ------ | ---------- |\n"
        + string.Concat(ids.Select(static id => $"| {id} | Which? | Nothing | Open |\n"));

    private static string Finding(string specification, string id, int occurrence)
    {
        var constraint = id.StartsWith("C-", StringComparison.Ordinal);
        var (rule, noun, reference, grammar) = constraint
            ? ("SPEC3003", "constraint", "§ 4", ConstraintGrammar)
            : ("SPEC3004", "open question", "§ 11", QuestionGrammar);
        var first = Line(specification, id, 1);

        return $"Error {rule} {FirstPath}({Line(specification, id, occurrence)}) [{id}] "
            + $"{noun} '{id}' is declared twice in {reference} (also at line {first}) grammar={grammar} first={first}";
    }

    private static int Line(string specification, string id, int occurrence) =>
        specification.Split('\n')
            .Select(static (text, index) => (Text: text, Line: index + 1))
            .Where(line => line.Text.StartsWith($"| {id} |", StringComparison.Ordinal))
            .ElementAt(occurrence - 1)
            .Line;

    private const string ConstraintHeader = "| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n";

    private const string ConstraintGrammar = "^C-(?:[0-9]+|[0-9a-hjkmnp-tv-z]{6}|[0-9a-hjkmnp-tv-z]{13})$";

    private const string QuestionGrammar = "^OQ-(?:[0-9]+|[0-9a-hjkmnp-tv-z]{6}|[0-9a-hjkmnp-tv-z]{13})$";
}

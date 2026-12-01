namespace Specht.Tests.Facts;

/// <summary>
/// A pin, a shipped <c>sections</c> entry and the entries the manifest lists in its place, the manifest's <c>roles</c>,
/// the member read, the section titles the specification carries in document order, and the lines of the rows that
/// member gives (<c>0132-F2</c> B-016, C-7, decision 0004; <c>0001-F5</c> B-102). From <c>0.5.0</c> the constraints and
/// open questions are read under the heading the <c>constraints</c> and <c>openQuestions</c> roles name, the default one
/// included, and not under an entry that only carries the section's number; the out-of-scope and lessons-and-deltas
/// sections are still read by their number. Below <c>0.5.0</c> the constraints are read by their number even where
/// <c>roles</c> holds a <c>constraints</c> name the pin does not read (B-072). Each title in the specification carries one
/// row, at line 24 for the first title and ten lines on for each after it.
/// </summary>
public sealed class FactsRoleSections : TheoryData<string, string, string[], string, string, string[], int[]>
{
    public FactsRoleSections()
    {
        Add("0.5.0", "4. Constraints", ["4. Constraints"], "{}", "constraints", ["4. Constraints"], [24]);
        Add("0.5.0", "11. Open Questions", ["11. Open Questions"], "{}", "openQuestions", ["11. Open Questions"], [24]);
        Add("0.5.0", "4. Constraints", ["Limits"], """{"constraints":"Limits"}""", "constraints", ["4. Constraints", "Limits"], [34]);
        Add("0.5.0", "11. Open Questions", ["Questions"], """{"openQuestions":"Questions"}""", "openQuestions", ["11. Open Questions", "Questions"], [34]);
        Add("0.5.0", "4. Constraints", ["4. Limits", "Limits"], """{"constraints":"Limits"}""", "constraints", ["4. Limits", "Limits"], [34]);
        Add(
            "0.5.0",
            "11. Open Questions",
            ["11. Questions", "Questions"],
            """{"openQuestions":"Questions"}""",
            "openQuestions",
            ["11. Questions", "Questions"],
            [34]);
        Add("0.5.0", "5. Out of Scope", ["5. Exclusions"], "{}", "outOfScope", ["5. Out of Scope", "5. Exclusions"], [34]);
        Add("0.5.0", "10. Lessons / Spec Deltas", ["10. Changes"], "{}", "deltas", ["10. Lessons / Spec Deltas", "10. Changes"], [34]);
        Add("0.4.0", "4. Constraints", ["4. Limits", "Limits"], """{"constraints":"Limits"}""", "constraints", ["4. Limits", "Limits"], [24]);
    }
}

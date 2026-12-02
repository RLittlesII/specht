namespace Specht.Tests.Rules.RecordNumbers;

/// <summary>
/// Each tree of <c>0101-F7</c> § 3 that one set of files states, and the <c>SPEC3005</c> findings it gives under
/// <c>0.5.0</c> (B-001 to B-010, B-012 to B-021, B-023, B-026 to B-028; § 7, item <c>0469</c>): the manifest members
/// beside the pin, the root-relative files, and each finding as
/// <c>severity id file(line) [identifier] message grammar= value= first=</c>, in report order. A file whose name ends
/// in <c>README.md</c>, <c>spec.md</c> or <c>specification.md</c> is a specification; every other file is a record.
/// </summary>
public sealed class ClaimedRecordNumbers : TheoryData<string, string[], string[]>
{
    /// <summary>Initializes one row per tree.</summary>
    public ClaimedRecordNumbers()
    {
        Add("{}", [Spec, $"{Decisions}/0003-first-call.md", $"{Decisions}/0003-second-call.md"],
            Findings(Decision, "0003", $"{Decisions}/0003-first-call.md", $"{Decisions}/0003-second-call.md"));
        Add("{}", [Spec, $"{Decisions}/0001-x.md", $"{Decisions}/0003-c.md", $"{Decisions}/0003-a.md", $"{Decisions}/0003-B.md"],
            Findings(Decision, "0003", $"{Decisions}/0003-B.md", $"{Decisions}/0003-a.md", $"{Decisions}/0003-c.md"));
        Add("{}", [Spec, $"{Decisions}/0001-x.md", $"{Decisions}/0002-x.md", $"{Decisions}/0003-x.md"], []);
        Add("{}", [Spec, $"{Decisions}/0001-x.md", "src/b/.spec/README.md", "src/b/.spec/decisions/0001-y.md"], []);
        Add("{}", [Spec, "src/a/.spec/adr/0001-x.md", "src/a/.spec/lessons/0001-y.md"], []);
        Add("{}", [Spec, "src/a/.spec/adr/0001-x.md", ".spec/adr/0001-y.md"], []);
        Add("{}", [Spec, ".spec/adr/0001-x.md", ".spec/lessons/0001-y.md"], []);
        string[] notRecords =
            ["README.md", ".gitkeep", "0003.md", "0003_second-call.md", "0003-second-call.txt", "00030-second-call.md", "draft-0003-second.md"];
        foreach (var name in notRecords)
        {
            Add("{}", [Spec, $"{Decisions}/0003-first-call.md", $"{Decisions}/{name}"], []);
        }

        Add("{}", [Spec, $"{Decisions}/0003-first-call.md", $"{Decisions}/old/0003-second-call.md"], []);
        Add("""{ "ids": { "decision": { "id": "[0-9]+" } } }""",
            [Spec, $"{Decisions}/3-first-call.md", $"{Decisions}/3-second-call.md", $"{Decisions}/0003-third-call.md"],
            Findings("^(?:[0-9]+)$", "3", $"{Decisions}/3-first-call.md", $"{Decisions}/3-second-call.md"));
        Add("{}", [Spec, $"{Decisions}/0001-x.md", $"{Decisions}/0003-x.md"], []);
        Add("{}", ["epics/0001-epic/F1-x/spec.md", "epics/0001-epic/F1-x/decisions/0003-first-call.md", "epics/0001-epic/F1-x/decisions/0003-second-call.md"],
            Findings(Decision, "0003", "epics/0001-epic/F1-x/decisions/0003-first-call.md", "epics/0001-epic/F1-x/decisions/0003-second-call.md"));
        Add("""
            { "layouts": [
              { "name": "epics", "glob": "epics/**/spec.md", "identity": { "epic": 1, "feature": 2 } },
              { "name": "features", "glob": "**/.spec/README.md" },
              { "name": "documentation", "glob": "docs/**/specification.md" } ] }
            """,
            ["docs/guide/specification.md", "docs/guide/decisions/0003-first-call.md", "docs/guide/decisions/0003-second-call.md"],
            Findings(Decision, "0003", "docs/guide/decisions/0003-first-call.md", "docs/guide/decisions/0003-second-call.md"));
        Add("{}", [Spec, "docs/adr/0003-first-call.md", "docs/adr/0003-second-call.md"], []);
        Add("""{ "exclusions": ["obj", "/.spec", "copies"] }""",
            ["copies/src/a/.spec/README.md", "copies/src/a/.spec/decisions/0003-first-call.md", "copies/src/a/.spec/decisions/0003-second-call.md"], []);
        Add("{}", [Spec, ".spec/adr/0003-first-call.md", ".spec/adr/0003-second-call.md"],
            Findings(AdrOrLesson, "0003", ".spec/adr/0003-first-call.md", ".spec/adr/0003-second-call.md"));
        Add("{}", [Spec, ".spec/lessons/0003-first-call.md", ".spec/lessons/0003-second-call.md"],
            Findings(AdrOrLesson, "0003", ".spec/lessons/0003-first-call.md", ".spec/lessons/0003-second-call.md"));
        Add("{}", [Spec, ".spec/adr/0001-x.md"], []);
        Add("{}", [Spec, "src/a/.spec/adr/0003-first-call.md", "src/a/.spec/adr/0003-second-call.md"],
            Findings(AdrOrLesson, "0003", "src/a/.spec/adr/0003-first-call.md", "src/a/.spec/adr/0003-second-call.md"));
        Add("{}", [Spec, "src/a/.spec/lessons/0003-first-call.md", "src/a/.spec/lessons/0003-second-call.md"],
            Findings(AdrOrLesson, "0003", "src/a/.spec/lessons/0003-first-call.md", "src/a/.spec/lessons/0003-second-call.md"));
        Add("{}", [Spec, $"{Decisions}/2024-10-01-review.md", $"{Decisions}/2024-11-05-review.md"],
            Findings(Decision, "2024", $"{Decisions}/2024-10-01-review.md", $"{Decisions}/2024-11-05-review.md"));
        Add("{}", [Spec, $"{Decisions}/0003-.md", $"{Decisions}/0003-first-call.md"],
            Findings(Decision, "0003", $"{Decisions}/0003-.md", $"{Decisions}/0003-first-call.md"));
        Add("""{ "recordFolders": ["decisions", "adr", "lessons", { "name": "rfcs", "type": "decision" }] }""",
            [Spec, "src/a/.spec/rfcs/0003-first-call.md", "src/a/.spec/rfcs/0003-second-call.md"],
            Findings(Decision, "0003", "src/a/.spec/rfcs/0003-first-call.md", "src/a/.spec/rfcs/0003-second-call.md"));
        Add("""{ "rootRecordFolders": [".spec/adr", ".spec/lessons", { "name": "docs/adr", "type": "adr" }] }""",
            [Spec, "docs/adr/0003-first-call.md", "docs/adr/0003-second-call.md"],
            Findings(AdrOrLesson, "0003", "docs/adr/0003-first-call.md", "docs/adr/0003-second-call.md"));
        Add("{}", [Spec, $"{Decisions}/7k2m9q-first-call.md", $"{Decisions}/7k2m9q-second-call.md"],
            Findings(Decision, "7k2m9q", $"{Decisions}/7k2m9q-first-call.md", $"{Decisions}/7k2m9q-second-call.md"));
        Add("{}", [Spec, $"{Decisions}/003-first-call.md", $"{Decisions}/003-second-call.md"], []);
        Add("{}", [Spec, $"{Decisions}/00030-first-call.md", $"{Decisions}/00030-second-call.md"], []);
        Add("""{ "ids": { "decision": { "id": "[0-9]{3}" } } }""", [Spec, $"{Decisions}/003-first-call.md", $"{Decisions}/003-second-call.md"],
            Findings("^(?:[0-9]{3})$", "003", $"{Decisions}/003-first-call.md", $"{Decisions}/003-second-call.md"));
        Add("""{ "recordFile": "{id}-*.txt" }""", [Spec, $"{Decisions}/0003-first-call.txt", $"{Decisions}/0003-second-call.txt"],
            Findings(Decision, "0003", $"{Decisions}/0003-first-call.txt", $"{Decisions}/0003-second-call.txt"));
    }

    private static string[] Findings(string grammar, string number, params string[] claimants)
    {
        var message =
            $"record number '{number}' is claimed by {claimants.Length} files ({string.Join(", ", claimants)}) - a number names one record in its folder";
        return [.. claimants.Select(path => $"Error SPEC3005 {path}(0) [{number}] {message} grammar={grammar} value={number} first={claimants[0]}")];
    }

    private const string Spec = "src/a/.spec/README.md";

    private const string Decisions = "src/a/.spec/decisions";

    private const string Decision = "^(?:[0-9]{4}|[0-9a-hjkmnp-tv-z]{6}|[0-9a-hjkmnp-tv-z]{13})$";

    private const string AdrOrLesson = "^(?:[0-9]{4}|[0-9a-hjkmnp-tv-z]{8}|[0-9a-hjkmnp-tv-z]{13})$";
}

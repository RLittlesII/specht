using Specht.Tests.Shared;

namespace Specht.Tests.Rules.WorkItemIds;

/// <summary>
/// The manifest members a tree adds to a <c>0.5.0</c> pin, the root-relative path and text of each file it holds, and each
/// claimed-twice finding the check should report, as <c>severity rule path(line) [id] message grammar=… value=… first=…</c>
/// (<c>0101-F8</c> B-001 to B-009, B-027, B-033, § 5 row 13; § 7, item <c>0472</c>): an id two work items claim in one folder
/// and in two; three claimants named in ordinal path order; ids each claimed once; a copy under an excluded folder; a work
/// item and an epic sharing an id, with and without the epic grammar, and under one that matches only part of the epic's id;
/// two epics alone; ids that differ only by leading zeros; and a manifest that declares no work-item files.
/// </summary>
public sealed class ClaimedTwiceTrees : TheoryData<string, string[], string[], string[]>
{
    /// <summary>Initializes one row per case of § 7's testability table that one tree states.</summary>
    public ClaimedTwiceTrees()
    {
        string[] oneFolder = [".issue/0118-detect-an-id.yml", ".issue/0118-run-ci.yml"];
        Add(WorkItems, oneFolder, Texts(oneFolder), [.. oneFolder.Select(path => Finding("0118", path, 0, oneFolder, FourDigits))]);

        string[] twoFolders = ["a/.issue/0118-detect-an-id.yml", "b/.issue/0118-run-ci.yml"];
        Add(WorkItems, twoFolders, Texts(twoFolders), [.. twoFolders.Select(path => Finding("0118", path, 0, twoFolders, FourDigits))]);

        string[] threeFolders = ["c/.issue/0118-c.yml", "a/.issue/0118-a.yml", "b/.issue/0118-b.yml"];
        string[] ordered = ["a/.issue/0118-a.yml", "b/.issue/0118-b.yml", "c/.issue/0118-c.yml"];
        Add(WorkItems, threeFolders, Texts(threeFolders), [.. ordered.Select(path => Finding("0118", path, 0, ordered, FourDigits))]);

        string[] claimedOnce = [".issue/0117-a.yml", ".issue/0118-b.yml", ".issue/0119-c.yml"];
        Add(WorkItems, claimedOnce, Texts(claimedOnce), []);

        string[] excludedCopy = [".issue/0118-a.yml", "obj/.issue/0118-a.yml"];
        Add(WorkItems, excludedCopy, Texts(excludedCopy), []);

        string[] workItemAndEpic = [".issue/0101-x.yml", "epics/0101-e/epic.md"];
        string[] workItemAndEpicTexts = ["", Epic("0101")];
        Add(
            WithEpicGrammar,
            workItemAndEpic,
            workItemAndEpicTexts,
            [Finding("0101", workItemAndEpic[0], 0, workItemAndEpic, FourDigits), Finding("0101", workItemAndEpic[1], 2, workItemAndEpic, FourDigits)]);
        Add(WorkItems, workItemAndEpic, workItemAndEpicTexts, []);
        Add(
            new WorkItemManifestFixture().WithSchemaVersion(null).WithWorkItemGrammar(FourDigits).WithEpicGrammar("[0-9]{3}"),
            workItemAndEpic,
            workItemAndEpicTexts,
            []);

        Add(WithEpicGrammar, ["epics/0101-a/epic.md", "epics/0101-b/epic.md", ".issue/0102-x.yml"], [Epic("0101"), Epic("0101"), ""], []);

        string[] leadingZeros = [".issue/118-a.yml", ".issue/0118-b.yml"];
        Add("""{ "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d+" }""", leadingZeros, Texts(leadingZeros), []);

        string[] undeclared = [".issue/0118-a.yml", ".issue/0118-b.yml"];
        Add("{}", undeclared, Texts(undeclared), []);
    }

    /// <summary>The members that declare work-item files under <c>.issue/</c> and a four-digit grammar.</summary>
    public const string WorkItems = """{ "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d{4}" }""";

    private static string[] Texts(string[] paths) => [.. paths.Select(static _ => string.Empty)];

    private static string Epic(string id) => $"---\nid: \"{id}\"\ntype: epic\n---\n\n# Epic\n";

    private static string Finding(string id, string path, int line, string[] paths, string grammar) =>
        $"Error SPEC5005 {path}({line}) [{id}] work-item id '{id}' is claimed by {paths.Length} files ({string.Join(", ", paths)}) - an id names one item "
        + $"grammar={grammar} value={id} first={paths[0]}";

    private const string WithEpicGrammar =
        """{ "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d{4}", "identifiers": { "epic": "^[0-9]{4}$" } }""";

    private const string FourDigits = @"\d{4}";
}

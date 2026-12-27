using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest, the <c>item</c> record's head, the tree's files, each as its path, a bar and its text, and the
/// digits its work items and epics hold (<c>0001-F19</c> B-100, B-101; A-11, A-13; § 7): both kinds in every folder; heads in any
/// letter case, another head left out and an epic's id read whole; ids with a letter, a hyphen, no digit or a digit outside ASCII,
/// which count for nothing; a file whose name holds no id and epics with no matching frontmatter <c>id</c>; no epic grammar
/// declared; the manifest's exclusions, the root <c>.spec/</c> among them; and one kind or neither in the tree.
/// </summary>
public sealed class SharedNumbers : TheoryData<string, string, string[], string[]>
{
    /// <summary>Initializes one row per kind of tree.</summary>
    public SharedNumbers()
    {
        const string FourDigits = "[0-9]{4}";
        const string EpicGrammar = "^[0-9]{4}$";

        foreach (var (grammar, epicGrammar, head, items, epics, others, expected) in new (string, string?, string, string[], string[], string[], string[])[]
        {
            (FourDigits, EpicGrammar, string.Empty, [".issue/0007-title.yml", "src/area/.issue/0497-title.yml"], ["0500"], [], ["0007", "0497", "0500"]),
            (
                "[A-Za-z]+-[0-9]{4}",
                EpicGrammar,
                "ITEM-",
                [".issue/ITEM-0497-title.yml", ".issue/item-0498-title.yml", ".issue/TASK-0600-title.yml"],
                ["0500"],
                [],
                ["0497", "0498", "0500"]),
            (
                "[^.]+",
                "^.+$",
                string.Empty,
                [".issue/0497.yml", ".issue/0001-x.yml", ".issue/0600a.yml", ".issue/\u0660\u0667\u0660\u0660.yml"],
                ["0500", "0800-x", "E0900"],
                [],
                ["0497", "0500"]),
            ("ITEM-[0-9]*", EpicGrammar, "ITEM-", [".issue/ITEM-0497-title.yml", ".issue/ITEM-title.yml"], [], [], ["0497"]),
            (
                FourDigits,
                EpicGrammar,
                string.Empty,
                [".issue/0497-title.yml", ".issue/notes.yml"],
                ["0500", "06000"],
                ["repo/epics/none/epic.md|---\ntype: epic\n---\n", "repo/epics/bare/epic.md|# Epic 0700\n"],
                ["0497", "0500"]),
            (FourDigits, null, string.Empty, [".issue/0497-title.yml"], ["0500"], [], ["0497"]),
            (
                FourDigits,
                EpicGrammar,
                string.Empty,
                [".issue/0497-title.yml", "skipped/.issue/0600-title.yml", ".spec/.issue/0601-title.yml"],
                ["0500"],
                ["repo/epics/skipped/epic.md|---\nid: \"0700\"\n---\n"],
                ["0497", "0500"]),
            (FourDigits, EpicGrammar, string.Empty, [], ["0500"], [], ["0500"]),
            (FourDigits, EpicGrammar, string.Empty, [".issue/0497-title.yml"], [], [], ["0497"]),
            (FourDigits, EpicGrammar, string.Empty, [], [], [], []),
        })
        {
            Add(
                new WorkItemManifestFixture()
                    .WithWorkItemGrammar(grammar)
                    .WithEpicGrammar(epicGrammar)
                    .WithEpicFiles("epics/**/epic.md")
                    .WithExclusions("skipped", "/.spec"),
                head,
                [
                    .. items.Select(static path => $"repo/{path}|title: Held\n"),
                    .. epics.Select(static id => $"repo/epics/{id}-epic/epic.md|---\nid: \"{id}\"\n---\n"),
                    .. others,
                ],
                expected);
        }
    }
}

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
        Add(
            Manifest("[0-9]{4}"),
            string.Empty,
            [Item(".issue/0007-title.yml"), Item("src/area/.issue/0497-title.yml"), Epic("0500")],
            ["0007", "0497", "0500"]);
        Add(
            Manifest("[A-Za-z]+-[0-9]{4}"),
            "ITEM-",
            [Item(".issue/ITEM-0497-title.yml"), Item(".issue/item-0498-title.yml"), Item(".issue/TASK-0600-title.yml"), Epic("0500")],
            ["0497", "0498", "0500"]);
        Add(
            Manifest("[^.]+", "^.+$"),
            string.Empty,
            [
                Item(".issue/0497.yml"),
                Item(".issue/0001-x.yml"),
                Item(".issue/0600a.yml"),
                Item(".issue/\u0660\u0667\u0660\u0660.yml"),
                Epic("0500"),
                Epic("0800-x"),
                Epic("E0900"),
            ],
            ["0497", "0500"]);
        Add(Manifest("ITEM-[0-9]*"), "ITEM-", [Item(".issue/ITEM-0497-title.yml"), Item(".issue/ITEM-title.yml")], ["0497"]);
        Add(
            Manifest("[0-9]{4}"),
            string.Empty,
            [
                Item(".issue/0497-title.yml"),
                Item(".issue/notes.yml"),
                Epic("0500"),
                Epic("06000"),
                "repo/epics/none/epic.md|---\ntype: epic\n---\n",
                "repo/epics/bare/epic.md|# Epic 0700\n",
            ],
            ["0497", "0500"]);
        Add(Manifest("[0-9]{4}", null), string.Empty, [Item(".issue/0497-title.yml"), Epic("0500")], ["0497"]);
        Add(
            Manifest("[0-9]{4}"),
            string.Empty,
            [
                Item(".issue/0497-title.yml"),
                Item("skipped/.issue/0600-title.yml"),
                Item(".spec/.issue/0601-title.yml"),
                Epic("0500"),
                "repo/epics/skipped/epic.md|---\nid: \"0700\"\n---\n",
            ],
            ["0497", "0500"]);
        Add(Manifest("[0-9]{4}"), string.Empty, [Epic("0500")], ["0500"]);
        Add(Manifest("[0-9]{4}"), string.Empty, [Item(".issue/0497-title.yml")], ["0497"]);
        Add(Manifest("[0-9]{4}"), string.Empty, [], []);
    }

    private static string Manifest(string grammar, string? epic = "^[0-9]{4}$") =>
        $$"""
        {
          "schemaVersion": "0.5.1",
          {{(epic is null ? string.Empty : $$"""
            "identifiers": { "epic": "{{epic}}" },
            """)}}
          "exclusions": ["skipped", "/.spec"],
          "epicFiles": ["epics/**/epic.md"],
          "workItemFiles": ["**/.issue/*.yml"],
          "workItemGrammar": "{{grammar}}"
        }
        """;

    private static string Item(string path) => $"repo/{path}|title: Held\n";

    private static string Epic(string id) => $"repo/epics/{id}-epic/epic.md|---\nid: \"{id}\"\n---\n";
}

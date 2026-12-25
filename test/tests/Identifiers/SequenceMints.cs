namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest pinned to schema <c>0.5.1</c> that opts a type in to <c>sequence</c>, the type, the files beside it in the clone,
/// each as its path, a bar and its text, the id minted and the number then reserved (<c>0001-F19</c> B-010, B-082 to B-084,
/// B-087 to B-090; C-4, C-24): the first number, the tree's highest, a greater reserved one, a record with a head and a width of
/// its own, and a lesson, which reads neither the ADRs nor their state. An <c>item</c> takes the number above the highest work
/// item and epic together (B-100, B-101; A-13, C-27), whichever holds it, or above a greater reserved one, and reads neither the
/// ADRs' state nor the file <c>workItemSequence</c> names. An ADR mints beside an <c>item</c> record that opts nothing in and
/// declares no work-item files, beside one that is opted in, and beside one whose ids <c>workItemGrammar</c> does not read
/// (B-128, B-130, B-131). An <c>item</c> goes past 9999 where the grammar reads five digits, above a work item and above a number
/// a refused request left reserved (B-131, B-132).
/// </summary>
public sealed class SequenceMints : TheoryData<string, string, string[], string, string>
{
    /// <summary>Initializes one row per source of the number.</summary>
    public SequenceMints()
    {
        const string Adr = """{ "schemaVersion": "0.5.1", "ids": { "adr": { "mint": { "strategy": "sequence" } } } }""";
        const string Lesson = """{ "schemaVersion": "0.5.1", "ids": { "lesson": { "mint": { "strategy": "sequence" } } } }""";
        const string Headed = """
            {
              "schemaVersion": "0.5.1",
              "ids": {
                "adr": {
                  "plain": "ADR-{id}",
                  "id": "[0-9]{6}",
                  "mint": { "strategy": "sequence", "sequence": { "start": 100, "width": 6 } }
                }
              }
            }
            """;
        const string Held = "repo/.spec/adr/0037-title.md|# Held\n";
        const string Reserved = "repo/.git/specht/sequence/adr|40\n";

        Add(Adr, "adr", [], "0001", "1");
        Add(Adr, "adr", [Held], "0038", "38");
        Add(Adr, "adr", [Reserved], "0041", "41");
        Add(Adr, "adr", [Held, Reserved], "0041", "41");
        Add(Adr, "adr", ["repo/.spec/adr/0050-title.md|# Held\n", Reserved], "0051", "51");
        Add(Headed, "adr", [], "ADR-000100", "100");
        Add(Headed, "adr", ["repo/.spec/adr/ADR-000137-title.md|# Held\n"], "ADR-000138", "138");
        Add(Lesson, "lesson", [Held, Reserved, "repo/.spec/lessons/0007-title.md|# Held\n"], "0008", "8");

        const string Item = """
            {
              "schemaVersion": "0.5.1",
              "identifiers": { "epic": "^[0-9]{4}$" },
              "workItemFiles": ["**/.issue/*.yml"],
              "workItemGrammar": "[0-9]{4}",
              "workItemSequence": ".issue/.sequence",
              "ids": { "item": { "plain": "{id}", "id": "[0-9]{4}", "mint": { "strategy": "sequence" } }, "adr": { "mint": { "strategy": "sequence" } } }
            }
            """;
        const string HeadedItem = """
            {
              "schemaVersion": "0.5.1",
              "identifiers": { "epic": "^[0-9]{4}$" },
              "workItemFiles": ["**/.issue/*.yml"],
              "workItemGrammar": "ITEM-[0-9]{6}",
              "ids": {
                "item": { "plain": "ITEM-{id}", "id": "[0-9]{6}", "mint": { "strategy": "sequence", "sequence": { "width": 6 } } }
              }
            }
            """;
        const string UnmintedItem = """
            {
              "schemaVersion": "0.5.1",
              "ids": { "item": { "plain": "{id}", "id": "[0-9]{4}" }, "adr": { "mint": { "strategy": "sequence" } } }
            }
            """;
        const string UnreadItem = """
            {
              "schemaVersion": "0.5.1",
              "workItemFiles": ["**/.issue/*.yml"],
              "workItemGrammar": "[0-9]{4}",
              "ids": { "item": { "plain": "WI-{id}", "id": "[0-9]{4}", "mint": { "strategy": "sequence" } }, "adr": { "mint": { "strategy": "sequence" } } }
            }
            """;
        const string WideItem = """
            {
              "schemaVersion": "0.5.1",
              "workItemFiles": ["**/.issue/*.yml"],
              "workItemGrammar": "[0-9]{4,}",
              "ids": { "item": { "plain": "{id}", "id": "[0-9]+", "mint": { "strategy": "sequence" } } }
            }
            """;
        const string WorkItem = "repo/.issue/0497-title.yml|title: Held\n";
        const string LowEpic = "repo/epics/0324-epic/epic.md|---\nid: \"0324\"\n---\n";
        const string HighEpic = "repo/epics/0500-epic/epic.md|---\nid: \"0500\"\n---\n";

        Add(Item, "item", [], "0001", "1");
        Add(Item, "item", [WorkItem, HighEpic], "0501", "501");
        Add(Item, "item", [WorkItem, LowEpic], "0498", "498");
        Add(Item, "item", [WorkItem, HighEpic, "repo/.git/specht/sequence/item|510\n"], "0511", "511");
        Add(Item, "item", [WorkItem, "repo/.git/specht/sequence/adr|900\n", "repo/.issue/.sequence|0950\n"], "0498", "498");
        Add(HeadedItem, "item", ["repo/.issue/ITEM-000497-title.yml|title: Held\n", HighEpic], "ITEM-000501", "501");
        Add(HeadedItem, "item", ["repo/.issue/ITEM-000497-title.yml|title: Held\n", LowEpic], "ITEM-000498", "498");
        Add(UnmintedItem, "adr", [], "0001", "1");
        Add(Item, "adr", [WorkItem, HighEpic], "0001", "1");
        Add(UnreadItem, "adr", [WorkItem], "0001", "1");
        Add(WideItem, "item", ["repo/.issue/9999-title.yml|title: Held\n"], "10000", "10000");
        Add(WideItem, "item", ["repo/.git/specht/sequence/item|9999\n"], "10000", "10000");
    }
}

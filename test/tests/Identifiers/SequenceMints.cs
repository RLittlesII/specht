namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest pinned to schema <c>0.5.1</c> that opts a type in to <c>sequence</c>, the type, the files beside it in the clone,
/// each as its path, a bar and its text, the id minted and the number then reserved (<c>0001-F19</c> B-010, B-082 to B-084,
/// B-087 to B-090; C-4, C-24): the first number, the tree's highest, a greater reserved one, a record with a head and a width of
/// its own, and a lesson, which reads neither the ADRs nor their state.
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
    }
}

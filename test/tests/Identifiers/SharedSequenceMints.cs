using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest pinned to schema <c>0.5.1</c> that opts <c>epic</c> in to <c>sequence</c>, the type requested, the files beside it in
/// the clone, each as its path, a bar and its text, the id minted and the number then reserved for both types (<c>0001-F19</c>
/// B-119 to B-121, B-134, B-135; A-13, C-27; item <c>0513</c>). An <c>epic</c> takes the number above the highest work item, the
/// highest epic or a greater reserved one, with the head, <c>width</c> and <c>start</c> of its own record, as an <c>item</c>
/// does. An id of either type has the number whose digits alone follow either record's head, in any letter case, and the greater
/// where they follow both; an <c>item</c> record gives its head whether or not it opts in, and an absent one an empty head. With
/// no work-item files declared the epics alone count. An epic only a specification or a claim file set names counts for both
/// types. The epic grammar matches an epic as it is written or with letter case ignored, and an epic it matches neither way is
/// not counted. An <c>epic</c> goes past 9999 beside a work-item grammar of four digits.
/// </summary>
public sealed class SharedSequenceMints : TheoryData<string, string, string[], string, string>
{
    /// <summary>Initializes one row per source of the number.</summary>
    public SharedSequenceMints()
    {
        const string FourDigits = "^[0-9]{4}$";
        const string EitherHead = "(?:WI-)?[0-9]{4}";
        const string Six = """{ "strategy": "sequence", "sequence": { "start": 100, "width": 6 } }""";
        string epics = new WorkItemManifestFixture().WithEpicGrammar(FourDigits).WithEpic();
        string both = new WorkItemManifestFixture().WithEpicGrammar(FourDigits).WithItem().WithEpic();
        string headedEpics = new WorkItemManifestFixture()
            .WithEpicGrammar("^(?:E-[0-9]{6}|[0-9]{4})$")
            .WithItem()
            .WithEpic("E-{id}", Six);
        string headedItems = new WorkItemManifestFixture()
            .WithEpicGrammar(FourDigits)
            .WithWorkItemGrammar("WI-[0-9]{6}")
            .WithItem("WI-{id}", "[0-9]{6}", Six)
            .WithEpic();
        string undeclared = new WorkItemManifestFixture().WithNoWorkItemFiles().WithEpicGrammar(FourDigits).WithEpic();
        string claimFiles = new IdSettingsManifestFixture()
            .WithEntry("item", WorkItemManifestFixture.Sequence, "[0-9]{4}", "{id}")
            .WithEntry("epic", WorkItemManifestFixture.Sequence)
            .WithGrammar("epic", FourDigits)
            .WithWorkItemFiles("[0-9]{4}")
            .WithClaimFiles("F1", "0500");
        const string WorkItem = "repo/.issue/0497-title.yml|title: Held\n";
        const string LowEpic = "repo/epics/0324-epic/epic.md|---\nid: \"0324\"\n---\n";
        const string HighEpic = "repo/epics/0500-epic/epic.md|---\nid: \"0500\"\n---\n";
        const string HeadedEpic = "repo/epics/E-000500-epic/epic.md|---\nid: \"E-000500\"\n---\n";
        const string NamedEpic = "repo/features/one/.spec/README.md|---\nid: \"F1\"\nepic: \"0500\"\n---\n# Specification: F1\n";

        Add(epics, "epic", [WorkItem, LowEpic], "0498", "498");
        Add(epics, "epic", [WorkItem, HighEpic], "0501", "501");
        Add(both, "epic", [WorkItem, HighEpic, "repo/.git/specht/sequence/item|510\n"], "0511", "511");

        Add(headedEpics, "epic", [], "E-000100", "100");
        Add(headedEpics, "item", [], "0001", "1");
        Add(headedEpics, "epic", [WorkItem, HeadedEpic], "E-000501", "501");
        Add(headedEpics, "item", [WorkItem, HeadedEpic], "0501", "501");
        Add(headedEpics, "item", [WorkItem, HighEpic], "0501", "501");
        Add(headedItems, "epic", ["repo/.issue/WI-000600-title.yml|title: Held\n", HighEpic], "0601", "601");

        Add(
            new WorkItemManifestFixture().WithEpicGrammar(FourDigits).WithWorkItemGrammar(EitherHead).WithEpic(),
            "epic",
            ["repo/.issue/WI-0497-title.yml|title: Held\n", "repo/.issue/0007-title.yml|title: Held\n"],
            "0008",
            "8");
        Add(
            new WorkItemManifestFixture()
                .WithEpicGrammar(FourDigits)
                .WithWorkItemGrammar(EitherHead)
                .WithItem("WI-{id}", mint: null)
                .WithEpic(),
            "epic",
            ["repo/.issue/WI-0497-title.yml|title: Held\n", "repo/.issue/0600-title.yml|title: Held\n"],
            "0601",
            "601");

        foreach (var grammar in new[] { "^E[0-9]{4}$", "^[Ee][0-9]{4}$" })
        {
            Add(
                new WorkItemManifestFixture().WithEpicGrammar(grammar).WithEpic("E{id}"),
                "epic",
                [WorkItem, "repo/epics/e0498-epic/epic.md|---\nid: \"e0498\"\n---\n"],
                "E0499",
                "499");
        }

        Add(
            new WorkItemManifestFixture().WithEpicGrammar("^2[0-9]{4,}$").WithEpic("2{id}"),
            "epic",
            ["repo/epics/20600-epic/epic.md|---\nid: \"20600\"\n---\n"],
            "220601",
            "20601");

        Add(undeclared, "epic", [WorkItem, LowEpic], "0325", "325");
        Add(undeclared, "epic", [], "0001", "1");

        foreach (var type in new[] { "epic", "item" })
        {
            Add(both, type, [WorkItem, LowEpic, NamedEpic], "0501", "501");
            Add(claimFiles, type, [WorkItem, LowEpic], "0501", "501");
        }

        Add(
            headedEpics,
            "epic",
            [
                WorkItem,
                "repo/features/one/.spec/README.md|---\nid: \"F1\"\nepic: \"0900\"\n---\n# Specification: F1\n",
                "repo/features/two/.spec/README.md|---\nid: \"F2\"\nepic: \"E-9000000\"\n---\n# Specification: F2\n",
            ],
            "E-000901",
            "901");
        Add(
            new WorkItemManifestFixture().WithEpicGrammar("^[0-9]{4,}$").WithItem().WithEpic(),
            "epic",
            ["repo/.issue/9999-title.yml|title: Held\n"],
            "10000",
            "10000");
    }
}

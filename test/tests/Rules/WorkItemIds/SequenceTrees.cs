using System.Text.Json.Nodes;

namespace Specht.Tests.Rules.WorkItemIds;

/// <summary>
/// The manifest members a tree adds to a <c>0.5.0</c> pin, whether the manifest is written indented, the root-relative path
/// and text of each file the tree holds, and each sequence finding the check should report, as
/// <c>severity rule path(line) [id] message</c>, with its <c>Expected</c> as JSON (<c>0101-F8</c> B-005, B-007, B-017 to
/// B-026, B-028, B-030, B-033 to B-035; § 7, item <c>0473</c>): a missing sequence file on one line, indented, and named
/// through <c>./</c>; content that is not one id; content with white space around one id; a sequence file behind one, two
/// and differently written highest work items and behind an epic; an epic whose id is not a run of digits,
/// and one whose id the epic grammar matches only in part, left out; and the trees that report nothing.
/// </summary>
public sealed class SequenceTrees : TheoryData<string, bool, string[], string[], string[], string[]>
{
    /// <summary>Initializes one row per case of § 7's testability table that one tree states.</summary>
    public SequenceTrees()
    {
        string[] twoItems = [".issue/0117-a.yml", ".issue/0118-b.yml"];
        string[] twoTexts = ["", ""];
        string[] withSequence = [.. twoItems, Sequence];

        Add(Sequenced, false, twoItems, twoTexts, [Missing(1, Sequence)], [$$"""{ "workItemSequence": "{{Sequence}}" }"""]);
        Add(Sequenced, true, twoItems, twoTexts, [Missing(2, Sequence)], [$$"""{ "workItemSequence": "{{Sequence}}" }"""]);
        Add(
            """{ "workItemSequence": "./.issue/.sequence", "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d{4}" }""",
            false,
            twoItems,
            twoTexts,
            [Missing(1, "./.issue/.sequence")],
            ["""{ "workItemSequence": "./.issue/.sequence" }"""]);

        foreach (var content in new[] { "", " \n\t", "0116\n0117", "next" })
        {
            Add(Sequenced, false, withSequence, ["", "", content], [NotOneId(FourDigits)], [NotOneIdExpected]);
        }

        Add(Sequenced, false, withSequence, ["", "", " 0118\n"], [], []);

        Add(
            Sequenced,
            false,
            withSequence,
            ["", "", "0117"],
            [Behind("0117", "'0118' (.issue/0118-b.yml)")],
            [Highest(FourDigits, "0117", ("0118", ".issue/0118-b.yml"))]);

        Add(
            Sequenced,
            false,
            [".issue/0117-a.yml", "src/b/.issue/0118-b.yml", "src/a/.issue/0118-a.yml", Sequence],
            ["", "", "", "0117"],
            [Behind("0117", "'0118' (src/a/.issue/0118-a.yml), '0118' (src/b/.issue/0118-b.yml)")],
            [Highest(FourDigits, "0117", ("0118", "src/a/.issue/0118-a.yml"), ("0118", "src/b/.issue/0118-b.yml"))]);

        Add(
            AnyDigits,
            false,
            [".issue/0117-a.yml", ".issue/118-b.yml", ".issue/0118-c.yml", Sequence],
            ["", "", "", "0117"],
            [Behind("0117", "'0118' (.issue/0118-c.yml), '118' (.issue/118-b.yml)")],
            [Highest(AnyDigitGrammar, "0117", ("0118", ".issue/0118-c.yml"), ("118", ".issue/118-b.yml"))]);

        string[] withEpic = [.. twoItems, "epics/0132-e/epic.md", Sequence];
        string[] withEpicTexts = ["", "", "---\nid: \"0132\"\ntype: epic\n---\n\n# Epic\n", "0118"];
        Add(
            SequencedWithEpicGrammar,
            false,
            withEpic,
            withEpicTexts,
            [Behind("0118", "'0132' (epics/0132-e/epic.md)")],
            [Highest(FourDigits, "0118", ("0132", "epics/0132-e/epic.md"))]);
        Add(Sequenced, false, withEpic, withEpicTexts, [], []);
        Add(SequencedWithThreeDigitEpicGrammar, false, withEpic, withEpicTexts, [], []);
        Add(
            SequencedWithLetteredEpicGrammar,
            false,
            [.. twoItems, "epics/E0132-e/epic.md", Sequence],
            ["", "", "---\nid: \"E0132\"\ntype: epic\n---\n\n# Epic\n", "0118"],
            [],
            []);

        Add(Sequenced, false, withSequence, ["", "", "0118"], [], []);
        Add(Sequenced, false, withSequence, ["", "", "0126"], [], []);
        Add(Sequenced, false, [".issue/0064-a.yml", ".issue/0066-b.yml", Sequence], ["", "", "0066"], [], []);
        Add(Sequenced, false, [Sequence], ["0002"], [], []);
        Add(Sequenced, false, [.. withSequence, "obj/.issue/0140-x.yml"], ["", "", "0118", ""], [], []);
        Add(ClaimedTwiceTrees.WorkItems, false, twoItems, twoTexts, [], []);

        Add(
            AnyDigits,
            false,
            [".issue/100000000000000000000000-a.yml", Sequence],
            ["", "99999999999999999999999"],
            [Behind("99999999999999999999999", "'100000000000000000000000' (.issue/100000000000000000000000-a.yml)")],
            [Highest(AnyDigitGrammar, "99999999999999999999999", ("100000000000000000000000", ".issue/100000000000000000000000-a.yml"))]);
    }

    /// <summary>The members that declare work-item files under <c>.issue/</c>, a four-digit grammar and the sequence file, the sequence first.</summary>
    public const string Sequenced =
        """{ "workItemSequence": ".issue/.sequence", "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d{4}" }""";

    private static string Missing(int line, string path) =>
        $"Error SPEC5006 .specht/manifest.json({line}) [] the sequence file '{path}' that workItemSequence names is missing";

    private static string NotOneId(string grammar) =>
        $"Error SPEC5006 {Sequence}(0) [] the sequence file does not hold exactly one work-item id matching '{grammar}'";

    private static string Behind(string held, string top) =>
        $"Error SPEC5006 {Sequence}(0) [{held}] the sequence file holds '{held}', behind the highest id present: {top}";

    private static string Highest(string grammar, string held, params (string Id, string Path)[] top) =>
        new JsonObject
        {
            ["grammar"] = grammar,
            ["value"] = held,
            ["highest"] = new JsonArray([.. top.Select(static entry => (JsonNode) new JsonObject { ["id"] = entry.Id, ["path"] = entry.Path })]),
        }.ToJsonString();

    private const string Sequence = ".issue/.sequence";

    private const string FourDigits = @"\d{4}";

    private const string AnyDigitGrammar = @"\d+";

    private const string NotOneIdExpected = """{ "grammar": "\\d{4}" }""";

    private const string AnyDigits =
        """{ "workItemSequence": ".issue/.sequence", "workItemFiles": ["**/.issue/*.yml"], "workItemGrammar": "\\d+" }""";

    private const string SequencedWithEpicGrammar =
        """
        {
          "workItemSequence": ".issue/.sequence",
          "workItemFiles": ["**/.issue/*.yml"],
          "workItemGrammar": "\\d{4}",
          "identifiers": { "epic": "^[0-9]{4}$" }
        }
        """;

    private const string SequencedWithLetteredEpicGrammar =
        """
        {
          "workItemSequence": ".issue/.sequence",
          "workItemFiles": ["**/.issue/*.yml"],
          "workItemGrammar": "\\d{4}",
          "identifiers": { "epic": "^[A-Z]?[0-9]{4}$" }
        }
        """;

    private const string SequencedWithThreeDigitEpicGrammar =
        """
        {
          "workItemSequence": ".issue/.sequence",
          "workItemFiles": ["**/.issue/*.yml"],
          "workItemGrammar": "\\d{4}",
          "identifiers": { "epic": "[0-9]{3}" }
        }
        """;
}

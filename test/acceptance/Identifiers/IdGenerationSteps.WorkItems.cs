using System.Globalization;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Tests.Shared;

namespace Specht.Acceptance.Identifiers;

/// <summary>
/// Steps for work-item numbers (<c>0001-F19</c> B-100, B-101, B-128 to B-132, item <c>0501</c>). A step that opts work item numbers
/// in declares the work-item files and a grammar that reads the ids its record admits (A-6), and writes the record's <c>plain</c>
/// and <c>id</c>, which <c>0001-F5</c> B-125 needs. The sequence strategy puts the tree in a git repository, so a root outside one
/// (B-103) refuses nothing here. Work items are <c>.issue/&lt;id&gt;-&lt;slug&gt;.yml</c> and epics <c>epics/&lt;id&gt;-epic/epic.md</c>
/// under the synthetic manifest's own epic grammar.
/// <para>
/// So do the steps for the epic ids that share the sequence (B-119 to B-122, B-134, B-135; item <c>0513</c>). A step that opts
/// epic ids in alone declares the work-item files too and writes no <c>item</c> record; the step that says no work-item files are
/// named takes them away. Both types keep one record of reserved numbers. Two steps read ids of either type written before its
/// record took a prefix, with the prefix or without it (B-100, B-119; A-13).
/// </para>
/// </summary>
/// <remarks>
/// Where the manifest is one the request is refused under, the step checks that the parser accepts it, so an invalid-manifest exit
/// is the minter's, and holds the key at fault, which the reason on standard error names. The steps of B-131 and B-132 write a
/// record whose <c>id</c> admits the number, so <c>workItemGrammar</c> alone is at fault. A number "given" is one the built tool
/// printed, above a work item the tree holds.
/// </remarks>
public sealed partial class IdGenerationSteps
{
    [Given("^a manifest that opts work item numbers in to the sequence strategy$")]
    public void GivenAManifestThatOptsWorkItemNumbersInToTheSequenceStrategy()
    {
        GivenAManifestPinnedToSchema("0.5.1");
        GivenItOptsWorkItemNumbersInTo("the sequence strategy");
    }

    [Given("^it opts work item numbers in to (Nano ID|Snowflake|a strategy that is not known|the sequence strategy)$")]
    public void GivenItOptsWorkItemNumbersInTo(string strategy)
    {
        var sequence = strategy == "the sequence strategy";
        var id = sequence ? "[0-9]{4}" : $"[{Base32}]+";
        var manifest = ReadManifest();
        manifest["workItemFiles"] = new JsonArray("**/.issue/*.yml");
        manifest["workItemGrammar"] = id;
        WriteManifest(manifest);
        Record("item", record =>
        {
            record["plain"] = "{id}";
            record["id"] = id;
            record["mint"] = new JsonObject
            {
                ["strategy"] = strategy switch
                {
                    "Nano ID" => "nanoid",
                    "Snowflake" => "snowflake",
                    "a strategy that is not known" => "unknown",
                    _ => "sequence",
                },
            };
        });
        if (sequence)
        {
            Git(Tree.Root, "init", "--quiet");
        }
        else
        {
            RefusedFor("ids.item.mint.strategy");
        }
    }

    [Given("^it opts epic ids in to the sequence strategy$")]
    public void GivenItOptsEpicIdsInToTheSequenceStrategy()
    {
        var manifest = ReadManifest();
        manifest["workItemFiles"] = new JsonArray("**/.issue/*.yml");
        manifest["workItemGrammar"] = "[0-9]{4}";
        WriteManifest(manifest);
        Record("epic", static record => record["mint"] = new JsonObject { ["strategy"] = "sequence" });
        Git(Tree.Root, "init", "--quiet");
    }

    [Given("^it opts work item numbers and epic ids in to the sequence strategy$")]
    public void GivenItOptsWorkItemNumbersAndEpicIdsInToTheSequenceStrategy()
    {
        GivenItOptsWorkItemNumbersInTo("the sequence strategy");
        GivenItOptsEpicIdsInToTheSequenceStrategy();
    }

    [Given("^it does not say which files are work items$")]
    public void GivenItDoesNotSayWhichFilesAreWorkItems()
    {
        var manifest = ReadManifest();
        manifest.Remove("workItemFiles");
        manifest.Remove("workItemGrammar");
        WriteManifest(manifest);
        RefusedFor("workItemFiles");
    }

    [Given("^work items numbered up to (\\d+)$")]
    public void GivenWorkItemsNumberedUpTo(int highest)
    {
        Tree.WriteRaw(".issue/0001-first.yml", "title: First\n");
        Tree.WriteRaw($".issue/{FourDigits(highest)}-highest.yml", "title: Highest\n");
    }

    [Given("^an epic numbered (\\d+)$")]
    public void GivenAnEpicNumbered(int number) => Tree.WriteEpic(FourDigits(number));

    [Given("^epics numbered up to (\\d+)$")]
    public void GivenEpicsNumberedUpTo(int highest)
    {
        Tree.WriteEpic("0001");
        Tree.WriteEpic(FourDigits(highest));
    }

    [Given("^(a Feature|the manifest's list of a Feature's Gherkin files) names an epic numbered (\\d+) that has no file of its own$")]
    public void GivenAHolderNamesAnEpicThatHasNoFileOfItsOwn(string holder, int number)
    {
        if (holder == "a Feature")
        {
            Tree.WriteCoLocatedFeature(Feature, FourDigits(number), "F1");
        }
        else
        {
            ListGherkinFilesOf(FourDigits(number), "F1");
        }
    }

    [Given("^no (?:work item|epic) number has been reserved in the clone$")]
    public void GivenNoWorkItemOrEpicNumberHasBeenReservedInTheClone() =>
        File.Exists(ItemReservations).Should().BeFalse();

    [Given(
        "^its work item record (has the plain text \"WI-\\{id\\}\" and an id that admits four digits"
        + "|names a width of 6 and has an id that admits six digits|has an id that admits any number of digits)$")]
    public void GivenItsWorkItemRecord(string shape) => Record("item", record =>
    {
        if (shape.StartsWith("has the plain text", StringComparison.Ordinal))
        {
            record["plain"] = "WI-{id}";
        }
        else if (shape.StartsWith("names a width", StringComparison.Ordinal))
        {
            record["id"] = "[0-9]{6}";
            record["mint"] = new JsonObject { ["strategy"] = "sequence", ["sequence"] = new JsonObject { ["width"] = 6 } };
        }
        else
        {
            record["id"] = "[0-9]+";
        }
    });

    [Given("^its work item files are read for an id of four digits$")]
    public void GivenItsWorkItemFilesAreReadForAnIdOfFourDigits()
    {
        ReadWorkItemsBy("[0-9]{4}");
        RefusedFor("workItemGrammar");
    }

    [Given("^its work item files are read for an id of four digits, with or without \"WI-\" before them$")]
    public void GivenItsWorkItemFilesAreReadForAnIdOfFourDigitsWithOrWithoutAPrefix() => ReadWorkItemsBy("(?:WI-)?[0-9]{4}");

    [Given("^its epic record has the plain text \"([^\"]*)\"$")]
    public void GivenItsEpicRecordHasThePlainText(string plain) => Record("epic", record => record["plain"] = plain);

    [Given("^its epic ids are four digits, with or without \"E-\" before them$")]
    public void GivenItsEpicIdsAreFourDigitsWithOrWithoutAPrefix() => ReadIdsBy("epic", "^(?:E-)?[0-9]{4}$");

    [Given("^a work item numbered (\\d+)$")]
    public void GivenAWorkItemNumbered(int number) => Tree.WriteRaw($".issue/{FourDigits(number)}-highest.yml", "title: Highest\n");

    [Given("^work item number (\\d+) has been given and no work item has taken it$")]
    public void GivenAWorkItemNumberHasBeenGivenAndNoWorkItemHasTakenIt(int number)
    {
        GivenAWorkItemNumbered(number - 1);
        NumberOf(AcceptanceTool.Launch(Tree.Root, "mint", "item", "--root", ".")).Should().Be(number);
        _reserved = File.ReadAllText(ItemReservations);
    }

    [Given("^epic number (\\d+) has been given and no epic has taken it$")]
    public void GivenAnEpicNumberHasBeenGivenAndNoEpicHasTakenIt(int number) =>
        NumberOf(AcceptanceTool.Launch(Tree.Root, "mint", "epic", "--root", ".")).Should().Be(number);

    [When("^the manifest is changed to read its work item files for an id of four or more digits$")]
    public void WhenTheManifestIsChangedToReadItsWorkItemFilesForAnIdOfFourOrMoreDigits() => ReadWorkItemsBy("[0-9]{4,}");

    [Then("^the clone's record of reserved work item numbers is unchanged$")]
    public void ThenTheClonesRecordOfReservedWorkItemNumbersIsUnchanged()
    {
        ThenTheRequestEndsAsItDoesForAnInvalidManifest();
        File.ReadAllText(ItemReservations).Should().Be(_reserved);
    }

    private string ItemReservations => Path.Combine(Tree.Root, ".git", "specht", "sequence", "item");

    private static string FourDigits(int number) => number.ToString("D4", CultureInfo.InvariantCulture);

    private void ReadWorkItemsBy(string grammar)
    {
        var manifest = ReadManifest();
        manifest["workItemGrammar"] = grammar;
        WriteManifest(manifest);
    }

    private void RefusedFor(string key)
    {
        var parse = () => EngineServices.Parser().Parse(ReadManifest().ToJsonString());
        parse.Should().NotThrow("the check accepts the manifest the request is refused under");
        _keyAtFault = key;
    }

    private string? _keyAtFault;
}

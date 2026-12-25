using System.Diagnostics;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AwesomeAssertions;
using Reqnroll;
using Specht.Tests.Shared;

namespace Specht.Acceptance.Identifiers;

/// <summary>
/// Steps for what a type opted in to the sequence strategy mints (<c>0001-F19</c> B-010, B-017, B-081 to B-092, B-102, B-103,
/// B-123 to B-127, item <c>0499</c>). "A manifest that opts" a type in to it is pinned to schema <c>0.5.1</c>, the first that
/// accepts the strategy, and holds the settings the step names in the type's <c>ids</c> record and no other. The tree is
/// temporary, in no repository, and that step makes it one with git itself, the clone each scenario reads; "a root that lies in no
/// git repository" is the tree with its <c>.git</c> removed again. Every request launches the built tool.
/// </summary>
/// <remarks>
/// A number "reserved" or "given" is one the built tool printed: in another worktree git added, whose tree holds the number
/// before it, or in this one. "The clone's record of reserved ADR numbers" is <c>specht/sequence/adr</c> in the clone's git
/// directory (§ 7): it cannot be written where a directory stands in place of the temporary file that replaces it, and another
/// request "keeps hold" of it while its lock file is open here with nothing shared, until the scenario ends. "The number of the
/// minted id" is its digits, read as a number.
/// </remarks>
public sealed partial class IdGenerationSteps
{
    [Given("^a manifest that opts (ADR numbers|claim ids) in to the sequence strategy(?:| with no start| with no width)$")]
    public void GivenAManifestThatOptsATypeInToTheSequenceStrategy(string type) => OptInSequence(TypeOf(type), null);

    [Given("^a manifest that opts ADR numbers in to the sequence strategy (starting at|with a width of) (.+)$")]
    public void GivenAManifestThatOptsAdrNumbersInToTheSequenceStrategyWithAStartOrAWidth(string setting, string value)
    {
        var text = Regex.Match(value, "^\"(.*)\", given as text$");
        OptInSequence(
            "adr",
            new JsonObject
            {
                [setting == "starting at" ? "start" : "width"] = text.Success ? JsonValue.Create(text.Groups[1].Value) : JsonNode.Parse(value),
            });
    }

    [Given("^a manifest that opts ADR numbers in to the sequence strategy with its sequence settings given as (a number|a list|text)$")]
    public void GivenAManifestThatOptsAdrNumbersInToTheSequenceStrategyWithItsSettingsGivenAs(string value) =>
        OptInSequence("adr", value switch
        {
            "a number" => JsonValue.Create(8),
            "a list" => new JsonArray(1, 4),
            _ => JsonValue.Create("8"),
        });

    [Given("^its ADR record has the plain text \"([^\"]*)\" and an id that admits six digits$")]
    public void GivenItsAdrRecordHasThePlainTextAndAnIdThatAdmitsSixDigits(string plain) =>
        Record("adr", record =>
        {
            record["plain"] = plain;
            record["id"] = "[0-9]{6}";
        });

    [Given("^the manifest is pinned to schema 0\\.5\\.0$")]
    public void GivenTheManifestIsPinnedToTheSchemaBeforeTheSequenceStrategy() => Tree.Pin("0.5.0");

    [Given("^its opt-in for ADR numbers also names the encoding none$")]
    public void GivenItsOptInForAdrNumbersAlsoNamesTheEncodingNone() =>
        Record("adr", static record => record["mint"]!["encoding"] = "none");

    [Given("^its lesson record's opt-in names a prefix$")]
    public void GivenItsLessonRecordsOptInNamesAPrefix() =>
        Record("lesson", static record => record["mint"] = new JsonObject { ["strategy"] = "nanoid", ["prefix"] = "L-" });

    [Given("^ADRs numbered up to (\\d+|\".*\")$")]
    public void GivenAdrsNumberedUpTo(string highest)
    {
        Tree.WriteRaw(".spec/adr/0001-first.md", "# First\n");
        Tree.WriteRaw($".spec/adr/{highest.Trim('"').PadLeft(4, '0')}-highest.md", "# Highest\n");
    }

    [Given("^no ADR in the tree$")]
    public void GivenNoAdrInTheTree() => Directory.Exists(Path.Combine(Tree.Root, ".spec", "adr")).Should().BeFalse();

    [Given("^no ADR number has been reserved in the clone$")]
    public void GivenNoAdrNumberHasBeenReservedInTheClone()
    {
        File.Exists(Reservations(Tree.Root)).Should().BeFalse();
    }

    [Given("^two worktrees of one clone of the repository$")]
    public void GivenTwoWorktreesOfOneClone() => AddAWorktree();

    [Given("^two clones of one repository$")]
    public void GivenTwoClonesOfOneRepository()
    {
        CommitTheTree();
        _other = Beside();
        Git(Tree.Root, "clone", "--quiet", ".", _other);
        Reserve(_other).Should().Be(1);
    }

    [Given("^another worktree of the clone has been given ADR number (\\d+)$")]
    public void GivenAnotherWorktreeOfTheCloneHasBeenGivenAdrNumber(int number)
    {
        var worktree = AddAWorktree();
        File.WriteAllText(
            Path.Combine(worktree, ".spec", "adr", $"{(number - 1).ToString("D4", CultureInfo.InvariantCulture)}-only-there.md"), "# There\n");
        Reserve(worktree).Should().Be(number);
    }

    [Given("^ADR number (\\d+) has been given and no ADR has taken it$")]
    public void GivenAnAdrNumberHasBeenGivenAndNoAdrHasTakenIt(int number) => Reserve(Tree.Root).Should().Be(number);

    [Given("^a root that lies in no git repository$")]
    public void GivenARootThatLiesInNoGitRepository() => Directory.Delete(Path.Combine(Tree.Root, ".git"), recursive: true);

    [Given("^the clone's record of reserved ADR numbers (holds text in place of a number|is there and holds nothing at all)$")]
    public void GivenTheClonesRecordOfReservedAdrNumbersIsDamaged(string damage) =>
        Tree.WriteRaw(".git/specht/sequence/adr", damage.StartsWith("holds text", StringComparison.Ordinal) ? "forty\n" : string.Empty);

    [Given("^the clone's record of reserved ADR numbers cannot be written$")]
    public void GivenTheClonesRecordOfReservedAdrNumbersCannotBeWritten() => Directory.CreateDirectory(Reservations(Tree.Root) + ".tmp");

    [Given("^another request keeps hold of the clone's record of reserved ADR numbers$")]
    public void GivenAnotherRequestKeepsHoldOfTheClonesRecordOfReservedAdrNumbers()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Reservations(Tree.Root))!);
        _held = new FileStream(Reservations(Tree.Root) + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    [Given(
        "^an ADR number requested in sequence "
        + "(when the reserved numbers cannot be read|when it cannot be reserved|while the reserved numbers stay held)$")]
    public void GivenAnAdrNumberRequestedInSequence(string condition)
    {
        OptInSequence("adr", null);
        switch (condition)
        {
            case "when the reserved numbers cannot be read":
                GivenTheClonesRecordOfReservedAdrNumbersIsDamaged("holds text in place of a number");
                break;
            case "when it cannot be reserved":
                GivenTheClonesRecordOfReservedAdrNumbersCannotBeWritten();
                break;
            default:
                GivenAnotherRequestKeepsHoldOfTheClonesRecordOfReservedAdrNumbers();
                break;
        }

        _pending = ("adr", false);
    }

    [When("^an ADR number is requested in each worktree at the same time$")]
    public async Task WhenAnAdrNumberIsRequestedInEachWorktreeAtTheSameTime() =>
        _pair = await Task.WhenAll(new[] { Tree.Root, Other }.Select(static root => Task.Run(() => AcceptanceTool.Launch(root, "mint", "adr", "--root", "."))));

    [When("^an ADR number is requested in one clone$")]
    public void WhenAnAdrNumberIsRequestedInOneClone()
    {
        _reserved = File.ReadAllText(Reservations(Other));
        _request = Request("adr", forFeature: false);
    }

    [Then("^the two ADR numbers printed are different$")]
    public void ThenTheTwoAdrNumbersPrintedAreDifferent() =>
        _pair.Select(static run => NumberOf(run)).Should().HaveCount(2).And.OnlyHaveUniqueItems();

    [Then("^the numbers reserved in the other clone are unchanged$")]
    public void ThenTheNumbersReservedInTheOtherCloneAreUnchanged()
    {
        NumberOf(LastRequest.Run).Should().Be(1, "neither clone holds an ADR, and this one has reserved none");
        File.ReadAllText(Reservations(Other)).Should().Be(_reserved);
    }

    [Then("^the number of the minted id is (\\d+)$")]
    public void ThenTheNumberOfTheMintedIdIs(int number) => NumberOf(LastRequest.Run).Should().Be(number);

    [Then("^the number of the minted id is not (\\d+)$")]
    public void ThenTheNumberOfTheMintedIdIsNot(int number) => NumberOf(LastRequest.Run).Should().NotBe(number);

    [Then("^the minted id is \"([^\"]*)\"$")]
    public void ThenTheMintedIdIs(string id) => Minted().Should().Be(id);

    [Then("^no file outside the clone's shared git directory has been created, modified or deleted$")]
    public void ThenNoFileOutsideTheClonesSharedGitDirectoryHasBeenChanged()
    {
        Minted().Should().NotBeEmpty();
        OutsideGit(Snapshot()).Should().BeEquivalentTo(OutsideGit(_before ?? throw new InvalidOperationException("No tree was numbered.")));
    }

    [Then("^the request ends$")]
    public void ThenTheRequestEnds() =>
        LastRequest.Run.Stderr.Should().StartWith("specht: ", "the request ends of itself, saying why");

    [AfterScenario(Order = 1)]
    public void DisposeTheHoldAndTheOtherRoot()
    {
        _held?.Dispose();
        if (_other is not null)
        {
            Directory.Delete(_other, recursive: true);
        }
    }

    private string Other => _other ?? throw new InvalidOperationException("No other worktree or clone was made.");

    private static string Reservations(string root) => Path.Combine(root, ".git", "specht", "sequence", "adr");

    private static int NumberOf((string Stdout, string Stderr, int ExitCode) run)
    {
        var digits = Regex.Match(run.Stdout, @"\A(?:ADR-)?([0-9]+)\r?\n\z");
        digits.Success.Should().BeTrue($"standard output is one numbered id, not '{run.Stdout}': {run.Stderr}");
        return int.Parse(digits.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    private static int Reserve(string root) => NumberOf(AcceptanceTool.Launch(root, "mint", "adr", "--root", "."));

    private static void Git(string root, params string[] arguments)
    {
        var start = new ProcessStartInfo("git") { WorkingDirectory = root };
        foreach (var name in new[] { "GIT_DIR", "GIT_COMMON_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE" })
        {
            start.Environment.Remove(name);
        }

        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        var (stdout, stderr, exitCode) = AcceptanceTool.Run(start);
        exitCode.Should().Be(0, stdout + stderr);
    }

    private static Dictionary<string, string> OutsideGit(Dictionary<string, (string Text, DateTime Written)> snapshot) =>
        snapshot.Where(static entry => entry.Key.Split(Path.DirectorySeparatorChar)[0] != ".git")
            .ToDictionary(static entry => entry.Key, static entry => $"{entry.Value.Written:O} {entry.Value.Text}", StringComparer.Ordinal);

    private void OptInSequence(string type, JsonNode? settings)
    {
        GivenAManifestPinnedToSchema("0.5.1");
        Record(type, record => record["mint"] = settings is null
            ? new JsonObject { ["strategy"] = "sequence" }
            : new JsonObject { ["strategy"] = "sequence", ["sequence"] = settings });
        Git(Tree.Root, "init", "--quiet");
    }

    private string Beside() => Tree.Root + "-other";

    private void CommitTheTree()
    {
        Git(Tree.Root, "add", "--all");
        Git(
            Tree.Root,
            "-c", "user.name=Test fixture",
            "-c", "user.email=fixture@example.invalid",
            "-c", "commit.gpgSign=false",
            "-c", "core.hooksPath=no-hooks",
            "commit", "--quiet", "--message", "Fixture");
    }

    private string AddAWorktree()
    {
        CommitTheTree();
        _other = Beside();
        Git(Tree.Root, "worktree", "add", "--quiet", _other);
        return _other;
    }

    private string? _other;

    private string? _reserved;

    private FileStream? _held;

    private (string Stdout, string Stderr, int ExitCode)[] _pair = [];
}

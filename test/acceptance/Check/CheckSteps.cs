using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Specht.Acceptance.Engine;
using Specht.Check;
using Specht.Composition;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Model;
using Specht.Report;
using Specht.Rules;
using Specht.Tests.Shared;
using Specht.Tool;
using Specht.Tool.Features.Check;
using Spectre.Console.Cli.Testing;
using Spectre.Console.Testing;


namespace Specht.Acceptance.Check;

/// <summary>
/// Steps for <c>src/tool/Features/Check/.spec/check.feature</c> (0001-F2). A run launches the built tool over a
/// synthetic tree, so a scenario sees the process's stdout, stderr and exit code as a shell does: stderr is not captured
/// by Spectre's command tester, which the integration tier uses (C-7). The version steps (B-040 to B-043) launch it with
/// <c>--version</c> alone, inside the root, and compare stdout with the version the launched assembly's metadata states.
/// The call-site steps (B-010, B-011) run the tool, <c>build.sh Specht</c> and the pre-commit hook as processes, over a root
/// that copies this repository's files, and compare the lines each carries, after its log prefix, with the tool's own stdout.
/// The rejected-line steps (B-060 to B-062) launch a line the host refuses inside the root and keep the word it must name.
/// Scoped to the feature: <c>engine.feature</c> words some of its steps the same way, and its steps are 0001-F1's to bind.
/// </summary>
[Binding]
[Scope(Feature = "The check command")]
public sealed partial class CheckSteps
{
    [Given("a repository root holding a manifest and the three frontmatter schemas")]
    public void GivenARepositoryRootHoldingAManifestAndTheThreeFrontmatterSchemas() => _tree = new SpechtTree();

    [Given("the root holds a specification whose claim B-002 has no traceability row")]
    public void GivenTheRootHoldsASpecificationWhoseClaimB002HasNoTraceabilityRow() =>
        Tree.WriteFeature("0001", "F1", sections: SpechtTree.SectionsWith("3. Acceptance Criteria", TwoClaims));

    [Given("the root holds two specifications in the epics layout and one in the features layout")]
    public void GivenTheRootHoldsTwoSpecificationsInTheEpicsLayoutAndOneInTheFeaturesLayout()
    {
        Tree.WriteFeature("0001", "F1");
        Tree.WriteFeature("0001", "F2");
        Tree.WriteCoLocatedFeature("src/area", "0001", "F3");
        var report = Tree.Run();
        report.Layouts.Should().Equal(new SpechtReportLayout("epics", 2), new SpechtReportLayout("features", 1));
    }

    [Given("the root holds a specification with one error-severity violation")]
    [Given("the root holds a specification with one violation")]
    public void GivenTheRootHoldsASpecificationWithOneErrorSeverityViolation()
    {
        Tree.WriteFeature("0001", "F1", featureFile: null);
        Tree.Run().Violations.Should().ContainSingle().Which.Severity.Should().Be(SpechtSeverity.Error);
    }

    [Given("the root holds a specification with no frontmatter")]
    public void GivenTheRootHoldsASpecificationWithNoFrontmatter()
    {
        Tree.WriteRaw("epics/0001-epic/F1-feature/spec.md", "# Specification: F1\n\n" + string.Join('\n', SpechtTree.Sections));
        Tree.WriteRaw("epics/0001-epic/F1-feature/feature.feature", "Feature: it\n");
        MissingFrontmatter.Identifier.Should().BeNull();
    }

    [Given("the root holds specifications with no violation")]
    public void GivenTheRootHoldsSpecificationsWithNoViolation()
    {
        Tree.WriteFeature("0001", "F1");
        Tree.WriteCoLocatedFeature("src/area", "0001", "F2");
        Tree.Run().Violations.Should().BeEmpty();
    }

    [Given("the root is a deeply nested directory on this machine")]
    public void GivenTheRootIsADeeplyNestedDirectoryOnThisMachine() =>
        _nested = Path.Combine(Path.GetTempPath(), "specht-check", Guid.NewGuid().ToString("N"), "a", "b", "c", "d", "e", "f");

    [Given("a root path that does not exist")]
    public void GivenARootPathThatDoesNotExist() => _typed = "no-such-root";

    [Given("a root directory with no manifest at the manifest path")]
    public void GivenARootDirectoryWithNoManifestAtTheManifestPath()
    {
        File.Delete(Path.Combine(Tree.Root, SpechtTree.ManifestPath));
        _typed = ".";
    }

    [Given("a root directory with a manifest at the retired manifest path and none at the manifest path")]
    public void GivenARootDirectoryWithAManifestAtTheRetiredManifestPathAndNoneAtTheManifestPath()
    {
        var retired = Path.Combine(Tree.Root, SpechtTree.RetiredManifestPath);
        Directory.CreateDirectory(Path.GetDirectoryName(retired)!);
        File.Move(Path.Combine(Tree.Root, SpechtTree.ManifestPath), retired);
        _typed = ".";
    }

    [Given("a file that is not a manifest at the retired manifest path")]
    public void GivenAFileThatIsNotAManifestAtTheRetiredManifestPath()
    {
        _without = AcceptanceTool.Launch(Tree.Root, "--root", ".");
        Tree.WriteRaw(SpechtTree.RetiredManifestPath, "not a manifest\n");
    }

    [Given("the root's manifest is not well-formed JSON")]
    public void GivenTheRootsManifestIsNotWellFormedJson() => Tree.WriteRaw(SpechtTree.ManifestPath, "{ \"sections\": ");

    [Given("a directory with no manifest at the manifest path")]
    public void GivenADirectoryWithNoManifestAtTheManifestPath() => File.Delete(Path.Combine(Tree.Root, SpechtTree.ManifestPath));

    [Given("a snapshot of every file under the root")]
    public void GivenASnapshotOfEveryFileUnderTheRoot() => _snapshot = Snapshot(Tree.Root);

    [When("the check runs")]
    [When("the check runs without asking for the JSON document")]
    public void WhenTheCheckRuns()
    {
        if (!_ruleFails)
        {
            Launch(Tree.Root, "--root", ".");
            return;
        }

        var services = new ServiceCollection().AddSpechtEngine();
        services.AddSingleton<ISpechtRule>(new FaultIsolatedRule(new FailingRule()));
        services.AddSingleton<Func<string, SchemaSourceSelection?, SpechtReport>>(static provider => provider.GetRequiredService<SpechtCheck>().Run);
        var app = new CommandAppTester(new TypeRegistrar(services), console: new TestConsole());
        app.SetDefaultCommand<CheckCommand>();
        var result = app.Run("--root", Tree.Root);
        (_stdout, _stderr, _exitCode) = (result.Output, string.Empty, result.ExitCode);
    }

    [Given("the root holds a specification")]
    public void GivenTheRootHoldsASpecification() => Tree.WriteFeature("0001", "F1");

    [Given("one rule fails while it is evaluated")]
    public void GivenOneRuleFailsWhileItIsEvaluated() => _ruleFails = true;

    [When("the check runs against it")]
    public void WhenTheCheckRunsAgainstIt() => Launch(Tree.Root, "--root", _typed ?? throw new InvalidOperationException("No root was typed."));

    [When("the check runs from inside the root without naming it")]
    public void WhenTheCheckRunsFromInsideTheRootWithoutNamingIt()
    {
        Copy(Tree.Root, Nested);
        Launch(Nested);
    }

    [When("the tool is asked for help")]
    public void WhenTheToolIsAskedForHelp() => Launch(Path.GetTempPath(), "--help");

    [When("the tool is asked for its version")]
    [When("the tool is asked for its version from inside that directory")]
    [When("the tool is asked for its version from inside the root")]
    public void WhenTheToolIsAskedForItsVersion() => Launch(Tree.Root, "--version");

    [When("the tool is given a command it does not have")]
    public void WhenTheToolIsGivenACommandItDoesNotHave() => Reject("bogus", "bogus");

    [When("the tool is given an option it does not have")]
    [When("the check runs with an option the tool does not have")]
    public void WhenTheToolIsGivenAnOptionItDoesNotHave() => Reject("bogus", "--bogus");

    [When("the tool is given an option typed without its value")]
    public void WhenTheToolIsGivenAnOptionTypedWithoutItsValue() => Reject("root", "--root");

    [When("the tool is given a command typed without its argument")]
    public void WhenTheToolIsGivenACommandTypedWithoutItsArgument() => Reject("type", "mint");

    [When("the tool is given an option with a value it does not take")]
    public void WhenTheToolIsGivenAnOptionWithAValueItDoesNotTake() => Reject("schema source", "--schema-source", "nonsense");

    [When("the tool is asked to initialize the root with an option it does not have")]
    public void WhenTheToolIsAskedToInitializeTheRootWithAnOptionItDoesNotHave() => Reject("bogus", "init", "--bogus");

    [Given("a directory stands where the report file is to be written")]
    public void GivenADirectoryStandsWhereTheReportFileIsToBeWritten() => Directory.CreateDirectory(Path.Combine(Tree.Root, ReportDirectory));

    [When("the check runs with that report path")]
    public void WhenTheCheckRunsWithThatReportPath() => Launch(Tree.Root, "--root", ".", "--report", ReportDirectory);

    [Then("the standard output carries one line per violation")]
    public void ThenTheStandardOutputCarriesOneLinePerViolation()
    {
        Violations.Should().NotBeEmpty();
        Lines(_stdout).Should().Equal(Expected);
    }

    [Then("each line names the file, the line, the severity, the rule id and the message in the build's diagnostic form")]
    public void ThenEachLineNamesTheFileTheLineTheSeverityTheRuleIdAndTheMessageInTheBuildsDiagnosticForm() =>
        ViolationLines().Should().NotBeEmpty().And.AllSatisfy(line =>
        {
            var match = Diagnostic().Match(line);
            match.Success.Should().BeTrue(line);
            File.Exists(Path.Combine(Tree.Root, match.Groups["file"].Value)).Should().BeTrue(line);
        });

    [Then("the line reporting that claim ends with B-002 in square brackets")]
    public void ThenTheLineReportingThatClaimEndsWithB002InSquareBrackets()
    {
        var claim = Tree.Run().Violations.Should().ContainSingle(static violation => violation.Identifier == "B-002").Which;
        LineReporting(claim).Should().EndWith($"{claim.Message} [B-002]");
    }

    [Then("the line reporting the missing frontmatter ends with its message")]
    public void ThenTheLineReportingTheMissingFrontmatterEndsWithItsMessage()
    {
        var missing = MissingFrontmatter;
        LineReporting(missing).Should().EndWith(missing.Message);
    }

    [Then("nothing in square brackets follows the message")]
    public void ThenNothingInSquareBracketsFollowsTheMessage()
    {
        var missing = MissingFrontmatter;
        var line = LineReporting(missing);
        line[(line.IndexOf(missing.Message, StringComparison.Ordinal) + missing.Message.Length)..].Should().NotContainAny("[", "]");
    }

    [Then("the standard output ends with the specification count per layout")]
    public void ThenTheStandardOutputEndsWithTheSpecificationCountPerLayout()
    {
        var summary = Summary;
        Lines(_stdout).TakeLast(summary.Count).Should().Equal(summary);
        SummaryLine(0).Should().Contain("epics 2").And.Contain("features 1");
    }

    [Then("the item count and the count of rule ids evaluated")]
    public void ThenTheItemCountAndTheCountOfRuleIdsEvaluated()
    {
        var report = Tree.Run();
        var summary = Summary;
        SummaryLine(1).Should().Be(summary[1]).And.Contain(report.ItemCount.ToString(CultureInfo.InvariantCulture));
        SummaryLine(2).Should().Be(summary[2]).And.Contain(report.RulesEvaluated.ToString(CultureInfo.InvariantCulture));
    }

    [Then("the error count and the warning count")]
    public void ThenTheErrorCountAndTheWarningCount()
    {
        var report = Tree.Run();
        SummaryLine(3).Should().Be(Summary[3])
            .And.Contain(report.ErrorCount.ToString(CultureInfo.InvariantCulture))
            .And.Contain(report.WarningCount.ToString(CultureInfo.InvariantCulture));
    }

    [Then("the output names the root option and the strict option")]
    public void ThenTheOutputNamesTheRootOptionAndTheStrictOption() => _stdout.Should().Contain("--root").And.Contain("--strict");

    [Then("the ASCII Specht wordmark appears above the usage on standard output")]
    public void ThenTheHelpOpensWithTheSpechtWordmark() =>
        SgrEscape().Replace(_stdout, string.Empty).ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries).Take(6).Should().Equal(
            " ####  ####   #####   ####  #   #  #####",
            "#      #   #  #      #      #   #    #",
            " ###   ####   ####   #      #####    #",
            "    #  #      #      #      #   #    #",
            "####   #      #####   ####  #   #    #",
            "USAGE:"
        );

    [Then("the output names the version option")]
    public void ThenTheOutputNamesTheVersionOption() => _stdout.Should().Contain("--version");

    [Then("the standard output is one line")]
    public void ThenTheStandardOutputIsOneLine() =>
        _stdout.TrimEnd('\r', '\n').Split('\n').Should().ContainSingle(_stdout + _stderr).Which.Should().NotBeEmpty(_stderr);

    [Then("that line is the version the tool's program file states")]
    public void ThenThatLineIsTheVersionTheToolsProgramFileStates() =>
        _stdout.TrimEnd('\r', '\n').Should().Be(AcceptanceTool.InformationalVersion(), _stderr).And.NotBeEmpty();

    [Then("the standard output says what the tool rejected")]
    public void ThenTheStandardOutputSaysWhatTheToolRejected() =>
        _stdout.Should().Contain("Error:").And.Contain(_rejected ?? throw new InvalidOperationException("Nothing was rejected."));

    [Then("the standard error is empty")]
    public void ThenTheStandardErrorIsEmpty() => _stderr.Should().BeEmpty();

    [Then("the standard output carries no violation line and no summary")]
    public void ThenTheStandardOutputCarriesNoViolationLineAndNoSummary() =>
        _stdout.Should().NotContain("SPEC").And.NotContain("rules evaluated");

    [Then("the exit code is not {int}")]
    public void ThenTheExitCodeIsNot(int exitCode) => _exitCode.Should().NotBe(exitCode, _stdout).And.NotBe(ExitCodes.Success, "the failure happened");

    [Then("the exit code is {int}")]
    public void ThenTheExitCodeIs(int code) => _exitCode.Should().Be(code, _stderr);

    [Then("the standard output holds the violation lines and the summary and nothing else")]
    public void ThenTheStandardOutputHoldsTheViolationLinesAndTheSummaryAndNothingElse() =>
        Lines(_stdout).Should().Equal(Expected);

    [Then("nothing about the tool itself appears on the standard output")]
    public void ThenNothingAboutTheToolItselfAppearsOnTheStandardOutput()
    {
        var summary = Summary;
        ViolationLines().Should().AllSatisfy(static line => Diagnostic().IsMatch(line).Should().BeTrue(line));
        Lines(_stdout).TakeLast(summary.Count).Should().Equal(summary);
    }

    [Then("the standard error names that path as it was typed")]
    public void ThenTheStandardErrorNamesThatPathAsItWasTyped() => _stderr.Should().Contain(_typed);

    [Then("the standard error names the manifest path")]
    public void ThenTheStandardErrorNamesTheManifestPath() => _stderr.Should().Contain(SpechtTree.ManifestPath);

    [Then("the standard error says the manifest at the retired manifest path is not read")]
    public void ThenTheStandardErrorSaysTheManifestAtTheRetiredManifestPathIsNotRead() =>
        _stderr.Should().Contain(SpechtTree.RetiredManifestPath).And.Contain("not read");

    [Then("the standard output, the standard error and the exit code are those of the same root without that file")]
    public void ThenTheStandardOutputTheStandardErrorAndTheExitCodeAreThoseOfTheSameRootWithoutThatFile() =>
        (_stdout, _stderr, _exitCode).Should().Be(_without ?? throw new InvalidOperationException("The root was not checked without the file."));

    [Then("the standard error names the manifest path relative to the root")]
    public void ThenTheStandardErrorNamesTheManifestPathRelativeToTheRoot() =>
        _stderr.Should().Contain(SpechtTree.ManifestPath).And.NotContain(Tree.Root);

    [Then("the standard output is empty")]
    public void ThenTheStandardOutputIsEmpty() => _stdout.Should().BeEmpty();

    [Then("every path on the standard output is relative to the root")]
    public void ThenEveryPathOnTheStandardOutputIsRelativeToTheRoot()
    {
        _exitCode.Should().Be(ExitCodes.Violations);
        ViolationLines().Should().NotBeEmpty().And.AllSatisfy(line =>
        {
            var file = Diagnostic().Match(line).Groups["file"].Value;
            Path.IsPathRooted(file).Should().BeFalse(line);
            File.Exists(Path.Combine(Nested, file)).Should().BeTrue(line);
        });
        _stdout.Should().NotContain(Nested).And.NotContain(Tree.Root);
    }

    [Then("every path on the standard error is relative to the root")]
    public void ThenEveryPathOnTheStandardErrorIsRelativeToTheRoot() =>
        _stderr.Should().NotContain(Nested).And.NotContain(Tree.Root).And.NotContain(Path.GetTempPath());

    [Then("no path in either uses the platform's directory separator where it differs from a forward slash")]
    public void ThenNoPathInEitherUsesThePlatformsDirectorySeparatorWhereItDiffersFromAForwardSlash()
    {
        if (Path.DirectorySeparatorChar != '/')
        {
            (_stdout + _stderr).Should().NotContain(Path.DirectorySeparatorChar.ToString());
        }
    }

    [Then("no file under the root was created, modified or deleted")]
    public void ThenNoFileUnderTheRootWasCreatedModifiedOrDeleted() =>
        Snapshot(Tree.Root).Should().BeEquivalentTo(_snapshot ?? throw new InvalidOperationException("No snapshot was taken."));

    [AfterScenario]
    public void DeleteRoots()
    {
        _tree?.Dispose();
        if (_nested is not null && Directory.Exists(_nested))
        {
            Directory.Delete(Path.GetFullPath(Path.Combine(_nested, "..", "..", "..", "..", "..", "..")), recursive: true);
        }
    }

    private SpechtTree Tree => _tree ?? throw new InvalidOperationException("No repository root was prepared.");

    private string Nested => _nested ?? throw new InvalidOperationException("No nested root was named.");

    private SpechtViolation MissingFrontmatter =>
        Tree.Run().Violations.Should().ContainSingle(violation => violation.RuleId == RuleIds.Under(Tree, "SPEC001")).Which;

    private string[] Violations => Tree.Run().Violations.Select(static violation => violation.ToString()).ToArray();

    private IReadOnlyList<string> Summary => new SpechtReportDocumentMapper().Map(Tree.Run()).SummaryLines();

    private string[] Expected => [.. Violations, .. Summary];

    [GeneratedRegex(@"^(?<file>[^\s(:][^(:]*)(\((?<line>\d+)\))?: (?<severity>error|warning) (?<rule>SPEC\d{3,4}): \S.*$")]
    private static partial Regex Diagnostic();

    [GeneratedRegex(@"\e\[[0-9;]*m")]
    private static partial Regex SgrEscape();

    private static string[] Lines(string output) =>
        output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static void Copy(string from, string to)
    {
        foreach (var directory in Directory.GetDirectories(from, "*", SearchOption.AllDirectories))
        {
            Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, directory)));
        }

        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
        {
            File.Copy(file, Path.Combine(to, Path.GetRelativePath(from, file)));
        }
    }

    private static Dictionary<string, string> Snapshot(string root) =>
        Directory.EnumerateFiles(root, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = 0 })
            .ToDictionary(
                file => Path.GetRelativePath(root, file).Replace(Path.DirectorySeparatorChar, '/'),
                static file => $"{new FileInfo(file).Length}:{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))}",
                StringComparer.Ordinal);

    private string[] ViolationLines() => Lines(_stdout).SkipLast(Summary.Count).ToArray();

    private string LineReporting(SpechtViolation violation) =>
        ViolationLines()
            .Should()
            .ContainSingle(line => line.Contains($" {violation.RuleId}: {violation.Message}", StringComparison.Ordinal))
            .Which;

    private string SummaryLine(int index)
    {
        var tail = Lines(_stdout).TakeLast(Summary.Count).ToArray();
        tail.Should().HaveCount(Summary.Count, _stdout);
        return tail[index];
    }

    private void Launch(string workingDirectory, params string[] args) =>
        (_stdout, _stderr, _exitCode) = AcceptanceTool.Launch(workingDirectory, args);

    private void Reject(string rejected, params string[] args)
    {
        _rejected = rejected;
        Launch(Tree.Root, args);
    }

    private const string ReportDirectory = "report.json";

    private const string TwoClaims =
        "## 3. Acceptance Criteria\n\n| ID | Claim | Source | Status |\n| -- | ----- | ------ | ------ |\n"
            + "| B-001 | It does the thing. | brd | Active |\n| B-002 | It does another thing. | brd | Active |\n";

    private SpechtTree? _tree;
    private string? _nested;
    private string? _typed;
    private Dictionary<string, string>? _snapshot;
    private string? _rejected;
    private (string Stdout, string Stderr, int ExitCode)? _without;
    private string _stdout = string.Empty;
    private string _stderr = string.Empty;
    private int _exitCode = -1;
    private bool _ruleFails;
}

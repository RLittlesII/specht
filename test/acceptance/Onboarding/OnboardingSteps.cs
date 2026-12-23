using AwesomeAssertions;
using Markdig;
using Markdig.Syntax;
using Reqnroll;
using Specht.Evaluation;
using Specht.Model;
using Specht.Tests.Engine.Baseline;
using Specht.Tests.Shared;

namespace Specht.Acceptance.Onboarding;

/// <summary>
/// Steps for <c>src/tool/Features/Onboarding/.spec/onboarding-report.feature</c> (<c>0001-F15</c>): item 0385 binds B-001,
/// B-002, B-004 to B-006, B-008, B-009 and B-011 to B-013. Each launches the built tool in the root, as a shell launches it,
/// so a scenario sees stdout, stderr and the exit code apart. A request is <c>specht onboard --output onboarding.md</c>,
/// <c>--output</c> being required (B-009); "without a path for its file" leaves it out, and "for a root that does not exist"
/// adds <c>--root does-not-exist</c>. A tree "whose check reports findings" is the baseline tree, pinned to <c>0.1.0</c>,
/// whose findings span many rules and carry an identifier or none. What "that execution" found is the engine's run over the
/// same tree in process, which the check's determinism makes the launched run's (C-1); that the command calls the check once
/// is pinned in process by <c>OnboardCommandIntegrationTests</c>, and here each finding of the run is printed once. A rule's
/// definition is the page the version the run reports ships for its id (A-2). Item 0386 binds B-003, B-007, B-010 and B-014
/// to B-019: the file is read at the path the request typed, resolved from the directory the tool was launched in, which is
/// the root unless a scenario names another; a file's findings are the lines of its fenced blocks that hold findings and
/// nothing else, read with Markdig. The file system refuses a write to a path that is a directory, to one whose directory
/// would be a file, and to a read-only file, each refused on every platform the tool runs on. Item 0462 binds B-020 and B-021:
/// the earlier file moves to a directory of its own, so the root stays writable, and its removal is refused by that directory,
/// without write permission, on Linux and macOS, where a read-only file can be deleted, and by the read-only file on Windows.
/// </summary>
[Binding]
[Scope(Feature = "The onboarding report")]
public sealed class OnboardingSteps
{
    [Given("a repository root with a valid Specht manifest")]
    public void GivenARootWithAValidManifest() => _tree = new SpechtTree();

    [Given("a repository root whose specifications would produce findings with rule ids, severities, paths, lines, and identifiers")]
    public void GivenFindingsWithAndWithoutIdentifiers()
    {
        BaselineTree.Write(Tree);
        var violations = Expected.Violations;
        violations.Should().Contain(static violation => violation.Identifier != null).And.Contain(static violation => violation.Identifier == null);
    }

    [Given("a repository root whose check reports findings")]
    public void GivenARootWhoseCheckReportsFindings()
    {
        BaselineTree.Write(Tree);
        Expected.Violations.Should().NotBeEmpty();
    }

    [Given("a repository root whose check reports findings under multiple rules")]
    public void GivenFindingsUnderMultipleRules()
    {
        BaselineTree.Write(Tree);
        Expected.Violations.Select(static violation => violation.RuleId).Distinct(StringComparer.Ordinal).Should().HaveCountGreaterThan(1);
    }

    [Given("the check reports findings")]
    public void GivenTheCheckReportsFindings() => BaselineTree.Write(Tree);

    [Given("a repository root whose specifications would produce a finding for a rule")]
    public void GivenAFindingForARule()
    {
        Tree.WriteFeature("0001", "F1", new Dictionary<string, string> { ["priority"] = "wrong" });
        Expected.Violations.Should().NotBeEmpty();
    }

    [Given("a repository root whose check reports no findings")]
    [Given("the check reports no findings")]
    public void GivenNoFindings() => Expected.Violations.Should().BeEmpty();

    [Given("the manifest has been removed from the root")]
    public void GivenTheManifestRemoved() => File.Delete(Path.Combine(Tree.Root, SpechtTree.ManifestPath));

    [Given("the manifest has been replaced with one that is not valid")]
    public void GivenAnInvalidManifest() => Tree.WriteRaw(SpechtTree.ManifestPath, "{ \"sections\": ");

    [Given("a file an earlier run wrote at the report's path")]
    public void GivenAnEarlierFile()
    {
        _earlier = string.Concat(Enumerable.Repeat("an earlier run's longer report\n", 50));
        File.WriteAllText(OutputFile, _earlier);
    }

    [Given("no file at the report's path")]
    public void GivenNoFileAtThePath() => File.Exists(OutputFile).Should().BeFalse();

    [Given("the file system refuses a write to that path")]
    public void GivenTheWriteIsRefused()
    {
        if (File.Exists(OutputFile))
        {
            File.SetAttributes(OutputFile, FileAttributes.ReadOnly);
            return;
        }

        _output = "blocker/onboarding.md";
        File.WriteAllText(Path.Combine(WorkingDirectory, "blocker"), "a file, not a directory\n");
    }

    [Given("the file system refuses to remove that file")]
    public void GivenTheRemovalIsRefused()
    {
        var earlier = OutputFile;
        _output = "locked/onboarding.md";
        var directory = Directory.CreateDirectory(Path.Combine(WorkingDirectory, "locked")).FullName;
        File.Move(earlier, OutputFile);
        if (OperatingSystem.IsWindows())
        {
            File.SetAttributes(OutputFile, FileAttributes.ReadOnly);
            return;
        }

        _locked = directory;
        File.SetUnixFileMode(directory, UnixFileMode.UserRead | UnixFileMode.UserExecute);
    }

    [Given("a root other than the working directory")]
    public void GivenAnotherWorkingDirectory()
    {
        BaselineTree.Write(Tree);
        _workingDirectory = Directory.CreateDirectory(Path.Combine(Tree.Root, "work")).FullName;
    }

    [When("an onboarding report is requested")]
    [When("an onboarding report is requested with a path for its file")]
    [When("an onboarding report is requested with that path")]
    public void WhenRequested() => _result = AcceptanceTool.Launch(WorkingDirectory, "onboard", "--output", _output);

    [When("an onboarding report is requested with a path the file system refuses to write")]
    public void WhenRequestedWithARefusedPath()
    {
        Directory.CreateDirectory(OutputFile);
        WhenRequested();
    }

    [When("an onboarding report is requested with a path under directories that do not exist")]
    public void WhenRequestedUnderNewDirectories()
    {
        _output = "reports/new/onboarding.md";
        Directory.Exists(Path.Combine(WorkingDirectory, "reports")).Should().BeFalse();
        WhenRequested();
    }

    [When("an onboarding report is requested for that root with a relative path for its file")]
    public void WhenRequestedForThatRoot() =>
        _result = AcceptanceTool.Launch(WorkingDirectory, "onboard", "--root", Tree.Root, "--output", _output);

    [When("an onboarding report is requested without a path for its file")]
    public void WhenRequestedWithoutAPath() => _result = AcceptanceTool.Launch(Tree.Root, "onboard");

    [When("an onboarding report is requested for a root that does not exist, with a path for its file")]
    public void WhenRequestedForAMissingRoot() =>
        _result = AcceptanceTool.Launch(Tree.Root, "onboard", "--root", MissingRoot, "--output", _output);

    [When("an onboarding report is requested for a root that does not exist, without a path for its file")]
    public void WhenRequestedForAMissingRootWithoutAPath() => _result = AcceptanceTool.Launch(Tree.Root, "onboard", "--root", MissingRoot);

    [When("the check runs without an onboarding report request")]
    public void WhenTheCheckRuns() => _result = AcceptanceTool.Launch(Tree.Root);

    [Then("the report includes every finding of one run of the check, as many times as that run reports it")]
    public void ThenEachFindingOfOneRunIsPrintedAsOftenAsItIsReported()
    {
        _result.ExitCode.Should().Be(0, _result.Stderr);
        var lines = Lines;
        foreach (var finding in Expected.Violations.GroupBy(static violation => violation.ToString(), StringComparer.Ordinal))
        {
            lines.Count(line => string.Equals(line, finding.Key, StringComparison.Ordinal)).Should().Be(finding.Count(), finding.Key);
        }
    }

    [Then("the report identifies the violation message and evidence that triggered the finding")]
    public void ThenEveryFindingIsPrinted()
    {
        _result.ExitCode.Should().Be(0, _result.Stderr);
        Lines.Should().Contain(Expected.Violations.Select(static violation => violation.ToString()));
    }

    [Then("each finding retains its rule id, severity, repository-relative path, and line")]
    public void ThenEachFindingRetainsItsLocation()
    {
        var lines = Lines;
        foreach (var violation in Expected.Violations)
        {
            var severity = violation.Severity == SpechtSeverity.Error ? "error" : "warning";
            var position = violation.Line > 0 ? $"({violation.Line})" : string.Empty;
            lines.Should().Contain(line => line.StartsWith($"{violation.File}{position}: {severity} {violation.RuleId}: ", StringComparison.Ordinal),
                violation.ToString());
        }

        _result.Stdout.Should().NotContain(Tree.Root);
    }

    [Then("each finding includes its identifier when one is present")]
    public void ThenEachFindingIncludesItsIdentifier()
    {
        var lines = Lines;
        foreach (var violation in Expected.Violations.Where(static violation => violation.Identifier != null))
        {
            lines.Should().Contain(line => line.StartsWith($"{violation.File}", StringComparison.Ordinal)
                && line.EndsWith($": {violation.Message} [{violation.Identifier}]", StringComparison.Ordinal), violation.ToString());
        }
    }

    [Then("the report gives the selected schema version's definition of the rule")]
    public void ThenTheDefinitionIsGiven()
    {
        _result.ExitCode.Should().Be(0, _result.Stderr);
        foreach (var page in Pages.Values)
        {
            Stdout.Should().Contain(page);
        }
    }

    [Then("the report groups findings by rule")]
    public void ThenFindingsAreGroupedByRule()
    {
        _result.ExitCode.Should().Be(0, _result.Stderr);
        var stdout = Stdout;
        var starts = Pages.ToDictionary(static page => page.Key, page => stdout.IndexOf(page.Value, StringComparison.Ordinal), StringComparer.Ordinal);
        starts.Values.Should().NotContain(-1);
        foreach (var violation in Expected.Violations)
        {
            var start = starts[violation.RuleId];
            var end = starts.Values.Where(other => other > start).DefaultIfEmpty(stdout.Length).Min();
            var position = stdout.IndexOf(violation.ToString(), start, StringComparison.Ordinal);
            position.Should().BeInRange(start, end - 1, $"{violation} is printed after {violation.RuleId}'s definition and before the next rule's");
        }
    }

    [Then("the report gives the total number of findings")]
    public void ThenTheTotalIsGiven() => Lines.Should().Contain($"total: {Expected.Violations.Count}");

    [Then("the report says that no findings were reported")]
    public void ThenNoFindingsAreReported()
    {
        _result.ExitCode.Should().Be(0, _result.Stderr);
        Lines.Should().Contain("no findings were reported");
    }

    [Then("its output and exit code are unchanged by this Feature")]
    public void ThenTheCheckIsUnchanged()
    {
        _result.ExitCode.Should().Be(1, _result.Stderr);
        var golden = GoldenReport.Read().Select(static verdict => new SpechtViolation(
            verdict.RuleId,
            verdict.Severity == "error" ? SpechtSeverity.Error : SpechtSeverity.Warning,
            verdict.File,
            verdict.Line,
            verdict.Identifier,
            verdict.Message).ToString()).ToList();
        Lines.Take(golden.Count).Should().Equal(golden);
        foreach (var page in Pages.Values)
        {
            Stdout.Should().NotContain(page);
        }
    }

    [Then("the reason for the failure is written to standard error")]
    public void ThenTheReasonIsOnStandardError() =>
        _result.Stderr.Trim().Should().StartWith("specht: ").And.NotContain(UsageLine);

    [Then("the command's usage is written to standard error")]
    public void ThenTheUsageIsOnStandardError() => _result.Stderr.Should().Contain(UsageLine);

    [Then("nothing is written to standard output")]
    public void ThenNothingOnStandardOutput() => _result.Stdout.Should().BeEmpty();

    [Then("only the {word} failure is reported")]
    public void ThenOnlyTheFailureIsReported(string failure)
    {
        failure.Should().Be("usage", "B-013's examples name the usage failure alone");
        _result.Stderr.Trim().Should().Be(UsageLine);
        _result.Stdout.Should().BeEmpty();
    }

    [Then("a Markdown report is written at that path")]
    [Then("the report is written at that path")]
    [Then("the report is written at that path under the working directory")]
    public void ThenTheFileIsWritten()
    {
        _result.ExitCode.Should().Be(0, _result.Stderr);
        File.Exists(OutputFile).Should().BeTrue(_result.Stderr);
        File.Exists(Path.Combine(Tree.Root, _output)).Should().Be(_workingDirectory is null);
    }

    [Then("the terminal report and the file contain the same complete set of findings from the check")]
    public void ThenTheFileHoldsTheTerminalsFindings()
    {
        var findings = Expected.Violations.Select(static violation => violation.ToString()).ToList();
        var printed = Lines.Where(findings.Contains).ToList();
        var blocks = Markdown.Parse(File.ReadAllText(OutputFile)).Descendants<FencedCodeBlock>()
            .Select(static block => block.Lines.ToString().ReplaceLineEndings("\n").Split('\n'))
            .Where(lines => lines.Any(findings.Contains))
            .ToList();
        blocks.Should().AllSatisfy(lines => lines.Should().OnlyContain(line => findings.Contains(line)));
        printed.Should().BeEquivalentTo(findings);
        blocks.SelectMany(static lines => lines).Should().Equal(printed);
    }

    [Then("a line naming the path that could not be written is written to standard error")]
    public void ThenTheUnwrittenPathIsOnStandardError()
    {
        var stderr = _result.Stderr.Trim();
        stderr.Should().StartWith("specht: ").And.Contain($"'{_output}'").And.NotContain("\n").And.NotContain(Tree.Root);
    }

    [Then("a line naming the path that could not be removed follows it on standard error")]
    public void ThenTheUnremovedPathFollowsOnStandardError()
    {
        var lines = _result.Stderr.TrimEnd().ReplaceLineEndings("\n").Split('\n');
        lines.Should().HaveCount(2, _result.Stderr);
        lines[1].Should().Be($"specht: '{_output}' could not be removed.");
        _result.Stderr.Should().NotContain(Tree.Root);
    }

    [Then("those directories are created")]
    public void ThenTheDirectoriesAreCreated() =>
        Directory.Exists(Path.Combine(WorkingDirectory, "reports", "new")).Should().BeTrue(_result.Stderr);

    [Then("none of those directories is created")]
    public void ThenNoDirectoryIsCreated() => Directory.Exists(Path.Combine(WorkingDirectory, "reports")).Should().BeFalse(_result.Stderr);

    [Then("the file holds only this run's report")]
    public void ThenTheFileHoldsOnlyThisRun()
    {
        _result.ExitCode.Should().Be(0, _result.Stderr);
        File.ReadAllText(OutputFile).Should().NotBe(_earlier);
        var fresh = AcceptanceTool.Launch(WorkingDirectory, "onboard", "--output", "fresh.md");
        fresh.ExitCode.Should().Be(0, fresh.Stderr);
        File.ReadAllText(OutputFile).Should().Be(File.ReadAllText(Path.Combine(WorkingDirectory, "fresh.md")));
    }

    [Then("no file is left at that path")]
    [Then("the path holds no file")]
    public void ThenNoFileIsLeft() => File.Exists(OutputFile).Should().BeFalse("exit {0}; stderr: {1}", _result.ExitCode, _result.Stderr);

    [Then("the path holds that earlier file, unchanged")]
    public void ThenTheEarlierFileIsUnchanged()
    {
        _result.ExitCode.Should().Be(4, _result.Stderr);
        File.ReadAllText(OutputFile).Should().Be(_earlier);
    }

    [Then("that earlier file is unchanged")]
    public void ThenTheUnremovedFileIsUnchanged()
    {
        _result.ExitCode.Should().Be(2, _result.Stderr);
        File.ReadAllText(OutputFile).Should().Be(_earlier);
    }

    [Then("the command exits with code {int}")]
    public void ThenTheExitCode(int code) => _result.ExitCode.Should().Be(code, _result.Stderr);

    [AfterScenario]
    public void DisposeTree()
    {
        if (_locked is not null && !OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(_locked, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        if (_tree is not null && File.Exists(OutputFile))
        {
            File.SetAttributes(OutputFile, FileAttributes.Normal);
        }

        _tree?.Dispose();
    }

    private SpechtTree Tree => _tree ?? throw new InvalidOperationException("No repository root was prepared.");

    private SpechtReport Expected => field ??= Tree.Run();

    private IReadOnlyDictionary<string, string> Pages
    {
        get
        {
            var version = EngineServices.Versions().Find(Expected.SchemaVersion)
                ?? throw new InvalidOperationException($"No shipped version {Expected.SchemaVersion}.");
            return Expected.Violations.Select(static violation => violation.RuleId).Distinct(StringComparer.Ordinal)
                .ToDictionary(static id => id, id => version.RulePages[id].ReplaceLineEndings("\n"), StringComparer.Ordinal);
        }
    }

    private string WorkingDirectory => _workingDirectory ?? Tree.Root;

    private string OutputFile => Path.Combine(WorkingDirectory, _output);

    private string Stdout => _result.Stdout.ReplaceLineEndings("\n");

    private string[] Lines => Stdout.Split('\n');

    private const string OutputPath = "onboarding.md";

    private const string MissingRoot = "does-not-exist";

    private const string UsageLine = "specht onboard [--root <dir>] --output <path>";

    private SpechtTree? _tree;

    private string _output = OutputPath;

    private string? _workingDirectory;

    private string? _earlier;

    private string? _locked;

    private (string Stdout, string Stderr, int ExitCode) _result;
}

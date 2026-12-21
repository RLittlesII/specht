using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Reconciliation;

public sealed partial class ReconciliationSteps
{
    [Given("a current compilation-only artifact of a declared production project")]
    public void GivenCompilationOnlyOfProduction() => DeclareCompilationOnly(null);

    [Given("a current compilation-only artifact carrying a claim's resolved implementation binding")]
    public void GivenCompilationOnlyImplementation() => DeclareCompilationOnly("implements");

    [Given("a current compilation-only artifact carrying a binding to a claim")]
    public void GivenCompilationOnlyBinding() => DeclareCompilationOnly("verifies");

    [Given("no test artifact carries a test binding to that claim")]
    public void GivenNoTestArtifactBinding() => _binding = false;

    [Given("a compilation-only artifact whose production assembly changed after it was written")]
    public void GivenChangedCompilationOnly()
    {
        DeclareCompilationOnly(null);
        _compilationOnlyChanged = true;
    }

    [Given("it carries a claim's resolved implementation binding")]
    public void GivenItCarriesImplementation() => _compilationOnlyRole = "implements";

    [Given("no current evidence carries that claim's implementation binding")]
    public void GivenNoCurrentImplementation() { }

    [Given("a claim whose implementation link only a current compilation-only artifact satisfies")]
    public void GivenImplementationOnlyFromCompilationOnly()
    {
        DeclareCompilationOnly("implements");
        _tree.Require("implementation", true);
    }

    [Given("a well-formed compilation-only artifact of a project the consumer has not declared")]
    public void GivenUndeclaredCompilationOnly()
    {
        _compilationOnlyProject = UndeclaredProject;
        _tree.Require("implementation", true);
    }

    [Given("a supplied compilation-only artifact that cannot be read and names a project the consumer has not declared")]
    public void GivenUnreadableUndeclaredCompilationOnly()
    {
        _compilationOnlyProject = UndeclaredProject;
        _compilationOnlyUnreadable = true;
    }

    [Given("a current compilation-only artifact of a declared test project whose evidence is required")]
    public void GivenCompilationOnlyOfTestProject() => _compilationOnlyProject = TestProject;

    [Given("no test artifact of that project is supplied")]
    public void GivenNoTestArtifact() => _compilationOnlyReplacesTestArtifact = true;

    [Then("neither deferred cases nor a missing compilation are reported for the production project")]
    public void ThenNoDeferredOrMissingCompilation() => Report()["findings"]!.AsArray()
        .Where(static item => item!["kind"]!.GetValue<string>() is "deferredCases" or "missingCompilation")
        .SelectMany(static item => new[] { item!["path"]!.GetValue<string>(), item["identity"]!.GetValue<string>() })
        .Should().NotContain([ProductionProject, CompilationOnlyFile]);

    [Then("that claim's implementation link is reported satisfied")]
    public void ThenImplementationSatisfied() => Claim()["links"]!["implementation"]!["state"]!.GetValue<string>().Should().Be("satisfied");

    [Then("that claim's test link is reported missing")]
    public void ThenTestLinkMissing() => Claim()["links"]!["test"]!["state"]!.GetValue<string>().Should().Be("missing");

    [Then("the compilation-only artifact is reported stale and its bindings are excluded")]
    public void ThenCompilationOnlyStale()
    {
        Report()["scope"]!["supplied"]!.AsArray().Single(static item => item!["path"]!.GetValue<string>() == CompilationOnlyFile)!["state"]!
            .GetValue<string>().Should().NotBe("current");
        Report()["findings"]!.AsArray().Should().Contain(static item => item!["kind"]!.GetValue<string>() == "staleEvidence"
            && item["path"]!.GetValue<string>() == CompilationOnlyFile);
        Report()["bindings"]!.AsArray().Where(static item => item!["evidence"]!.GetValue<string>() == CompilationOnlyFile)
            .Should().NotBeEmpty().And.OnlyContain(static item => !item!["current"]!.GetValue<bool>());
    }

    [Then("that claim's implementation link is reported missing")]
    public void ThenImplementationMissing() => Claim()["links"]!["implementation"]!["state"]!.GetValue<string>().Should().Be("missing");

    [Then("no case and no outcome are added to that claim")]
    public void ThenNoCaseOrOutcomeAdded()
    {
        Claim()["cases"]!.AsArray().Select(static item => item!.GetValue<string>()).Should().Equal("case-1");
        Report()["cases"]!.AsArray().Should().NotContain(static row => row!["evidence"]!.GetValue<string>() == CompilationOnlyFile);
        Report()["summary"]!["execution"]!["passed"]!.GetValue<int>().Should().Be(1);
    }

    [Then("no link of that claim is satisfied from it")]
    public void ThenNoLinkFromUndeclared()
    {
        var link = Claim()["links"]!["implementation"];
        link.Should().NotBeNull();
        link!["state"]!.GetValue<string>().Should().NotBe("satisfied");
    }

    [Then("no finding is reported for it")]
    public void ThenNoFindingForUndeclared() => Report()["findings"]!.AsArray()
        .SelectMany(static item => new[] { item!["path"]!.GetValue<string>(), item["identity"]!.GetValue<string>() })
        .Should().NotContain([UndeclaredProject, CompilationOnlyFile]);

    [Then("it is reported as invalid input at its evidence path")]
    public void ThenUnreadableInvalidInput() => Report()["findings"]!.AsArray().Should().Contain(static item =>
        item!["kind"]!.GetValue<string>() == "invalidInput" && item["path"]!.GetValue<string>() == CompilationOnlyFile);

    [Then("that project's compilation is reported missing")]
    public void ThenTestProjectCompilationMissing() => Report()["findings"]!.AsArray().Should().Contain(static item =>
        item!["kind"]!.GetValue<string>() == "missingCompilation" && item["path"]!.GetValue<string>() == TestProject);

    private void DeclareCompilationOnly(string? role)
    {
        _tree.DeclareProduction(ProductionProject);
        _compilationOnlyProject = ProductionProject;
        _compilationOnlyRole = role;
    }

    private string[] WriteCompilationOnly()
    {
        if (_compilationOnlyProject is null)
        {
            return [];
        }

        var file = _compilationOnlyReplacesTestArtifact ? "evidence.json" : CompilationOnlyFile;
        _tree.WriteCompilationOnly(file, _compilationOnlyProject, _compilationOnlyRole, !_compilationOnlyUnreadable);
        if (_compilationOnlyChanged)
        {
            File.AppendAllText(Path.Combine(_tree.Root, _compilationOnlyProject[..^".csproj".Length] + ".dll"), "\n");
        }

        return _compilationOnlyReplacesTestArtifact ? [] : [CompilationOnlyFile];
    }

    private const string CompilationOnlyFile = "compilation.json";
    private const string ProductionProject = "src/app/app.csproj";
    private const string UndeclaredProject = "src/other/other.csproj";
    private const string TestProject = "test/tests.csproj";

    private string? _compilationOnlyProject;
    private string? _compilationOnlyRole;
    private bool _compilationOnlyChanged;
    private bool _compilationOnlyUnreadable;
    private bool _compilationOnlyReplacesTestArtifact;
}

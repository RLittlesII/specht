using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AwesomeAssertions;
using Reqnroll;
using Specht.Model;
using Specht.Tool.Features.Evidence;

namespace Specht.Acceptance.CodeAnalysis;

public sealed partial class CodeAnalysisPackageSteps
{
    [Given("^a consumer test project run by (Microsoft Testing Platform|VSTest) that says nothing about collecting test evidence$")]
    public async Task GivenATestProjectCollectingByDefault(string runner)
    {
        await GivenConsumerInstallingThePackage();
        RunBy(runner, null);
    }

    [Given("^a consumer test project run by (Microsoft Testing Platform|VSTest) that opts out of collecting test evidence$")]
    public async Task GivenATestProjectOptedOutUnder(string runner)
    {
        await GivenConsumerInstallingThePackage();
        RunBy(runner, "false");
    }

    [Given("a consumer test project that opts out of collecting test evidence")]
    [Given("a consumer test project with mandatory test bindings that opts out of collecting test evidence")]
    public async Task GivenATestProjectOptedOut()
    {
        await GivenATestProjectOptedOutUnder("VSTest");
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        manifest["codeAnalysis"]!["mappings"]!["/policy"] = "/codeAnalysis";
        manifest["codeAnalysis"]!["requiredLinks"] = new JsonObject { ["test"] = true };
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
    }

    [Given("the consumer supplies test evidence collected another way")]
    public async Task GivenEvidenceCollectedAnotherWay() => await GivenConsumerDeclaresTestEvidence();

    [Given("the consumer supplies no test evidence")]
    public void GivenNoTestEvidence() => _evidence = null;

    [When("the project is built and evidence is reconciled")]
    public async Task WhenBuiltAndReconciled()
    {
        await WhenConsumerProjectIsAnalyzed();
        WhenEvidenceIsReconciled();
    }

    [When("evidence is reconciled")]
    public void WhenEvidenceIsReconciled()
    {
        var produced = Path.Combine(_consumer!, "obj", "specht-test-evidence");
        _reconciliation = new EvidenceReconciler(new SpechtDocumentParser(new FrontmatterReader()))
            .Reconcile(_consumer!, Directory.Exists(produced) ? ["obj/specht-test-evidence"] : [], null);
    }

    [Then("Specht evidence collection is registered with its runner")]
    public async Task ThenCollectionIsRegistered()
    {
        _exitCode.Should().Be(0, _analysis);
        var registration = await Registration();
        if (_runner == MicrosoftTestingPlatform)
        {
            Identities(registration, "TestingPlatformBuilderHook").Should().Contain(MtpBuilderHook);
            Identities(registration, "Reference").Should()
                .Contain(static reference => reference.EndsWith("Specht.TestEvidence.Mtp.dll", StringComparison.Ordinal));
        }
        else
        {
            Property(registration, "VSTestLogger").Split(';').Should().Contain("specht");
            Property(registration, "VSTestTestAdapterPath").Should().Contain("build/vstest/");
        }
    }

    [Then("the runner is told where to write the evidence")]
    public async Task ThenTheRunnerIsToldWhereToWrite()
    {
        var configuration = Path.Combine(Output(), "specht.test-evidence.config.json");
        File.Exists(configuration).Should().BeTrue(_analysis);
        JsonNode.Parse(await File.ReadAllTextAsync(configuration))!["outputPath"]!.GetValue<string>().Should()
            .EndWith("obj/specht-test-evidence/Consumer-net10.0.json");
    }

    [Then("no Specht evidence collector is registered with its runner")]
    public async Task ThenNoCollectorIsRegistered()
    {
        _exitCode.Should().Be(0, _analysis);
        var registration = await Registration();
        Identities(registration, "TestingPlatformBuilderHook").Should().NotContain(MtpBuilderHook);
        Identities(registration, "Reference").Should().NotContain(static reference => reference.Contains("build/runner/", StringComparison.Ordinal));
        Property(registration, "VSTestLogger").Split(';').Should().NotContain("specht");
        Property(registration, "VSTestTestAdapterPath").Should().NotContain("build/vstest/");
    }

    [Then("no part of the collector is placed beside the project's tests")]
    public void ThenNoCollectorFileInTheOutput()
    {
        Directory.GetFiles(Output()).Select(Path.GetFileName).Should()
            .NotContain(static file => file!.StartsWith("Specht.TestEvidence.", StringComparison.Ordinal));
        Directory.Exists(Path.Combine(Output(), "specht-collector")).Should().BeFalse();
    }

    [Then("no runner configuration is written for it")]
    public void ThenNoRunnerConfiguration()
    {
        _exitCode.Should().Be(0, _analysis);
        File.Exists(Path.Combine(Output(), "specht.test-evidence.config.json")).Should().BeFalse();
    }

    [Then("the supplied evidence and the consumer's specification inputs reach the analysis")]
    public void ThenSuppliedInputsReachTheAnalysis()
    {
        _exitCode.Should().Be(0, _analysis);
        _analysis.Should().Contain("SPECHT-INPUT:test-evidence|evidence/Sample.json");
        _analysis.Should().Contain("SPECHT-INPUT:configuration|.specht/manifest.json");
        _analysis.Should().Contain("SPECHT-INPUT:feature|src/Feature/.spec/README.md");
        _analysis.Should().Contain("SPECHT-INPUT:schema|" + DefaultFeatureSchema);
        _analysis.Should().Contain("warning SPCT0007: M:Sample.Run requires verifies");
    }

    [Then("the build succeeds with test recognition provisional")]
    public void ThenTheBuildSucceedsProvisionally()
    {
        _exitCode.Should().Be(0, _analysis);
        _analysis.Should().NotContain("SPCT");
    }

    [Then("reconciliation is reported incomplete, as for a project whose evidence was never collected")]
    public void ThenReconciliationIsIncomplete()
    {
        _reconciliation!.ExitCode.Should().Be(2, _reconciliation.Report.ToJsonString());
        _reconciliation.Report["inputState"]!["state"]!.GetValue<string>().Should().Be("incomplete");
        Findings().Select(static finding => finding["kind"]!.GetValue<string>()).Should().Contain("missingCompilation");
    }

    [Then("no claim is counted as covered or exempt because of the opt-out")]
    public void ThenNoClaimIsCoveredOrExempt()
    {
        var summary = _reconciliation!.Report["summary"]!;
        summary["selectedClaims"]!.GetValue<int>().Should().BePositive();
        summary["coveredClaims"]!.GetValue<int>().Should().Be(0);
        summary["exemptClaims"]!.GetValue<int>().Should().Be(0);
    }

    [Then("no finding reports the opt-out itself")]
    public void ThenNoFindingReportsTheOptOut() =>
        Findings().Select(static finding => finding["message"]!.GetValue<string>()).Should()
            .NotContain(static message => message.Contains("SpechtCollectTestEvidence", StringComparison.Ordinal)
                || Regex.IsMatch(message, "opt(ed|s)?[ -]?out", RegexOptions.IgnoreCase));

    private static string[] Identities(JsonNode registration, string item) =>
        registration["Items"]?[item]?.AsArray().Select(static node => node!["Identity"]!.GetValue<string>().Replace('\\', '/')).ToArray() ?? [];

    private static string Property(JsonNode registration, string property) =>
        registration["Properties"]![property]!.GetValue<string>().Replace('\\', '/');

    private void RunBy(string runner, string? collect)
    {
        _runner = runner;
        var setting = collect is null ? string.Empty : $"<SpechtCollectTestEvidence>{collect}</SpechtCollectTestEvidence>";
        var platform = runner == MicrosoftTestingPlatform ? "true" : "false";
        _items += $"""
            <PropertyGroup>
              <IsTestProject>true</IsTestProject>
              <IsTestingPlatformApplication>{platform}</IsTestingPlatformApplication>
              {setting}
            </PropertyGroup>
            """;
    }

    private async Task<JsonNode> Registration()
    {
        var result = Path.Combine(_consumer!, "obj", "specht-runner-registration.json");
        var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("msbuild", Path.Combine(_consumer!, "Consumer.csproj"), "-target:ResolveAssemblyReferences",
            "-getItem:TestingPlatformBuilderHook", "-getItem:Reference", "-getProperty:VSTestLogger", "-getProperty:VSTestTestAdapterPath",
            $"-getResultOutputFile:{result}", "-nologo");
        ExitCode.Should().Be(0, Stdout + Stderr);
        return JsonNode.Parse(await File.ReadAllTextAsync(result))!;
    }

    private string Output() => Path.Combine(_consumer!, "bin", "Debug", "net10.0");

    private JsonNode[] Findings() => _reconciliation!.Report["findings"]!.AsArray().Select(static finding => finding!).ToArray();

    private const string MicrosoftTestingPlatform = "Microsoft Testing Platform";
    private const string MtpBuilderHook = "D8CB5E70-324E-42A5-9A61-75B6D2AC1084";
    private string? _runner;
    private EvidenceResult? _reconciliation;
}

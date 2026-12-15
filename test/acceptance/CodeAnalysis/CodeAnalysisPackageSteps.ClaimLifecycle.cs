using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.CodeAnalysis;

public sealed partial class CodeAnalysisPackageSteps
{
    [Given("a consumer whose Feature has a claim with the status {string}")]
    public async Task GivenAClaimWithTheStatus(string status)
    {
        await GivenConsumerInstallingThePackage();
        _claims.Add(("B-001", status));
        await WriteClaims();
    }

    [Given("the consumer maps no claim status spellings")]
    public async Task GivenNoClaimStatusMapping() =>
        (await Manifest())["codeAnalysis"]!["records"]!.AsObject().ContainsKey("claimStatuses").Should().BeFalse();

    [Given("another claim of that Feature is Active")]
    public async Task GivenAnotherActiveClaim()
    {
        _claims.Add(("B-002", "Active"));
        await WriteClaims();
    }

    [Given("a consumer whose Feature has the lifecycle {string}")]
    public async Task GivenAFeatureLifecycle(string lifecycle)
    {
        await GivenConsumerInstallingThePackage();
        _lifecycle = lifecycle;
        _claims.Add(("B-001", "Active"));
        await WriteClaims();
    }

    [Given("^that Feature's claims are read from (its claims table|native Gherkin claim files)$")]
    public async Task GivenTheClaimSource(string source)
    {
        if (source == "native Gherkin claim files")
        {
            await ReadClaimsFromGherkin();
        }

        (await Manifest())["codeAnalysis"]!["records"]!["claimSource"]?.GetValue<string>()
            .Should().Be(source == "its claims table" ? null : "gherkin");
    }

    [Given("a consumer that maps the claim status spelling {string} to the {word} state")]
    public async Task GivenAMappedClaimStatus(string spelling, string state)
    {
        await GivenConsumerInstallingThePackage();
        await MapClaimStatuses(new JsonObject { [spelling] = state });
    }

    [Given("a claim of its Feature has the status {string}")]
    public async Task GivenAClaimOfItsFeatureWithTheStatus(string status)
    {
        _claims.Add(("B-001", status));
        await WriteClaims();
    }

    [Given("a consumer whose Feature has a claim with an empty status")]
    public async Task GivenAnEmptyClaimStatus()
    {
        await GivenConsumerInstallingThePackage();
        var manifest = await Manifest();
        manifest["lifecycleOmissions"] = new JsonObject { ["feature"] = false, ["claim"] = true, ["adr"] = false };
        manifest["codeAnalysis"]!["mappings"]!["/omissions"] = "/lifecycleOmissions";
        await File.WriteAllTextAsync(ManifestPath, manifest.ToJsonString());
        _claims.Add(("B-001", string.Empty));
        await WriteClaims();
    }

    [Then("a binding to the claim with that status is reported as ineligible")]
    [Then("a binding to a claim of that Feature is reported as ineligible")]
    public void ThenTheBindingIsIneligible() => Ineligible("B-001");

    [Then("a binding to the Active claim is eligible")]
    public void ThenTheActiveClaimBindingIsEligible() => Eligible("B-002");

    [Then("a binding to that claim is reported as {word}")]
    public void ThenTheBindingIsReportedAs(string verdict)
    {
        if (verdict == "eligible")
        {
            Eligible("B-001");
        }
        else
        {
            verdict.Should().Be("ineligible");
            Ineligible("B-001");
        }
    }

    [Then("that claim's eligibility is the one the pinned schema gives an omitted lifecycle")]
    public async Task ThenTheEligibilityOfAnOmittedLifecycle()
    {
        var empty = Reported("B-001");
        _claims.Clear();
        _claims.Add(("B-001", null));
        await WriteClaims();

        (_analysis, _exitCode) = await Build();

        _analysis.Should().NotContain("SPCT0001");
        Reported("B-001").Should().Be(empty, _analysis);
        Reported("B-001").Should().BeFalse(_analysis);
    }

    private string ManifestPath => Path.Combine(_consumer!, ".specht", "manifest.json");

    private void Ineligible(string claim) =>
        _analysis.Should().MatchRegex(@"Bound\.cs\(\d+,\d+\): warning SPCT0006: feature=""F1"" claim=""" + claim + @"""");

    private void Eligible(string claim)
    {
        _analysis.Should().MatchRegex(@"Bound\.cs\(\d+,\d+\): warning SPCT0004: feature=""F1"" claim=""B-999""");
        Reported(claim).Should().BeFalse(_analysis);
    }

    private bool Reported(string claim) =>
        Regex.IsMatch(_analysis!, @"Bound\.cs\(\d+,\d+\): warning SPCT000[2-6]: feature=""F1"" claim=""" + claim + @"""");

    private async Task<JsonNode> Manifest() => JsonNode.Parse(await File.ReadAllTextAsync(ManifestPath))!;

    private async Task MapClaimStatuses(JsonObject statuses)
    {
        var manifest = await Manifest();
        manifest["codeAnalysis"]!["records"]!["claimStatuses"] = statuses;
        await File.WriteAllTextAsync(ManifestPath, manifest.ToJsonString());
    }

    private async Task WriteClaims()
    {
        var columns = _claims.Any(static claim => claim.Status is null) ? "| ID |\n| --- |\n" : "| ID | Status |\n| --- | --- |\n";
        var rows = string.Concat(_claims.Select(static claim => claim.Status is null
            ? "| " + claim.Id + " |\n" : "| " + claim.Id + " | " + claim.Status + " |\n"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "src", "Feature", ".spec", "README.md"),
            "---\nid: F1\nspec_status: " + _lifecycle + "\n---\n## Claims\n" + columns + rows);
        var members = string.Concat(_claims.Select(static claim => claim.Id).Append("B-999").Select(static id =>
            "    /// <implements feature=\"F1\" claim=\"" + id + "\" />\n    public void " + id.Replace("-", "_") + "() { }\n"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "src", "Bound.cs"), "public sealed class Bound\n{\n" + members + "}\n");
        if (!_items.Contains("GenerateDocumentationFile", StringComparison.Ordinal))
        {
            _items += "<PropertyGroup><GenerateDocumentationFile>true</GenerateDocumentationFile><NoWarn>$(NoWarn);CS1591</NoWarn></PropertyGroup>";
        }
    }

    private readonly List<(string Id, string? Status)> _claims = [];
    private string _lifecycle = "draft";
}

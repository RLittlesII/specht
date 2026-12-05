using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Docs;

/// <summary>
/// Steps for B-005 of <c>docs/.spec/docs-as-first-class-citizen.feature</c> (0002-F1, decision 0003). The release build
/// is the entry script's <c>Release</c> target over B-001's synthetic tree, skipping the targets B-001's default build
/// skips and the tag check, which runs only on a tag. NUKE also skips a dependency only skipped targets need, so
/// <c>Pack</c> runs: the tree gains a project at each other path it packs, none of them packable. The boundary shares
/// B-001's <c>When the default build runs</c>.
/// Each <c>Then</c> observes the documentation target in the run: its summary line, and what it writes under the tree's
/// <c>.artifacts/api/</c>.
/// </summary>
public sealed partial class ApiReferenceSteps
{
    [When("the release build runs")]
    public void WhenTheReleaseBuildRuns()
    {
        WriteSurface();
        Write("src/codeanalysis/codeanalysis.csproj", Library);
        Write("src/mcp/mcp.csproj", Library);
        Write("fixture.slnx", string.Concat(
            "<Solution>\n",
            "  <Project Path=\"src/specht/specht.csproj\" />\n  <Project Path=\"src/tool/tool.csproj\" />\n",
            "  <Project Path=\"src/codeanalysis/codeanalysis.csproj\" />\n  <Project Path=\"src/mcp/mcp.csproj\" />\n",
            "</Solution>\n"));
        RunTheBuild(["Release", .. NotInTheTree, "VerifyTag"]);
    }

    [Then("the documentation target runs as part of it")]
    public void ThenTheDocumentationTargetRunsAsPartOfIt()
    {
        _exitCode.Should().Be(0, _output);
        SummaryLine().Matches(_output).Where(static line => line.Groups[2].Value == "Succeeded").Select(static line => line.Groups[1].Value)
            .Should().Contain(Target, $"the release build runs the documentation target (B-005)\n{_output}");
        var reference = Path.Combine(_root, ".artifacts", "api");
        Directory.EnumerateFiles(reference, "*", SearchOption.AllDirectories).Select(File.ReadAllText)
            .Should().Contain(static page => page.Contains(DocumentedEngine, StringComparison.Ordinal),
                "the reference the release build writes documents the engine's public type (B-005)");
    }

    [Then("the documentation target does not run")]
    public void ThenTheDocumentationTargetDoesNotRun()
    {
        _exitCode.Should().Be(0, _output);
        var ran = SummaryLine().Matches(_output).Where(static line => line.Groups[2].Value is "Succeeded" or "Failed")
            .Select(static line => line.Groups[1].Value).ToList();
        ran.Should().Contain("Compile", $"the default build compiled the tree (B-005)\n{_output}");
        ran.Should().NotContain(Target, $"the default build does not run the documentation target (B-005)\n{_output}");
        var after = AcceptanceTool.Snapshot(_root);
        static bool Reference(KeyValuePair<string, string> file) => file.Key.StartsWith(".artifacts/api/", StringComparison.Ordinal);
        after.Where(Reference).Should().BeEquivalentTo(_before.Where(Reference), "the default build writes nothing under .artifacts/api/ (B-005)");
    }
}

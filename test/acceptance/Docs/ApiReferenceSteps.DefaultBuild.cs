using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Docs;

/// <summary>
/// Steps for B-005 of <c>docs/.spec/docs-as-first-class-citizen.feature</c> (0002-F1). The scenario shares B-001's
/// <c>When the default build runs</c> over the B-002 steps' synthetic tree, and observes the documentation target in that
/// run: its summary line, and the reference it writes under the tree's <c>.artifacts/api/</c>.
/// </summary>
public sealed partial class ApiReferenceSteps
{
    [Then("the documentation target runs as part of it")]
    public void ThenTheDocumentationTargetRunsAsPartOfIt()
    {
        SummaryLine().Matches(_output).Where(static line => line.Groups[2].Value == "Succeeded").Select(static line => line.Groups[1].Value)
            .Should().Contain(Target, $"the default build runs the documentation target (B-005)\n{_output}");
        var reference = Path.Combine(_root, ".artifacts", "api");
        Directory.Exists(reference).Should().BeTrue($"the default build writes the reference under .artifacts/api/ (B-005)\n{_output}");
        Directory.EnumerateFiles(reference, "*", SearchOption.AllDirectories).Select(File.ReadAllText)
            .Should().Contain(static page => page.Contains(DocumentedEngine, StringComparison.Ordinal),
                "the reference the default build writes documents the engine's public type (B-005)");
    }
}

using System.Diagnostics;
using System.Runtime.InteropServices;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Docs;

/// <summary>
/// Steps for B-001 of <c>docs/.spec/docs-as-first-class-citizen.feature</c> (0002-F1). They build on the synthetic tree
/// the B-002 steps write, whose engine and tool projects are named <c>specht</c> and <c>tool</c> as the repository's are,
/// and copy this repository's own <c>Directory.Build.props</c> and <c>Directory.Packages.props</c> beside them, so the
/// projects compile under the settings the repository's projects do. The repository's entry script then runs a build - the
/// default one here, the release one in B-005's steps - with <c>--root</c> at that tree, skipping the targets that need
/// this repository's own projects.
/// </summary>
public sealed partial class ApiReferenceSteps
{
    [Given("a public member in the engine with no XML doc comment")]
    public void GivenAPublicMemberInTheEngineWithNoXmlDocComment()
    {
        WriteSurface();
        Write("src/specht/PartlyDocumentedEngine.cs", $$"""
            namespace Fixture.Engine;

            /// <summary>The engine fixture's public type with one undocumented public member.</summary>
            public sealed class PartlyDocumentedEngine
            {
                public int {{UndocumentedPublicMember}}() => 0;
            }
            """);
    }

    [Given("an internal member with no XML doc comment")]
    public void GivenAnInternalMemberWithNoXmlDocComment() =>
        Write("src/specht/UndocumentedHelper.cs", """
            namespace Fixture.Engine;

            internal static class UndocumentedHelper
            {
                internal static int Count() => 0;
            }
            """);

    [When("the default build runs")]
    public void WhenTheDefaultBuildRuns() => RunTheBuild(NotInTheTree);

    [Then("the build fails")]
    public void ThenTheBuildFails() => _exitCode.Should().NotBe(0, $"an undocumented public member fails the build (B-001)\n{_output}");

    [Then("the failure reports CS1591 as an error")]
    public void ThenTheFailureReportsCs1591AsAnError() =>
        _output.Split('\n')
            .Should().Contain(
                static line => line.Contains("error CS1591:", StringComparison.Ordinal)
                               && line.Contains($"PartlyDocumentedEngine.{UndocumentedPublicMember}()", StringComparison.Ordinal),
                $"the undocumented public member is reported as CS1591, an error (B-001)\n{_output}");

    [Then("the build reports no documentation error")]
    public void ThenTheBuildReportsNoDocumentationError()
    {
        _output.Should().NotContain("CS1591", "an internal member is not the public surface (C-3)");
        _exitCode.Should().Be(0, $"the build compiled the tree and reported no error (C-3)\n{_output}");
    }

    private void RunTheBuild(IEnumerable<string> targets)
    {
        if (!_written)
        {
            WriteSurface();
        }

        WriteBuild();
        foreach (var file in BuildSettings)
        {
            File.Copy(Path.Combine(Repository, file), Path.Combine(_root, file));
        }

        _before = AcceptanceTool.Snapshot(_root);
        var (fileName, arguments) = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? ("cmd.exe", new[] { "/c", Path.Combine(Repository, "build.cmd") })
            : ("bash", new[] { Path.Combine(Repository, "build.sh") });
        var start = new ProcessStartInfo(fileName)
        {
            WorkingDirectory = _root,
            RedirectStandardInput = true,
            Environment = { ["NO_COLOR"] = "1", ["NUKE_TELEMETRY_OPTOUT"] = "1" },
        };
        foreach (var argument in arguments.Concat(targets).Concat(["--root", _root, "--no-logo"]))
        {
            start.ArgumentList.Add(argument);
        }

        var (stdout, stderr, exitCode) = AcceptanceTool.Run(start, string.Empty);
        _output = AnsiEscape().Replace(stdout + stderr, string.Empty);
        _exitCode = exitCode;
    }

    private const string UndocumentedPublicMember = "Count";

    private static readonly string[] BuildSettings = ["Directory.Build.props", "Directory.Packages.props"];

    private static readonly string[] NotInTheTree = ["--skip", "Specht", "Format", "CodeAnalysis", "UnitTest", "IntegrationTest", "AcceptanceTest"];
}

using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Specht.Composition;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Tests.Engine.Baseline;
using Specht.Tests.Shared;
using Specht.Tool;
using Specht.Tool.Features.Onboarding;
using Spectre.Console.Cli.Testing;
using Spectre.Console.Testing;

namespace Specht.Tests.Onboarding;

/// <summary>
/// <c>specht onboard</c> through Spectre's command tester, its registrations <see cref="OnboardingRegistration"/>'s
/// (<c>0001-F15</c> B-001, B-008, B-009, B-011 to B-013; C-1, C-2): the real engine's check over a synthetic tree on disk,
/// wrapped to count its calls and keep the report it returned, and standard error read through the command's injected writer.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class OnboardCommandIntegrationTests
{
    [Fact]
    public void ATreeWithFindings_WhenOnboarded_ShouldRunTheCheckOnceAndPrintEveryFindingOfThatRun()
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        var calls = 0;
        SpechtReport? returned = null;
        using var errors = new StringWriter();

        // When
        var result = Onboard((root, source) =>
        {
            calls++;
            returned = EngineServices.Check().Run(root, source);
            return returned;
        }, errors, "onboard", "--root", tree.Root, "--output", "onboarding.md");

        // Then
        result.ExitCode.Should().Be(0, errors.ToString());
        calls.Should().Be(1);
        returned!.Violations.Should().NotBeEmpty();
        var lines = result.Output.ReplaceLineEndings("\n").Split('\n');
        foreach (var violation in returned.Violations)
        {
            lines.Should().Contain(violation.ToString());
        }
    }

    [Theory]
    [ClassData(typeof(OnboardInputFailures))]
    public void ARequestThatCannotRun_WhenOnboarded_ShouldWriteOnlyItsFirstFailureOnStandardErrorNothingOnStandardOutputAndExitWithItsCode(
        OnboardFault fault, bool output, int code, string reason)
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        var manifest = Path.Combine(tree.Root, SpechtTree.ManifestPath);
        if (fault == OnboardFault.NoManifest)
        {
            File.Delete(manifest);
        }

        if (fault == OnboardFault.InvalidManifest)
        {
            File.WriteAllText(manifest, "{ \"sections\": ");
        }

        string[] args =
            ["onboard", "--root", fault == OnboardFault.MissingRoot ? "does-not-exist" : tree.Root, .. output ? new[] { "--output", "onboarding.md" } : []];
        using var errors = new StringWriter();

        // When
        var result = Onboard(static (root, source) => EngineServices.Check().Run(root, source), errors, args);

        // Then
        result.ExitCode.Should().Be(code);
        result.Output.Should().BeEmpty();
        var stderr = errors.ToString().Trim();
        stderr.Should().StartWith(reason).And.NotContain("\n");
    }

    private static CommandAppResult Onboard(Func<string, SchemaSourceSelection?, SpechtReport> run, TextWriter errors, params string[] args)
    {
        var services = new ServiceCollection().AddSpechtEngine();
        services.AddSingleton(run);
        services.AddSingleton(errors);
        services.AddOnboarding();
        var app = new CommandAppTester(new TypeRegistrar(services), console: new TestConsole().Width(80));
        app.Configure(static configuration => configuration.AddOnboarding());
        return app.Run(args);
    }
}

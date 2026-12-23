using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Markdig;
using Markdig.Syntax;
using Microsoft.Extensions.DependencyInjection;
using Specht.Composition;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Tests.Engine.Baseline;
using Specht.Tests.Shared;
using Specht.Tool;
using Specht.Tool.Features.Onboarding;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Testing;
using Spectre.Console.Testing;

namespace Specht.Tests.Onboarding;

/// <summary>
/// <c>specht onboard</c> through Spectre's command tester, its registrations <see cref="OnboardingRegistration"/>'s
/// (<c>0001-F15</c> B-001, B-003, B-007 to B-021; C-1 to C-4): the real engine's check over a synthetic tree on disk, wrapped
/// to count its calls and keep the report it returned, and standard error read through the command's injected writer. The
/// command's own file system, which resolves the root and writes the file at <c>--output</c>, is a
/// <see cref="MockFileSystem"/> whose current directory is the test's working directory, so a relative <c>--output</c>
/// lands where the test can see it and nothing is written to disk.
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
        var result = Onboard(WorkingDirectoryFileSystem(), (root, source) =>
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
        using var tree = FaultyTree(fault);
        string[] args = ["onboard", "--root", RootArgument(tree, fault), .. output ? new[] { "--output", "onboarding.md" } : []];
        using var errors = new StringWriter();

        // When
        var result = Onboard(WorkingDirectoryFileSystem(), static (root, source) => EngineServices.Check().Run(root, source), errors, args);

        // Then
        result.ExitCode.Should().Be(code);
        result.Output.Should().BeEmpty();
        var stderr = errors.ToString().Trim();
        stderr.Should().StartWith(reason).And.NotContain("\n");
    }

    [Fact]
    public void ATreeWithFindings_WhenOnboardedWithAnOutputPath_ShouldWriteAMarkdownFileWhoseFindingsAreTheOnesTheTerminalPrints()
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        SpechtReport? returned = null;
        var fileSystem = WorkingDirectoryFileSystem();
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, (root, source) => returned = EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", tree.Root, "--output", "onboarding.md");

        // Then
        result.ExitCode.Should().Be(0, errors.ToString());
        var findings = returned!.Violations.Select(static violation => violation.ToString()).ToList();
        findings.Should().NotBeEmpty();
        var printed = result.Output.ReplaceLineEndings("\n").Split('\n').Where(findings.Contains).ToList();
        var written = fileSystem.Path.GetFullPath("onboarding.md");
        fileSystem.File.Exists(written).Should().BeTrue();
        var filed = FencedFindings(fileSystem.File.ReadAllText(written), findings);
        printed.Should().BeEquivalentTo(findings);
        filed.Should().Equal(printed);
    }

    [Theory]
    [ClassData(typeof(OnboardCheckResults))]
    public void ATree_WhenOnboardedWithAnOutputPath_ShouldWriteTheFileAndExitZeroWhateverTheCheckFound(string because, bool findings)
    {
        // Given
        using var tree = new SpechtTree();
        if (findings)
        {
            BaselineTree.Write(tree);
        }

        var fileSystem = WorkingDirectoryFileSystem();
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", tree.Root, "--output", "onboarding.md");

        // Then
        fileSystem.File.Exists(fileSystem.Path.GetFullPath("onboarding.md")).Should().BeTrue(because + "; stderr: " + errors);
        result.ExitCode.Should().Be(0, because);
    }

    [Theory]
    [ClassData(typeof(OnboardRefusals))]
    public void AnOutputPathTheFileSystemRefuses_WhenOnboarded_ShouldWriteOnlyThatReasonOnStandardErrorNothingOnStandardOutputAndExitFour(
        OnboardRefusal refusal, string output)
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        var fileSystem = WorkingDirectoryFileSystem();
        Refuse(fileSystem, refusal, output);
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", tree.Root, "--output", output);

        // Then
        result.ExitCode.Should().Be(4, "{0}; stderr: {1}", refusal, errors);
        result.Output.Should().BeEmpty();
        errors.ToString().Trim().Should().Be($"specht: '{output}' could not be written.");
    }

    [Theory]
    [ClassData(typeof(OnboardRefusals))]
    public void AnOutputPathTheFileSystemRefuses_WhenOnboarded_ShouldLeaveEveryFileAsItWas(OnboardRefusal refusal, string output)
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        var fileSystem = WorkingDirectoryFileSystem();
        Refuse(fileSystem, refusal, output);
        var before = Snapshot(fileSystem);
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", tree.Root, "--output", output);

        // Then
        result.ExitCode.Should().Be(4, "{0}; stderr: {1}", refusal, errors);
        Snapshot(fileSystem).Should().BeEquivalentTo(before, "{0}", refusal);
    }

    [Fact]
    public void AnOutputPathUnderDirectoriesThatDoNotExist_WhenOnboarded_ShouldCreateThemAndWriteTheFile()
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        var fileSystem = WorkingDirectoryFileSystem();
        var directory = fileSystem.Path.GetFullPath(fileSystem.Path.Combine("reports", "new"));
        fileSystem.Directory.Exists(directory).Should().BeFalse();
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", tree.Root, "--output", "reports/new/onboarding.md");

        // Then
        result.ExitCode.Should().Be(0, errors.ToString());
        fileSystem.Directory.Exists(directory).Should().BeTrue();
        fileSystem.File.Exists(fileSystem.Path.Combine(directory, "onboarding.md")).Should().BeTrue();
    }

    [Fact]
    public void AnOutputPathHoldingAnEarlierRunsFile_WhenOnboarded_ShouldHoldOnlyThisRunsReport()
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        SpechtReport? returned = null;
        var fileSystem = WorkingDirectoryFileSystem();
        var written = fileSystem.Path.GetFullPath("onboarding.md");
        fileSystem.File.WriteAllText(written, string.Concat(Enumerable.Repeat("an earlier run's longer report\n", 5000)));
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, (root, source) => returned = EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", tree.Root, "--output", "onboarding.md");

        // Then
        result.ExitCode.Should().Be(0, errors.ToString());
        fileSystem.File.Exists(written).Should().BeTrue();
        fileSystem.File.ReadAllText(written).Should().Be(new OnboardingReportMapper(EngineServices.Versions()).Map(returned!).Markdown());
    }

    [Fact]
    public void ARelativeOutputPath_WhenOnboardedWithARootOtherThanTheWorkingDirectory_ShouldWriteTheFileUnderTheWorkingDirectory()
    {
        // Given
        using var tree = new SpechtTree();
        BaselineTree.Write(tree);
        var fileSystem = WorkingDirectoryFileSystem();
        var written = fileSystem.Path.GetFullPath("onboarding.md");
        var underRoot = fileSystem.Path.Combine(tree.Root, "onboarding.md");
        underRoot.Should().NotBe(written);
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", tree.Root, "--output", "onboarding.md");

        // Then
        result.ExitCode.Should().Be(0, errors.ToString());
        fileSystem.File.Exists(written).Should().BeTrue();
        fileSystem.File.Exists(underRoot).Should().BeFalse();
    }

    [Theory]
    [ClassData(typeof(OnboardRunFailures))]
    public void AnOutputPathHoldingAnEarlierRunsFile_WhenARequestCannotRun_ShouldLeaveNoFileThere(OnboardFault fault, int code)
    {
        // Given
        using var tree = FaultyTree(fault);
        var fileSystem = WorkingDirectoryFileSystem();
        var written = fileSystem.Path.GetFullPath("onboarding.md");
        fileSystem.File.WriteAllText(written, "an earlier run's report\n");
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", RootArgument(tree, fault), "--output", "onboarding.md");

        // Then
        result.ExitCode.Should().Be(code, errors.ToString());
        fileSystem.File.Exists(written).Should().BeFalse("a request that exits {0} leaves no file", code);
    }

    [Theory]
    [ClassData(typeof(OnboardRunFailures))]
    public void AnOutputPathUnderDirectoriesThatDoNotExist_WhenARequestCannotRun_ShouldCreateNoneOfThem(OnboardFault fault, int code)
    {
        // Given
        using var tree = FaultyTree(fault);
        var fileSystem = WorkingDirectoryFileSystem();
        var directory = fileSystem.Path.GetFullPath("reports");
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", RootArgument(tree, fault), "--output", "reports/new/onboarding.md");

        // Then
        result.ExitCode.Should().Be(code, errors.ToString());
        fileSystem.Directory.Exists(directory).Should().BeFalse("a request that exits {0} creates no directory", code);
    }

    [Theory]
    [ClassData(typeof(OnboardRefusedRemovals))]
    public void AnEarlierFileTheFileSystemRefusesToRemove_WhenARequestCannotRun_ShouldNameItAfterTheInputFailureAndExitWithThatFailuresCode(
        OnboardFault fault, int code, OnboardRefusal refusal)
    {
        // Given
        using var tree = FaultyTree(fault);
        string[] args = ["onboard", "--root", RootArgument(tree, fault), "--output", "onboarding.md"];
        using var reason = new StringWriter();
        Onboard(WorkingDirectoryFileSystem(), static (root, source) => EngineServices.Check().Run(root, source), reason, args);
        var fileSystem = WorkingDirectoryFileSystem();
        Refuse(fileSystem, refusal, "onboarding.md");
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors, args);

        // Then
        result.ExitCode.Should().Be(code, "{0}; stderr: {1}", refusal, errors);
        result.Output.Should().BeEmpty();
        reason.ToString().Should().StartWith("specht: ");
        errors.ToString().Should().Be($"{reason}specht: 'onboarding.md' could not be removed.{Environment.NewLine}")
            .And.NotContain(fileSystem.Directory.GetCurrentDirectory()).And.NotContain(tree.Root);
    }

    [Theory]
    [ClassData(typeof(OnboardRefusedRemovals))]
    public void AnEarlierFileTheFileSystemRefusesToRemove_WhenARequestCannotRun_ShouldLeaveEveryFileAsItWas(
        OnboardFault fault, int code, OnboardRefusal refusal)
    {
        // Given
        using var tree = FaultyTree(fault);
        var fileSystem = WorkingDirectoryFileSystem();
        Refuse(fileSystem, refusal, "onboarding.md");
        var before = Snapshot(fileSystem);
        using var errors = new StringWriter();

        // When
        var result = Onboard(fileSystem, static (root, source) => EngineServices.Check().Run(root, source), errors,
            "onboard", "--root", RootArgument(tree, fault), "--output", "onboarding.md");

        // Then
        result.ExitCode.Should().Be(code, "{0}; stderr: {1}", refusal, errors);
        Snapshot(fileSystem).Should().BeEquivalentTo(before, "{0}", refusal);
    }

    private static SpechtTree FaultyTree(OnboardFault fault)
    {
        var tree = new SpechtTree();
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

        return tree;
    }

    private static string RootArgument(SpechtTree tree, OnboardFault fault) => fault == OnboardFault.MissingRoot ? "does-not-exist" : tree.Root;

    private static void Refuse(MockFileSystem fileSystem, OnboardRefusal refusal, string output)
    {
        switch (refusal)
        {
            case OnboardRefusal.DirectoryAtPath:
                fileSystem.Directory.CreateDirectory(fileSystem.Path.GetFullPath(output));
                break;
            case OnboardRefusal.FileAsParent:
                fileSystem.File.WriteAllText(fileSystem.Path.GetFullPath(fileSystem.Path.GetDirectoryName(output)!), "a file, not a directory\n");
                break;
            case OnboardRefusal.ReadOnlyFile:
                var path = fileSystem.Path.GetFullPath(output);
                fileSystem.File.WriteAllText(path, "an earlier run's report\n");
                fileSystem.File.SetAttributes(path, FileAttributes.ReadOnly);
                break;
            case OnboardRefusal.FileInUse:
                fileSystem.AddFile(fileSystem.Path.GetFullPath(output),
                    new MockFileData("an earlier run's report\n") { AllowedFileShare = FileShare.Read });
                break;
            case OnboardRefusal.EmptyPath:
                break;
        }
    }

    private static Dictionary<string, string> Snapshot(MockFileSystem fileSystem) =>
        fileSystem.AllFiles.ToDictionary(static path => path, path => Convert.ToHexString(fileSystem.File.ReadAllBytes(path)), StringComparer.Ordinal);

    private static List<string> FencedFindings(string markdown, IReadOnlyCollection<string> findings)
    {
        var blocks = Markdown.Parse(markdown).Descendants<FencedCodeBlock>()
            .Select(static block => block.Lines.ToString().ReplaceLineEndings("\n").Split('\n'))
            .Where(lines => lines.Any(findings.Contains))
            .ToList();
        blocks.Should().AllSatisfy(lines => lines.Should().OnlyContain(line => findings.Contains(line)));
        return [.. blocks.SelectMany(static lines => lines)];
    }

    private static MockFileSystem WorkingDirectoryFileSystem()
    {
        var workingDirectory = Directory.GetCurrentDirectory();
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>(), workingDirectory);
        fileSystem.Directory.CreateDirectory(workingDirectory);
        return fileSystem;
    }

    private static CommandAppResult Onboard(
        IFileSystem fileSystem, Func<string, SchemaSourceSelection?, SpechtReport> run, TextWriter errors, params string[] args)
    {
        var services = new ServiceCollection();
        services.AddSingleton(fileSystem);
        services.AddSpechtEngine();
        services.AddSingleton(run);
        services.AddSingleton(errors);
        services.AddOnboarding();
        var app = new CommandAppTester(new TypeRegistrar(services), console: new TestConsole().Width(80));
        app.Configure(static configuration => configuration.PropagateExceptions().AddOnboarding());
        return app.Run(args);
    }
}

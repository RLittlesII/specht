using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.RegularExpressions;
using Nuke.Common;
using Nuke.Common.CI.GitHubActions;
using Nuke.Common.Tooling;
using Rocket.Surgery.Nuke.ContinuousIntegration;
using Rocket.Surgery.Nuke.DotNetCore;
using Rocket.Surgery.Nuke.GithubActions;
using static Nuke.Common.Tools.Git.GitTasks;

// 0055-F2: the integration workflow, generated into .github/workflows/ci.yml and committed (C-1).
// B-001, B-002: a pull request to main and a push to main. B-004: every gate, each through the entry script; § 5 #17.
[GitHubActionsSteps(
    "ci",
    GitHubActionsImage.UbuntuLatest,
    AutoGenerate = true,
    OnPullRequestBranches = ["main"],
    InvokedTargets = [nameof(SpechtMergeTree), nameof(ContinuousIntegration)],
    NonEntryTargets =
    [
        nameof(ICIEnvironment.CIEnvironment),
        nameof(ITriggerCodeCoverageReports.GenerateCodeCoverageReportCobertura),
        nameof(IGenerateCodeCoverageBadges.GenerateCodeCoverageBadges),
        nameof(IGenerateCodeCoverageReport.GenerateCodeCoverageReport),
        nameof(IGenerateCodeCoverageSummary.GenerateCodeCoverageSummary),
    ],
    ExcludedTargets =
    [
        nameof(ICanClean.Clean),
        nameof(ICanRestoreWithDotNetCore.DotnetToolRestore),
    ],
    Enhancements = [nameof(ContinuousIntegrationMiddleware)]
)]
[GitHubActionsSteps(
    "main",
    GitHubActionsImage.UbuntuLatest,
    GitHubActionsImage.WindowsLatest,
    AutoGenerate = true,
    OnPushBranches = ["main"],
    InvokedTargets = [nameof(ContinuousIntegration), nameof(Benchmark)],
    NonEntryTargets =
    [
        nameof(ICIEnvironment.CIEnvironment),
        nameof(ITriggerCodeCoverageReports.GenerateCodeCoverageReportCobertura),
        nameof(IGenerateCodeCoverageBadges.GenerateCodeCoverageBadges),
        nameof(IGenerateCodeCoverageReport.GenerateCodeCoverageReport),
        nameof(IGenerateCodeCoverageSummary.GenerateCodeCoverageSummary),
    ],
    ExcludedTargets =
    [
        nameof(ICanClean.Clean),
        nameof(ICanRestoreWithDotNetCore.DotnetToolRestore),
    ],
    Enhancements = [nameof(ContinuousIntegrationMiddleware)]
)]
[SuppressMessage("Design", "RSA2002:Private members should appear after non-private members", Justification = "Build")]
internal sealed partial class SpechtBuild
{
    private Target ContinuousIntegration => _ => _
        .OnlyWhenStatic(GitHubActionsTasks.IsRunningOnGitHubActions)
        .DependsOn(Build);

    public static RocketSurgeonGitHubActionsConfiguration ContinuousIntegrationMiddleware(
        RocketSurgeonGitHubActionsConfiguration configuration)
    {
        configuration = Middleware(configuration);

        var buildJob = configuration.Jobs.Cast<RocketSurgeonsGithubActionsJob>()
            .First(static z => z.Name.Equals("build", StringComparison.OrdinalIgnoreCase));

        // B-004: every gate through the entry script, which bootstraps the build from the local tool manifest
        // (0055-F1 C-3) - never a global NUKE installation, never the build assembly directly.
        // The Restore step restores the manifest's tools (0055-F1 B-010); the generator's own restore step, emitted only
        // where a manifest exists, would make the workflow depend on the root it is generated in.
        RunThroughEntryScript(buildJob);

        // C-2: the pull request's head commit, not GitHub's merge commit; empty on a push, so the pushed commit.
        buildJob.Steps.OfType<CheckoutStep>().Single().Ref = "${{ github.event.pull_request.head.sha }}";

        // B-008: a read-only token.
        configuration.Permissions = Rocket.Surgery.Nuke.GithubActions.GitHubActionsPermissions.None with
        {
            Contents = GitHubActionsPermission.Read,
        };

        // B-003, B-005, B-010: each image is a matrix leg and its own check; a failure on one leg never cancels
        // the other, so each operating system reports its own result.
        buildJob.FailFast = false;

        if (configuration.Name == "ci")
        {
            configuration.Concurrency = new RocketSurgeonsGithubActionsConcurrency
            {
                Group = "${{ github.workflow }}-${{ github.ref }}",
                CancelInProgress = true,
            };
        }

        AddCodecovUpload(buildJob);
        AddBenchmarkResults(buildJob);
        PassAnnotationContext(buildJob);
        PassMergeRefs(buildJob);
        GateOnChangedFiles(buildJob);
        LimitBuildJobTime(configuration, buildJob);

        return configuration;
    }

    public static RocketSurgeonGitHubActionsConfiguration Middleware(
        RocketSurgeonGitHubActionsConfiguration configuration)
    {
        var buildJob = configuration.Jobs.Cast<RocketSurgeonsGithubActionsJob>()
            .First(static z => z.Name.Equals("build", StringComparison.OrdinalIgnoreCase));
        buildJob.Matrix = buildJob.Matrix.Select(static image => image == "ubuntu-latest" ? RunnerPool : image).ToArray();
        var checkoutStep = buildJob.Steps.OfType<CheckoutStep>().Single();
        // For fetch all
        checkoutStep.FetchDepth = 0;
        // C-11: a pool runner keeps its workspace between jobs, so every checkout removes untracked and ignored files.
        checkoutStep.Clean = true;
        buildJob.Steps.InsertRange(
            buildJob.Steps.IndexOf(checkoutStep) + 1,
            [
                new RunStep("Fetch all history for all tags and branches") { Run = "git fetch --prune" },
                new SetupDotNetStep("Use .NET 10 and 11 SDKs") { DotNetVersion = "10.0.401", With = { ["global-json-file"] = "global.json" } }
            ]
        );

        return configuration;
    }

    public static RocketSurgeonGitHubActionsConfiguration DeployMiddleware(
        RocketSurgeonGitHubActionsConfiguration configuration)
    {
        configuration = Middleware(configuration);

        var buildJob = configuration.Jobs.Cast<RocketSurgeonsGithubActionsJob>()
            .First(static z => z.Name.Equals("build", StringComparison.OrdinalIgnoreCase));

        var setupDotNetStep = buildJob.Steps.OfType<SetupDotNetStep>().Single();
        buildJob.Steps.InsertRange(
            buildJob.Steps.IndexOf(setupDotNetStep) + 1,
            [
                new UsingStep("Login to GitHub Container Registry")
                {
                    Uses = "docker/login-action@v3",
                    With = new Dictionary<string, string>
                    {
                        ["registry"] = "ghcr.io",
                        ["username"] = "${{ github.actor }}",
                        ["password"] = "${{ secrets.GITHUB_TOKEN }}"
                    }
                },
                new UsingStep("Azure Login")
                {
                    Uses = "azure/login@v2",
                    With = new Dictionary<string, string>
                    {
                        ["client-id"] = "${{ secrets.AZURE_CLIENT_ID }}",
                        ["tenant-id"] = "${{ secrets.AZURE_TENANT_ID }}",
                        ["subscription-id"] = "${{ secrets.AZURE_SUBSCRIPTION_ID }}"
                    }
                }
            ]
        );

        buildJob.Environment["ImageVersion"] = "${{ github.ref_name }}";

        if (configuration.Permissions is not null)
        {
            configuration.Permissions.Packages = GitHubActionsPermission.Write;
            configuration.Permissions.IdToken = GitHubActionsPermission.Write;
        }

        return configuration;
    }

    /// <summary>GitHub Actions related methods.</summary>
    public static class GitHubActionsTasks
    {
        /// <summary>A function that evaluates whether this build is running on GitHub Actions.</summary>
        public static Func<bool> IsRunningOnGitHubActions => static ()
            => Host is GitHubActions || Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == true.ToString();

        /// <summary>A function that evaluates whether this build is running on GitHub Actions.</summary>
        public static Func<bool> IsNotRunningOnGitHubActions => static ()
            => !(Host is GitHubActions ||
                 Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == true.ToString());
    }

    /// <summary>Puts the build job's time limit on it, so a hung leg gives its runner back.</summary>
    private static void LimitBuildJobTime(RocketSurgeonGitHubActionsConfiguration configuration, RocketSurgeonsGithubActionsJob buildJob) =>
        configuration.Jobs[configuration.Jobs.IndexOf(buildJob)] = new TimeLimitedJob(buildJob, BuildJobMinutes);

    /// <summary>Removes the generator's tool-restore and global NUKE install steps and runs every target step through the entry script.</summary>
    private static void RunThroughEntryScript(RocketSurgeonsGithubActionsJob buildJob)
    {
        buildJob.Steps.RemoveAll(static z => z is RunStep { StepName: "Install Nuke Global Tool" or "dotnet tool restore" });
        foreach (var run in buildJob.Steps.OfType<RunStep>().Where(static z => z.Run.Contains("--target ", StringComparison.Ordinal)))
        {
            run.Run = $"./build.cmd {run.Run[run.Run.IndexOf("--target ", StringComparison.Ordinal)..]}";
        }
    }

    /// <summary>Uploads tier coverage reports to Codecov on macOS after the last tier, warning on upload failure.</summary>
    private static void AddCodecovUpload(RocketSurgeonsGithubActionsJob buildJob)
    {
        var acceptanceTestStep = buildJob.Steps.Cast<BaseGitHubActionsStep>().Single(static z => z.Id == "acceptanceTest");
        var uploadStep = new UsingStep("Upload coverage to Codecov")
        {
            Id = "codecov",
            If = "${{ !cancelled() && runner.os == 'macOS' }}",
            ContinueOnError = true,
            Uses = "codecov/codecov-action@v5",
            With = new Dictionary<string, string>
            {
                ["token"] = "${{ secrets.CODECOV_TOKEN }}",
                ["directory"] = ".artifacts/coverage",
                ["override_commit"] = "${{ github.event.pull_request.head.sha || github.sha }}",
                ["fail_ci_if_error"] = "true",
            },
        };
        var warningStep = new RunStep("Warn on a failed coverage upload")
        {
            If = "${{ !cancelled() && steps.codecov.outcome == 'failure' }}",
            Run = "echo \"::warning title=Codecov upload failed::The coverage upload to Codecov failed; this check is not failed on that account.\"",
        };

        buildJob.Steps.InsertRange(buildJob.Steps.IndexOf(acceptanceTestStep) + 1, [uploadStep, warningStep]);
    }

    /// <summary>Runs benchmarks after the gates and publishes only their exporter results per operating system.</summary>
    private static void AddBenchmarkResults(RocketSurgeonsGithubActionsJob buildJob)
    {
        var benchmarkStep = buildJob.Steps.OfType<RunStep>().SingleOrDefault(static step => step.Id == "benchmark");
        if (benchmarkStep is null)
        {
            return;
        }

        benchmarkStep.Run += " --benchmark-job Short";
        buildJob.Steps.Remove(benchmarkStep);
        var buildStep = buildJob.Steps.Cast<BaseGitHubActionsStep>().Single(static step => step.Id == "build");
        var uploadStep = new UsingStep("Upload benchmark results")
        {
            Id = "benchmarkResults",
            If = "${{ !cancelled() && (steps.benchmark.outcome == 'success' || steps.benchmark.outcome == 'failure') }}",
            Uses = "actions/upload-artifact@v7",
            With = new Dictionary<string, string>
            {
                ["name"] = "benchmarks-${{ runner.os }}",
                ["path"] = ".artifacts/benchmarks/results/*-report-*",
                ["include-hidden-files"] = "true",
                ["if-no-files-found"] = "error",
            },
        };

        buildJob.Steps.InsertRange(buildJob.Steps.IndexOf(buildStep) + 1, [benchmarkStep, uploadStep]);
    }

    /// <summary>Gives the Specht step the event and the pull request's commits, so the target decides what to annotate.</summary>
    private static void PassAnnotationContext(RocketSurgeonsGithubActionsJob buildJob)
    {
        var spechtStep = buildJob.Steps.OfType<RunStep>().Single(static z => z.Id == "specht");
        spechtStep.Environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["EVENT_NAME"] = "${{ github.event_name }}",
            ["BASE_SHA"] = "${{ github.event.pull_request.base.sha }}",
            ["HEAD_SHA"] = "${{ github.event.pull_request.head.sha }}",
        };
    }

    /// <summary>Gives the pull request's merge-tree step main as the run fetched it and the head, and no annotation context (B-017, B-020).</summary>
    private static void PassMergeRefs(RocketSurgeonsGithubActionsJob buildJob)
    {
        var mergeTreeStep = buildJob.Steps.OfType<RunStep>().SingleOrDefault(static z => z.Id == "spechtMergeTree");
        if (mergeTreeStep is null)
        {
            return;
        }

        mergeTreeStep.Environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["BASE_REF"] = "origin/${{ github.event.pull_request.base.ref }}",
            ["HEAD_SHA"] = "${{ github.event.pull_request.head.sha }}",
        };
    }

    [GeneratedRegex(@"^(?<file>.+?)(\((?<line>\d+)\))?: (?<severity>error|warning) (?<rule>SPEC\d{3}): (?<message>.*)$")]
    private static partial Regex Diagnostic();

    /// <summary>Decides inside each leg whether the run builds, and runs every later step only when it does.</summary>
    private static void GateOnChangedFiles(RocketSurgeonsGithubActionsJob buildJob)
    {
        // B-012, B-014, B-015, C-5: a pull request skips on windows, and on macOS when its changed files are all
        // Markdown outside any .spec/ or .specht/ folder; a push builds, as does macOS on no changed files or a failed diff.
        const string gate = "steps.changes.outputs.build == 'true'";
        var fetchStep = buildJob.Steps.OfType<RunStep>().Single(static z => z.Run == "git fetch --prune");
        var decisionStep = new RunStep("Decide whether the change needs a build")
        {
            Id = "changes",
            Shell = GithubActionShell.Bash,
            Environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["EVENT_NAME"] = "${{ github.event_name }}",
                ["BASE_SHA"] = "${{ github.event.pull_request.base.sha }}",
                ["HEAD_SHA"] = "${{ github.event.pull_request.head.sha }}",
            },
            Run = """
                build=true
                if [ "$EVENT_NAME" = "pull_request" ] && [ "$RUNNER_OS" = "Windows" ]; then
                build=false
                echo "::notice title=Windows gates skipped::The Windows gates run on a push to main only."
                elif [ "$EVENT_NAME" = "pull_request" ] && files="$(git diff --name-only --no-renames "$BASE_SHA...$HEAD_SHA")" && [ -n "$files" ]; then
                if ! grep -Evq '\.md$' <<< "$files" && ! grep -Eq '(^|/)\.spec(ht)?/' <<< "$files"; then
                build=false
                echo "::notice title=Build skipped::Every changed file is Markdown outside any .spec/ or .specht/ folder."
                fi
                fi
                echo "build=$build" >> "$GITHUB_OUTPUT"
                """,
        };

        var decisionIndex = buildJob.Steps.IndexOf(fetchStep) + 1;
        buildJob.Steps.Insert(decisionIndex, decisionStep);

        foreach (var step in buildJob.Steps.Skip(decisionIndex + 1).Cast<BaseGitHubActionsStep>())
        {
            var condition = step.If?.ToString().Trim();
            step.If = string.IsNullOrEmpty(condition)
                ? $"${{{{ {gate} }}}}"
                : $"${{{{ ({condition.TrimStart('$').Trim('{', '}').Trim()}) && {gate} }}}}";
        }
    }

    private static string EscapeData(string data) => data.Replace("%", "%25").Replace("\r", "%0D").Replace("\n", "%0A");

    private static string EscapeProperty(string value) => EscapeData(value).Replace(":", "%3A").Replace(",", "%2C");

    /// <summary>Writes each violation in a pull request's changed files as a GitHub annotation, from the macOS runner only.</summary>
    private void AnnotateChangedFiles(IReadOnlyCollection<string> output)
    {
        if (GitHubActions.Instance is null
            || Environment.GetEnvironmentVariable("EVENT_NAME") != "pull_request"
            || Environment.GetEnvironmentVariable("RUNNER_OS") != "macOS"
            || Environment.GetEnvironmentVariable("BASE_SHA") is not { Length: > 0 } baseSha
            || Environment.GetEnvironmentVariable("HEAD_SHA") is not { Length: > 0 } headSha)
        {
            return;
        }

        var changed = Git($"diff --name-only --no-renames {baseSha}...{headSha}", RootDirectory, logOutput: false, exitHandler: static _ => null)
            .Where(static line => line.Type == OutputType.Std).Select(static line => line.Text).ToHashSet(StringComparer.Ordinal);
        var violations = output
            .Select(static line => Diagnostic().Match(line))
            .Where(match => match.Success && changed.Contains(match.Groups["file"].Value));

        foreach (var violation in violations)
        {
            var line = violation.Groups["line"].Success ? $",line={EscapeProperty(violation.Groups["line"].Value)}" : string.Empty;
            Console.WriteLine(
                $"::{violation.Groups["severity"].Value} file={EscapeProperty(violation.Groups["file"].Value)}{line}," +
                $"title={EscapeProperty(violation.Groups["rule"].Value)}::{EscapeData(violation.Groups["message"].Value)}");
        }
    }

    // C-12 (decision 0005): the owner's self-hosted macOS pool takes every leg that ran on ubuntu-latest.
    private const string RunnerPool = "[self-hosted, macOS, ARM64]";

    private const int BuildJobMinutes = 45;
}

using AwesomeAssertions;
using YamlDotNet.RepresentationModel;

namespace Specht.Build.Tests;

[Trait("Tier", "Integration")]
public sealed class ReleaseComparisonWorkflowIntegrationTests
{
    [Fact]
    public void ComparisonJob_WhenGenerated_ShouldNeedOnlyBuildAndRunOnlyForATagPush()
    {
        // Given
        var jobs = Jobs();

        // When
        var comparison = (YamlMappingNode) jobs["comparison"];

        // Then
        Scalars(comparison["needs"]).Should().Equal("build");
        comparison["if"].ToString().Should().Be("${{ github.event_name == 'push' && startsWith(github.ref, 'refs/tags/v') }}");
    }

    [Fact]
    public void ComparisonJob_WhenGenerated_ShouldBeGrantedOnlyContentsReadAndActionsRead()
    {
        // Given
        var comparison = (YamlMappingNode) Jobs()["comparison"];

        // When
        var granted = Granted((YamlMappingNode) comparison["permissions"]);

        // Then
        granted.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["actions"] = "read",
            ["contents"] = "read",
        });
        comparison.AllNodes.OfType<YamlScalarNode>().Select(static scalar => scalar.Value ?? string.Empty)
            .Should().NotContain(static value => value.Contains("secrets.", StringComparison.Ordinal));
    }

    [Fact]
    public void ComparisonJob_WhenGenerated_ShouldRunOnTheSelfHostedPool()
    {
        // Given
        var comparison = (YamlMappingNode) Jobs()["comparison"];

        // When
        var runner = Scalars(comparison["runs-on"]);

        // Then
        runner.Should().Equal("self-hosted", "macOS", "ARM64");
    }

    [Fact]
    public void ComparisonJob_WhenGenerated_ShouldCheckOutTheFullHistoryWithoutPersistedCredentials()
    {
        // Given
        var steps = Steps("comparison");

        // When
        var checkout = steps.Single(static step => Uses(step).StartsWith("actions/checkout@", StringComparison.Ordinal));

        // Then
        var with = (YamlMappingNode) checkout["with"];
        with["persist-credentials"].ToString().Should().Be("false");
        with["fetch-depth"].ToString().Should().Be("0");
    }

    [Fact]
    public void ReleaseJob_WhenGenerated_ShouldCheckOutWithoutPersistedCredentials()
    {
        // Given
        var steps = Steps("release");

        // When
        var checkout = steps.Single(static step => Uses(step).StartsWith("actions/checkout@", StringComparison.Ordinal));

        // Then
        var with = (YamlMappingNode) checkout["with"];
        with["persist-credentials"].ToString().Should().Be("false");
        with["fetch-depth"].ToString().Should().Be("0");
    }

    [Fact]
    public void ReleaseJob_WhenGenerated_ShouldNotDownloadThePackage()
    {
        // Given
        var steps = Steps("release");

        // When
        var publication = Array.FindIndex(steps, static step => Value(step, "name") == "Create GitHub Release");

        // Then
        steps.Should().NotContain(static step => Uses(step).StartsWith("actions/download-artifact@", StringComparison.Ordinal)
            && ((YamlMappingNode) step["with"])["name"].ToString() == "nupkg");
        publication.Should().BeGreaterThan(-1);
        steps.Take(publication).Select(static step => Uses(step).Split('@')[0])
            .Should().Contain("actions/checkout").And.Contain("actions/setup-dotnet");
    }

    [Fact]
    public void ComparisonJob_WhenGenerated_ShouldContinueOnErrorAtEveryStepAndAlwaysSummarise()
    {
        // Given
        var steps = Steps("comparison");

        // When
        var advisory = steps.Select(static step => Value(step, "continue-on-error")).ToArray();

        // Then
        advisory.Should().AllBe("true");
        Value(steps[^1], "if").Should().Contain("always()");
    }

    [Fact]
    public void WriteGrants_WhenGenerated_ShouldGiveContentsWriteToReleaseAndIdTokenWriteToPublishAndPagesAlone()
    {
        // Given
        var workflow = Workflow();
        var jobs = Jobs();

        // When
        var release = Granted((YamlMappingNode) ((YamlMappingNode) jobs["release"])["permissions"]);
        var publish = Granted((YamlMappingNode) Job("publish")["permissions"]);

        // Then
        release.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["actions"] = "read",
            ["contents"] = "write",
        });
        publish.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["contents"] = "read",
            ["id-token"] = "write",
        });
        Granted((YamlMappingNode) workflow["permissions"]).Values.Should().NotContain("write");
        jobs.Children.Where(static job => job.Key.ToString() is not "release" and not "publish" and not "pages")
            .Select(static job => (YamlMappingNode) job.Value)
            .Where(static job => job.Children.ContainsKey("permissions"))
            .SelectMany(static job => Granted((YamlMappingNode) job["permissions"]).Values)
            .Should().NotContain("write");
        jobs.Children.Where(static job => ((YamlMappingNode) job.Value).Children.ContainsKey("permissions")
                && Value((YamlMappingNode) ((YamlMappingNode) job.Value)["permissions"], "id-token") == "write")
            .Select(static job => job.Key.ToString())
            .Should().BeEquivalentTo("publish", "pages");
    }

    [Fact]
    public void ReleaseJob_WhenGenerated_ShouldKeepPublicationFailingAndRunTheComparisonStepsAfterItAsAdvisory()
    {
        // Given
        var pushing = Steps("publish");
        var steps = Steps("release");

        // When
        var publication = Array.FindIndex(steps, static step => Value(step, "name") == "Create GitHub Release");

        // Then
        Scalars(Job("release")["needs"]).Should().Equal("publish");
        pushing.Should().ContainSingle(static step => Value(step, "name") == "Push release packages");
        foreach (var step in pushing)
        {
            step.Children.ContainsKey("continue-on-error").Should().BeFalse(Value(step, "name"));
            step.Children.ContainsKey("if").Should().BeFalse(Value(step, "name"));
        }

        steps.Should().NotContain(static step => Value(step, "name") == "Push release packages");
        steps.Should().NotContain(static step => Uses(step).StartsWith("NuGet/login@", StringComparison.Ordinal));
        publication.Should().BeGreaterThan(-1);
        foreach (var step in steps.Take(publication + 1))
        {
            step.Children.ContainsKey("continue-on-error").Should().BeFalse(Value(step, "name"));
            step.Children.ContainsKey("if").Should().BeFalse(Value(step, "name"));
        }

        steps.Skip(publication + 1).Should().NotBeEmpty();
        steps.Skip(publication + 1).Select(static step => Value(step, "continue-on-error")).Should().AllBe("true");
    }

    [Fact]
    public void ReleaseWorkflow_WhenGenerated_ShouldNotSignalTheComparisonThroughReleaseJobOutputs()
    {
        // Given
        var release = (YamlMappingNode) Jobs()["release"];

        // When
        var text = File.ReadAllText(WorkflowPath());

        // Then
        text.Should().NotContain("needs.release.outputs");
        release.Children.ContainsKey("outputs").Should().BeFalse();
        Jobs().Children.Keys.Select(static key => key.ToString()).Should().BeEquivalentTo("build", "publish", "release", "comparison", "pages");
    }

    [Fact]
    public void PublishAndReleaseJobs_WhenGenerated_ShouldRunOnlyForATagPushAfterAnUnconditionedBuild()
    {
        // Given
        var build = Job("build");
        var steps = Steps("build");

        // When
        var publish = Job("publish");
        var release = Job("release");

        // Then
        build.Children.ContainsKey("if").Should().BeFalse();
        steps.Should().ContainSingle(static step => Uses(step).StartsWith("actions/upload-artifact@", StringComparison.Ordinal)
            && ((YamlMappingNode) step["with"])["name"].ToString() == "nupkg");
        foreach (var step in steps)
        {
            step.Children.ContainsKey("if").Should().BeFalse(Value(step, "name"));
        }

        Scalars(publish["needs"]).Should().Equal("build");
        publish["if"].ToString().Should().Be("${{ github.event_name == 'push' && startsWith(github.ref, 'refs/tags/v') }}");
        release["if"].ToString().Should().Be("${{ github.event_name == 'push' && startsWith(github.ref, 'refs/tags/v') }}");
    }

    [Fact]
    public void PublishJob_WhenGenerated_ShouldRunHostedAndPushOnlyTheDownloadedPackageWhileBuildAndReleaseStayOnThePool()
    {
        // Given
        var publish = Job("publish");
        var steps = Steps("publish");

        // When
        var checkout = steps.Single(static step => Uses(step).StartsWith("actions/checkout@", StringComparison.Ordinal));
        var download = Array.FindIndex(steps, static step => Uses(step).StartsWith("actions/download-artifact@", StringComparison.Ordinal)
            && ((YamlMappingNode) step["with"])["name"].ToString() == "nupkg");
        var push = Array.FindIndex(steps, static step => Value(step, "name") == "Push release packages");

        // Then
        Scalars(publish["runs-on"]).Should().Equal("ubuntu-latest");
        ((YamlMappingNode) checkout["with"])["persist-credentials"].ToString().Should().Be("false");
        foreach (var job in new[] { "build", "release" })
        {
            Scalars(Job(job)["runs-on"]).Should().Equal(["self-hosted", "macOS", "ARM64"], job);
        }

        download.Should().BeGreaterThan(-1).And.BeLessThan(push);
        ((YamlMappingNode) steps[download]["with"]).Children.ContainsKey("run-id").Should().BeFalse();
        steps.Select(static step => Value(step, "run"))
            .Should().NotContain(static run => run.Contains("--target Pack", StringComparison.Ordinal)
                || run.Contains("dotnet pack", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("release", "comparisonRequest")]
    [InlineData("comparison", "comparisonCompare")]
    public void ConsumingJob_WhenGenerated_ShouldBuildItsComparatorFromSourceBeforeInvocation(string job, string invocationId)
    {
        // Given
        var steps = Steps(job);

        // When
        var build = Array.FindIndex(steps, static step => Value(step, "id") == "comparatorBuild");
        var invocation = Array.FindIndex(steps, step => Value(step, "id") == invocationId);

        // Then
        build.Should().BeGreaterThan(-1).And.BeLessThan(invocation);
        Value(steps[build], "if").Should().Be("${{ steps.checkout.outcome == 'success' }}");
        Uses(steps.Single(static step => Value(step, "id") == "checkout")).Should().StartWith("actions/checkout@");
        Value(steps[build], "run").Trim().Should().Be(
            "dotnet publish .performance/comparison/comparison.csproj -c Release -f net10.0 -o .artifacts/comparator");
        steps[build].Children.ContainsKey("env").Should().BeFalse();
        steps.Take(build).Should().Contain(static step => Uses(step).StartsWith("actions/checkout@", StringComparison.Ordinal));
        steps.Take(build).Should().Contain(static step => Uses(step).StartsWith("actions/setup-dotnet@", StringComparison.Ordinal));
        if (job == "release")
        {
            Array.FindIndex(steps, static step => Value(step, "name") == "Create GitHub Release").Should().BeLessThan(build);
        }
    }

    [Theory]
    [InlineData("release", "comparisonRequest", "comparisonAttach")]
    [InlineData("comparison", "comparisonCompare", "comparisonCompare")]
    public void ComparatorBuildFailure_WhenGenerated_ShouldSkipInvocationAndLeaveAnAdvisorySummary(string job, string firstId, string lastId)
    {
        // Given
        var steps = Steps(job);

        // When
        var build = steps.Single(static step => Value(step, "id") == "comparatorBuild");
        var invocations = steps.Where(step => Value(step, "id") == firstId || Value(step, "id") == lastId).ToArray();

        // Then
        Value(build, "continue-on-error").Should().Be("true");
        invocations.Select(static step => Value(step, "id")).Should().BeEquivalentTo(new[] { firstId, lastId }.Distinct());
        foreach (var invocation in invocations)
        {
            Value(invocation, "if").Should().Be("${{ steps.comparatorBuild.outcome == 'success' }}");
            Value(invocation, "continue-on-error").Should().Be("true");
        }

        Value(steps[^1], "if").Should().Contain($"steps.{lastId}.outcome != 'success'");
        Value(steps[^1], "run").Should().Contain("Incomplete").And.Contain("Re-run all jobs");
        Value(steps[^1], "continue-on-error").Should().Be("true");
    }

    [Fact]
    public void ReleaseWorkflow_WhenGenerated_ShouldTransferOnlyPackagesAndComparisonData()
    {
        // Given
        var build = Steps("build");

        // When
        var uploads = build.Where(static step => Uses(step).StartsWith("actions/upload-artifact@", StringComparison.Ordinal))
            .Select(static step => ((YamlMappingNode) step["with"])["name"].ToString()).ToArray();

        // Then
        uploads.Should().BeEquivalentTo("nupkg", "github-pages");
        File.ReadAllText(WorkflowPath()).Should().NotContain("PublishComparator");
        foreach (var job in new[] { "release", "comparison" })
        {
            Steps(job).Should().NotContain(static step => Uses(step).StartsWith("actions/download-artifact@", StringComparison.Ordinal));
            var upload = Steps(job).Single(static step => Uses(step).StartsWith("actions/upload-artifact@", StringComparison.Ordinal));
            ((YamlMappingNode) upload["with"])["name"].ToString().Should().Be(
                job == "release" ? "comparison-request-${{ github.run_id }}-${{ github.run_attempt }}"
                    : "comparison-result-${{ github.run_id }}-${{ github.run_attempt }}");
        }
    }

    [Fact]
    public void BuildJob_WhenGenerated_ShouldUploadTheSiteArchiveAsThePagesArtifactAfterBuildingIt()
    {
        // Given
        var steps = Steps("build");

        // When
        var archive = Array.FindIndex(steps, static step => Value(step, "run").Contains("--target DocumentationSiteArchive", StringComparison.Ordinal));
        var upload = Array.FindIndex(steps, static step => Uses(step).StartsWith("actions/upload-artifact@", StringComparison.Ordinal)
            && ((YamlMappingNode) step["with"])["name"].ToString() == "github-pages");

        // Then
        archive.Should().BeGreaterThan(-1);
        upload.Should().BeGreaterThan(archive);
        Entries((YamlMappingNode) steps[upload]["with"]).Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["name"] = "github-pages",
            ["path"] = ".artifacts/pages/artifact.tar",
            ["if-no-files-found"] = "error",
            ["retention-days"] = "1",
        });
    }

    [Fact]
    public void PagesJob_WhenGenerated_ShouldNeedReleaseAndRunOnlyForATagPushOnTheSelfHostedPool()
    {
        // Given
        const string tagPush = "${{ github.event_name == 'push' && startsWith(github.ref, 'refs/tags/v') }}";

        // When
        var pages = Job("pages");

        // Then
        Scalars(pages["needs"]).Should().Equal("release");
        pages["if"].ToString().Should().Be(tagPush);
        Scalars(pages["runs-on"]).Should().Equal("self-hosted", "macOS", "ARM64");
    }

    [Fact]
    public void PagesJob_WhenGenerated_ShouldBeGrantedOnlyPagesWriteAndIdTokenWrite()
    {
        // Given
        var pages = Job("pages");

        // When
        var granted = Granted((YamlMappingNode) pages["permissions"]);

        // Then
        granted.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["pages"] = "write",
            ["id-token"] = "write",
        });
        pages.AllNodes.OfType<YamlScalarNode>().Select(static scalar => scalar.Value ?? string.Empty)
            .Should().NotContain(static value => value.Contains("secrets.", StringComparison.Ordinal));
    }

    [Fact]
    public void PagesJob_WhenGenerated_ShouldDeployInTurnWithoutCancellingADeployInFlight()
    {
        // Given
        var pages = Job("pages");

        // When
        var concurrency = (YamlMappingNode) pages["concurrency"];

        // Then
        concurrency["group"].ToString().Should().Be("pages");
        concurrency["cancel-in-progress"].ToString().Should().Be("false");
    }

    [Fact]
    public void PagesJob_WhenGenerated_ShouldTargetTheGithubPagesEnvironmentAtTheDeployedAddress()
    {
        // Given
        var pages = Job("pages");

        // When
        var environment = (YamlMappingNode) pages["environment"];

        // Then
        environment["name"].ToString().Should().Be("github-pages");
        environment["url"].ToString().Should().Be("${{ steps.deployment.outputs.page_url }}");
    }

    [Fact]
    public void PagesJob_WhenGenerated_ShouldOnlyDeployThePagesArtifactWithoutACheckout()
    {
        // Given
        var steps = Steps("pages");

        // When
        var deploy = steps[^1];

        // Then
        steps.Should().ContainSingle();
        Uses(deploy).Should().Be("actions/deploy-pages@v5");
        Value(deploy, "id").Should().Be("deployment");
        Value(deploy, "run").Should().BeEmpty();
        (deploy.Children.ContainsKey("with") ? Value((YamlMappingNode) deploy["with"], "artifact_name") : string.Empty)
            .Should().BeOneOf(string.Empty, "github-pages");
    }

    [Theory]
    [ClassData(typeof(GeneratedWorkflows))]
    public void AnyJobButPages_WhenGenerated_ShouldHoldNoPagesGrant(string file)
    {
        // Given
        var workflow = Load(WorkflowPath(file));

        // When
        var grants = ((YamlMappingNode) workflow["jobs"]).Children
            .Where(job => file != "release.yml" || job.Key.ToString() != "pages")
            .Select(static job => (YamlMappingNode) job.Value)
            .Where(static job => job.Children.ContainsKey("permissions"))
            .Select(static job => (YamlMappingNode) job["permissions"])
            .Append((YamlMappingNode) workflow["permissions"])
            .Select(static permissions => Value(permissions, "pages"))
            .ToArray();

        // Then
        grants.Should().NotBeEmpty();
        grants.Should().AllSatisfy(static grant => grant.Should().BeOneOf(string.Empty, "none"));
    }

    private static string WorkflowPath() => WorkflowPath("release.yml");

    private static string WorkflowPath(string file) => Path.Combine(FindRepositoryRoot(), ".github", "workflows", file);

    private static YamlMappingNode Workflow() => Load(WorkflowPath());

    private static YamlMappingNode Load(string path)
    {
        var stream = new YamlStream();
        using var input = File.OpenText(path);
        stream.Load(input);
        return (YamlMappingNode) stream.Documents[0].RootNode;
    }

    private static YamlMappingNode Jobs() => (YamlMappingNode) Workflow()["jobs"];

    private static YamlMappingNode Job(string name)
    {
        var jobs = Jobs();
        jobs.Children.Keys.Select(static key => key.ToString()).Should().Contain(name);
        return (YamlMappingNode) jobs[name];
    }

    private static YamlMappingNode[] Steps(string job) =>
        ((YamlSequenceNode) Job(job)["steps"]).Cast<YamlMappingNode>().ToArray();

    private static Dictionary<string, string> Granted(YamlMappingNode permissions) => permissions.Children
        .Where(static permission => permission.Value.ToString() != "none")
        .ToDictionary(static permission => permission.Key.ToString(), static permission => permission.Value.ToString());

    private static Dictionary<string, string> Entries(YamlMappingNode mapping) => mapping.Children
        .ToDictionary(static entry => entry.Key.ToString(), static entry => entry.Value.ToString());

    private static string Uses(YamlMappingNode step) => Value(step, "uses");

    private static string Value(YamlMappingNode step, string key) =>
        step.Children.TryGetValue(new YamlScalarNode(key), out var value) ? value.ToString() : string.Empty;

    private static string[] Scalars(YamlNode node) => node is YamlScalarNode scalar
        ? [scalar.Value ?? string.Empty]
        : ((YamlSequenceNode) node).Select(static item => item.ToString()).ToArray();

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "specht.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not locate the repository root.");
    }
}

using AwesomeAssertions;
using YamlDotNet.RepresentationModel;

namespace Specht.Build.Tests;

/// <summary>Where the generated workflows run the merge-tree check (0055-F2 B-017, B-018, B-020).</summary>
[Trait("Tier", "Integration")]
public sealed class MergeTreeWorkflowIntegrationTests
{
    [Fact]
    public void APullRequest_WhenTheWorkflowIsGenerated_ShouldCheckMainAsFetchedMergedWithTheHeadOnTheMacOSLegWhenTheGatesRun()
    {
        // Given
        var job = Job("ci.yml");

        // When
        var step = MergeTreeSteps(job).Single();

        // Then
        ((YamlSequenceNode) job["runs-on"]).Select(static label => label.ToString()).Should().Contain("macOS");
        step["if"].ToString().Should().Be("${{ steps.changes.outputs.build == 'true' }}");
        var environment = (YamlMappingNode) step["env"];
        environment["BASE_REF"].ToString().Should().Be("origin/${{ github.event.pull_request.base.ref }}");
        environment["HEAD_SHA"].ToString().Should().Be("${{ github.event.pull_request.head.sha }}");
    }

    [Fact]
    public void APushToMain_WhenTheWorkflowIsGenerated_ShouldRunNoMergeTreeCheck()
    {
        // Given
        var job = Job("main.yml");

        // When
        var steps = MergeTreeSteps(job);

        // Then
        steps.Should().BeEmpty();
    }

    [Fact]
    public void TheMergeTreeStep_WhenTheWorkflowIsGenerated_ShouldCarryNoAnnotationContext()
    {
        // Given
        var job = Job("ci.yml");

        // When
        var step = MergeTreeSteps(job).Single();

        // Then
        ((YamlMappingNode) step["env"]).Children.Keys.Select(static key => key.ToString())
            .Should().NotContain("EVENT_NAME").And.NotContain("BASE_SHA");
    }

    private static YamlMappingNode[] MergeTreeSteps(YamlMappingNode job) =>
        ((YamlSequenceNode) job["steps"]).Cast<YamlMappingNode>()
            .Where(static step => step.Children.ContainsKey("run")
                && step["run"].ToString().Contains("--target SpechtMergeTree", StringComparison.Ordinal))
            .ToArray();

    private static YamlMappingNode Job(string workflow)
    {
        var stream = new YamlStream();
        using var input = File.OpenText(Path.Combine(FindRepositoryRoot(), ".github", "workflows", workflow));
        stream.Load(input);
        var jobs = (YamlMappingNode) ((YamlMappingNode) stream.Documents[0].RootNode)["jobs"];
        return (YamlMappingNode) jobs["build"];
    }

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

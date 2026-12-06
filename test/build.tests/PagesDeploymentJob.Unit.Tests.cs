using AwesomeAssertions;
using Nuke.Common.Utilities;
using Rocket.Surgery.Nuke.GithubActions;
using YamlDotNet.RepresentationModel;

namespace Specht.Build.Tests;

/// <summary>The deployment environment the release's <c>pages</c> job targets (0002-F2 B-002).</summary>
[Trait("Tier", "Unit")]
public sealed class PagesDeploymentJobUnitTests
{
    [Fact]
    public void ThePagesJob_WhenWritten_ShouldTargetTheGithubPagesEnvironmentAtTheDeployedAddress()
    {
        // Given
        var job = new PagesDeploymentJob
        {
            RunsOn = ["self-hosted"],
            Steps = [new UsingStep("Deploy") { Id = "deployment", Uses = "actions/deploy-pages@v5" }],
        };
        using var bytes = new MemoryStream();

        // When
        using (var output = new StreamWriter(bytes, leaveOpen: true))
        {
            job.Write(new CustomFileWriter(output, 2, "#"));
        }

        // Then
        var stream = new YamlStream();
        bytes.Position = 0;
        stream.Load(new StreamReader(bytes));
        var environment = (YamlMappingNode) ((YamlMappingNode) ((YamlMappingNode) stream.Documents[0].RootNode)["pages"])["environment"];
        environment["name"].ToString().Should().Be("github-pages");
        environment["url"].ToString().Should().Be("${{ steps.deployment.outputs.page_url }}");
    }
}

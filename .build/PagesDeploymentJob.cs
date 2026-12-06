using Nuke.Common.Utilities;
using Rocket.Surgery.Nuke.GithubActions;

/// <summary>The release workflow's <c>pages</c> job, which targets the <c>github-pages</c> deployment environment.</summary>
public sealed class PagesDeploymentJob() : RocketSurgeonsGithubActionsJob("pages")
{
    /// <inheritdoc />
    public override void Write(CustomFileWriter writer)
    {
        base.Write(writer);
        using (writer.Indent())
        {
            writer.WriteLine("environment:");
            using (writer.Indent())
            {
                writer.WriteLine("name: github-pages");
                writer.WriteLine("url: ${{ steps.deployment.outputs.page_url }}");
            }
        }
    }
}

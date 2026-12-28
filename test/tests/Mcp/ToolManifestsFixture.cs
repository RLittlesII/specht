using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>Builds the reading of the local tool manifests over scripted files, until a test supplies its own.</summary>
internal sealed class ToolManifestsFixture : AutoFixtureBase<ToolManifestsFixture>
{
    public ToolManifestsFixture WithFiles(ScriptedManifestFiles files) => With(ref _files, files);

    public static implicit operator ToolManifests(ToolManifestsFixture fixture) => new(fixture._files);

    private ScriptedManifestFiles _files = new ScriptedManifestFilesFixture();
}

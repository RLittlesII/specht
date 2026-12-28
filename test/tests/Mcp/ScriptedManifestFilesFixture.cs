using Rocket.Surgery.Extensions.Testing.AutoFixtures;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds the local tool manifests of a lookup: one that lists the pinned tool alone, in every folder, until a test names its own files,
/// each as the end of its path and then its content.
/// </summary>
internal sealed class ScriptedManifestFilesFixture : AutoFixtureBase<ScriptedManifestFilesFixture>
{
    public ScriptedManifestFilesFixture WithFiles(params string[] pathsAndContents) => With(ref _pathsAndContents, pathsAndContents);

    public static implicit operator ScriptedManifestFiles(ScriptedManifestFilesFixture fixture)
    {
        var files = new ScriptedManifestFiles();
        foreach (var file in fixture._pathsAndContents.Chunk(2))
        {
            files.Files[file[0]] = file[1];
        }

        return files;
    }

    private string[] _pathsAndContents = [".config/dotnet-tools.json", new ToolManifestFixture().WithPin()];
}

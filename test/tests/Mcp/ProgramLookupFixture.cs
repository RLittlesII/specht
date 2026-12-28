using System.IO.Abstractions;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>Builds the lookup of programs over the disk, with no own folder and no path, until a test states them.</summary>
internal sealed class ProgramLookupFixture : AutoFixtureBase<ProgramLookupFixture>
{
    public ProgramLookupFixture WithFiles(IFileSystem files) => With(ref _files, files);

    public ProgramLookupFixture WithOwnFolder(string folder) => With(ref _ownFolder, folder);

    public ProgramLookupFixture WithPath(params string[] entries) => With(ref _path, string.Join(Path.PathSeparator, entries));

    public static implicit operator ProgramLookup(ProgramLookupFixture fixture) => new(fixture._files, fixture._ownFolder, fixture._path);

    private IFileSystem _files = new FileSystem();

    private string? _ownFolder;

    private string? _path;
}

using System.IO.Abstractions.TestingHelpers;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds a file system in memory that holds, under the name <see cref="Name"/>, the programs and what is no program that a test puts in
/// a folder. A relative folder stands in the file system's current directory.
/// </summary>
internal sealed class ProgramFilesFixture : AutoFixtureBase<ProgramFilesFixture>
{
    public const string Name = "sample-program";

    public ProgramFilesFixture WithProgram(string folder) => With(ref _programs, [.. _programs, folder]);

    public ProgramFilesFixture WithFileNobodyMayExecute(string folder) => With(ref _files, [.. _files, folder]);

    public ProgramFilesFixture WithFolderOfTheName(string folder) => With(ref _folders, [.. _folders, folder]);

    public ProgramFilesFixture WithRefusal(Exception refusal) => With(ref _refusal, refusal);

    public static implicit operator MockFileSystem(ProgramFilesFixture fixture)
    {
        var name = OperatingSystem.IsWindows() ? Name + ".exe" : Name;
        MockFileSystem files = fixture._refusal is { } refusal ? new RefusingFileSystem(refusal) : new MockFileSystem();
        foreach (var folder in fixture._programs)
        {
            files.AddFile(Path.Combine(folder, name), new MockFileData(string.Empty) { UnixMode = UnixFileMode.UserRead | UnixFileMode.UserExecute });
        }

        foreach (var folder in fixture._files)
        {
            files.AddFile(Path.Combine(folder, name), new MockFileData(string.Empty) { UnixMode = UnixFileMode.UserRead });
        }

        foreach (var folder in fixture._folders)
        {
            files.AddDirectory(Path.Combine(folder, name));
        }

        return files;
    }

    private string[] _programs = [];

    private string[] _files = [];

    private string[] _folders = [];

    private Exception? _refusal;
}

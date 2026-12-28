using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds a tree with the folders <see cref="Own"/>, <see cref="First"/> and <see cref="Second"/>, all empty until a test puts something
/// under the name <see cref="Name"/> in one. The programs are empty files, and none is meant to be started, until a test gives them a body.
/// </summary>
internal sealed class ProgramFoldersFixture : AutoFixtureBase<ProgramFoldersFixture>
{
    public const string Name = "sample-program";

    public const string Own = "own";

    public const string First = "first";

    public const string Second = "second";

    public ProgramFoldersFixture WithPlace(string folder, ProgramPlace place = ProgramPlace.Program) =>
        With(ref _places, [.. _places, (folder, place)]);

    public ProgramFoldersFixture WithBody(string body) => With(ref _body, body);

    public static implicit operator SpechtTree(ProgramFoldersFixture fixture)
    {
        var tree = new SpechtTree();
        var file = OperatingSystem.IsWindows() ? Name + ".exe" : Name;
        foreach (var folder in new[] { Own, First, Second, "target" })
        {
            Directory.CreateDirectory(Path.Combine(tree.Root, folder));
        }

        foreach (var (folder, place) in fixture._places)
        {
            var path = Path.Combine(tree.Root, folder, file);
            var target = Path.Combine(tree.Root, "target", file);
            switch (place)
            {
                case ProgramPlace.Program:
                    Write(path, executable: true);
                    break;
                case ProgramPlace.LinkToAProgram:
                    Write(target, executable: true);
                    File.CreateSymbolicLink(path, target);
                    break;
                case ProgramPlace.Folder:
                    Directory.CreateDirectory(path);
                    break;
                case ProgramPlace.FileNobodyMayExecute:
                    Write(path, executable: false);
                    break;
                case ProgramPlace.LinkToNothing:
                    File.CreateSymbolicLink(path, target);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(fixture), place, "No place is known by that name.");
            }
        }

        return tree;

        void Write(string path, bool executable)
        {
            File.WriteAllText(path, fixture._body);
            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | (executable ? UnixFileMode.UserExecute : UnixFileMode.None));
            }
        }
    }

    private (string Folder, ProgramPlace Place)[] _places = [];

    private string _body = string.Empty;
}

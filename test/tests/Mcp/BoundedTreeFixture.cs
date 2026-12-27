using System.Diagnostics;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds a session root on disk with every kind of path a call can name (0132-F3 C-15): folders and links to them beneath it, a link to
/// itself, a link in a loop, a file, a link to a folder within a sibling whose name begins with the session root's, and a folder whose
/// name starts with a dash.
/// </summary>
internal sealed class BoundedTreeFixture : AutoFixtureBase<BoundedTreeFixture>
{
    public const string Repository = "repository";

    public const string UnreadableLink = "hidden";

    public static implicit operator SpechtTree(BoundedTreeFixture _)
    {
        var tree = new SpechtTree(["holder", Repository]);
        Directory.CreateDirectory(Path.Combine(tree.Root, "nested", "deep"));
        Directory.CreateDirectory(Path.Combine(tree.Root, "..dotted"));
        Directory.CreateDirectory(Path.Combine(tree.Root, "-dashed"));
        Directory.CreateDirectory(Path.Combine(tree.Root, "..", Repository + "-other", "deep"));
        File.WriteAllText(Path.Combine(tree.Root, "a-file.txt"), string.Empty);
        Link("alias", "nested");
        Link("chain", Path.Combine("alias", "deep"));
        Link("full", Path.Combine(tree.Root, "nested"));
        Link("self", ".");
        Link("loop", "loop");
        Link("out", Path.Combine("..", Repository + "-other", "deep"));
        if (OperatingSystem.IsMacOS())
        {
            Link(UnreadableLink, Path.Combine("..", Repository + "-other", "deep"));
            using var chmod = Process.Start("/bin/chmod", ["-h", "000", Path.Combine(tree.Root, UnreadableLink)]);
            chmod.WaitForExit();
        }

        return tree;

        void Link(string name, string target) => Directory.CreateSymbolicLink(Path.Combine(tree.Root, name), target);
    }
}

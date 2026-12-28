using System.IO.Abstractions;
using AwesomeAssertions;
using Reqnroll;
using Specht.Mcp.Features.PinnedTool;
using Specht.Tests.Shared;

namespace Specht.Acceptance.Mcp;

/// <summary>
/// The steps of where the server finds a program (0132-F3 B-062). They ask the lookup over folders on disk; no server and no program is
/// started, and the current directory stays the test run's.
/// </summary>
[Binding]
[Scope(Feature = "The MCP host")]
public sealed class McpProgramSteps : IDisposable
{
    /// <inheritdoc />
    public void Dispose() => _tree?.Dispose();

    [Given("a program in a folder the path lists only relative to where the server started")]
    public void GivenAProgramInARelativeFolder()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "A relative path cannot reach another Windows drive.");
        _tree = new SpechtTree();
        _path.Add(Path.GetRelativePath(Environment.CurrentDirectory, Path.GetDirectoryName(Plant("relative"))!));
    }

    [Given("a program of the same name in a folder the path lists later by full path")]
    public void GivenAProgramInAFolderNamedInFull()
    {
        _listedInFull = Plant("full");
        _path.Add(Path.GetDirectoryName(_listedInFull)!);
    }

    [When("the server looks for that program")]
    public void WhenTheServerLooks() =>
        _found = new ProgramLookup(new FileSystem(), Path.Combine(_tree!.Root, "own"), string.Join(Path.PathSeparator, _path)).Find(ProgramName);

    [Then("it finds the one in the folder listed by full path")]
    public void ThenTheOneListedInFull() => _found.Should().Be(_listedInFull);

    [Then("it finds none")]
    public void ThenNone() => _found.Should().BeNull();

    private string Plant(string folder)
    {
        _tree!.WriteRaw(Path.Combine(folder, ProgramName), string.Empty);
        var program = Path.Combine(_tree.Root, folder, ProgramName);
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(program, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        return program;
    }

    private const string ProgramName = "sample-program";

    private readonly List<string> _path = [];

    private SpechtTree? _tree;

    private string? _listedInFull;

    private string? _found;
}

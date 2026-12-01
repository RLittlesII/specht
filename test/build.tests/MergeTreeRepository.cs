using System.Diagnostics;
using AwesomeAssertions;

namespace Specht.Build.Tests;

internal sealed class MergeTreeRepository : IDisposable
{
    public string Root { get; } = Path.GetFullPath(Path.Combine(".artifacts", "merge-tree-tests", Guid.NewGuid().ToString("N")));

    public async Task Initialize()
    {
        Directory.CreateDirectory(Root);
        await Git("init", "--initial-branch=main");
        await Commit("base.md", "base\n");
        await Git("branch", "branch");
        await Git("branch", "conflict");
        await Commit("main.md", "main\n");
        await Commit("base.md", "main\n");
        await Git("checkout", "--quiet", "branch");
        await Commit(Path.Combine("docs", "branch.md"), "branch\n");
        await Git("checkout", "--quiet", "conflict");
        await Commit("base.md", "conflict\n");
        await Git("checkout", "--quiet", "main");
    }

    public async Task<string> Git(params string[] arguments)
    {
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo("git")
        {
            WorkingDirectory = Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        process.StartInfo.Environment.Remove("GIT_DIR");
        process.StartInfo.Environment.Remove("GIT_WORK_TREE");
        process.StartInfo.Environment.Remove("GIT_INDEX_FILE");
        foreach (var argument in arguments)
        {
            process.StartInfo.ArgumentList.Add(argument);
        }

        process.Start();
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        process.ExitCode.Should().Be(0, await error);
        return await output;
    }

    /// <inheritdoc />
    public void Dispose() => Directory.Delete(Root, recursive: true);

    private async Task Commit(string path, string content)
    {
        var file = Path.Combine(Root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        await File.WriteAllTextAsync(file, content, TestContext.Current.CancellationToken);
        await Git("add", ".");
        await Git("-c", "user.name=Synthetic", "-c", "user.email=synthetic@example.invalid",
            "-c", "core.hooksPath=/dev/null", "-c", "commit.gpgsign=false", "commit", "--quiet", "-m", path);
    }
}

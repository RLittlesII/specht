using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

/// <summary>Checks the tree git computes for a merge of a head into a base, held outside the repository (0055-F2 B-017, C-9).</summary>
/// <param name="repositoryRoot">The repository that holds both commits.</param>
/// <param name="check">Checks one tree, given as a directory, and returns the checker's exit code.</param>
/// <param name="report">Receives the message when no merge tree can be checked.</param>
public sealed class MergeTreeCheck(string repositoryRoot, Func<string, Task<int>> check, Action<string> report)
{
    /// <summary>Returns the checker's code over the merge tree, or zero when the merge cannot be computed (B-019, B-024).</summary>
    /// <param name="baseRef">The base the head merges into.</param>
    /// <param name="headRef">The head being merged.</param>
    /// <returns>The checker's exit code, or zero.</returns>
    public async Task<int> RunAsync(string baseRef, string headRef)
    {
        var (code, tree, reason) = await Git("merge-tree", "--write-tree", baseRef, headRef);
        if (code != 0)
        {
            var conflicts = code == 1 && FirstLine(tree) is { Length: > 0 } oid && oid.All(char.IsAsciiHexDigit);
            return Uncomputable(baseRef, headRef, conflicts ? "the merge conflicts" : reason);
        }

        (code, var commit, reason) = await Git("-c", "user.name=specht merge tree", "-c", "user.email=merge-tree@specht.invalid",
            "commit-tree", "--no-gpg-sign", FirstLine(tree), "-p", baseRef, "-p", headRef, "-m", "Merge tree");
        if (code != 0)
        {
            return Uncomputable(baseRef, headRef, reason);
        }

        var worktrees = (await Git("worktree", "list", "--porcelain")).Output;
        var directory = Path.Combine(Path.GetTempPath(), $"specht-merge-tree-{Guid.NewGuid():N}");
        try
        {
            (code, _, reason) = await Git("-c", "core.hooksPath=/dev/null", "worktree", "add", "--detach", "--quiet", directory, FirstLine(commit));
            return code != 0 ? Uncomputable(baseRef, headRef, reason) : await check(directory);
        }
        finally
        {
            await Git("worktree", "remove", "--force", directory);
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }

            if ((await Git("worktree", "list", "--porcelain")).Output != worktrees)
            {
                await Git("worktree", "prune");
            }
        }
    }

    private static string FirstLine(string output) => output.Split('\n')[0].Trim();

    private int Uncomputable(string baseRef, string headRef, string reason)
    {
        report($"No merge tree was checked: git could not merge {headRef} into {baseRef} ({reason}).");
        return 0;
    }

    private async Task<(int Code, string Output, string Reason)> Git(params string[] arguments)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = repositoryRoot,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.Environment.Remove("GIT_DIR");
        start.Environment.Remove("GIT_WORK_TREE");
        start.Environment.Remove("GIT_INDEX_FILE");
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("git did not start.");
        process.StandardInput.Close();
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        var reason = $"{await error}\n{await output}".Split('\n').Select(static line => line.Trim()).FirstOrDefault(static line => line.Length > 0)
            ?? $"git exited with code {process.ExitCode}";
        return (process.ExitCode, await output, reason);
    }
}

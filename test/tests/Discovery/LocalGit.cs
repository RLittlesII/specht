using System.Diagnostics;
using AwesomeAssertions;

namespace Specht.Tests.Discovery;

/// <summary>
/// Runs the real <c>git</c> in a test's temporary root and fails the test unless it exits <c>0</c>, so a work tree a test
/// makes is the one it asserts over (<c>0001-F6</c> B-005, B-010, B-011). The variables a hook sets to name another repository are
/// taken from its environment, so it never writes in the repository the tests are run from.
/// </summary>
internal static class LocalGit
{
    /// <summary>Makes <paramref name="root"/> a repository whose one commit holds every file in it.</summary>
    /// <param name="root">The folder.</param>
    public static void InitCommitted(string root)
    {
        Run(root, "init", "--quiet");
        Run(root, "add", "--all");
        Run(
            root,
            "-c", "user.name=Test fixture",
            "-c", "user.email=fixture@example.invalid",
            "-c", "commit.gpgSign=false",
            "-c", "core.hooksPath=no-hooks",
            "commit", "--quiet", "--message", "Fixture");
    }

    public static void Run(string root, params string[] arguments)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var name in new[] { "GIT_DIR", "GIT_COMMON_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE" })
        {
            start.Environment.Remove(name);
        }

        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start)!;
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        process.ExitCode.Should().Be(0, output + error.GetAwaiter().GetResult());
    }
}

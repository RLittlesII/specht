using System;
using System.IO.Abstractions;
using Nuke.Common;
using Nuke.Common.CI.GitHubActions;
using Serilog;
using Serilog.Events;

internal partial class SpechtBuild
{
    // 0055-F2 B-017, C-7, C-10: the same installed check a second time, over the merge tree git computes, gating as Specht does.
    private Target SpechtMergeTree => definition => definition
        .DependsOn(Specht)
        .Executes(async () =>
        {
            var baseRef = Environment.GetEnvironmentVariable("BASE_REF");
            var headSha = Environment.GetEnvironmentVariable("HEAD_SHA");
            if (string.IsNullOrEmpty(baseRef) || string.IsNullOrEmpty(headSha))
            {
                ReportNoMergeTree("No merge tree was checked: the run names no pull request base and head.");
                return;
            }

            // B-020: the merge-tree run never annotates.
            var checker = new SelfCheckTool(new FileSystem(),
                async start => (await RunCheckerCommandAsync(start, LogEventLevel.Information)).Code);
            var exitCode = await new MergeTreeCheck(RootDirectory, tree => checker.CheckAsync(RootDirectory, tree), ReportNoMergeTree)
                .RunAsync(baseRef, headSha);
            if (exitCode != 0)
            {
                ExitCode = exitCode;
            }

            Assert.True(exitCode == 0, $"Specht exited with code {exitCode} over the merge tree");
        });

    // B-019: reported on the run, with no file, so never on the diff.
    private static void ReportNoMergeTree(string message)
    {
        Log.Warning("{Message}", message);
        if (GitHubActions.Instance is not null)
        {
            Console.WriteLine($"::warning title=No merge tree checked::{EscapeData(message)}");
        }
    }
}

using System.Diagnostics;
using System.Globalization;
using AwesomeAssertions;
using Specht.Mcp.Features.PinnedTool;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds <see cref="SystemProcessRun"/> against real programs started with <c>sh</c>: what a program writes and how it ends comes
/// back as it was, a program never reads the session's standard input, and a program that does not exist (0132-F3 B-017), or that the
/// lookup does not find, is none, and the file started is the one the lookup finds (0132-F3 B-062);
/// a request's variables replace the ones the program inherits and leave the rest (0132-F3 B-056);
/// a cancelled run ends cancelled and leaves neither the program nor the program it started alive (0132-F3 B-040, B-041). The
/// cancelled run polls for the file of process ids every 10 ms, bounded at 10 seconds by a token linked to the test's.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class SystemProcessRunIntegrationTests
{
    public static bool IsWindows => OperatingSystem.IsWindows();

    [Fact(Skip = "The fixture program is a shell script.", SkipWhen = nameof(IsWindows), Timeout = 30_000)]
    public async Task AProgramThatWrites_WhenItEnds_ShouldGiveBackItsCodeAndBothStreamsUnchanged()
    {
        // Given
        SystemProcessRun process = new SystemProcessRunFixture();
        var request = new ProcessRequest("sh", ["-c", "printf ' a — b '; printf 'e\\n' >&2; exit 3"], Directory.GetCurrentDirectory());

        // When
        var result = await process.RunAsync(request, TestContext.Current.CancellationToken);

        // Then
        result.Should().Be(new ProcessResult(3, " a — b ", "e\n"));
    }

    [Fact(Skip = "The fixture program is a shell script.", SkipWhen = nameof(IsWindows), Timeout = 30_000)]
    public async Task AProgramThatReadsStandardInput_WhenItRuns_ShouldFindItClosedAndEnd()
    {
        // Given
        SystemProcessRun process = new SystemProcessRunFixture();
        var request = new ProcessRequest("sh", ["-c", "cat >/dev/null; printf ended"], Directory.GetCurrentDirectory());

        // When
        var result = await process.RunAsync(request, TestContext.Current.CancellationToken);

        // Then
        result.Should().Be(new ProcessResult(0, "ended", string.Empty));
    }

    [Fact(Skip = "The fixture program is a shell script.", SkipWhen = nameof(IsWindows), Timeout = 30_000)]
    public async Task ARequestWithAVariableTheProgramInherits_WhenItRuns_ShouldReplaceThatOneAndLeaveTheRest()
    {
        // Given
        SystemProcessRun process = new SystemProcessRunFixture();
        var request = new ProcessRequest("sh", ["-c", "printf '%s|%s' \"$HOME\" \"$PATH\""], Directory.GetCurrentDirectory())
        {
            Environment = new Dictionary<string, string>(StringComparer.Ordinal) { ["HOME"] = "home-of-the-request" },
        };

        // When
        var result = await process.RunAsync(request, TestContext.Current.CancellationToken);

        // Then
        result.Should().Be(new ProcessResult(0, "home-of-the-request|" + Environment.GetEnvironmentVariable("PATH"), string.Empty));
    }

    [Fact(Timeout = 30_000)]
    public async Task AProgramThatDoesNotExist_WhenItRuns_ShouldGiveBackNothing()
    {
        // Given
        SystemProcessRun process = new SystemProcessRunFixture();
        var request = new ProcessRequest("specht-program-that-does-not-exist", [], Directory.GetCurrentDirectory());

        // When
        var result = await process.RunAsync(request, TestContext.Current.CancellationToken);

        // Then
        result.Should().BeNull();
    }

    [Fact(Skip = "The fixture program is a shell script.", SkipWhen = nameof(IsWindows), Timeout = 30_000)]
    public async Task AProgramTheLookupDoesNotFind_WhenItRuns_ShouldGiveBackNothing()
    {
        // Given
        SystemProcessRun process = new SystemProcessRunFixture().WithPrograms(new ProgramLookupFixture());
        var request = new ProcessRequest("sh", ["-c", "exit 0"], Directory.GetCurrentDirectory());

        // When
        var result = await process.RunAsync(request, TestContext.Current.CancellationToken);

        // Then
        result.Should().BeNull();
    }

    [Fact(Skip = "The fixture program is a shell script.", SkipWhen = nameof(IsWindows), Timeout = 30_000)]
    public async Task AProgramOnlyTheLookupFinds_WhenItRunsByItsName_ShouldStartTheFileTheLookupFinds()
    {
        // Given
        using SpechtTree tree = new ProgramFoldersFixture()
            .WithPlace(ProgramFoldersFixture.First)
            .WithBody("#!/bin/sh\nprintf 'sample ran'\nexit 42\n");
        SystemProcessRun process = new SystemProcessRunFixture()
            .WithPrograms(new ProgramLookupFixture().WithPath(Path.Combine(tree.Root, ProgramFoldersFixture.First)));
        var request = new ProcessRequest(ProgramFoldersFixture.Name, [], Directory.GetCurrentDirectory());

        // When
        var result = await process.RunAsync(request, TestContext.Current.CancellationToken);

        // Then
        result.Should().Be(new ProcessResult(42, "sample ran", string.Empty));
    }

    [Fact(Skip = "The fixture program is a shell script.", SkipWhen = nameof(IsWindows), Timeout = 30_000)]
    public async Task AProgramThatIsRunning_WhenTheRunIsCancelled_ShouldThrowCancelledAndLeaveNoProgramAlive()
    {
        // Given
        var token = TestContext.Current.CancellationToken;
        var directory = Directory.CreateTempSubdirectory("specht-process-").FullName;
        var pids = Path.Combine(directory, "pids");
        using var cancel = new CancellationTokenSource();
        var request = new ProcessRequest("sh", ["-c", "sleep 300 & printf '%s\\n%s\\n' \"$$\" \"$!\" >pids.next && mv pids.next pids; wait"], directory);
        SystemProcessRun process = new SystemProcessRunFixture();
        var run = process.RunAsync(request, cancel.Token);
        try
        {
            using (var waiting = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                waiting.CancelAfter(TimeSpan.FromSeconds(10));
                while (!File.Exists(pids))
                {
                    await Task.Delay(ReadyPoll, waiting.Token);
                }
            }

            var written = await File.ReadAllLinesAsync(pids, token);
            var shell = int.Parse(written[0], CultureInfo.InvariantCulture);
            var sleeper = int.Parse(written[1], CultureInfo.InvariantCulture);

            // When
            await cancel.CancelAsync();
            var thrown = await Record.ExceptionAsync(() => run);
            var survivors = new List<int>();
            using var exiting = CancellationTokenSource.CreateLinkedTokenSource(token);
            exiting.CancelAfter(TimeSpan.FromSeconds(10));
            foreach (var pid in new[] { shell, sleeper })
            {
                try
                {
                    using var program = Process.GetProcessById(pid);
                    try
                    {
                        await program.WaitForExitAsync(exiting.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        survivors.Add(pid);
                        program.Kill();
                    }
                }
                catch (ArgumentException)
                {
                }
            }

            // Then
            thrown.Should().BeAssignableTo<OperationCanceledException>();
            survivors.Should().BeEmpty();
        }
        finally
        {
            await cancel.CancelAsync();
            await run.ContinueWith(static _ => { }, TaskScheduler.Default);
            Directory.Delete(directory, recursive: true);
        }
    }

    private static readonly TimeSpan ReadyPoll = TimeSpan.FromMilliseconds(10);
}

using System;
using System.IO;
using System.IO.Abstractions;
using System.Threading;
using System.Threading.Tasks;
using Specht.Comparison.Model;

namespace Specht.Comparison.Workflow;

/// <summary>
/// Runs one comparison-owned workflow step so that it always succeeds and always leaves its summary. The step reports each stage it
/// enters through the action it is given; an unexpected failure is summarised at the last stage entered, else at the stage <see cref="RunAsync"/> is given.
/// </summary>
public static class AdvisoryStep
{
    public static async Task<int> RunAsync(Func<Action<ReportingStage>, CancellationToken, Task<ReportingOutcome?>> step, ReportingStage stage,
        IFileSystem fileSystem, string summaryPath, CancellationToken cancellationToken)
    {
        await WriteAsync(fileSystem, summaryPath, RunSummary.Pending);
        var current = stage;
        ReportingOutcome? outcome;
        try
        {
            outcome = await step(entered => current = entered, cancellationToken);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            outcome = ReportingOutcome.Failed(current, null);
        }

        await WriteAsync(fileSystem, summaryPath, outcome is null ? "" : RunSummary.Markdown(outcome));
        return 0;
    }

    private static async Task WriteAsync(IFileSystem fileSystem, string path, string content)
    {
        try
        {
            await fileSystem.File.WriteAllTextAsync(path, content, CancellationToken.None);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }
}

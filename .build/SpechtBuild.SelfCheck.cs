using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Serilog;
using Serilog.Events;

internal partial class SpechtBuild
{
    private static async Task<(int Code, string[] Output)> RunCheckerCommandAsync(ProcessStartInfo start, LogEventLevel outputLevel)
    {
        Log.Information("dotnet {Arguments}", string.Join(' ', start.ArgumentList));
        using var process = Process.Start(start) ?? throw new InvalidOperationException("The self-check process did not start.");
        process.StandardInput.Close();
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        var output = (await stdout).TrimEnd('\r', '\n').Split('\n')
            .Where(static line => line.Length > 0)
            .Select(static line => line.TrimEnd('\r')).ToArray();
        foreach (var line in output)
        {
            Log.Write(outputLevel, "{Line}", line);
        }

        foreach (var line in (await stderr).Split('\n').Where(static line => line.Length > 0))
        {
            Log.Warning("{Line}", line.TrimEnd('\r'));
        }

        return (process.ExitCode, output);
    }

    private async Task<int> RunSelfCheckCommandAsync(ProcessStartInfo start)
    {
        var checking = start.ArgumentList[0] == "tool" && start.ArgumentList[1] == "run";
        var (code, output) = await RunCheckerCommandAsync(start, checking ? LogEventLevel.Debug : LogEventLevel.Information);
        if (checking)
        {
            AnnotateChangedFiles(output);
        }

        return code;
    }
}

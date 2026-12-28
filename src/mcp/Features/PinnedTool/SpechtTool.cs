using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Specht.Mcp.Features.Host;

namespace Specht.Mcp.Features.PinnedTool;

/// <summary>
/// Finds the <c>specht</c> the session runs and runs a command with it (<c>0132-F3</c> § 7, ADR-0031). The root's local tool
/// manifest decides: a pin runs through <c>dotnet tool run</c> in the root, and no other <c>specht</c> is looked for while a pin
/// exists. A pin runs only when the listed tools give the command <c>specht</c> to the pinned package alone and the version listed reaches
/// <see cref="Minimum"/>; both are decided before any <c>specht</c> starts. With no pin the global <c>specht</c> runs, held to the
/// minimum by the version it states, and the answer is reported as unpinned. Nothing is restored or installed. Each tool is asked for
/// its version once per session for each root; a pinned one only shows that it is restored. A call may name its own root, which
/// <see cref="SessionRoot.Admit"/> bounds before any program starts.
/// </summary>
/// <param name="process">Starts the programs.</param>
/// <param name="session">The session's root, and the bound on the root a call names.</param>
/// <implements epic="0132" feature="F3" claim="B-017" />
/// <implements epic="0132" feature="F3" claim="B-018" />
/// <implements epic="0132" feature="F3" claim="B-020" />
/// <implements epic="0132" feature="F3" claim="B-022" />
/// <implements epic="0132" feature="F3" claim="B-023" />
/// <implements epic="0132" feature="F3" claim="B-024" />
/// <implements epic="0132" feature="F3" claim="B-026" />
/// <implements epic="0132" feature="F3" claim="B-027" />
/// <implements epic="0132" feature="F3" claim="B-030" />
/// <implements epic="0132" feature="F3" claim="B-045" />
/// <implements epic="0132" feature="F3" claim="B-046" />
/// <implements epic="0132" feature="F3" claim="B-047" />
/// <implements epic="0132" feature="F3" claim="B-050" />
/// <implements epic="0132" feature="F3" claim="B-051" />
/// <implements epic="0132" feature="F3" claim="B-053" />
/// <implements epic="0132" feature="F3" claim="B-054" />
/// <implements epic="0132" feature="F3" claim="B-055" />
/// <implements epic="0132" feature="F3" claim="B-056" />
/// <implements epic="0132" feature="F3" claim="B-057" />
/// <implements epic="0132" feature="F3" claim="B-058" />
/// <implements epic="0132" feature="F3" claim="B-059" />
/// <implements epic="0132" feature="F3" claim="B-060" />
/// <implements epic="0132" feature="F3" claim="B-061" />
public sealed class SpechtTool(IProcessRun process, SessionRoot session)
{
    /// <summary>The package a repository pins.</summary>
    public const string PackageId = "specht.tool";

    /// <summary>
    /// Gets the oldest <c>specht.tool</c> the host runs: the first published release with the <c>trace</c> its tools call, one minimum
    /// for every tool. <c>mint</c> ships in <c>0.6.1</c>, <c>rules --json</c> and <c>manifest --json</c> in <c>0.3.1</c>,
    /// <c>explain</c> in <c>0.2.4</c>, and <c>--version</c> and the check's <c>--json</c> before it.
    /// </summary>
    public ToolVersion Minimum { get; } = new(0, 7, 1);

    /// <summary>Runs <c>specht</c> with <paramref name="arguments"/> in the root the call is answered for.</summary>
    /// <param name="arguments">The command's arguments.</param>
    /// <param name="root">The root the call names; <see langword="null"/> for the session's.</param>
    /// <param name="cancellationToken">Ends the call when the session ends.</param>
    /// <returns>What the tool wrote, or why none ran.</returns>
    /// <implements epic="0132" feature="F3" claim="B-017" />
    /// <implements epic="0132" feature="F3" claim="B-047" />
    /// <implements epic="0132" feature="F3" claim="B-053" />
    public async Task<ToolOutcome> RunAsync(IReadOnlyList<string> arguments, string? root, CancellationToken cancellationToken)
    {
        if (session.Admit(root) is not { } directory)
        {
            return new ToolOutcome.Refused(
                "The root argument must name the session root or a folder beneath it, and the folder must exist. No command was run.");
        }

        var listing = await Start(directory, Dotnet, ["tool", "list"], cancellationToken);
        if (listing is { ExitCode: not 0 })
        {
            return new ToolOutcome.Refused(
                $"The local tool manifests for this root cannot be read: dotnet tool list ended with code {listing.ExitCode}. Nothing was run. "
                + "Repair the manifest, then call again (docs/mcp.md#pin-the-tool).");
        }

        string? pinned = null;
        ToolVersion pin = default;
        var tools = listing is null ? [] : Listed(listing.StandardOutput);
        if (tools.Any(static tool => tool.IsPin))
        {
            if (tools.Where(static tool => tool.SuppliesSpecht).ToList() is not [{ IsPin: true } supplier])
            {
                return new ToolOutcome.Refused(
                    $"The command specht is not the pinned package's alone. The local tool manifests for this root list {PackageId}, but another "
                    + "package also supplies specht, or its own entry does not list specht. Nothing was run. Make specht the pinned "
                    + "package's alone, then call again (docs/mcp.md#pin-the-tool).");
            }

            pinned = supplier.Version;
            if (!ToolVersion.TryParse(pinned, out pin) || pin.CompareTo(Minimum) < 0)
            {
                return new ToolOutcome.Refused(
                    $"{PackageId} {pinned} is pinned in the local tool manifest, and this host requires a major.minor.patch version of {Minimum} or later. "
                    + $"Nothing was run. Update {PackageId} to {Minimum} or later (docs/mcp.md#update-the-tool).");
            }
        }

        var target = pinned is null
            ? new Target(directory, "global", "specht", null, "specht", [])
            : new Target(directory, $"pinned {pinned}", $"{PackageId} {pinned}", pin, Dotnet, ["tool", "run", "specht", "--"]);

        var refusal = await CheckVersionAsync(target, cancellationToken);
        if (refusal is not null)
        {
            return refusal;
        }

        var ran = await Run(target, arguments, cancellationToken);
        if (ran is null)
        {
            return new ToolOutcome.Refused($"{target.Name} could not be started.");
        }

        return new ToolOutcome.Ran(ran, pinned is null ? UnpinnedReport(_versions[target.Key]) : null);
    }

    private static List<ListedTool> Listed(string listing) =>
        listing
            .Split('\n')
            .Select(static line => line.Split("  ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(static columns => columns.Length > 2)
            .Select(static columns => new ListedTool(
                columns[0],
                columns[1],
                columns.Skip(2).SelectMany(static column => column.Split(',', StringSplitOptions.TrimEntries)).ToList()))
            .ToList();

    private static string UnpinnedReport(ToolVersion version) =>
        $"unpinned: no local tool manifest for this root pins {PackageId}, so the global specht tool {version} answered. "
        + "A pinned tool is the version the repository chose; pin it to get that (docs/mcp.md#pin-the-tool).";

    private async Task<ToolOutcome.Refused?> CheckVersionAsync(Target target, CancellationToken cancellationToken)
    {
        if (!_versions.TryGetValue(target.Key, out var version))
        {
            await _gate.WaitAsync(cancellationToken);
            try
            {
                if (!_versions.TryGetValue(target.Key, out version))
                {
                    var answer = await Run(target, ["--version"], cancellationToken);
                    if (target.Pin is { } pin)
                    {
                        if (answer is not { ExitCode: 0 })
                        {
                            return new ToolOutcome.Refused(
                                $"{target.Name} is pinned in the local tool manifest and cannot run, as it is not restored. The host never restores "
                                + "it: restore it, then call again (docs/mcp.md#restore-the-tool).");
                        }

                        version = pin;
                    }
                    else if (answer is null)
                    {
                        return new ToolOutcome.Refused(
                            "No pin and no global tool: the pin in a local tool manifest for this root is not found, and the global specht tool "
                            + $"is not found. Pin {PackageId} (docs/mcp.md#pin-the-tool) or install it as a global tool.");
                    }
                    else if (answer.ExitCode != 0 || !ToolVersion.TryParse(answer.StandardOutput, out version))
                    {
                        return new ToolOutcome.Refused(
                            $"{target.Name} did not state a version for --version, so it cannot be checked against the minimum {Minimum}. "
                            + $"Update {PackageId} to {Minimum} or later (docs/mcp.md#update-the-tool).");
                    }

                    _versions[target.Key] = version;
                }
            }
            finally
            {
                _gate.Release();
            }
        }

        return version.CompareTo(Minimum) < 0
            ? new ToolOutcome.Refused(
                $"{target.Name} states version {version}, older than the minimum {Minimum} this host requires. "
                + $"Update {PackageId} to {Minimum} or later (docs/mcp.md#update-the-tool).")
            : null;
    }

    private Task<ProcessResult?> Run(Target target, IReadOnlyList<string> arguments, CancellationToken cancellationToken) =>
        Start(target.Directory, target.FileName, [.. target.Prefix, .. arguments], cancellationToken);

    private Task<ProcessResult?> Start(
        string directory,
        string program,
        IReadOnlyList<string> arguments,
        CancellationToken cancellationToken) =>
        process.RunAsync(
            new ProcessRequest(program, arguments, directory)
            {
                Environment = program == Dotnet ? TelemetryOptedOut : ReadOnlyDictionary<string, string>.Empty,
            },
            cancellationToken);

    private sealed record ListedTool(string Id, string Version, IReadOnlyList<string> Commands)
    {
        public bool IsPin => string.Equals(Id, PackageId, StringComparison.OrdinalIgnoreCase);

        public bool SuppliesSpecht => Commands.Contains("specht", StringComparer.OrdinalIgnoreCase);
    }

    private sealed record Target(
        string Directory,
        string Tool,
        string Name,
        ToolVersion? Pin,
        string FileName,
        IReadOnlyList<string> Prefix)
    {
        public (string Directory, string Tool) Key => (Directory, Tool);
    }

    private const string Dotnet = "dotnet";

    private static readonly IReadOnlyDictionary<string, string> TelemetryOptedOut =
        new Dictionary<string, string>(StringComparer.Ordinal) { ["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1" };

    private readonly ConcurrentDictionary<(string Directory, string Tool), ToolVersion> _versions = new();

    private readonly SemaphoreSlim _gate = new(1, 1);
}

using System;
using System.ComponentModel;
using System.IO;
using System.IO.Abstractions;
using System.Threading;
using System.Threading.Tasks;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Tree;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Specht.Tool.Features.Onboarding;

/// <summary>
/// <c>specht onboard</c> (<c>0001-F15</c>): runs the check once and prints every finding grouped by rule, with the rule's
/// shipped definition, a summary by rule and the total, and exits <c>0</c> whatever the check found. An absent
/// <c>--output</c> is a usage failure, reported before the root and the manifest.
/// </summary>
/// <param name="console">The standard output.</param>
/// <param name="run">The engine's check, <see cref="Specht.Check.SpechtCheck.Run(string, SchemaSourceSelection?)"/> outside a test.</param>
/// <param name="mapper">Makes the onboarding report from the check's report.</param>
/// <param name="files">Resolves the root to a full path.</param>
/// <param name="errors">Standard error, or the injected writer.</param>
/// <implements epic="0001" feature="F15" claim="B-001" />
/// <implements epic="0001" feature="F15" claim="B-008" />
/// <implements epic="0001" feature="F15" claim="B-009" />
/// <implements epic="0001" feature="F15" claim="B-011" />
/// <implements epic="0001" feature="F15" claim="B-012" />
/// <implements epic="0001" feature="F15" claim="B-013" />
public sealed class OnboardCommand(
    IAnsiConsole console,
    Func<string, SchemaSourceSelection?, SpechtReport> run,
    OnboardingReportMapper mapper,
    IFileSystem files,
    TextWriter? errors = null)
    : AsyncCommand<OnboardCommand.Settings>
{
    /// <inheritdoc />
    /// <implements epic="0001" feature="F15" claim="B-001" />
    /// <implements epic="0001" feature="F15" claim="B-008" />
    /// <implements epic="0001" feature="F15" claim="B-009" />
    /// <implements epic="0001" feature="F15" claim="B-011" />
    /// <implements epic="0001" feature="F15" claim="B-012" />
    /// <implements epic="0001" feature="F15" claim="B-013" />
    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (settings.Output is null)
        {
            return await Fail(ExitCodes.MissingInput, "specht onboard [--root <dir>] --output <path>");
        }

        SpechtReport report;
        try
        {
            report = run(files.Path.GetFullPath(settings.Root), null);
        }
        catch (SpechtRootNotFoundException)
        {
            return await Fail(ExitCodes.MissingInput, $"specht: '{settings.Root}' is not a directory.");
        }
        catch (SpechtManifestNotFoundException exception)
        {
            return await Fail(ExitCodes.MissingInput, $"specht: {exception.Message}");
        }
        catch (Exception exception) when (exception is SpechtManifestUnreadableException or SpechtManifestException)
        {
            return await Fail(ExitCodes.InvalidManifest, $"specht: {exception.Message}");
        }

        foreach (var line in mapper.Map(report).TerminalLines())
        {
            console.Profile.Out.Writer.WriteLine(line);
        }

        return ExitCodes.Success;
    }

    /// <summary>The onboard command's options.</summary>
    /// <implements epic="0001" feature="F15" claim="B-001" />
    /// <implements epic="0001" feature="F15" claim="B-009" />
    public sealed class Settings : CommandSettings
    {
        /// <summary>Gets the root to check, as typed; the working directory when omitted.</summary>
        [CommandOption("--root <DIR>")]
        [Description("The repository root to check. Defaults to the working directory.")]
        public string Root { get; init; } = ".";

        /// <summary>Gets the path of the report file, as typed; required, and not yet written.</summary>
        [CommandOption("--output <PATH>")]
        [Description("Required. The path of the Markdown report file; this version writes no file yet.")]
        public string? Output { get; init; }
    }

    /// <implements epic="0001" feature="F15" claim="B-008" />
    /// <implements epic="0001" feature="F15" claim="B-009" />
    private async Task<int> Fail(int code, string message)
    {
        await (errors ?? Console.Error).WriteLineAsync(message);
        return code;
    }
}

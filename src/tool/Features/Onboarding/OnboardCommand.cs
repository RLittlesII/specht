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
/// <c>specht onboard</c> (<c>0001-F15</c>): runs the check once, writes the report as Markdown to <c>--output</c>, then prints
/// every finding grouped by rule, with the rule's shipped definition, a summary by rule and the total, and exits <c>0</c>
/// whatever the check found. An absent <c>--output</c> is a usage failure, reported before the root and the manifest; a
/// request that cannot run removes a file at <c>--output</c>, or names it on a second stderr line when the removal is refused;
/// a refused write exits <c>4</c> with nothing on stdout.
/// </summary>
/// <param name="console">The standard output.</param>
/// <param name="run">The engine's check, <see cref="Specht.Check.SpechtCheck.Run(string, SchemaSourceSelection?)"/> outside a test.</param>
/// <param name="mapper">Makes the onboarding report from the check's report.</param>
/// <param name="files">Resolves the root to a full path.</param>
/// <param name="store">Writes the Markdown file at <c>--output</c>, and removes it when the request cannot run.</param>
/// <param name="errors">Standard error, or the injected writer.</param>
/// <implements epic="0001" feature="F15" claim="B-001" />
/// <implements epic="0001" feature="F15" claim="B-008" />
/// <implements epic="0001" feature="F15" claim="B-009" />
/// <implements epic="0001" feature="F15" claim="B-011" />
/// <implements epic="0001" feature="F15" claim="B-012" />
/// <implements epic="0001" feature="F15" claim="B-013" />
/// <implements epic="0001" feature="F15" claim="B-003" />
/// <implements epic="0001" feature="F15" claim="B-007" />
/// <implements epic="0001" feature="F15" claim="B-010" />
/// <implements epic="0001" feature="F15" claim="B-014" />
/// <implements epic="0001" feature="F15" claim="B-015" />
/// <implements epic="0001" feature="F15" claim="B-016" />
/// <implements epic="0001" feature="F15" claim="B-017" />
/// <implements epic="0001" feature="F15" claim="B-018" />
/// <implements epic="0001" feature="F15" claim="B-019" />
/// <implements epic="0001" feature="F15" claim="B-020" />
/// <implements epic="0001" feature="F15" claim="B-021" />
public sealed class OnboardCommand(
    IAnsiConsole console,
    Func<string, SchemaSourceSelection?, SpechtReport> run,
    OnboardingReportMapper mapper,
    IFileSystem files,
    OnboardingFileStore store,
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
    /// <implements epic="0001" feature="F15" claim="B-003" />
    /// <implements epic="0001" feature="F15" claim="B-007" />
    /// <implements epic="0001" feature="F15" claim="B-010" />
    /// <implements epic="0001" feature="F15" claim="B-014" />
    /// <implements epic="0001" feature="F15" claim="B-015" />
    /// <implements epic="0001" feature="F15" claim="B-016" />
    /// <implements epic="0001" feature="F15" claim="B-017" />
    /// <implements epic="0001" feature="F15" claim="B-018" />
    /// <implements epic="0001" feature="F15" claim="B-019" />
    /// <implements epic="0001" feature="F15" claim="B-020" />
    /// <implements epic="0001" feature="F15" claim="B-021" />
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
            return await Unrun(settings.Output, ExitCodes.MissingInput, $"specht: '{settings.Root}' is not a directory.");
        }
        catch (SpechtManifestNotFoundException exception)
        {
            return await Unrun(settings.Output, ExitCodes.MissingInput, $"specht: {exception.Message}");
        }
        catch (Exception exception) when (exception is SpechtManifestUnreadableException or SpechtManifestException)
        {
            return await Unrun(settings.Output, ExitCodes.InvalidManifest, $"specht: {exception.Message}");
        }

        var onboarding = mapper.Map(report);
        try
        {
            store.Save(onboarding.Markdown(), settings.Output);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return await Fail(ExitCodes.NotFound, $"specht: '{settings.Output}' could not be written.");
        }

        foreach (var line in onboarding.TerminalLines())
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

        /// <summary>Gets the path of the Markdown report file, as typed; required.</summary>
        [CommandOption("--output <PATH>")]
        [Description("Required. The Markdown report file to write, relative to the working directory.")]
        public string? Output { get; init; }
    }

    /// <implements epic="0001" feature="F15" claim="B-008" />
    /// <implements epic="0001" feature="F15" claim="B-011" />
    /// <implements epic="0001" feature="F15" claim="B-012" />
    /// <implements epic="0001" feature="F15" claim="B-017" />
    /// <implements epic="0001" feature="F15" claim="B-018" />
    /// <implements epic="0001" feature="F15" claim="B-020" />
    /// <implements epic="0001" feature="F15" claim="B-021" />
    private async Task<int> Unrun(string output, int code, string message)
    {
        try
        {
            store.Delete(output);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            await Fail(code, message);
            return await Fail(code, $"specht: '{output}' could not be removed.");
        }

        return await Fail(code, message);
    }

    /// <implements epic="0001" feature="F15" claim="B-008" />
    /// <implements epic="0001" feature="F15" claim="B-009" />
    /// <implements epic="0001" feature="F15" claim="B-010" />
    private async Task<int> Fail(int code, string message)
    {
        await (errors ?? Console.Error).WriteLineAsync(message);
        return code;
    }
}

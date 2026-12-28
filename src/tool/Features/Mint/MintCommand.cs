using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Specht.Identifiers;
using Specht.Manifest;
using Specht.Model;
using Specht.Tree;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Specht.Tool.Features.Mint;

/// <summary>
/// Prints one id the engine mints for a type the manifest opts in, and folds a refusal into an exit code the check already
/// gives, with the reason on standard error and nothing on standard output (<c>0001-F19</c> A-2, C-1, C-9, C-10).
/// </summary>
/// <implements epic="0001" feature="F19" claim="B-003" />
public sealed class MintCommand(IAnsiConsole console, SpechtModelReader reader, Minter minter, TextWriter? errors = null)
    : AsyncCommand<MintCommand.Settings>
{
    /// <inheritdoc />
    /// <implements epic="0001" feature="F19" claim="B-001" />
    /// <implements epic="0001" feature="F19" claim="B-002" />
    /// <implements epic="0001" feature="F19" claim="B-003" />
    /// <implements epic="0001" feature="F19" claim="B-004" />
    /// <implements epic="0001" feature="F19" claim="B-015" />
    /// <implements epic="0001" feature="F19" claim="B-016" />
    /// <implements epic="0001" feature="F19" claim="B-017" />
    /// <implements epic="0001" feature="F19" claim="B-018" />
    /// <implements epic="0001" feature="F19" claim="B-043" />
    /// <implements epic="0001" feature="F19" claim="B-057" />
    /// <implements epic="0001" feature="F19" claim="B-058" />
    /// <implements epic="0001" feature="F19" claim="B-059" />
    /// <implements epic="0001" feature="F19" claim="B-060" />
    /// <implements epic="0001" feature="F19" claim="B-061" />
    /// <implements epic="0001" feature="F19" claim="B-103" />
    /// <implements epic="0001" feature="F19" claim="B-115" />
    /// <implements epic="0001" feature="F19" claim="B-128" />
    /// <implements epic="0001" feature="F19" claim="B-129" />
    /// <implements epic="0001" feature="F19" claim="B-130" />
    /// <implements epic="0001" feature="F19" claim="B-131" />
    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (settings.Feature is not null && IdTypes.RepositoryWide.Contains(settings.Type))
        {
            return await Fail(ExitCodes.MissingInput, $"specht: '{settings.Type}' ids are repository-wide; mint one without --feature.");
        }

        try
        {
            var root = Path.GetFullPath(settings.Root);
            var manifest = reader.ReadManifestDocument(root);
            var id = minter.Mint(manifest, settings.Type, root, settings.Feature);
            await console.Profile.Out.Writer.WriteLineAsync(id);
            return ExitCodes.Success;
        }
        catch (SpechtRootNotFoundException)
        {
            return await Fail(ExitCodes.MissingInput, "specht: --root must name an existing directory.");
        }
        catch (SpechtManifestNotFoundException exception)
        {
            return await Fail(ExitCodes.MissingInput, $"specht: {exception.Message}");
        }
        catch (Exception exception) when (exception is IdFeatureNotNamedException or IdFeatureRefusedException or IdRepositoryNotFoundException)
        {
            return await Fail(ExitCodes.MissingInput, $"specht: {exception.Message}");
        }
        catch (Exception exception) when (exception is IdNotOptedInException or IdFeatureNotFoundException)
        {
            return await Fail(ExitCodes.NotFound, $"specht: {exception.Message}");
        }
        catch (Exception exception) when (exception is SpechtManifestUnreadableException or SpechtManifestException or IdRefusedException)
        {
            return await Fail(ExitCodes.InvalidManifest, $"specht: {exception.Message}");
        }
    }

    /// <summary>The type, the Feature and the root a request names.</summary>
    /// <implements epic="0001" feature="F19" claim="B-003" />
    public sealed class Settings : CommandSettings
    {
        /// <summary>Gets the id type: an <c>ids</c> record from schema 0.4.0, a member of the manifest's <c>mint</c> key below it.</summary>
        [CommandArgument(0, "<type>")]
        [Description("The id type, as the manifest's ids record names it, or its mint key below schema 0.4.0.")]
        public string Type { get; init; } = string.Empty;

        /// <summary>Gets the folder, relative to the root and spelled with <c>/</c>, that holds the Feature's <c>.spec/</c>, or nothing.</summary>
        [CommandOption("--feature <DIR>")]
        [Description(
            "The folder, relative to the root, that holds the Feature's .spec/. Required for per-Feature types; "
            + "refused for adr, lesson, item, feature and epic.")]
        public string? Feature { get; init; }

        /// <summary>Gets the repository root.</summary>
        [CommandOption("--root <DIR>")]
        [Description("The repository root. Defaults to the working directory.")]
        public string Root { get; init; } = ".";
    }

    /// <implements epic="0001" feature="F19" claim="B-017" />
    private async Task<int> Fail(int code, string message)
    {
        await (errors ?? Console.Error).WriteLineAsync(message);
        return code;
    }
}

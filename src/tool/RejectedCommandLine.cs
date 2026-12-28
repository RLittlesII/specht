using System;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Specht.Tool;

/// <summary>Gives a command line the library rejects its exit code, for the host and for a command tester alike.</summary>
/// <implements epic="0001" feature="F2" claim="B-060" />
/// <implements epic="0001" feature="F2" claim="B-061" />
/// <implements epic="0001" feature="F2" claim="B-062" />
/// <implements epic="0001" feature="F2" claim="B-063" />
internal sealed class RejectedCommandLine
{
    /// <summary>Configures an app to refuse an option it does not have and to map a rejected command line.</summary>
    /// <param name="configuration">The app's configuration.</param>
    /// <implements epic="0001" feature="F2" claim="B-060" />
    public void Configure(IConfigurator configuration) =>
        configuration.SetInterceptor(new UnknownOptionInterceptor())
            .SetExceptionHandler((exception, _) => Exit(configuration.Settings, exception));

    /// <summary>The exit code an exception ends the run with, once its message is written.</summary>
    /// <implements epic="0001" feature="F2" claim="B-060" />
    /// <implements epic="0001" feature="F2" claim="B-063" />
    private int Exit(ICommandAppSettings settings, Exception exception)
    {
        if (exception is OperationCanceledException)
        {
            return settings.CancellationExitCode;
        }

        Write(settings.Console ?? AnsiConsole.Console, exception);
        return exception is CommandParseException or UnknownOptionException or CommandRuntimeException { InnerException: null }
            ? ExitCodes.MissingInput
            : UnexpectedExitCode;
    }

    /// <summary>Writes the message the library writes for an exception it is left to handle.</summary>
    /// <implements epic="0001" feature="F2" claim="B-061" />
    private void Write(IAnsiConsole console, Exception exception)
    {
        if (exception is CommandAppException { Pretty: { } message })
        {
            console.Write(message);
            return;
        }

        console.MarkupLineInterpolated($"[red]Error:[/] {exception.Message}");
    }

    private const int UnexpectedExitCode = -1;
}

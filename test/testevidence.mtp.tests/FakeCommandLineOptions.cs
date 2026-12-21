using System.Diagnostics.CodeAnalysis;
using Microsoft.Testing.Platform.CommandLine;

namespace Specht.TestEvidence.Mtp.Tests;

internal sealed class FakeCommandLineOptions(string? option, string[] optionArguments) : ICommandLineOptions
{
    /// <inheritdoc />
    public bool IsOptionSet(string optionName) => optionName == option;

    /// <inheritdoc />
    public bool TryGetOptionArgumentList(string optionName, [NotNullWhen(true)] out string[]? arguments)
    {
        arguments = optionName == option ? optionArguments : null;
        return arguments is not null;
    }
}

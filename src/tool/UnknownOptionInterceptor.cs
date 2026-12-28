using System;
using System.Linq;
using Spectre.Console.Cli;

namespace Specht.Tool;

/// <summary>Refuses an option the library set aside because the command does not have it, before the command runs.</summary>
/// <implements epic="0001" feature="F2" claim="B-060" />
/// <implements epic="0001" feature="F2" claim="B-062" />
internal sealed class UnknownOptionInterceptor : ICommandInterceptor
{
    /// <inheritdoc />
    /// <implements epic="0001" feature="F2" claim="B-060" />
    /// <implements epic="0001" feature="F2" claim="B-062" />
    public void Intercept(CommandContext context, CommandSettings settings)
    {
        var typed = context.Arguments.TakeWhile(static word => word != Delimiter).Where(IsRefusable).ToArray();
        var passed = context.Arguments.SkipWhile(static word => word != Delimiter).Skip(1).ToArray();
        var (unknown, _) = context.Remaining.Parsed
            .Select(static option => (Name: option.Key.TrimStart('-'), Count: option.Count()))
            .FirstOrDefault(option => typed.Any(word => Names(word, option.Name)) && option.Count > passed.Count(word => Names(word, option.Name)));
        if (unknown is not null)
        {
            throw new UnknownOptionException(unknown);
        }
    }

    /// <summary>Whether a typed word is open to refusal: the version option is not.</summary>
    /// <implements epic="0001" feature="F2" claim="B-060" />
    private bool IsRefusable(string word) => word is not ("--version" or "-v");

    /// <summary>Whether a typed word spells the option set aside under a name.</summary>
    /// <implements epic="0001" feature="F2" claim="B-060" />
    private bool Names(string word, string name) =>
        word.StartsWith("--", StringComparison.Ordinal)
            ? word[2..].Split('=', ':')[0] == name
            : word.StartsWith('-') && word[1..].Split('=', ':')[0].Contains(name, StringComparison.Ordinal);

    private const string Delimiter = "--";
}

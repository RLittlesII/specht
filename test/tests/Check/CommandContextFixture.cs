using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Spectre.Console.Cli;

namespace Specht.Tests.Check;

/// <summary>Builds the context the library hands an interceptor: the words typed, and the options it set aside from them.</summary>
internal sealed class CommandContextFixture : AutoFixtureBase<CommandContextFixture>
{
    public CommandContextFixture WithTyped(params string[] typed) => With(ref _typed, typed);

    public CommandContextFixture WithSetAside(params string[] setAside) => With(ref _setAside, setAside);

    public static implicit operator CommandContext(CommandContextFixture fixture) =>
        new(fixture._typed, new SetAsideOptions(fixture._setAside), "check", null);

    private sealed class SetAsideOptions(string[] names) : IRemainingArguments
    {
        /// <inheritdoc />
        public ILookup<string, string?> Parsed { get; } = names.ToLookup(static name => name, static _ => default(string?));

        /// <inheritdoc />
        public IReadOnlyList<string> Raw { get; } = [];
    }

    private string[] _typed = [];

    private string[] _setAside = [];
}

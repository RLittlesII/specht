using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Identifiers;
using Specht.Tests.Identifiers;
using Specht.Tests.Shared;
using Specht.Tool.Features.Mint;
using Spectre.Console;
using Spectre.Console.Testing;

namespace Specht.Tests.Mint;

/// <summary>
/// Builds a <see cref="MintCommand"/> whose reader and minter read one tree: an empty in-memory one, drawn over with <c>0</c>
/// and written to a console no test reads, until a test supplies its own.
/// </summary>
/// <remarks>
/// Written on <see cref="AutoFixtureBase{TFixture}"/> rather than declared with <c>[AutoFixture]</c>, for the reasons
/// <see cref="HeldIdsFixture"/> gives.
/// </remarks>
internal sealed class MintCommandFixture : AutoFixtureBase<MintCommandFixture>
{
    /// <summary>Sets the console the minted id is written to.</summary>
    /// <param name="console">The console.</param>
    /// <returns>The fixture.</returns>
    public MintCommandFixture WithConsole(IAnsiConsole console) => With(ref _console, console);

    /// <summary>Sets the writer a refusal's reason is written to.</summary>
    /// <param name="errors">The writer.</param>
    /// <returns>The fixture.</returns>
    public MintCommandFixture WithErrors(TextWriter errors) => With(ref _errors, errors);

    /// <summary>Sets the file system holding the tree and its manifest.</summary>
    /// <param name="fileSystem">The file system.</param>
    /// <returns>The fixture.</returns>
    public MintCommandFixture WithFileSystem(IFileSystem fileSystem) => With(ref _fileSystem, fileSystem);

    /// <summary>Sets the random source the strategies draw from.</summary>
    /// <param name="randomSource">The random source.</param>
    /// <returns>The fixture.</returns>
    public MintCommandFixture WithRandomSource(IRandomSource randomSource) => With(ref _randomSource, randomSource);

    public static implicit operator MintCommand(MintCommandFixture fixture) => new(
        fixture._console,
        EngineServices.Reader(fixture._fileSystem),
        new MinterFixture().WithRandomSource(fixture._randomSource).WithFileSystem(fixture._fileSystem),
        fixture._errors);

    private IAnsiConsole _console = new TestConsole();

    private TextWriter _errors = TextWriter.Null;

    private IFileSystem _fileSystem = new MockFileSystem();

    private IRandomSource _randomSource = new FixedRandomSource(0);
}

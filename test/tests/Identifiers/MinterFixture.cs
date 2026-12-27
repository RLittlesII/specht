using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Discovery;
using Specht.Identifiers;
using Specht.Tests.Discovery;

namespace Specht.Tests.Identifiers;

/// <summary>
/// Builds a <see cref="Minter"/> that draws <c>0</c> at <see cref="FixedClock.CheckTime"/> over an empty in-memory tree, walked
/// with no process started, and keeps its reservation state in a file system apart from the tree, until a test overrides
/// what it depends on.
/// </summary>
/// <remarks>
/// Written on <see cref="AutoFixtureBase{TFixture}"/> rather than declared with <c>[AutoFixture]</c>, for the reasons
/// <see cref="HeldIdsFixture"/> gives.
/// </remarks>
internal sealed class MinterFixture : AutoFixtureBase<MinterFixture>
{
    /// <summary>Sets the random source the strategies draw from.</summary>
    /// <param name="randomSource">The random source.</param>
    /// <returns>The fixture.</returns>
    public MinterFixture WithRandomSource(IRandomSource randomSource) => With(ref _randomSource, randomSource);

    /// <summary>Sets the file system holding the tree the held ids are read from.</summary>
    /// <param name="fileSystem">The file system.</param>
    /// <returns>The fixture.</returns>
    public MinterFixture WithFileSystem(IFileSystem fileSystem) => With(ref _fileSystem, fileSystem);

    /// <summary>Sets the child process the discovery starts.</summary>
    /// <param name="childProcess">The child process.</param>
    /// <returns>The fixture.</returns>
    public MinterFixture WithChildProcess(IChildProcess childProcess) => With(ref _childProcess, childProcess);

    /// <summary>Sets the clock the Snowflake strategy reads.</summary>
    /// <param name="clock">The clock.</param>
    /// <returns>The fixture.</returns>
    public MinterFixture WithClock(IClock clock) => With(ref _clock, clock);

    /// <summary>Sets the file system the sequence strategy keeps its reservation state in.</summary>
    /// <param name="stateFileSystem">The file system, the tree's own where a test reads the state back from the clone.</param>
    /// <returns>The fixture.</returns>
    public MinterFixture WithStateFileSystem(IFileSystem stateFileSystem) => With(ref _stateFileSystem, stateFileSystem);

    public static implicit operator Minter(MinterFixture fixture) => new(
        fixture._randomSource,
        new HeldIdsFixture().WithFileSystem(fixture._fileSystem).WithChildProcess(fixture._childProcess),
        fixture._clock,
        new SequenceStateStore(fixture._stateFileSystem));

    private IRandomSource _randomSource = new FixedRandomSource(0);

    private IFileSystem _fileSystem = new MockFileSystem();

    private IChildProcess _childProcess = new UnexpectedChildProcess();

    private IClock _clock = new FixedClock(FixedClock.CheckTime);

    private IFileSystem _stateFileSystem = new MockFileSystem();
}

using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Discovery;

namespace Specht.Tests.Discovery;

/// <summary>Builds a <see cref="SpechtDiscovery"/> over an empty in-memory tree that starts no process, until a test supplies its own.</summary>
/// <remarks>
/// Written on <see cref="AutoFixtureBase{TFixture}"/> rather than declared with <c>[AutoFixture]</c>: for an interface
/// parameter the generator emits a default from a mocking library, which this repository does not reference.
/// </remarks>
internal sealed class SpechtDiscoveryFixture : AutoFixtureBase<SpechtDiscoveryFixture>
{
    /// <summary>Sets the file system holding the tree.</summary>
    /// <param name="fileSystem">The file system.</param>
    /// <returns>The fixture.</returns>
    public SpechtDiscoveryFixture WithFileSystem(IFileSystem fileSystem) => With(ref _fileSystem, fileSystem);

    /// <summary>Sets the child process the discovery starts.</summary>
    /// <param name="childProcess">The child process.</param>
    /// <returns>The fixture.</returns>
    public SpechtDiscoveryFixture WithChildProcess(IChildProcess childProcess) => With(ref _childProcess, childProcess);

    public static implicit operator SpechtDiscovery(SpechtDiscoveryFixture fixture) => new(fixture._fileSystem, fixture._childProcess);

    private IFileSystem _fileSystem = new MockFileSystem();

    private IChildProcess _childProcess = new UnexpectedChildProcess();
}

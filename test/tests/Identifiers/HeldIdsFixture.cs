using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Discovery;
using Specht.Identifiers;
using Specht.Model;
using Specht.Tests.Discovery;
using Specht.Tree;

namespace Specht.Tests.Identifiers;

/// <summary>
/// Builds a <see cref="HeldIds"/> whose discovery and store read one tree: an empty in-memory one, walked with no process
/// started, until a test supplies its own.
/// </summary>
/// <remarks>
/// Written on <see cref="AutoFixtureBase{TFixture}"/> rather than declared with <c>[AutoFixture]</c>: the discovery and the
/// store share one file system, and for an interface parameter the generator emits a default from a mocking library, which
/// this repository does not reference.
/// </remarks>
internal sealed class HeldIdsFixture : AutoFixtureBase<HeldIdsFixture>
{
    /// <summary>Sets the file system holding the tree.</summary>
    /// <param name="fileSystem">The file system.</param>
    /// <returns>The fixture.</returns>
    public HeldIdsFixture WithFileSystem(IFileSystem fileSystem) => With(ref _fileSystem, fileSystem);

    /// <summary>Sets the child process the discovery starts.</summary>
    /// <param name="childProcess">The child process.</param>
    /// <returns>The fixture.</returns>
    public HeldIdsFixture WithChildProcess(IChildProcess childProcess) => With(ref _childProcess, childProcess);

    public static implicit operator HeldIds(HeldIdsFixture fixture) => new(
        (SpechtDiscovery) new SpechtDiscoveryFixture().WithFileSystem(fixture._fileSystem).WithChildProcess(fixture._childProcess),
        new SpechtTreeStore(fixture._fileSystem),
        new SpechtDocumentParser(new FrontmatterReader()),
        new FeatureTagParser());

    private IFileSystem _fileSystem = new MockFileSystem();

    private IChildProcess _childProcess = new UnexpectedChildProcess();
}

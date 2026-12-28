using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Runtime.Versioning;

namespace Specht.Tests.Mcp;

/// <summary>A file system in memory whose files exist and do not give their mode, as when one is replaced while it is read.</summary>
internal sealed class RefusingFileSystem : MockFileSystem
{
    public RefusingFileSystem(Exception refusal) => File = new RefusingFile(this, refusal);

    public override IFile File { get; }

    private sealed class RefusingFile(IMockFileDataAccessor accessor, Exception refusal) : MockFile(accessor)
    {
        [UnsupportedOSPlatform("windows")]
        public override UnixFileMode GetUnixFileMode(string path) => throw refusal;
    }
}

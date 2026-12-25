using Specht.Discovery;

namespace Specht.Tests.Discovery;

/// <summary>A child process that never starts, as when <c>git</c> is absent from the path, so discovery walks the tree.</summary>
internal sealed class AbsentGit : IChildProcess
{
    /// <inheritdoc />
    public ChildProcessResult? Run(string fileName, IReadOnlyList<string> arguments, string workingDirectory) => null;
}

using System.Collections.Concurrent;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Tests.Mcp;

/// <summary>
/// The local tool manifests a test sets, by the end of their path, so a manifest is found in the folder it names whatever stands above
/// it: <c>.config/dotnet-tools.json</c> is in every folder and <c>nested/.config/dotnet-tools.json</c> in one named <c>nested</c>.
/// </summary>
internal sealed class ScriptedManifestFiles : IManifestFiles
{
    /// <summary>The content of a file that cannot be read.</summary>
    public const string Unreadable = "<cannot be read>";

    /// <summary>The content of a file that may not be read.</summary>
    public const string Forbidden = "<may not be read>";

    public ConcurrentDictionary<string, string> Files { get; } = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public string? Read(string path)
    {
        var full = Path.GetFullPath(path).Replace('\\', '/');

        return Files.SingleOrDefault(file => full.EndsWith("/" + file.Key, StringComparison.Ordinal)).Value switch
        {
            Unreadable => throw new IOException("The file cannot be read."),
            Forbidden => throw new UnauthorizedAccessException("The file may not be read."),
            var text => text,
        };
    }
}

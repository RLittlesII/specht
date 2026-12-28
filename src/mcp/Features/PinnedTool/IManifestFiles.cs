namespace Specht.Mcp.Features.PinnedTool;

/// <summary>
/// The one place the host reads a local tool manifest (<c>0132-F3</c> § 7). It is a seam because a test decides which manifests a
/// folder and the folders above it hold, and which of them cannot be read, without a disk.
/// </summary>
public interface IManifestFiles
{
    /// <summary>Reads the file at <paramref name="path"/>.</summary>
    /// <param name="path">The file's full path.</param>
    /// <returns>The file's text; <see langword="null"/> when there is no such file.</returns>
    /// <exception cref="System.IO.IOException">The file cannot be read.</exception>
    /// <exception cref="System.UnauthorizedAccessException">The file may not be read.</exception>
    string? Read(string path);
}

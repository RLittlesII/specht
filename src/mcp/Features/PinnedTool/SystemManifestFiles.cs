using System.IO;

namespace Specht.Mcp.Features.PinnedTool;

/// <summary>Reads local tool manifests from the disk.</summary>
public sealed class SystemManifestFiles : IManifestFiles
{
    /// <inheritdoc />
    public string? Read(string path)
    {
        try
        {
            return File.ReadAllText(path);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
    }
}

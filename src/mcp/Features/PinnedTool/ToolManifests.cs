using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Specht.Mcp.Features.PinnedTool;

/// <summary>
/// Reads the version of the pinned package when the command <c>specht</c> resolves to it, by the local tool manifests of a folder and
/// the folders above it (<c>0132-F3</c> A-2).
/// </summary>
/// <param name="files">Reads the manifests.</param>
/// <implements epic="0132" feature="F3" claim="B-017" />
/// <implements epic="0132" feature="F3" claim="B-057" />
/// <implements epic="0132" feature="F3" claim="B-060" />
public sealed class ToolManifests(IManifestFiles files)
{
    /// <summary>Reads the version of the first entry that is the pinned package or declares the command <c>specht</c>, when it is both.</summary>
    /// <param name="directory">The folder the lookup starts in, with every link resolved.</param>
    /// <returns>The version's text; <see langword="null"/> when no entry is both, when it states no version or when a manifest cannot be read.</returns>
    /// <implements epic="0132" feature="F3" claim="B-017" />
    /// <implements epic="0132" feature="F3" claim="B-057" />
    /// <implements epic="0132" feature="F3" claim="B-060" />
    public string? PinnedVersion(string directory)
    {
        try
        {
            for (var folder = directory; folder is not null; folder = Path.GetDirectoryName(folder))
            {
                foreach (var name in new[] { Path.Combine(".config", ManifestName), ManifestName })
                {
                    if (files.Read(Path.Combine(folder, name)) is not { } text)
                    {
                        continue;
                    }

                    using var document = JsonDocument.Parse(text);
                    var manifest = document.RootElement;
                    if (manifest.TryGetProperty("tools", out var tools))
                    {
                        foreach (var entry in tools.EnumerateObject())
                        {
                            var isPin = string.Equals(entry.Name, SpechtTool.PackageId, StringComparison.OrdinalIgnoreCase);
                            var declaresSpecht = entry.Value.GetProperty("commands").EnumerateArray()
                                .Select(static command => command.GetString())
                                .Contains("specht", StringComparer.OrdinalIgnoreCase);
                            if (isPin || declaresSpecht)
                            {
                                return isPin && declaresSpecht ? entry.Value.GetProperty("version").GetString() : null;
                            }
                        }
                    }

                    if (manifest.TryGetProperty("isRoot", out var isRoot) && isRoot.GetBoolean())
                    {
                        return null;
                    }
                }
            }

            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException
            or InvalidOperationException or KeyNotFoundException)
        {
            return null;
        }
    }

    private const string ManifestName = "dotnet-tools.json";
}

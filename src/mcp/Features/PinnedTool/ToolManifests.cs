using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Specht.Mcp.Features.PinnedTool;

/// <summary>
/// Decides whether the command <c>specht</c> resolves to the pinned package, by the local tool manifests of a folder and the folders
/// above it (<c>0132-F3</c> A-2).
/// </summary>
/// <param name="files">Reads the manifests.</param>
/// <implements epic="0132" feature="F3" claim="B-017" />
/// <implements epic="0132" feature="F3" claim="B-057" />
public sealed class ToolManifests(IManifestFiles files)
{
    /// <summary>Reads whether the first entry that is the pinned package or declares the command <c>specht</c> is both.</summary>
    /// <param name="directory">The folder the lookup starts in, with every link resolved.</param>
    /// <returns>Whether <c>specht</c> is the pinned package's; <see langword="false"/> when no entry says so or a manifest cannot be read.</returns>
    /// <implements epic="0132" feature="F3" claim="B-017" />
    /// <implements epic="0132" feature="F3" claim="B-057" />
    public bool SpechtIsThePins(string directory)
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
                                return isPin && declaresSpecht;
                            }
                        }
                    }

                    if (manifest.TryGetProperty("isRoot", out var isRoot) && isRoot.GetBoolean())
                    {
                        return false;
                    }
                }
            }

            return false;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException
            or InvalidOperationException or KeyNotFoundException)
        {
            return false;
        }
    }

    private const string ManifestName = "dotnet-tools.json";
}

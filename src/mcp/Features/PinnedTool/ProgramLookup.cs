using System;
using System.IO;
using System.IO.Abstractions;
using System.Linq;

namespace Specht.Mcp.Features.PinnedTool;

/// <summary>
/// Finds a program by its name in the host's own folder and then in the folders the path lists by full path, and nowhere else
/// (<c>0132-F3</c> B-062).
/// </summary>
/// <param name="files">The file system the folders are read through.</param>
/// <param name="ownFolder">The folder of the host's own executable; <see langword="null"/> when it is not known.</param>
/// <param name="path">The path variable; <see langword="null"/> when it is not set.</param>
/// <implements epic="0132" feature="F3" claim="B-062" />
public sealed class ProgramLookup(IFileSystem files, string? ownFolder, string? path)
{
    /// <summary>Finds the program <paramref name="name"/>.</summary>
    /// <param name="name">The program's name with no extension, or its full path.</param>
    /// <returns>The program's full path; <see langword="null"/> when no folder of the lookup holds it.</returns>
    /// <implements epic="0132" feature="F3" claim="B-062" />
    public string? Find(string name)
    {
        if (files.Path.IsPathFullyQualified(name))
        {
            return IsProgram(name) ? name : null;
        }

        if (files.Path.GetFileName(name) != name)
        {
            return null;
        }

        var file = OperatingSystem.IsWindows() ? name + ".exe" : name;
        string?[] folders = [ownFolder, .. path?.Split(files.Path.PathSeparator) ?? []];
        return folders
            .OfType<string>()
            .Where(folder => files.Path.IsPathFullyQualified(folder))
            .Select(folder => files.Path.Combine(folder, file))
            .FirstOrDefault(IsProgram);
    }

    private bool IsProgram(string file)
    {
        try
        {
            return files.File.Exists(file)
                && (files.FileInfo.New(file).LinkTarget is null || files.File.ResolveLinkTarget(file, returnFinalTarget: true) is { Exists: true })
                && (OperatingSystem.IsWindows() || (files.File.GetUnixFileMode(file) & AnyExecute) != UnixFileMode.None);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private const UnixFileMode AnyExecute = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;
}

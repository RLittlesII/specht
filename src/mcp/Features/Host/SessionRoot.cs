using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Specht.Mcp.Features.Host;

/// <summary>
/// The repository root the session answers for (<c>0132-F3</c> B-009), and the bound on the root a call may name instead (C-15). The
/// command line names it after the application is composed, so the command states it once, before the session starts, and every part
/// reads it from here.
/// </summary>
/// <implements epic="0132" feature="F3" claim="B-042" />
/// <implements epic="0132" feature="F3" claim="B-043" />
/// <implements epic="0132" feature="F3" claim="B-044" />
/// <implements epic="0132" feature="F3" claim="B-052" />
public sealed class SessionRoot
{
    /// <summary>Gets or sets the root, a full path once the command has stated it.</summary>
    public string Value { get; set; } = ".";

    /// <summary>Decides the directory a call is answered for, before any program starts in it.</summary>
    /// <param name="argument">The root the call names, relative to the session root or a full path; <see langword="null"/> when it names none.</param>
    /// <returns>
    /// The directory with every link resolved: the session root when the call names none or names it, or the named one beneath it. A
    /// session root that does not resolve, such as a missing one, is given as <see cref="Value"/> to a call that names none.
    /// <see langword="null"/> when the argument names no existing directory or one outside the bound.
    /// </returns>
    /// <implements epic="0132" feature="F3" claim="B-042" />
    /// <implements epic="0132" feature="F3" claim="B-043" />
    /// <implements epic="0132" feature="F3" claim="B-044" />
    /// <implements epic="0132" feature="F3" claim="B-052" />
    public string? Admit(string? argument)
    {
        if (argument is not null && (argument.Length == 0 || argument.Contains('\0', StringComparison.Ordinal)))
        {
            return null;
        }

        try
        {
            return Bound(argument);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return argument is null ? Value : null;
        }
    }

    private static string? Resolve(string path, string from, string? volume = null)
    {
        if (!StaysOn(volume, path))
        {
            return null;
        }

        var current = from;
        var pending = new Stack<string>();
        Follow(path);
        for (var links = 0; pending.TryPop(out var segment);)
        {
            if (!StaysOn(volume, segment))
            {
                return null;
            }

            var next = Path.GetFullPath(segment, current);
            var entry = new DirectoryInfo(next);
            if (entry.LinkTarget is { } target)
            {
                if (++links > MaximumLinks || !StaysOn(volume, target))
                {
                    return null;
                }

                Follow(target);
            }
            else if (entry.Exists && !entry.Attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                current = next;
            }
            else
            {
                return null;
            }
        }

        return current;

        void Follow(string target)
        {
            var root = Path.GetPathRoot(target) ?? string.Empty;
            current = Path.GetFullPath(root.ToUpperInvariant(), current);
            foreach (var segment in Split(target[root.Length..]).Reverse())
            {
                pending.Push(segment);
            }
        }
    }

    private static bool StaysOn(string? volume, string path)
    {
        var root = Path.GetPathRoot(path) ?? string.Empty;

        return volume is null || root.Length <= 1 || VolumeName(root) == VolumeName(volume);
    }

    private static string VolumeName(string root) =>
        root.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)
            .TrimEnd(Path.DirectorySeparatorChar)
            .ToUpperInvariant();

    private static string[] Segments(string path)
    {
        var root = Path.GetPathRoot(path) ?? string.Empty;

        return [root, .. Split(path[root.Length..])];
    }

    private static string[] Split(string path) =>
        path.Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries);

    private string? Bound(string? argument)
    {
        var session = Path.GetFullPath(Value);
        var bound = Resolve(session, session);
        if (argument is null)
        {
            return bound ?? Value;
        }

        if (bound is null || Resolve(argument, bound, Path.GetPathRoot(bound)) is not { } named)
        {
            return null;
        }

        var boundSegments = Segments(bound);

        return Segments(named).Take(boundSegments.Length).SequenceEqual(boundSegments, StringComparer.Ordinal) ? named : null;
    }

    private const int MaximumLinks = 40;
}

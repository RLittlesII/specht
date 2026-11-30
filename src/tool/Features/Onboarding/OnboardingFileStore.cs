using System.IO.Abstractions;
using Specht.Report;

namespace Specht.Tool.Features.Onboarding;

/// <summary>
/// Writes the onboarding report's Markdown file at <c>--output</c> through <see cref="SpechtReportStore"/>, and puts back what
/// stood at the path when the write is refused after it began (<c>0001-F15</c> B-014 to B-019).
/// </summary>
/// <param name="fileSystem">The file system the earlier file is read from and put back through.</param>
/// <param name="reports">The store that writes and removes the file.</param>
/// <implements epic="0001" feature="F15" claim="B-014" />
/// <implements epic="0001" feature="F15" claim="B-015" />
/// <implements epic="0001" feature="F15" claim="B-016" />
/// <implements epic="0001" feature="F15" claim="B-017" />
/// <implements epic="0001" feature="F15" claim="B-018" />
/// <implements epic="0001" feature="F15" claim="B-019" />
public sealed class OnboardingFileStore(IFileSystem fileSystem, SpechtReportStore reports)
{
    /// <summary>
    /// Writes <paramref name="text"/> to <paramref name="path"/>; when the write throws, restores the earlier file's bytes, or
    /// removes the partial file where there was none, and rethrows.
    /// </summary>
    /// <param name="text">The Markdown document.</param>
    /// <param name="path">The path as typed; a relative path resolves from the file system's working directory.</param>
    /// <implements epic="0001" feature="F15" claim="B-014" />
    /// <implements epic="0001" feature="F15" claim="B-015" />
    /// <implements epic="0001" feature="F15" claim="B-016" />
    /// <implements epic="0001" feature="F15" claim="B-019" />
    public void Save(string text, string path)
    {
        var earlier = fileSystem.File.Exists(path) ? fileSystem.File.ReadAllBytes(path) : null;
        try
        {
            reports.Save(text, path);
        }
        catch
        {
            if (earlier is null)
            {
                reports.Delete(path);
            }
            else
            {
                fileSystem.File.WriteAllBytes(path, earlier);
            }

            throw;
        }
    }

    /// <summary>Removes the file at <paramref name="path"/> when there is one, creating no directory.</summary>
    /// <param name="path">The path as typed.</param>
    /// <implements epic="0001" feature="F15" claim="B-017" />
    /// <implements epic="0001" feature="F15" claim="B-018" />
    public void Delete(string path) => reports.Delete(path);
}

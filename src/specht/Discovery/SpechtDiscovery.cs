using System.IO.Abstractions;
using System.Text.RegularExpressions;
using Specht.Manifest;

namespace Specht.Discovery;

/// <summary>
/// Lists the repository's specifications, items, epics, companion files and declared test files where the manifest says
/// they are (<c>0001-F6</c> B-001, B-002, B-003, B-012), each by its root-relative path, and finds the git
/// common directory of the clone a root lies in (<c>0001-F19</c> A-10); it reads no file but the pointers git writes.
/// </summary>
/// <param name="fileSystem">The file system the tree is listed through.</param>
/// <param name="childProcess">The child process git is run through (<c>0001-F6</c> B-005, decision 0002).</param>
/// <implements epic="0001" feature="F6" claim="B-001" />
public sealed class SpechtDiscovery(IFileSystem fileSystem, IChildProcess childProcess) : ISpecDiscovery
{
    /// <inheritdoc />
    /// <summary>
    /// Discovers every specification under <paramref name="root"/> in the layouts <paramref name="inputs"/> declares,
    /// skipping what it excludes (<c>0001-F6</c> B-001, B-002, C-6, C-7).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <returns>Each specification, carrying its root-relative path and directory and the layout it was found in.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    /// <implements epic="0001" feature="F6" claim="B-008" />
    public IReadOnlyList<SpechtLocation> FindSpecifications(string root, SpechtDiscoveryInputs inputs)
    {
        var files = Files(root, inputs.Layouts.Select(static layout => layout.Glob).ToList(), inputs.Exclusions);

        return inputs.Layouts
            .SelectMany(layout => Matching(files, [layout.Glob])
                .Select(file => new SpechtLocation(file.Relative, layout, DirectoryOf(file.Relative))))
            .OrderBy(static specification => specification.RelativePath, StringComparer.Ordinal)
            .ToList();
    }

    /// <inheritdoc />
    /// <summary>
    /// Discovers the item files beside each specification: every file whose name matches one of the manifest's task file
    /// shapes, <c>{task}</c> standing for <paramref name="taskGrammar"/> (<c>0001-F6</c> B-003, B-012).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="specifications">The discovered specifications.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <param name="taskGrammar">The manifest's <c>identifiers.task</c> grammar.</param>
    /// <param name="workItemGlobs">
    /// The manifest's work-item file globs; a path one of them matches is a work item and not a child item
    /// (<c>0001-F6</c> B-023).
    /// </param>
    /// <returns>The root-relative path of each item file, in ordinal order.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-008" />
    /// <implements epic="0001" feature="F6" claim="B-023" />
    public IReadOnlyList<string> FindChildItems(
        string root,
        IEnumerable<SpechtLocation> specifications,
        SpechtDiscoveryInputs inputs,
        string taskGrammar,
        IReadOnlyList<string> workItemGlobs)
    {
        var shapes = new SpechtTaskShapes(inputs.TaskFiles, taskGrammar);
        var workItem = CompanionShapes(workItemGlobs);

        return specifications
            .SelectMany(specification => Beside(root, specification.Directory, shapes.IsMatch))
            .Where(path => !workItem(path))
            .Order(StringComparer.Ordinal)
            .ToList();
    }

    /// <inheritdoc />
    /// <summary>
    /// Discovers every epic file under <paramref name="root"/>: each file one of the manifest's epic globs matches and
    /// its exclusions do not skip (<c>0001-F6</c> B-002, B-003, B-012).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <returns>The root-relative path of each epic file, in ordinal order.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    public IReadOnlyList<string> FindEpics(string root, SpechtDiscoveryInputs inputs) =>
        Matching(Files(root, inputs.EpicFiles, inputs.Exclusions), inputs.EpicFiles).Select(static file => file.Relative).ToList();

    /// <inheritdoc />
    /// <summary>
    /// Discovers the companion files beside <paramref name="specification"/>: every file whose name matches one of the
    /// manifest's companion globs (<c>0001-F6</c> B-003, B-012).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="specification">The specification.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <returns>The root-relative path of each companion file, in ordinal order of file name.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    public IReadOnlyList<string> FindCompanions(string root, SpechtLocation specification, SpechtDiscoveryInputs inputs) =>
        Beside(root, specification.Directory, CompanionShapes(inputs.CompanionFiles)).ToList();

    /// <inheritdoc />
    /// <summary>
    /// Discovers the companion files beside no specification: every file a companion glob matches in a directory the
    /// directory part of a layout glob matches, outside the manifest's exclusions, whose directory is that of no
    /// specification in <paramref name="specifications"/> (<c>0001-F6</c> B-013).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="specifications">The discovered specifications, of every layout.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <returns>The root-relative path of each companion beside no specification, in ordinal order.</returns>
    /// <implements epic="0001" feature="F6" claim="B-013" />
    public IReadOnlyList<string> FindOrphanCompanions(
        string root,
        IEnumerable<SpechtLocation> specifications,
        SpechtDiscoveryInputs inputs)
    {
        var candidates = inputs.Layouts
            .SelectMany(layout => inputs.CompanionFiles.Select(entry => Joined(DirectoryOf(layout.Glob), entry)))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var occupied = specifications.Select(static specification => specification.Directory).ToHashSet(StringComparer.Ordinal);

        return Matching(Files(root, candidates, inputs.Exclusions), candidates)
            .Select(static file => file.Relative)
            .Where(relative => !occupied.Contains(DirectoryOf(relative)))
            .ToList();
    }

    /// <inheritdoc />
    /// <summary>
    /// Discovers the records in one folder beside <paramref name="specification"/>: every Markdown file directly in the
    /// child folder named <paramref name="folder"/>, compared ordinally, of the folder holding the specification file,
    /// entering no folder that is a link (<c>0132-F2</c> B-011).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="specification">The specification.</param>
    /// <param name="folder">The record folder's name, such as <c>adr</c>.</param>
    /// <returns>The root-relative path of each record, in ordinal order of file name; empty without that folder.</returns>
    /// <implements epic="0132" feature="F2" claim="B-011" />
    public IReadOnlyList<string> FindRecords(string root, SpechtLocation specification, string folder) =>
        fileSystem.Directory.EnumerateDirectories(Under(root, specification.Directory))
            .Where(child => string.Equals(fileSystem.Path.GetFileName(child), folder, StringComparison.Ordinal)
                && fileSystem.DirectoryInfo.New(child).LinkTarget is null)
            .SelectMany(_ => Beside(root, Joined(specification.Directory, folder), static name => name.EndsWith(".md", StringComparison.Ordinal)))
            .ToList();

    /// <inheritdoc />
    /// <summary>
    /// Lists the claim files of one claim file set: each <c>.feature</c> file its glob matches outside the manifest's
    /// exclusions (<c>0001-F16</c> B-001).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="glob">The set's glob.</param>
    /// <param name="exclusions">The selected manifest's directory exclusions.</param>
    /// <returns>The root-relative path of each claim file, in root-relative ordinal order.</returns>
    /// <implements epic="0001" feature="F16" claim="B-001" />
    /// <implements epic="0001" feature="F19" claim="B-078" />
    public IReadOnlyList<string> FindClaimFiles(string root, string glob, IReadOnlyList<string> exclusions) =>
        FindTestFiles(root, [glob], exclusions).Where(static path => path.EndsWith(".feature", StringComparison.Ordinal)).ToArray();

    /// <inheritdoc />
    /// <summary>
    /// Lists each declared test file once, in root-relative ordinal order, outside the manifest's exclusions; with no glob
    /// declared it walks nothing.
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="globs">The test file globs.</param>
    /// <param name="exclusions">The selected manifest's directory exclusions.</param>
    /// <returns>The root-relative path of each selected file.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    public IReadOnlyList<string> FindTestFiles(
        string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions) =>
        globs.Count == 0
            ? []
            : Matching(Files(root, globs, exclusions), globs).Select(static file => file.Relative).ToArray();

    /// <inheritdoc />
    /// <summary>
    /// Lists each work-item file once, in root-relative ordinal order: every file one of the manifest's work-item globs
    /// matches outside its exclusions; with no glob declared it lists nothing (<c>0001-F6</c> B-021, B-022).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="globs">The work-item file globs, <c>workItemFiles</c>.</param>
    /// <param name="exclusions">The selected manifest's directory exclusions.</param>
    /// <returns>The root-relative path of each work-item file.</returns>
    /// <implements epic="0001" feature="F6" claim="B-021" />
    /// <implements epic="0001" feature="F6" claim="B-022" />
    public IReadOnlyList<string> FindWorkItems(string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions) =>
        FindTestFiles(root, globs, exclusions);

    /// <inheritdoc />
    /// <implements epic="0001" feature="F6" claim="B-016" />
    /// <implements epic="0001" feature="F6" claim="B-017" />
    /// <implements epic="0001" feature="F6" claim="B-018" />
    /// <implements epic="0001" feature="F6" claim="B-019" />
    /// <implements epic="0001" feature="F6" claim="B-020" />
    /// <implements epic="0001" feature="F6" claim="B-024" />
    public IReadOnlyList<SpechtRecordFolderFiles> FindRecordFolders(
        string root,
        IEnumerable<SpechtLocation> specifications,
        IReadOnlyList<SpechtRecordFolder> names,
        IReadOnlyList<SpechtRecordFolder> roots,
        IReadOnlyList<string> exclusions)
    {
        var repositoryWide = roots
            .Where(entry => !Skips(entry.Path, exclusions)
                && fileSystem.Directory.Exists(Under(root, entry.Path))
                && !Linked(root, entry.Path))
            .Select(static entry => (entry.Path, entry.Type));
        var besideSpecifications = specifications
            .Select(static specification => specification.Directory)
            .Distinct(StringComparer.Ordinal)
            .SelectMany(directory => fileSystem.Directory.EnumerateDirectories(Under(root, directory))
                .Where(child => fileSystem.DirectoryInfo.New(child).LinkTarget is null)
                .Select(child => fileSystem.Path.GetFileName(child))
                .SelectMany(name => names.Where(entry => string.Equals(entry.Path, name, StringComparison.Ordinal)).Take(1))
                .Select(entry => (Path: Joined(directory, entry.Path), entry.Type))
                .Where(folder => !Skips(folder.Path, exclusions)));

        return repositoryWide.Concat(besideSpecifications)
            .DistinctBy(static folder => folder.Path, StringComparer.Ordinal)
            .OrderBy(static folder => folder.Path, StringComparer.Ordinal)
            .Select(folder => new SpechtRecordFolderFiles(folder.Path, folder.Type, Beside(root, folder.Path, static _ => true).ToList()))
            .ToList();
    }

    /// <inheritdoc />
    /// <implements epic="0001" feature="F19" claim="B-081" />
    /// <implements epic="0001" feature="F19" claim="B-086" />
    /// <implements epic="0001" feature="F19" claim="B-102" />
    public string? CommonDirectoryOf(string root)
    {
        try
        {
            if (WorkTreeOf(fileSystem.Path.GetFullPath(root)) is not { } tree)
            {
                return null;
            }

            var git = fileSystem.Path.Combine(tree, ".git");
            if (!fileSystem.Directory.Exists(git))
            {
                var pointer = PathIn(git);
                if (pointer.Length <= GitPointer.Length || !pointer.StartsWith(GitPointer, StringComparison.Ordinal))
                {
                    return null;
                }

                git = fileSystem.Path.GetFullPath(fileSystem.Path.Combine(tree, pointer[GitPointer.Length..]));
            }

            var shared = fileSystem.Path.Combine(git, "commondir");
            var common = fileSystem.File.Exists(shared) ? fileSystem.Path.GetFullPath(fileSystem.Path.Combine(git, PathIn(shared))) : git;
            return fileSystem.Directory.Exists(fileSystem.Path.Combine(common, "objects")) ? common : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    /// <summary>The anchored expression a glob is read as, <c>**</c> spanning directories and <c>*</c> matching within one.</summary>
    /// <param name="glob">The glob.</param>
    /// <returns>The expression's text.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    internal static string Pattern(string glob)
    {
        var segments = glob.Split('/').Select(static segment =>
            segment == "**" ? "(?:[^/]+/)*" : Regex.Escape(segment).Replace(@"\*", "[^/]*", StringComparison.Ordinal) + "/");

        return @"\A" + string.Concat(segments).TrimEnd('/') + @"\z";
    }

    /// <summary>The root-relative directory holding <paramref name="relative"/>, empty at the root.</summary>
    /// <param name="relative">A root-relative path, its segments separated by <c>/</c>.</param>
    /// <returns>The part of the path before its last <c>/</c>.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F16" claim="B-026" />
    internal static string DirectoryOf(string relative) =>
        relative.LastIndexOf('/') is var slash and >= 0 ? relative[..slash] : string.Empty;

    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-008" />
    private static IEnumerable<(string Path, string Relative)> Matching(List<(string Path, string Relative)> files, IReadOnlyList<string> globs)
    {
        var expressions = globs.Select(static glob => new Regex(Pattern(glob))).ToList();

        return files
            .Where(file => expressions.Any(expression => expression.IsMatch(file.Relative)))
            .OrderBy(static file => file.Relative, StringComparer.Ordinal);
    }

    /// <implements epic="0001" feature="F6" claim="B-002" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    private static bool Skips(string relative, IReadOnlyList<string> exclusions) =>
        exclusions.Any(entry => entry.StartsWith('/')
            ? entry.AsSpan(1).SequenceEqual(relative)
            : relative.Length > 0 && entry == relative[(relative.LastIndexOf('/') + 1)..]);

    /// <implements epic="0001" feature="F6" claim="B-001" />
    private static Func<string, bool> CompanionShapes(IReadOnlyList<string> globs)
    {
        var shapes = globs.Select(static glob => new Regex(Pattern(glob))).ToList();

        return name => shapes.Any(shape => shape.IsMatch(name));
    }

    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F6" claim="B-010" />
    private static List<string> Arguments(string prefix, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions)
    {
        var anchor = "/" + Escaped(prefix, Wildcards);

        return
        [
            "ls-files",
            "-z",
            "--cached",
            "--others",
            "--exclude-standard",
            .. exclusions.Select(entry =>
                "--exclude=" + anchor + (entry.StartsWith('/') ? Escaped(entry[1..], Wildcards) : "**/" + Escaped(entry, Wildcards)) + "/"),
            "--",
            .. globs.Select(static glob => ":(glob)" + Bracketed(glob)),
            .. exclusions.Select(static entry =>
                entry.StartsWith('/') ? ":(exclude,literal)" + entry[1..] : ":(exclude,glob)**/" + Escaped(entry, Wildcards) + "/**"),
        ];
    }

    /// <implements epic="0001" feature="F6" claim="B-007" />
    /// <implements epic="0001" feature="F6" claim="B-010" />
    private static string Bracketed(string glob) => glob switch
    {
        [] or ['*' or '\\', ..] => Escaped(glob, GlobLiterals),
        ['!' or '^', ..] => "[]" + glob[0] + "]" + Escaped(glob[1..], GlobLiterals),
        [']', ..] => "[]]" + Escaped(glob[1..], GlobLiterals),
        _ => "[" + glob[0] + "]" + Escaped(glob[1..], GlobLiterals),
    };

    /// <implements epic="0001" feature="F6" claim="B-010" />
    private static string Escaped(string text, string special) =>
        string.Concat(text.Select(character => special.Contains(character, StringComparison.Ordinal) ? "\\" + character : character.ToString()));

    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-013" />
    /// <implements epic="0132" feature="F2" claim="B-011" />
    private static string Joined(string directory, string name) => directory.Length == 0 ? name : directory + "/" + name;

    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    /// <implements epic="0001" feature="F6" claim="B-007" />
    private List<(string Path, string Relative)> Files(string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions) =>
        Listed(root, globs, exclusions) ?? Walked(root, exclusions);

    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    /// <implements epic="0001" feature="F6" claim="B-010" />
    /// <implements epic="0001" feature="F6" claim="B-011" />
    private List<(string Path, string Relative)>? Listed(string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions)
    {
        if (exclusions.Any(static entry => entry.EndsWith('/') || entry.Contains("//", StringComparison.Ordinal)))
        {
            return null;
        }

        var origin = fileSystem.Path.GetFullPath(root);
        if (WorkTreePrefix(origin) is not { } prefix
            || childProcess.Run("git", Arguments(prefix, globs, exclusions), origin) is not { ExitCode: 0 } listing)
        {
            return null;
        }

        var kept = new HashSet<string>(StringComparer.Ordinal);

        return listing.StandardOutput.Split('\0', StringSplitOptions.RemoveEmptyEntries)
            .Where(relative => !relative.StartsWith("../", StringComparison.Ordinal) && kept.Add(relative))
            .Select(relative => (Path: fileSystem.Path.Combine(root, relative.Replace('/', fileSystem.Path.DirectorySeparatorChar)), Relative: relative))
            .Where(file => fileSystem.File.Exists(file.Path))
            .ToList();
    }

    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    private string? WorkTreePrefix(string origin)
    {
        if (WorkTreeOf(origin) is not { } tree)
        {
            return null;
        }

        var below = fileSystem.Path.GetRelativePath(tree, origin).Replace(fileSystem.Path.DirectorySeparatorChar, '/');
        return below == "." ? string.Empty : below + "/";
    }

    /// <summary>The nearest directory, from <paramref name="origin"/> upward, that holds a <c>.git</c> file or directory.</summary>
    /// <implements epic="0001" feature="F6" claim="B-005" />
    /// <implements epic="0001" feature="F19" claim="B-102" />
    private string? WorkTreeOf(string origin)
    {
        for (var directory = origin; directory is not null; directory = fileSystem.Path.GetDirectoryName(directory))
        {
            var git = fileSystem.Path.Combine(directory, ".git");
            if (fileSystem.Directory.Exists(git) || fileSystem.File.Exists(git))
            {
                return directory;
            }
        }

        return null;
    }

    /// <summary>The path a file git writes holds, less the line end after it.</summary>
    /// <implements epic="0001" feature="F19" claim="B-086" />
    private string PathIn(string file) => fileSystem.File.ReadAllText(file).TrimEnd('\r', '\n');

    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-006" />
    /// <implements epic="0001" feature="F6" claim="B-011" />
    private List<(string Path, string Relative)> Walked(string root, IReadOnlyList<string> exclusions)
    {
        var origin = fileSystem.Path.GetFullPath(root);
        var separator = fileSystem.Path.DirectorySeparatorChar;
        var files = new List<(string Path, string Relative)>();
        var pending = new Stack<(string Directory, bool Skipped)>([(root, Skips(string.Empty, exclusions))]);

        while (pending.TryPop(out var next))
        {
            if (!next.Skipped)
            {
                files.AddRange(fileSystem.Directory.EnumerateFiles(next.Directory).Select(path => (path, Relative(path))));
            }

            foreach (var child in fileSystem.Directory.EnumerateDirectories(next.Directory)
                .Where(child => !Skips(Relative(child), exclusions) && fileSystem.DirectoryInfo.New(child).LinkTarget is null))
            {
                pending.Push((child, false));
            }
        }

        return files;

        string Relative(string path) => fileSystem.Path.GetRelativePath(origin, fileSystem.Path.GetFullPath(path)).Replace(separator, '/');
    }

    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0132" feature="F2" claim="B-011" />
    private IEnumerable<string> Beside(string root, string directory, Func<string, bool> matches) =>
        fileSystem.Directory.EnumerateFiles(Under(root, directory))
            .Select(path => fileSystem.Path.GetFileName(path))
            .Where(matches)
            .Order(StringComparer.Ordinal)
            .Select(name => Joined(directory, name));

    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0132" feature="F2" claim="B-011" />
    private string Under(string root, string directory) =>
        fileSystem.Path.Combine(root, directory.Replace('/', fileSystem.Path.DirectorySeparatorChar));

    /// <implements epic="0001" feature="F6" claim="B-011" />
    /// <implements epic="0001" feature="F6" claim="B-017" />
    private bool Linked(string root, string relative)
    {
        var segments = relative.Split('/');

        return Enumerable.Range(1, segments.Length)
            .Any(count => fileSystem.DirectoryInfo.New(Under(root, string.Join('/', segments[..count]))).LinkTarget is not null);
    }

    private const string Wildcards = @"\*?[";

    private const string GlobLiterals = @"\?[";

    private const string GitPointer = "gitdir: ";
}

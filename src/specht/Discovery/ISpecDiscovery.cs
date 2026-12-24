using Specht.Manifest;

namespace Specht.Discovery;

/// <summary>
/// Lists the repository's specifications, items, epics, companion files and declared test files where the manifest says
/// they are, each by its root-relative path (<c>0001-F6</c> B-001; ADR-0001 stage E).
/// </summary>
/// <implements epic="0001" feature="F6" claim="B-001" />
public interface ISpecDiscovery
{
    /// <summary>
    /// Discovers every specification under <paramref name="root"/> in the layouts <paramref name="inputs"/> declares,
    /// skipping what it excludes (<c>0001-F6</c> B-001, B-002, C-6, C-7).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <returns>Each specification, carrying its root-relative path and directory and the layout it was found in.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    IReadOnlyList<SpechtLocation> FindSpecifications(string root, SpechtDiscoveryInputs inputs);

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
    /// <returns>The root-relative path of each item file, in specification order, each one's in ordinal order of file name.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    /// <implements epic="0001" feature="F6" claim="B-023" />
    IReadOnlyList<string> FindChildItems(
        string root,
        IEnumerable<SpechtLocation> specifications,
        SpechtDiscoveryInputs inputs,
        string taskGrammar,
        IReadOnlyList<string> workItemGlobs);

    /// <summary>
    /// Discovers every epic file under <paramref name="root"/>: each file one of the manifest's epic globs matches and
    /// its exclusions do not skip (<c>0001-F6</c> B-002, B-003, B-012).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <returns>The root-relative path of each epic file, in ordinal order.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    IReadOnlyList<string> FindEpics(string root, SpechtDiscoveryInputs inputs);

    /// <summary>
    /// Discovers the companion files beside <paramref name="specification"/>: every file whose name matches one of the
    /// manifest's companion globs (<c>0001-F6</c> B-003, B-012).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="specification">The specification.</param>
    /// <param name="inputs">The manifest's discovery inputs.</param>
    /// <returns>The root-relative path of each companion file, in ordinal order of file name.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    IReadOnlyList<string> FindCompanions(string root, SpechtLocation specification, SpechtDiscoveryInputs inputs);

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
    IReadOnlyList<string> FindOrphanCompanions(
        string root,
        IEnumerable<SpechtLocation> specifications,
        SpechtDiscoveryInputs inputs);

    /// <summary>
    /// Discovers the records in one folder beside <paramref name="specification"/>: every Markdown file directly in the
    /// child folder named <paramref name="folder"/>, compared ordinally, of the folder holding the specification file
    /// (<c>0132-F2</c> B-011).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="specification">The specification.</param>
    /// <param name="folder">The record folder's name, such as <c>adr</c>.</param>
    /// <returns>The root-relative path of each record, in ordinal order of file name; empty without that folder.</returns>
    /// <implements epic="0132" feature="F2" claim="B-011" />
    IReadOnlyList<string> FindRecords(string root, SpechtLocation specification, string folder);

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
    IReadOnlyList<string> FindClaimFiles(string root, string glob, IReadOnlyList<string> exclusions);

    /// <summary>
    /// Lists each declared test file once, in root-relative ordinal order, outside the manifest's exclusions; with no glob
    /// declared it lists nothing.
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="globs">The test file globs.</param>
    /// <param name="exclusions">The selected manifest's directory exclusions.</param>
    /// <returns>The root-relative path of each selected file.</returns>
    /// <implements epic="0001" feature="F6" claim="B-001" />
    IReadOnlyList<string> FindTestFiles(string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions);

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
    IReadOnlyList<string> FindWorkItems(string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions);

    /// <summary>
    /// Discovers the record folders: each folder beside a specification in <paramref name="specifications"/> whose name is
    /// one of <paramref name="names"/>, and each repository-wide folder <paramref name="roots"/> names, read at that exact
    /// path whatever exclusion covers a directory above it; an exclusion that names the folder itself holds, and a folder
    /// reached twice is read once, with the repository-wide entry's record type (<c>0001-F6</c> B-016 to B-020, B-024).
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <param name="specifications">The discovered specifications, of every layout.</param>
    /// <param name="names">The record folder names beside a specification, <c>recordFolders</c>.</param>
    /// <param name="roots">The repository-wide record folders, <c>rootRecordFolders</c>.</param>
    /// <param name="exclusions">The selected manifest's directory exclusions.</param>
    /// <returns>Each record folder, with its record type and the files directly in it, in ordinal order of path.</returns>
    /// <implements epic="0001" feature="F6" claim="B-016" />
    /// <implements epic="0001" feature="F6" claim="B-017" />
    /// <implements epic="0001" feature="F6" claim="B-018" />
    /// <implements epic="0001" feature="F6" claim="B-019" />
    /// <implements epic="0001" feature="F6" claim="B-020" />
    /// <implements epic="0001" feature="F6" claim="B-024" />
    IReadOnlyList<SpechtRecordFolderFiles> FindRecordFolders(
        string root,
        IEnumerable<SpechtLocation> specifications,
        IReadOnlyList<SpechtRecordFolder> names,
        IReadOnlyList<SpechtRecordFolder> roots,
        IReadOnlyList<string> exclusions);

    /// <summary>
    /// Finds the git common directory of the clone <paramref name="root"/> lies in, which every worktree of that clone shares
    /// (<c>0001-F19</c> A-10), from the files alone.
    /// </summary>
    /// <param name="root">The repository root.</param>
    /// <returns>The common directory's full path, or <see langword="null"/> when the root lies in no git repository.</returns>
    /// <implements epic="0001" feature="F19" claim="B-081" />
    /// <implements epic="0001" feature="F19" claim="B-102" />
    string? CommonDirectoryOf(string root);
}

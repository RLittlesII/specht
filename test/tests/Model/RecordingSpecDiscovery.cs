using Specht.Discovery;
using Specht.Manifest;

namespace Specht.Tests.Model;

/// <summary>
/// A discovery that passes every call through to <paramref name="inner"/> and records the arguments of each
/// <see cref="FindRecordFolders"/> call (<c>0001-F6</c> B-016, B-020; item 0467).
/// </summary>
/// <param name="inner">The discovery the calls pass through to.</param>
internal sealed class RecordingSpecDiscovery(ISpecDiscovery inner) : ISpecDiscovery
{
    public List<RecordedRecordFolderSearch> RecordFolderSearches { get; } = [];

    /// <inheritdoc />
    public IReadOnlyList<SpechtLocation> FindSpecifications(string root, SpechtDiscoveryInputs inputs) =>
        inner.FindSpecifications(root, inputs);

    /// <inheritdoc />
    public IReadOnlyList<string> FindChildItems(
        string root,
        IEnumerable<SpechtLocation> specifications,
        SpechtDiscoveryInputs inputs,
        string taskGrammar,
        IReadOnlyList<string> workItemGlobs) =>
        inner.FindChildItems(root, specifications, inputs, taskGrammar, workItemGlobs);

    /// <inheritdoc />
    public IReadOnlyList<string> FindEpics(string root, SpechtDiscoveryInputs inputs) => inner.FindEpics(root, inputs);

    /// <inheritdoc />
    public IReadOnlyList<string> FindCompanions(string root, SpechtLocation specification, SpechtDiscoveryInputs inputs) =>
        inner.FindCompanions(root, specification, inputs);

    /// <inheritdoc />
    public IReadOnlyList<string> FindOrphanCompanions(string root, IEnumerable<SpechtLocation> specifications, SpechtDiscoveryInputs inputs) =>
        inner.FindOrphanCompanions(root, specifications, inputs);

    /// <inheritdoc />
    public IReadOnlyList<string> FindRecords(string root, SpechtLocation specification, string folder) =>
        inner.FindRecords(root, specification, folder);

    /// <inheritdoc />
    public IReadOnlyList<string> FindClaimFiles(string root, string glob, IReadOnlyList<string> exclusions) =>
        inner.FindClaimFiles(root, glob, exclusions);

    /// <inheritdoc />
    public IReadOnlyList<string> FindTestFiles(string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions) =>
        inner.FindTestFiles(root, globs, exclusions);

    /// <inheritdoc />
    public IReadOnlyList<string> FindWorkItems(string root, IReadOnlyList<string> globs, IReadOnlyList<string> exclusions) =>
        inner.FindWorkItems(root, globs, exclusions);

    /// <inheritdoc />
    public IReadOnlyList<SpechtRecordFolderFiles> FindRecordFolders(
        string root,
        IEnumerable<SpechtLocation> specifications,
        IReadOnlyList<SpechtRecordFolder> names,
        IReadOnlyList<SpechtRecordFolder> roots,
        IReadOnlyList<string> exclusions)
    {
        var listed = specifications.ToList();
        RecordFolderSearches.Add(new RecordedRecordFolderSearch(listed.Select(static location => location.RelativePath).ToList(), names, roots, exclusions));
        return inner.FindRecordFolders(root, listed, names, roots, exclusions);
    }

    /// <inheritdoc />
    public string? CommonDirectoryOf(string root) => inner.CommonDirectoryOf(root);
}

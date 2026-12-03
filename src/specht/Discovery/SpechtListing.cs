namespace Specht.Discovery;

/// <summary>What discovery listed under one root, each file by its root-relative path, in the order discovery gave it.</summary>
/// <param name="Specifications">Each specification, in layout order and each layout's in ordinal order of relative path.</param>
/// <param name="Companions">The companion files beside each specification, at the same index as <paramref name="Specifications"/>.</param>
/// <param name="Items">The item files beside the specifications, in specification order.</param>
/// <param name="Epics">The epic files, in ordinal order of relative path.</param>
/// <param name="TestFiles">The declared test files, in ordinal order of relative path.</param>
/// <implements epic="0001" feature="F6" claim="B-001" />
public sealed record SpechtListing(
    IReadOnlyList<SpechtLocation> Specifications,
    IReadOnlyList<IReadOnlyList<string>> Companions,
    IReadOnlyList<string> Items,
    IReadOnlyList<string> Epics,
    IReadOnlyList<string> TestFiles)
{
    /// <summary>
    /// The <c>.feature</c> files of each claim file set, at the set's index in the manifest's <c>claim.files</c>, each set's
    /// in ordinal order of relative path; empty unless <c>claim.source</c> is <c>gherkin</c>.
    /// </summary>
    /// <implements epic="0001" feature="F16" claim="B-001" />
    public IReadOnlyList<IReadOnlyList<string>> ClaimFiles { get; init; } = [];

    /// <summary>
    /// The resolved root-relative path of each claim file set's loaded record, at the set's index in the manifest's
    /// <c>claim.files</c>; null for a set with no <c>record</c> or one that could not be read.
    /// </summary>
    /// <implements epic="0001" feature="F16" claim="B-003" />
    /// <implements epic="0001" feature="F16" claim="B-035" />
    public IReadOnlyList<string?> ClaimRecords { get; init; } = [];

    /// <summary>
    /// Where each claim file set's native Feature sits, at the set's index in the manifest's <c>claim.files</c>: its loaded
    /// record, else its first claim file, in the layout <c>claims</c> with the set's glob; null for a set that makes no
    /// Feature.
    /// </summary>
    /// <implements epic="0001" feature="F16" claim="B-026" />
    /// <implements epic="0001" feature="F16" claim="B-036" />
    public IReadOnlyList<SpechtLocation?> ClaimLocations { get; init; } = [];

    /// <summary>
    /// The companion files beside no specification of any layout, in ordinal order of relative path
    /// (<c>0001-F6</c> B-013).
    /// </summary>
    /// <implements epic="0001" feature="F6" claim="B-013" />
    public IReadOnlyList<string> OrphanCompanions { get; init; } = [];

    /// <summary>
    /// The work-item files, each a file a declared <c>workItemFiles</c> glob matches outside the exclusions, in ordinal
    /// order of relative path; empty where none is declared (<c>0001-F6</c> B-021, B-022).
    /// </summary>
    /// <implements epic="0001" feature="F6" claim="B-021" />
    /// <implements epic="0001" feature="F6" claim="B-022" />
    public IReadOnlyList<string> WorkItemFiles { get; init; } = [];

    /// <summary>
    /// The resolved root-relative path of the loaded sequence file the manifest's <c>workItemSequence</c> names; null when
    /// none is named or no file could be read there (<c>0101-F8</c> B-017, B-028).
    /// </summary>
    /// <implements epic="0101" feature="F8" claim="B-017" />
    /// <implements epic="0101" feature="F8" claim="B-028" />
    public string? WorkItemSequence { get; init; }

    /// <summary>
    /// The record folders, each with its record type and the files directly in it, in ordinal order of path; empty below
    /// schema <c>0.5.0</c> (<c>0001-F6</c> B-016, B-017).
    /// </summary>
    /// <implements epic="0001" feature="F6" claim="B-016" />
    /// <implements epic="0001" feature="F6" claim="B-017" />
    public IReadOnlyList<SpechtRecordFolderFiles> RecordFolders { get; init; } = [];
}

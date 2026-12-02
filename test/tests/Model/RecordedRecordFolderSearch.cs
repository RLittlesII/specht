using Specht.Manifest;

namespace Specht.Tests.Model;

/// <summary>The arguments one record folder search was given, as <see cref="RecordingSpecDiscovery"/> records them.</summary>
/// <param name="Specifications">The root-relative path of each specification handed to the search.</param>
/// <param name="Names">The record folder names.</param>
/// <param name="Roots">The repository-wide record folders.</param>
/// <param name="Exclusions">The exclusions.</param>
internal sealed record RecordedRecordFolderSearch(
    IReadOnlyList<string> Specifications,
    IReadOnlyList<SpechtRecordFolder> Names,
    IReadOnlyList<SpechtRecordFolder> Roots,
    IReadOnlyList<string> Exclusions);

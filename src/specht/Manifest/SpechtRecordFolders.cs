namespace Specht.Manifest;

/// <summary>
/// The record folder values a manifest pinned to schema 0.5.0 or later reads, each left out reading the shipped default
/// (<c>0001-F5</c> B-103; decision 0031).
/// </summary>
/// <param name="Names">The record folders beside a specification, <c>recordFolders</c>.</param>
/// <param name="Roots">The repository-wide record folders, <c>rootRecordFolders</c>.</param>
/// <param name="File">The record file shape, <c>recordFile</c>.</param>
/// <implements epic="0001" feature="F5" claim="B-103" />
public sealed record SpechtRecordFolders(IReadOnlyList<SpechtRecordFolder> Names, IReadOnlyList<SpechtRecordFolder> Roots, string File);

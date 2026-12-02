namespace Specht.Manifest;

/// <summary>A record folder a manifest pinned to schema 0.5.0 or later names, with the record type its records are (<c>0001-F5</c> B-109).</summary>
/// <param name="Path">The folder name beside a specification, or a root-relative path of a repository-wide record folder.</param>
/// <param name="Type">The record type, <c>decision</c>, <c>adr</c> or <c>lesson</c>.</param>
/// <implements epic="0001" feature="F5" claim="B-109" />
public sealed record SpechtRecordFolder(string Path, string Type);

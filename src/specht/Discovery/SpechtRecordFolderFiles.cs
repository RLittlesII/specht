namespace Specht.Discovery;

/// <summary>
/// A record folder discovery found, beside a specification or repository-wide, with the record type the manifest gives it
/// and every file directly in it (<c>0001-F6</c> B-016, B-017, B-024).
/// </summary>
/// <param name="Path">The folder's root-relative path.</param>
/// <param name="Type">The record type the manifest gives the folder: <c>decision</c>, <c>adr</c> or <c>lesson</c>.</param>
/// <param name="Files">The root-relative path of each file directly in the folder, in ordinal order.</param>
/// <implements epic="0001" feature="F6" claim="B-016" />
/// <implements epic="0001" feature="F6" claim="B-017" />
/// <implements epic="0001" feature="F6" claim="B-024" />
public sealed record SpechtRecordFolderFiles(string Path, string Type, IReadOnlyList<string> Files);

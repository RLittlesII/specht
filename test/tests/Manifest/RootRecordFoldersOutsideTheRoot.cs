namespace Specht.Tests.Manifest;

/// <summary>
/// Repository-wide record folder paths that are absolute or leave the root, each with the end of the rejection that names it
/// (<c>0001-F5</c> B-105; § 7 "The record folder values at schema 0.5.0").
/// </summary>
public sealed class RootRecordFoldersOutsideTheRoot : TheoryData<string, string>
{
    /// <summary>Initializes a leading slash, a leading backslash, a drive letter, and three walks above the root.</summary>
    public RootRecordFoldersOutsideTheRoot()
    {
        Add("/.spec/adr", "is an absolute path");
        Add(@"\.spec\adr", "is an absolute path");
        Add("C:/.spec/adr", "is an absolute path");
        Add("../.spec/adr", "leaves the root");
        Add("docs/../../adr", "leaves the root");
        Add(@"docs\..\..\adr", "leaves the root");
    }
}

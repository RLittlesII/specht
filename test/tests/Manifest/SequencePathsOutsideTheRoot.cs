namespace Specht.Tests.Manifest;

/// <summary>
/// Sequence file paths that are absolute or leave the root, each with the end of the rejection that names it
/// (<c>0001-F5</c> B-114; § 7 "The work-item values at schema 0.5.0").
/// </summary>
public sealed class SequencePathsOutsideTheRoot : TheoryData<string, string>
{
    /// <summary>Initializes a leading slash, a leading backslash, a drive letter, and three walks above the root.</summary>
    public SequencePathsOutsideTheRoot()
    {
        Add("/.issue/.sequence", "is an absolute path");
        Add(@"\.issue\.sequence", "is an absolute path");
        Add("C:/.issue/.sequence", "is an absolute path");
        Add("../.issue/.sequence", "leaves the root");
        Add("a/../../.sequence", "leaves the root");
        Add(@"a\..\..\.sequence", "leaves the root");
    }
}

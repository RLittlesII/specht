namespace Specht.Tests.Manifest;

/// <summary>
/// Root-relative sequence paths that stay inside the root, through a <c>..</c>, a <c>.</c> or an empty segment
/// (<c>0001-F5</c> B-114; decision 0026).
/// </summary>
public sealed class SequencePathsInsideTheRoot : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public SequencePathsInsideTheRoot()
    {
        Add("a/../.issue/.sequence");
        Add("./.issue/.sequence");
        Add(".issue//.sequence");
        Add(@"a\..\.issue\.sequence");
    }
}

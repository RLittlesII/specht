namespace Specht.Tests.Manifest;

/// <summary>
/// Root-relative repository-wide record folder paths that stay inside the root, through a <c>..</c>, a <c>.</c> or a
/// backslash (<c>0001-F5</c> B-105).
/// </summary>
public sealed class RootRecordFoldersInsideTheRoot : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public RootRecordFoldersInsideTheRoot()
    {
        Add("docs/../.spec/adr");
        Add("./docs/rfcs");
        Add(@"docs\..\.spec\adr");
    }
}

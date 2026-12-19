namespace Specht.TestEvidence.VsTest.Tests;

public sealed class SourceExportRows : TheoryData<bool>
{
    public SourceExportRows()
    {
        Add(true);
        Add(false);
    }
}

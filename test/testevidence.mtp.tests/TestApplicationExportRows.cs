namespace Specht.TestEvidence.Mtp.Tests;

internal sealed class TestApplicationExportRows : TheoryData<bool>
{
    public TestApplicationExportRows()
    {
        Add(true);
        Add(false);
    }
}

namespace Specht.TestEvidence.Mtp.Tests;

internal sealed class NonSelectionOptionRows : TheoryData<string?, string[]>
{
    public NonSelectionOptionRows()
    {
        Add(null, []);
        Add("explicit", ["off"]);
        Add("explicit", ["on"]);
        Add("server", ["dotnettestcli"]);
        Add("server", ["DotnetTestCli"]);
    }
}

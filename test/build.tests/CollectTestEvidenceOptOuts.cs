namespace Specht.Build.Tests;

public sealed class CollectTestEvidenceOptOuts : TheoryData<string, string>
{
    public CollectTestEvidenceOptOuts()
    {
        Add("MTP", "false");
        Add("VSTest", "false");
        Add("MTP", "FALSE");
        Add("VSTest", "False");
    }
}

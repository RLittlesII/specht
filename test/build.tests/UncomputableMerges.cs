namespace Specht.Build.Tests;

public sealed class UncomputableMerges : TheoryData<string>
{
    public UncomputableMerges()
    {
        Add("conflict");
        Add("missing");
    }
}

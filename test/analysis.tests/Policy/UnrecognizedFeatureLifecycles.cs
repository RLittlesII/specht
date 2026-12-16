namespace Specht.Analysis.Tests.Policy;

public sealed class UnrecognizedFeatureLifecycles : TheoryData<string>
{
    public UnrecognizedFeatureLifecycles()
    {
        Add("retired");
        Add("current");
    }
}

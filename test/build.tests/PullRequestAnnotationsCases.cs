namespace Specht.Build.Tests;

public sealed class PullRequestAnnotationsCases : TheoryData<string, string>
{
    public PullRequestAnnotationsCases()
    {
        Add("error", "SPEC031");
        Add("warning", "SPEC031");
        Add("error", "SPEC4004");
        Add("warning", "SPEC4004");
    }
}

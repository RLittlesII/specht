namespace Specht.Build.Tests;

public sealed class DocumentationTargetBuilds : TheoryData<string, bool>
{
    public DocumentationTargetBuilds()
    {
        Add("Release", true);
        Add("(default)", false);
    }
}

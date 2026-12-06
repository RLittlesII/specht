namespace Specht.Build.Tests;

public sealed class DocumentationTargetBuilds : TheoryData<string, string, bool>
{
    public DocumentationTargetBuilds()
    {
        Add("Release", "ApiReference", true);
        Add("(default)", "ApiReference", false);
        Add("Release", "DocumentationSite", true);
        Add("(default)", "DocumentationSite", false);
        Add("Release", "DocumentationSiteArchive", true);
        Add("(default)", "DocumentationSiteArchive", false);
    }
}

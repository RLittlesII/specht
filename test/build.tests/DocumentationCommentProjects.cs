namespace Specht.Build.Tests;

public sealed class DocumentationCommentProjects : TheoryData<string, bool>
{
    public DocumentationCommentProjects()
    {
        Add("src/specht/specht.csproj", true);
        Add("src/tool/tool.csproj", true);
        Add("src/analyzers/analyzers.csproj", false);
    }
}

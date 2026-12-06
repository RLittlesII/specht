namespace Specht.Build.Tests;

public sealed class GeneratedWorkflows : TheoryData<string>
{
    public GeneratedWorkflows()
    {
        Add("ci.yml");
        Add("main.yml");
        Add("mirror.yml");
        Add("release.yml");
        Add("renovate.yml");
    }
}

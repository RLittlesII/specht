using Specht.Acceptance;

namespace Specht.Tests.Mcp;

/// <summary>What the facts can be asked for with over the specifications a fake writes: no path, a specification's path and a directory that holds every one.</summary>
public sealed class FactsPaths : TheoryData<string?>
{
    public FactsPaths()
    {
        Add((string?) null);
        Add(AcceptanceTool.FakeTools.KnownSpecification);
        Add("features/");
    }
}

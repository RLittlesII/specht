namespace Specht.Tests.Mcp;

/// <summary>Root arguments that name the session root of <see cref="BoundedTreeFixture"/> itself.</summary>
public sealed class RootsThatResolveToTheSessionRoot : TheoryData<string>
{
    public RootsThatResolveToTheSessionRoot()
    {
        Add(".");
        Add("nested/..");
        Add("self");
        Add("../repository");
    }
}

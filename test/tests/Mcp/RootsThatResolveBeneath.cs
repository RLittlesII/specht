namespace Specht.Tests.Mcp;

/// <summary>Root arguments that name a folder beneath the session root of <see cref="BoundedTreeFixture"/>, each with the folder it is once every link is resolved.</summary>
public sealed class RootsThatResolveBeneath : TheoryData<string, string>
{
    public RootsThatResolveBeneath()
    {
        Add("nested", "nested");
        Add("nested/", "nested");
        Add("./nested//deep", "nested/deep");
        Add("..dotted", "..dotted");
        Add("./-dashed", "-dashed");
        Add("alias", "nested");
        Add("full", "nested");
        Add("chain", "nested/deep");
        Add("chain/..", "nested");
        Add("../repository/nested", "nested");
    }
}

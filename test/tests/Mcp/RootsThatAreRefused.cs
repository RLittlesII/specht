namespace Specht.Tests.Mcp;

/// <summary>
/// Root arguments that name no directory or one outside the session root of <see cref="BoundedTreeFixture"/>. <c>out/..</c> is the session
/// root when it is read as text and a sibling of it when the link is followed.
/// </summary>
public sealed class RootsThatAreRefused : TheoryData<string>
{
    public RootsThatAreRefused()
    {
        Add(string.Empty);
        Add("nested\0");
        Add("missing");
        Add("missing/..");
        Add("a-file.txt");
        Add("a-file.txt/..");
        Add("loop");
        Add("..");
        Add("../repository-other");
        Add("out");
        Add("out/..");
    }
}

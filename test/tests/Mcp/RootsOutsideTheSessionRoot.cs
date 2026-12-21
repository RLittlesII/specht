namespace Specht.Tests.Mcp;

/// <summary>
/// Root arguments the bound on them refuses (0132-F3 C-15, B-052 to B-055): a sibling of the session root whose name begins with the
/// session root's, by its full path, which a test by string prefix admits; the same sibling by a relative path; the directory that holds
/// the session root, by <c>..</c>; and a link in the session root to the sibling, which a test on the path as typed admits.
/// </summary>
public sealed class RootsOutsideTheSessionRoot : TheoryData<string>
{
    public RootsOutsideTheSessionRoot()
    {
        Add(SiblingByFullPath);
        Add(SiblingByRelativePath);
        Add(Parent);
        Add(LinkOut);
    }

    public const string SiblingByFullPath = "a sibling by its full path";

    public const string SiblingByRelativePath = "a sibling by a relative path";

    public const string Parent = "the directory that holds the session root";

    public const string LinkOut = "a link in the session root to a sibling";
}

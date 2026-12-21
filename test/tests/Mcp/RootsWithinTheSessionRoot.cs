namespace Specht.Tests.Mcp;

/// <summary>
/// Root arguments the bound on them admits (0132-F3 C-15, B-042), each as the way the session root and the argument are named: a folder of
/// the session root by a relative path, a link in the session root to that folder, and the folder by its full path under a session root
/// named through a link, which a bound that does not resolve both paths refuses.
/// </summary>
public sealed class RootsWithinTheSessionRoot : TheoryData<string>
{
    public RootsWithinTheSessionRoot()
    {
        Add(Relative);
        Add(LinkInside);
        Add(LinkedSessionRoot);
    }

    public const string Relative = "a folder by a relative path";

    public const string LinkInside = "a link in the session root to a folder beneath it";

    public const string LinkedSessionRoot = "a folder by its full path, the session root named through a link";
}

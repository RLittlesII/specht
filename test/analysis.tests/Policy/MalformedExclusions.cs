namespace Specht.Analysis.Tests.Policy;

/// <summary>An <c>exclusions</c> value that is not a list of directory entries, an invalid manifest (<c>0201-F6</c> B-047).</summary>
public sealed class MalformedExclusions : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public MalformedExclusions()
    {
        Add("\"drafts\"");
        Add("7");
        Add("""{"drafts":true}""");
        Add("[7]");
        Add("[null]");
        Add("""[["drafts"]]""");
        Add("""["docs/drafts"]""");
        Add("""["drafts","docs/old/drafts"]""");
    }
}

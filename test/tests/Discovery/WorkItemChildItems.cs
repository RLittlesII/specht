namespace Specht.Tests.Discovery;

/// <summary>
/// Why a row expects what it does, the work-item globs, and the child items found beside <c>src/a/.spec/README.md</c>,
/// which holds <c>0001-01-first.md</c> and <c>0001-02-second.md</c>, both of the default task shape: a file a work-item
/// glob also matches is a work item only, and with no work-item glob every child item stays (<c>0001-F6</c> B-023; item 0471).
/// </summary>
public sealed class WorkItemChildItems : TheoryData<string, string[], string[]>
{
    public WorkItemChildItems()
    {
        Add(
            "a work-item glob matching the first file's root-relative path takes it from the child items",
            ["**/.spec/0001-01-*.md"],
            ["src/a/.spec/0001-02-second.md"]);
        Add(
            "with no work-item glob declared both files stay child items",
            [],
            ["src/a/.spec/0001-01-first.md", "src/a/.spec/0001-02-second.md"]);
    }
}

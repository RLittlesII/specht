namespace Specht.Tests.Discovery;

/// <summary>
/// Why a row finds what it does, the one exclusion the manifest declares, the record folder it names, and the record folders
/// still found, beside <c>src/a/.spec/README.md</c>, which holds <c>decisions</c> and <c>lessons</c>, and at the default
/// repository-wide <c>.spec/adr</c> and <c>.spec/lessons</c>: an exclusion that names a record folder itself holds, beside a
/// specification or repository-wide (<c>0001-F6</c> B-019, B-002; item 0467).
/// </summary>
public sealed class ExcludedRecordFolders : TheoryData<string, string, string, string[]>
{
    public ExcludedRecordFolders()
    {
        Add(
            "a root-relative exclusion naming the repository-wide folder holds",
            "/.spec/adr",
            ".spec/adr",
            [".spec/lessons", "src/a/.spec/decisions", "src/a/.spec/lessons"]);
        Add(
            "a bare exclusion naming the repository-wide folder's name holds",
            "adr",
            ".spec/adr",
            [".spec/lessons", "src/a/.spec/decisions", "src/a/.spec/lessons"]);
        Add(
            "a bare exclusion naming a folder beside a specification holds",
            "decisions",
            "src/a/.spec/decisions",
            [".spec/adr", ".spec/lessons", "src/a/.spec/lessons"]);
    }
}

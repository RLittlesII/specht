namespace Specht.Tests.Discovery;

/// <summary>
/// Why a row reads as it does, the exclusion that covers <c>.spec</c>, the directory above the repository-wide record folder
/// <c>.spec/adr</c>, and whether the root is a git work tree: the folder is read at its exact path, the files directly in it
/// and nothing else under <c>.spec</c>, and no git is started to read it (<c>0001-F6</c> B-006, B-010, B-017, C-1; item 0467).
/// </summary>
public sealed class RepositoryWideRecordFolderExclusions : TheoryData<string, string, bool>
{
    public RepositoryWideRecordFolderExclusions()
    {
        Add("a root-relative exclusion of .spec, outside a work tree", "/.spec", false);
        Add("a bare exclusion of the name .spec, at any depth, outside a work tree", ".spec", false);
        Add("a root-relative exclusion of .spec in a git work tree, where git's exclude pathspecs would hide it", "/.spec", true);
    }
}

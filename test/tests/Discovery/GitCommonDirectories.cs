namespace Specht.Tests.Discovery;

/// <summary>
/// Why a root gives the common directory it does, the root, the directories and the files of the tree, a file as its path, a
/// bar and its text, and the common directory, or nothing (<c>0001-F19</c> B-081, B-086, B-102; A-10; § 7, "The common
/// directory"). <c>{here}</c> in a text is the folder every path is below, so a row can hold an absolute pointer.
/// </summary>
public sealed class GitCommonDirectories : TheoryData<string, string, string[], string[], string?>
{
    /// <summary>Initializes one row per shape of <c>.git</c>.</summary>
    public GitCommonDirectories()
    {
        Add("a main work tree's is its .git", "repo", [Clone], [], "repo/.git");
        Add("a root below the work tree finds the .git above it", "repo/src/deep", [Clone], [], "repo/.git");
        Add(
            "a linked worktree's is the one commondir names from its own git directory",
            "linked", [Clone], ["linked/.git|gitdir: {here}/repo/.git/worktrees/linked\n", $"{Linked}/commondir|../..\n"], "repo/.git");
        Add(
            "a pointer and a commondir may each be written the other way",
            "linked", [Clone], ["linked/.git|gitdir: ../repo/.git/worktrees/linked\n", $"{Linked}/commondir|{{here}}/repo/.git\n"], "repo/.git");
        Add(
            "a root below a linked worktree finds the pointer above it",
            "linked/src", [Clone], ["linked/.git|gitdir: ../repo/.git/worktrees/linked\r\n", $"{Linked}/commondir|../..\r\n"], "repo/.git");
        Add(
            "a submodule is a clone of its own",
            "repo/sub", [Clone, "repo/.git/modules/sub/objects"], ["repo/sub/.git|gitdir: ../.git/modules/sub\n"], "repo/.git/modules/sub");
        Add("no .git at the root or above it is no git repository", "repo", ["other/.git/objects"], [], null);
        Add("a .git that holds no objects is no git repository, and the one above is another clone", "repo/inner", [Clone, "repo/inner/.git"], [], null);
        Add("a pointer with no gitdir names nothing", "repo/inner", [Clone], ["repo/inner/.git|../.git\n"], null);
        Add("an empty pointer names nothing", "repo/inner", [Clone], ["repo/inner/.git|"], null);
        Add("a pointer whose text ends at gitdir names nothing", "repo/inner", [Clone], ["repo/inner/.git|gitdir: \n"], null);
        Add("a dangling pointer names no repository", "repo/inner", [Clone], ["repo/inner/.git|gitdir: ../absent\n"], null);
        Add(
            "a linked worktree's own directory with no commondir is never a clone",
            "linked", [Clone], ["linked/.git|gitdir: ../repo/.git/worktrees/linked\n", $"{Linked}/HEAD|ref: refs/heads/linked\n"], null);
        Add(
            "a commondir that names nothing leaves no repository",
            "linked", [Clone], ["linked/.git|gitdir: ../repo/.git/worktrees/linked\n", $"{Linked}/commondir|../../absent\n"], null);
    }

    private const string Clone = "repo/.git/objects";

    private const string Linked = "repo/.git/worktrees/linked";
}

namespace Specht.Tool;

/// <summary>
/// The process exit codes, returned from a command and never thrown (brief § 5; <c>0001-F2</c> C-2). The pre-commit hook
/// and CI read them, so a code is never reused for a second meaning.
/// </summary>
/// <implements epic="0001" feature="F2" claim="B-003" />
public static class ExitCodes
{
    /// <summary>The check found nothing that fails it.</summary>
    public const int Success = 0;

    /// <summary>An error-severity violation, or any violation under <c>--strict</c>.</summary>
    public const int Violations = 1;

    /// <summary>
    /// The command line is rejected before a command runs, the root or manifest is missing, a version is required without an
    /// interactive terminal, or <c>mint</c> is given <c>--feature</c> for a repository-wide type, <c>item</c>, <c>feature</c>
    /// and <c>epic</c> among them once the manifest opts them in, or none for a per-Feature type the manifest opts in, or
    /// requests a type opted in to the <c>sequence</c> strategy under a root in no git repository.
    /// </summary>
    public const int MissingInput = 2;

    /// <summary>
    /// The manifest is not well-formed JSON, not the manifest's shape, or a manifest the engine rejects, a top-level
    /// <c>mint</c> entry that opts in <c>epic</c>, <c>feature</c> or <c>task</c>, a <c>prefix</c> in an <c>ids</c> record's
    /// <c>mint</c>, one that names <c>sequence</c> below schema 0.5.1 or beside an <c>encoding</c> or an <c>attempts</c>, one
    /// that names <c>base32-upper</c> below schema 0.5.1, an <c>item</c> record that names another strategy or opts in with
    /// no <c>workItemFiles</c> declared, a <c>feature</c> record that names <c>sequence</c>, an <c>epic</c> record that opts
    /// in with no <c>identifiers.epic</c> declared, and one that names a strategy and gives no id for the type requested
    /// included, as one does whose reserved numbers stay held by other requests or cannot be read or written, or an
    /// <c>item</c> id that <c>workItemGrammar</c> does not read back whole.
    /// </summary>
    public const int InvalidManifest = 3;

    /// <summary>
    /// A target named on the command line is not found in the shipped catalog, the manifest's <c>mint</c> key, or from schema
    /// 0.4.0 the type's <c>ids</c> record, holds no entry for the type requested or its entry names no strategy, or the
    /// folder <c>mint</c>'s <c>--feature</c> names holds no Feature's <c>.spec/</c>, or the path <c>facts</c> is given selects no
    /// specification, or the file <c>onboard</c>'s <c>--output</c> names could not be written.
    /// </summary>
    public const int NotFound = 4;
}

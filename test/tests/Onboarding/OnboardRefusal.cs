namespace Specht.Tests.Onboarding;

/// <summary>
/// Why the file system refuses a <c>specht onboard</c> request's write to <c>--output</c>, or the removal of the file there
/// (<c>0001-F15</c> B-010, B-019 to B-021).
/// </summary>
public enum OnboardRefusal
{
    /// <summary>A directory stands at the path.</summary>
    DirectoryAtPath,

    /// <summary>A file stands where the path's directory would be.</summary>
    FileAsParent,

    /// <summary>An earlier run's file at the path is read-only.</summary>
    ReadOnlyFile,

    /// <summary>An earlier run's file at the path is open elsewhere, shared for reading alone.</summary>
    FileInUse,

    /// <summary>The path typed is empty.</summary>
    EmptyPath,
}

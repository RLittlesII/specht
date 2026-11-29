namespace Specht.Tests.Onboarding;

/// <summary>
/// The writes to <c>--output</c> the file system refuses, and the path typed for each (<c>0001-F15</c> B-010, B-019): a
/// directory at the path, a file where its directory would be, a read-only earlier file, and an empty path, which is a value
/// B-009's absent option does not cover.
/// </summary>
public sealed class OnboardRefusals : TheoryData<OnboardRefusal, string>
{
    public OnboardRefusals()
    {
        Add(OnboardRefusal.DirectoryAtPath, "onboarding.md");
        Add(OnboardRefusal.FileAsParent, "blocker/onboarding.md");
        Add(OnboardRefusal.ReadOnlyFile, "onboarding.md");
        Add(OnboardRefusal.EmptyPath, "");
    }
}

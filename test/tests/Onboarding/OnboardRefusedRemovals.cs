namespace Specht.Tests.Onboarding;

/// <summary>
/// The requests <c>specht onboard</c> cannot run whose earlier file at <c>--output</c> the file system refuses to remove, and
/// the code each exits with (<c>0001-F15</c> B-020, B-021): each fault of <see cref="OnboardRunFailures"/> over a read-only
/// file, refused as an <see cref="UnauthorizedAccessException"/>, and one over a file in use, refused as an <see cref="IOException"/>.
/// </summary>
public sealed class OnboardRefusedRemovals : TheoryData<OnboardFault, int, OnboardRefusal>
{
    public OnboardRefusedRemovals()
    {
        foreach (var failure in new OnboardRunFailures())
        {
            Add(failure.Data.Item1, failure.Data.Item2, OnboardRefusal.ReadOnlyFile);
        }

        Add(OnboardFault.NoManifest, 2, OnboardRefusal.FileInUse);
    }
}

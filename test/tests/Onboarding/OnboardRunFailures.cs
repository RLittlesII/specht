namespace Specht.Tests.Onboarding;

/// <summary>
/// The requests with <c>--output</c> that <c>specht onboard</c> cannot run, and the code each exits with (<c>0001-F15</c>
/// B-008, B-011, B-012, B-017, B-018): a root that is not a directory, a root without a manifest, and an invalid manifest.
/// </summary>
public sealed class OnboardRunFailures : TheoryData<OnboardFault, int>
{
    public OnboardRunFailures()
    {
        Add(OnboardFault.MissingRoot, 2);
        Add(OnboardFault.NoManifest, 2);
        Add(OnboardFault.InvalidManifest, 3);
    }
}

using Specht.Manifest;

namespace Specht.Tests.Onboarding;

/// <summary>
/// The requests <c>specht onboard</c> cannot run (<c>0001-F15</c> B-008, B-009, B-011 to B-013): the root's fault, whether
/// <c>--output</c> is given, the exit code, and the one line standard error starts with. Without <c>--output</c> the usage
/// line is the only failure whatever the root lacks (B-013); with it, the root's fault is reported in the check's words.
/// </summary>
public sealed class OnboardInputFailures : TheoryData<OnboardFault, bool, int, string>
{
    public OnboardInputFailures()
    {
        Add(OnboardFault.None, false, 2, Usage);
        Add(OnboardFault.MissingRoot, true, 2, "specht: 'does-not-exist' is not a directory.");
        Add(OnboardFault.NoManifest, true, 2, $"specht: {new SpechtManifestNotFoundException(false).Message}");
        Add(OnboardFault.InvalidManifest, true, 3, "specht: ");
        Add(OnboardFault.NoManifest, false, 2, Usage);
        Add(OnboardFault.InvalidManifest, false, 2, Usage);
        Add(OnboardFault.MissingRoot, false, 2, Usage);
    }

    private const string Usage = "specht onboard [--root <dir>] --output <path>";
}

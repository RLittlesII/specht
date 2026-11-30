namespace Specht.Tests.Onboarding;

/// <summary>What stands at <c>--output</c> before a refused write (<c>0001-F15</c> B-019): an earlier run's file, or none.</summary>
public sealed class OnboardingEarlierFiles : TheoryData<string, string?>
{
    public OnboardingEarlierFiles()
    {
        Add("an earlier run's file is kept byte for byte", "# Onboarding report\n\nan earlier run's report\n");
        Add("no file is left where there was none", null);
    }
}

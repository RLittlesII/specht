namespace Specht.Tests.Onboarding;

/// <summary>What the check of a <c>specht onboard</c> request finds (<c>0001-F15</c> B-007): findings, or none.</summary>
public sealed class OnboardCheckResults : TheoryData<string, bool>
{
    public OnboardCheckResults()
    {
        Add("the check reports findings", true);
        Add("the check reports no findings", false);
    }
}

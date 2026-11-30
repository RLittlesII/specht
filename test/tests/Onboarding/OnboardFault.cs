namespace Specht.Tests.Onboarding;

/// <summary>What a <c>specht onboard</c> request's root lacks, if anything (<c>0001-F15</c> B-008, B-011, B-012).</summary>
public enum OnboardFault
{
    /// <summary>The root is a directory holding a valid manifest.</summary>
    None,

    /// <summary>The root typed is not a directory.</summary>
    MissingRoot,

    /// <summary>The root holds no manifest.</summary>
    NoManifest,

    /// <summary>The root's manifest is not well-formed JSON.</summary>
    InvalidManifest,
}

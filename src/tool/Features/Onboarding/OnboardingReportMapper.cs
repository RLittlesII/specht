using System;
using System.Linq;
using Specht.Evaluation;
using Specht.Versioning;

namespace Specht.Tool.Features.Onboarding;

/// <summary>Makes the onboarding report of one check report, with the definitions the version it ran under ships.</summary>
/// <param name="versions">The shipped schema versions.</param>
/// <implements epic="0001" feature="F15" claim="B-002" />
public sealed class OnboardingReportMapper(SchemaVersions versions)
{
    /// <summary>Groups the report's findings by rule and gives each rule the page its version ships.</summary>
    /// <param name="report">The one check report.</param>
    /// <returns>The onboarding report.</returns>
    /// <implements epic="0001" feature="F15" claim="B-001" />
    /// <implements epic="0001" feature="F15" claim="B-002" />
    /// <implements epic="0001" feature="F15" claim="B-004" />
    public OnboardingReport Map(SpechtReport report)
    {
        var pages = versions.Find(report.SchemaVersion)?.RulePages
            ?? throw new InvalidOperationException($"No shipped schema version {report.SchemaVersion}.");
        return new OnboardingReport([
            .. report.Violations
                .GroupBy(static violation => violation.RuleId, StringComparer.Ordinal)
                .OrderBy(static group => group.Key, StringComparer.Ordinal)
                .Select(group => new OnboardingRule(group.Key, pages[group.Key], [.. group])),
        ]);
    }
}

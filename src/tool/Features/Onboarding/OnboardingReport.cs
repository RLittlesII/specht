using System.Collections.Generic;
using System.Linq;

namespace Specht.Tool.Features.Onboarding;

/// <summary>
/// The onboarding report of one check run (<c>0001-F15</c>): its findings grouped by rule, ordered by rule id, each with the
/// rule's shipped definition, and the total.
/// </summary>
/// <param name="Rules">The rules with findings, ordered by rule id.</param>
/// <implements epic="0001" feature="F15" claim="B-001" />
/// <implements epic="0001" feature="F15" claim="B-004" />
public sealed record OnboardingReport(IReadOnlyList<OnboardingRule> Rules)
{
    /// <summary>Gets how many findings the check reported.</summary>
    public int Total => Rules.Sum(static rule => rule.Findings.Count);

    /// <summary>Renders the report for the terminal, one line per element.</summary>
    /// <returns>Each rule's heading, definition and findings, then the summary by rule and the total.</returns>
    /// <implements epic="0001" feature="F15" claim="B-001" />
    /// <implements epic="0001" feature="F15" claim="B-002" />
    /// <implements epic="0001" feature="F15" claim="B-004" />
    /// <implements epic="0001" feature="F15" claim="B-005" />
    public IEnumerable<string> TerminalLines()
    {
        if (Rules.Count == 0)
        {
            yield return "no findings were reported";
            yield return "total: 0";
            yield break;
        }

        foreach (var rule in Rules)
        {
            yield return $"{rule.RuleId}: {Count(rule.Findings.Count)}";
            yield return rule.Definition;
            foreach (var finding in rule.Findings)
            {
                yield return finding.ToString();
            }

            yield return string.Empty;
        }

        yield return "findings by rule:";
        foreach (var rule in Rules)
        {
            yield return $"{rule.RuleId}: {rule.Findings.Count}";
        }

        yield return $"total: {Total}";
    }

    /// <implements epic="0001" feature="F15" claim="B-004" />
    private static string Count(int count) => count == 1 ? "1 finding" : $"{count} findings";
}

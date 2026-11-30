using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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

    /// <summary>Renders the report as one Markdown document whose lines end with <c>\n</c>.</summary>
    /// <returns>Each rule's heading, its page and its findings in fences of their own, then the summary by rule and the total.</returns>
    /// <implements epic="0001" feature="F15" claim="B-003" />
    /// <implements epic="0001" feature="F15" claim="B-004" />
    /// <implements epic="0001" feature="F15" claim="B-005" />
    public string Markdown()
    {
        var document = new StringBuilder("# Onboarding report\n\n");
        if (Rules.Count == 0)
        {
            return document.Append("No findings were reported.\n\nTotal: 0\n").ToString();
        }

        foreach (var rule in Rules)
        {
            document.Append("## ").Append(rule.RuleId).Append(": ").Append(Count(rule.Findings.Count)).Append("\n\n");
            Fence(document, "markdown", rule.Definition);
            Fence(document, "text", string.Concat(rule.Findings.Select(static finding => finding + "\n")));
        }

        document.Append("## Findings by rule\n\n| Rule | Findings |\n| ---- | -------- |\n");
        foreach (var rule in Rules)
        {
            document.Append("| ").Append(rule.RuleId).Append(" | ").Append(rule.Findings.Count).Append(" |\n");
        }

        return document.Append("\nTotal: ").Append(Total).Append('\n').ToString();
    }

    /// <implements epic="0001" feature="F15" claim="B-003" />
    private static void Fence(StringBuilder document, string info, string content)
    {
        var fence = new string('`', Math.Max(3, LongestBacktickRun(content) + 1));
        document.Append(fence).Append(info).Append('\n').Append(content);
        if (!content.EndsWith('\n'))
        {
            document.Append('\n');
        }

        document.Append(fence).Append("\n\n");
    }

    /// <implements epic="0001" feature="F15" claim="B-003" />
    private static int LongestBacktickRun(string content)
    {
        int longest = 0, run = 0;
        foreach (var character in content)
        {
            run = character == '`' ? run + 1 : 0;
            longest = Math.Max(longest, run);
        }

        return longest;
    }

    /// <implements epic="0001" feature="F15" claim="B-004" />
    private static string Count(int count) => count == 1 ? "1 finding" : $"{count} findings";
}

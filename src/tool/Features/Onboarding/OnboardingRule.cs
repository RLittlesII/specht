using System.Collections.Generic;
using Specht.Evaluation;

namespace Specht.Tool.Features.Onboarding;

/// <summary>One rule's part of an onboarding report: its id, the page its schema version ships for it, and its findings.</summary>
/// <param name="RuleId">The rule id the check reported the findings under.</param>
/// <param name="Definition">The shipped rule page, verbatim.</param>
/// <param name="Findings">The rule's findings, in the check's order.</param>
/// <implements epic="0001" feature="F15" claim="B-002" />
/// <implements epic="0001" feature="F15" claim="B-004" />
public sealed record OnboardingRule(string RuleId, string Definition, IReadOnlyList<SpechtViolation> Findings);

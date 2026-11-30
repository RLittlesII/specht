using AwesomeAssertions;
using Specht.Evaluation;
using Specht.Model;
using Specht.Tests.Shared;
using Specht.Tool.Features.Onboarding;
using Specht.Versioning;

namespace Specht.Tests.Onboarding;

/// <summary>
/// The terminal report <see cref="OnboardingReportMapper"/> makes from one check report (<c>0001-F15</c> B-001, B-002, B-004,
/// B-005; A-2; C-1), over a catalog built in memory: every finding as the check's own line, the definition the version the
/// report ran under ships for each rule, the findings grouped under their rule with a count per rule and a total, and a clean
/// report said to have none.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class OnboardingReportMapperUnitTests
{
    [Fact]
    public void FindingsWithAndWithoutAnIdentifier_WhenMapped_ShouldRenderEachOnceAsTheChecksLine()
    {
        // Given
        SpechtReport report = new SpechtReportFixture().WithViolations(
            new SpechtViolationFixture().WithRuleId("SPEC031").WithFile("a/spec.md").WithLine(3).WithIdentifier("B-002"),
            new SpechtViolationFixture().WithRuleId("SPEC031").WithSeverity(SpechtSeverity.Warning).WithFile("b/spec.md").WithLine(0)
                .WithIdentifier(null),
            new SpechtViolationFixture().WithRuleId("SPEC002").WithFile("c/spec.md").WithLine(7).WithIdentifier("C-1"));
        SchemaVersion version = new SchemaVersionFixture().WithRulePages(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["SPEC031"] = "---\nid: SPEC031\n---\n\nThe page of SPEC031.\n",
            ["SPEC002"] = "---\nid: SPEC002\n---\n\nThe page of SPEC002.\n",
        });
        var mapper = new OnboardingReportMapper(new SchemaVersions([version]));

        // When
        var lines = mapper.Map(report).TerminalLines().ToList();

        // Then
        foreach (var violation in report.Violations)
        {
            lines.Count(line => string.Equals(line, violation.ToString(), StringComparison.Ordinal)).Should().Be(1, violation.ToString());
        }
    }

    [Fact]
    public void AReportUnderTheLaterOfTwoVersions_WhenMapped_ShouldGiveThatVersionsDefinitionOfTheRuleAndNotTheOthers()
    {
        // Given
        var later = new SemanticVersion(0, 2, 0);
        SchemaVersion earlierVersion = new SchemaVersionFixture().WithRulePages(
            new Dictionary<string, string>(StringComparer.Ordinal) { ["SPEC031"] = "---\nid: SPEC031\n---\n\nThe earlier page.\n" });
        SchemaVersion laterVersion = new SchemaVersionFixture().WithNumber(later).WithRulePages(
            new Dictionary<string, string>(StringComparer.Ordinal) { ["SPEC031"] = "---\nid: SPEC031\n---\n\nThe later page.\n" });
        SpechtViolation violation = new SpechtViolationFixture().WithRuleId("SPEC031").WithMessage("claim B-002 has no traceability row")
            .WithIdentifier("B-002");
        SpechtReport report = new SpechtReportFixture().WithSchemaVersion(later).WithViolations(violation);
        var mapper = new OnboardingReportMapper(new SchemaVersions([earlierVersion, laterVersion]));

        // When
        var text = string.Join('\n', mapper.Map(report).TerminalLines()).ReplaceLineEndings("\n");

        // Then
        text.Should().Contain("---\nid: SPEC031\n---\n\nThe later page.\n").And.NotContain("The earlier page.");
        text.Should().Contain(violation.ToString());
    }

    [Fact]
    public void FindingsUnderTwoRules_WhenMapped_ShouldGroupEachUnderItsRuleAndCountEachRuleAndTheTotal()
    {
        // Given
        SpechtReport report = new SpechtReportFixture().WithViolations(
            new SpechtViolationFixture().WithRuleId("SPEC031").WithFile("a/spec.md").WithMessage("first of SPEC031"),
            new SpechtViolationFixture().WithRuleId("SPEC002").WithFile("b/spec.md").WithMessage("only one of SPEC002"),
            new SpechtViolationFixture().WithRuleId("SPEC031").WithFile("c/spec.md").WithMessage("second of SPEC031"));
        var pages = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["SPEC031"] = "---\nid: SPEC031\n---\n\nThe page of SPEC031.\n",
            ["SPEC002"] = "---\nid: SPEC002\n---\n\nThe page of SPEC002.\n",
        };
        SchemaVersion version = new SchemaVersionFixture().WithRulePages(pages);
        var mapper = new OnboardingReportMapper(new SchemaVersions([version]));

        // When
        var onboarding = mapper.Map(report);

        // Then
        onboarding.Total.Should().Be(3);
        var lines = onboarding.TerminalLines().ToList();
        lines.Should().Contain("SPEC031: 2").And.Contain("SPEC002: 1").And.Contain("total: 3");
        var text = string.Join('\n', lines).ReplaceLineEndings("\n");
        var starts = pages.ToDictionary(static page => page.Key, page => text.IndexOf(page.Value, StringComparison.Ordinal), StringComparer.Ordinal);
        starts.Values.Should().NotContain(-1);
        foreach (var violation in report.Violations)
        {
            var start = starts[violation.RuleId];
            var end = starts.Values.Where(other => other > start).DefaultIfEmpty(text.Length).Min();
            text.IndexOf(violation.ToString(), start, StringComparison.Ordinal).Should().BeInRange(start, end - 1,
                $"{violation} is under {violation.RuleId}'s definition and before the next rule's");
        }
    }

    [Fact]
    public void AReportWithNoFindings_WhenMapped_ShouldSayNoFindingsWereReportedAndGiveATotalOfZero()
    {
        // Given
        SpechtReport report = new SpechtReportFixture();
        SchemaVersion version = new SchemaVersionFixture();
        var mapper = new OnboardingReportMapper(new SchemaVersions([version]));

        // When
        var onboarding = mapper.Map(report);

        // Then
        onboarding.Total.Should().Be(0);
        onboarding.TerminalLines().Should().Contain("no findings were reported").And.Contain("total: 0");
    }
}

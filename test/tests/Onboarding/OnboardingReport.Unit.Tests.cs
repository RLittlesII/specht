using AwesomeAssertions;
using Markdig;
using Markdig.Syntax;
using Specht.Evaluation;
using Specht.Model;
using Specht.Tests.Shared;
using Specht.Tool.Features.Onboarding;
using Specht.Versioning;

namespace Specht.Tests.Onboarding;

/// <summary>
/// The Markdown file an onboarding report renders (<c>0001-F15</c> B-003; C-1), over a report <see cref="OnboardingReportMapper"/>
/// makes from a catalog built in memory: read as Markdown, the file's findings are blocks that hold findings and nothing
/// else, and they are the lines the terminal prints for the same report, in the same order, whatever the rule's page holds.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class OnboardingReportUnitTests
{
    [Theory]
    [ClassData(typeof(OnboardingMarkdownPages))]
    public void FindingsUnderTwoRules_WhenRenderedAsMarkdown_ShouldHoldInBlocksOfTheirOwnTheFindingLinesTheTerminalPrints(string because, string page)
    {
        // Given
        SpechtReport report = new SpechtReportFixture().WithViolations(
            new SpechtViolationFixture().WithRuleId("SPEC031").WithFile("a/spec.md").WithLine(3).WithIdentifier("B-002")
                .WithMessage("claim B-002 has no traceability row in `§ 9`"),
            new SpechtViolationFixture().WithRuleId("SPEC002").WithSeverity(SpechtSeverity.Warning).WithFile("b/spec.md").WithLine(0)
                .WithIdentifier(null).WithMessage("only one of SPEC002"),
            new SpechtViolationFixture().WithRuleId("SPEC031").WithFile("c/spec.md").WithLine(7).WithIdentifier("C-1")
                .WithMessage("second of SPEC031 [not an identifier]"));
        SchemaVersion version = new SchemaVersionFixture().WithRulePages(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["SPEC031"] = page,
            ["SPEC002"] = "---\nid: SPEC002\n---\n\n# SPEC002\n\nThe page of SPEC002.\n",
        });
        var onboarding = new OnboardingReportMapper(new SchemaVersions([version])).Map(report);
        var findings = report.Violations.Select(static violation => violation.ToString()).ToList();
        var printed = onboarding.TerminalLines().Where(findings.Contains).ToList();

        // When
        var markdown = onboarding.Markdown();

        // Then
        var blocks = Markdown.Parse(markdown).Descendants<FencedCodeBlock>()
            .Select(static block => block.Lines.ToString().ReplaceLineEndings("\n").Split('\n'))
            .Where(lines => lines.Any(findings.Contains))
            .ToList();
        blocks.Should().AllSatisfy(lines => lines.Should().OnlyContain(line => findings.Contains(line), because));
        blocks.SelectMany(static lines => lines).Should().Equal(printed, because);
        printed.Should().BeEquivalentTo(findings);
    }
}

namespace Specht.Tests.Onboarding;

/// <summary>
/// Rule pages an onboarding report's Markdown file holds beside the findings (<c>0001-F15</c> B-003): a plain page, one that
/// holds its own fenced example, one that holds a four-backtick fence, and one that does not end with a newline. Each is a
/// page whose text could end the block it sits in early, or never, and carry the findings out of their own block.
/// </summary>
public sealed class OnboardingMarkdownPages : TheoryData<string, string>
{
    public OnboardingMarkdownPages()
    {
        Add("a plain page", "---\nid: SPEC031\n---\n\n# SPEC031\n\nThe page of SPEC031.\n");
        Add("a page holding its own fenced example", "---\nid: SPEC031\n---\n\n# SPEC031\n\n```text\nan example line\n```\n");
        Add("a page holding a four-backtick fence", "---\nid: SPEC031\n---\n\n````markdown\n```text\nan example line\n```\n````\n");
        Add("a page that does not end with a newline", "---\nid: SPEC031\n---\n\n# SPEC031\n\nThe page of SPEC031.");
    }
}

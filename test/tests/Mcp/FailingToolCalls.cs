using Specht.Acceptance;

namespace Specht.Tests.Mcp;

/// <summary>
/// Each tool of rule text, the rule list, the manifest, the tree's facts and claim coverage, the argument its call carries, if any, and
/// that argument's value, the state of the manifest ("removed", "rejected" or "valid") and what the fake writes on standard error for that
/// call.
/// </summary>
public sealed class FailingToolCalls : TheoryData<string, string?, string?, string, string>
{
    public FailingToolCalls()
    {
        foreach (var tool in new[] { "explain", "rules", "manifest", "facts", "trace" })
        {
            var (argument, value) = tool == "explain" ? ("rule", AcceptanceTool.FakeTools.KnownRule) : ((string?) null, (string?) null);
            Add(tool, argument, value, "removed", AcceptanceTool.FakeTools.MissingManifestMessage);
            Add(tool, argument, value, "rejected", AcceptanceTool.FakeTools.RejectedManifestMessage);
        }

        Add(
            "explain",
            "rule",
            AcceptanceTool.FakeTools.UnknownRule,
            "valid",
            AcceptanceTool.FakeTools.UnknownRuleMessage(AcceptanceTool.FakeTools.UnknownRule));
        Add(
            "facts",
            "path",
            AcceptanceTool.FakeTools.UnknownPath,
            "valid",
            AcceptanceTool.FakeTools.NoSpecificationMessage(AcceptanceTool.FakeTools.UnknownPath));
    }
}

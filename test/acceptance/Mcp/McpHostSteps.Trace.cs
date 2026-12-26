using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Mcp;

/// <summary>The steps of Reading through MCP (0132-F4) that item 0515 delivers: claim coverage through the tool <c>trace</c> (B-007).</summary>
public sealed partial class McpHostSteps
{
    [When("claim coverage is asked for")]
    public void WhenClaimCoverageIsAskedFor() => Ask("trace", null, "trace", "--json");

    [Then("the answer is exactly what the trace prints as JSON for the same repository")]
    public void ThenTheAnswerIsTheTrace() =>
        AcceptanceTool.McpTextBlocks(_answers.Single()).Should().Equal(AcceptanceTool.FakeTools.TraceOutput(AcceptanceTool.FakeTools.Pinned, Tree.Root));
}

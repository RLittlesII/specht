using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Mcp;

/// <summary>
/// The steps of Reading through MCP (0132-F4) that item 0514 delivers: the tree's facts through the tool <c>facts</c> (B-006), given a
/// path (B-010) and given one that selects nothing (B-012).
/// </summary>
public sealed partial class McpHostSteps
{
    [Given("a path that selects no specification")]
    public void GivenAPathThatSelectsNoSpecification() => _expectedExit = 4;

    [When("the tree's facts are asked for")]
    public void WhenTheTreesFactsAreAskedFor() => Ask("facts", null, "facts", "--json");

    [When("the tree's facts is asked for with a specification's path")]
    public void WhenTheTreesFactsAreAskedForWithAPath()
    {
        FactsOf(AcceptanceTool.FakeTools.KnownSpecification);
        _expected = () => AcceptanceTool.FakeTools.FactsOutput(
            AcceptanceTool.FakeTools.Pinned,
            Tree.Root,
            AcceptanceTool.FakeTools.KnownSpecification);
    }

    [When("that path's facts is asked for")]
    public void WhenThatPathsFactsAreAskedFor() => FactsOf(AcceptanceTool.FakeTools.UnknownPath);

    [Then("the answer is exactly what the facts command prints as JSON for the same repository")]
    public void ThenTheAnswerIsTheFacts() =>
        AcceptanceTool.McpTextBlocks(_answers.Single()).Should().Equal(AcceptanceTool.FakeTools.FactsOutput(AcceptanceTool.FakeTools.Pinned, Tree.Root));

    private void FactsOf(string path) => Ask("facts", new JsonObject { ["path"] = path }, "facts", path, "--json");
}

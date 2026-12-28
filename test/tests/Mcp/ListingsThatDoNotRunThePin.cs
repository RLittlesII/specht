namespace Specht.Tests.Mcp;

/// <summary>A listing with the pin under which no pinned <c>specht</c> runs: what it shows and its text.</summary>
public sealed class ListingsThatDoNotRunThePin : TheoryData<string, string>
{
    public ListingsThatDoNotRunThePin()
    {
        Add("another package with the command, before the pin", new ToolListingFixture().WithTool("other.tool", "9.9.9", "specht").WithPin());
        Add("another package with the command, after the pin", new ToolListingFixture().WithPin().WithTool("other.tool", "9.9.9", "specht"));
        Add(
            "another package with the command among others",
            new ToolListingFixture().WithPin().WithTool("other.tool", "9.9.9", "first, specht, last"));
        Add(
            "another package with the command after a name with two spaces",
            new ToolListingFixture().WithPin().WithTool("other.tool", "9.9.9", "a  b, specht"));
        Add("another package with the command in other case", new ToolListingFixture().WithPin().WithTool("other.tool", "9.9.9", "SPECHT"));
        Add("the pin without the command", new ToolListingFixture().WithPin(commands: "foo"));
        Add(
            "the pin without the command and another package with it",
            new ToolListingFixture().WithPin(commands: "foo").WithTool("other.tool", "9.9.9", "specht"));
        Add("a second row of the pin", new ToolListingFixture().WithPin("99.0.0").WithPin("0.1.0"));
    }
}

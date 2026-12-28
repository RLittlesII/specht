namespace Specht.Tests.Mcp;

/// <summary>A listing under which the command <c>specht</c> is the pinned package's alone: what it shows and its text.</summary>
public sealed class ListingsThatRunThePin : TheoryData<string, string>
{
    public ListingsThatRunThePin()
    {
        Add("the pin alone", new ToolListingFixture().WithPin());
        Add("the pin with more commands", new ToolListingFixture().WithPin(commands: "first, specht"));
        Add("the pin in other case", new ToolListingFixture().WithTool("Specht.Tool", ScriptedProcessRun.Pin, "Specht"));
        Add("another package with a longer command", new ToolListingFixture().WithTool("other.tool", "9.9.9", "specht-other, my specht").WithPin());
        Add("lines ended as Windows ends them", ((string) new ToolListingFixture().WithPin()).Replace("\n", "\r\n", StringComparison.Ordinal));
    }
}

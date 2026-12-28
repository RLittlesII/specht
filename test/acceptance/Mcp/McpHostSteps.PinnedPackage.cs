using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Mcp;

/// <summary>
/// The steps of the package the command <c>specht</c> resolves to and of the version the pin names (0506: 0132-F3 B-026, B-057 to B-061):
/// local tool manifests under which it is not the pinned package's or that cannot be read, and a pinned program that states a version other than its own.
/// </summary>
public sealed partial class McpHostSteps
{
    [Given("^the repository's local tool manifests (.+)$")]
    public void GivenTheCommandIsNotThePins(string state)
    {
        var pin = new AcceptanceTool.ListedTool(AcceptanceTool.FakeTools.PinnedPackage, AcceptanceTool.FakeTools.PinnedVersion, "specht");
        var other = new AcceptanceTool.ListedTool(AcceptanceTool.FakeTools.OtherPackage, "9.9.9", "specht");
        switch (state)
        {
            case "list another package that supplies the same command, in a manifest nearer than the pinned tool's":
                Fakes().ListTools(Holder, restored: true, pin);
                Fakes().ListTools(Tree.Root, restored: true, other);
                break;
            case "list another package that supplies the same command, before the pinned tool in the same manifest":
                Fakes().ListTools(Tree.Root, restored: true, other, pin);
                break;
            case "list another package that supplies the same command, after the pinned tool in the same manifest":
                Fakes().ListTools(Tree.Root, restored: true, pin, other);
                break;
            case "list the pinned tool without its command":
                Fakes().ListTools(Tree.Root, restored: false, pin with { Command = "unrelated" });
                break;
            case "hold one nearer than the pinned tool's that cannot be read":
                Fakes().ListTools(Holder, restored: true, pin);
                Fakes().BreakManifest(Tree.Root);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state, "No manifests are known by that state.");
        }
    }

    [Given("the repository pins a version that meets the minimum the server requires")]
    public void GivenAPinThatMeetsTheMinimum() => PinStating(AcceptanceTool.FakeTools.PinnedVersion, states: null);

    [Given("the repository pins a version older than the minimum the server requires")]
    public void GivenAPinOlderThanTheMinimum() => PinStating(AcceptanceTool.FakeTools.OldVersion, states: null);

    [Given("the pinned program states a version older than that minimum")]
    public void GivenTheProgramStatesAnOlderVersion() => PinStating(_pinned, AcceptanceTool.FakeTools.OldVersion);

    [Given("the pinned program states a version that meets that minimum")]
    public void GivenTheProgramStatesANewerVersion() => PinStating(_pinned, AcceptanceTool.FakeTools.PinnedVersion);

    [Then("the error says the command is not the pinned package's")]
    public void ThenTheCommandIsNotThePins() => Failure().Should().Contain("not the pinned package's");

    [Then("the error says the manifests cannot be read")]
    public void ThenTheManifestsCannotBeRead() => Failure().Should().Contain("cannot be read");

    [Then("the error names where to read how to pin the tool")]
    public void ThenTheErrorPointsToHowToPin() => Failure().Should().Contain("docs/mcp.md#pin-the-tool");

    [Then("the server has asked the pinned tool for its version once")]
    public void ThenThePinnedToolIsAskedOnce()
    {
        RequireOneVersionCheck();
        Fakes().Runs.Should().OnlyContain(static run => run.Label == AcceptanceTool.FakeTools.Pinned);
    }

    private void PinStating(string version, string? states)
    {
        _pinned = version;
        Fakes().Unrestore();
        Fakes().Pin(Tree.Root, version, restored: true, states);
    }

    private string _pinned = string.Empty;
}

using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Tests.Shared;

namespace Specht.Acceptance.Mcp;

/// <summary>
/// The steps of a call's root argument (0505): the directory it names and its bound, through the tool check (0132-F3 B-042 to B-055), and
/// the argument each tool declares and answers for (0132-F4 B-027, B-028). The repository stands in a folder of its own, which is the
/// directory that holds it. These calls watch the <c>dotnet</c> of the world, so "no tool ran" holds that no .NET command was started.
/// </summary>
public sealed partial class McpHostSteps
{
    [Given("the client starts the server in the directory that holds the repository, naming no root")]
    public void GivenTheServerStartsInTheHolder() => _start = Holder;

    [Given("the client starts the server naming the directory that holds the repository as the server's root")]
    public void GivenTheHolderIsTheServersRoot() => _arguments = ["--root", Holder];

    [Given("the client starts the server naming, as its root, a link to the directory that holds the repository")]
    public void GivenALinkToTheHolderIsTheServersRoot()
    {
        var link = Path.Combine(Path.GetDirectoryName(Holder)!, "holder-link");
        Directory.CreateSymbolicLink(link, Holder);
        _arguments = ["--root", link];
    }

    [Given("that directory holds a link to the repository")]
    public void GivenALinkToTheRepository() => Directory.CreateSymbolicLink(Path.Combine(Holder, RepositoryLink), Tree.Root);

    [Given("the client offers its workspace roots")]
    public void GivenTheClientOffersItsRoots() => _offersRoots = true;

    [Given(@"^(.+) holds a manifest and a restored pin of its own$")]
    public void GivenAnAnswerableDirectory(string outside)
    {
        var directory = Path.GetFullPath(outside.StartsWith("the directory", StringComparison.Ordinal) ? Holder : Sibling);
        RootNamed(outside);
        WriteManifest(directory);
        Fakes().Pin(directory, AcceptanceTool.FakeTools.PinnedVersion, restored: true);
    }

    [Given("the client has called the check tool naming a folder beneath the repository as its root")]
    public void GivenACallNamedAFolderBeneath()
    {
        var beneath = Path.Combine(Tree.Root, "beneath");
        WriteManifest(beneath);
        _session = Fakes().StartSession(_start ?? Tree.Root, _arguments);
        AcceptanceTool.McpTextBlocks(_session.CallTool(_nextId += 10, "check", new JsonObject { ["root"] = "beneath" }))
            .Should()
            .Equal(AcceptanceTool.FakeTools.JsonOutput(AcceptanceTool.FakeTools.Pinned, beneath));
    }

    [Given("a repository beneath the server's root with a violation the check reports")]
    public void GivenARepositoryBeneathTheServersRoot()
    {
        WriteManifest(Path.Combine(Tree.Root, "beneath"));
        AcceptanceTool.FakeTools.WriteSpecifications(Path.Combine(Tree.Root, "beneath"));
    }

    [When("^the client calls the check tool naming (.+) as its root$")]
    public void WhenCheckIsCalledNaming(string root) => CallCheckNaming(RootNamed(root));

    [When("the client calls the check tool naming a root that is not a directory")]
    public void WhenCheckIsCalledNamingNoDirectory() => CallCheckNaming("no-such-directory");

    [When("the client calls the check tool naming no root")]
    public void WhenCheckIsCalledNamingNoRoot() => _answers = [Session().CallTool(_nextId += 10, "check")];

    [When("the verdict is asked for naming that repository as its root")]
    public void WhenTheVerdictIsAskedForNamingARoot() => Ask("check", new JsonObject { ["root"] = "beneath" }, "--json");

    [When("the server lists what the verdict can be asked for with, leaving out the root argument")]
    public void WhenTheVerdictsOtherArgumentsAreListed()
    {
        WhenTheToolsAreListed();
        Tool("check")["inputSchema"]!["properties"]!.AsObject().Remove("root").Should().BeTrue();
    }

    [Then("no tool ran")]
    public void ThenNoProgramRan()
    {
        Fakes().Runs.Should().BeEmpty();
        Fakes().DotnetRuns.Should().BeEmpty();
    }

    [Then("the error names the root argument")]
    public void ThenTheRootArgumentIsNamed() => Failure().Should().Contain("root argument");

    [Then("the error says the root argument must name the server's root or a folder beneath it")]
    public void ThenTheBoundIsNamed() => Failure().Should().Contain("must name").And.Contain("session root").And.Contain("beneath");

    [Then("the error does not repeat the root it was given")]
    public void ThenTheRootIsNotRepeated() => Failure().Should().NotContain(_namedRoot).And.NotContain(Holder);

    [Then("nothing the server wrote names a full path")]
    public void ThenNoFullPathIsWritten()
    {
        ThenTheAnswerIsForTheRepository();
        (_result.Stdout + _result.Stderr).Should().NotContain(Holder);
    }

    [Then("the server has not asked the client for its roots")]
    public void ThenTheRootsAreNotAskedFor()
    {
        ThenTheAnswerIsForTheRepository();
        AcceptanceTool.McpMessages(_result.Stdout).Should().NotContain(static message => message.ContainsKey("method"));
    }

    [Then("each tool that runs the tool takes an optional argument naming the root")]
    public void ThenEachToolTakesARoot() =>
        Names().Should().NotBeEmpty().And.AllSatisfy(name =>
        {
            var schema = Tool(name)["inputSchema"]!.AsObject();
            (schema["properties"] as JsonObject ?? []).Select(static property => property.Key).Should().Contain("root", name);
            (schema["required"] as JsonArray ?? []).Select(static required => required!.GetValue<string>()).Should().NotContain("root", name);
        });

    [Then("the answer is exactly what the check writes as its JSON report for that repository")]
    public void ThenTheAnswerIsTheNamedRepositorysReport()
    {
        var report = AcceptanceTool.FakeTools.JsonOutput(AcceptanceTool.FakeTools.Pinned, Path.Combine(Tree.Root, "beneath"));
        report.Should().Contain(AcceptanceTool.FakeTools.Violation);
        AcceptanceTool.McpTextBlocks(_answers.Single()).Should().Equal(report);
    }

    private string Holder => Path.GetDirectoryName(Tree.Root)!;

    private string Sibling => Tree.Root + "-other";

    private static void WriteManifest(string directory)
    {
        var path = Path.Combine(directory, SpechtTree.ManifestPath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, $"{{\"schemaVersion\":\"of {Path.GetFileName(directory)}\"}}\n");
    }

    private static JsonObject CallOfferingRoots(AcceptanceTool.McpSession session, JsonObject arguments)
    {
        var opening = JsonNode.Parse(AcceptanceTool.McpInitialize(1, "2025-11-25"))!.AsObject();
        opening["params"]!["capabilities"]!["roots"] = new JsonObject { ["listChanged"] = true };
        session.Exchange(opening.ToJsonString()).Should().NotBeNull();
        session.Exchange(AcceptanceTool.McpInitialized());
        var call = JsonNode.Parse(AcceptanceTool.McpSessionRequest(10, "tools/call"))!.AsObject();
        call["params"] = new JsonObject { ["name"] = "check", ["arguments"] = arguments };

        return JsonNode.Parse(session.Exchange(call.ToJsonString()) ?? "null")?.AsObject()
            ?? throw new Xunit.Sdk.XunitException("The host answered the call with nothing.");
    }

    private void CallCheckNaming(string root)
    {
        _namedRoot = root;
        Fakes().WatchDotnet("1");
        using var session = Fakes().StartSession(_start ?? _elsewhere?.Root ?? Tree.Root, _arguments);
        var arguments = new JsonObject { ["root"] = root };
        _answers = [_offersRoots ? CallOfferingRoots(session, arguments) : session.CallTool(10, "check", arguments)];
        _result = session.Close();
    }

    private string RootNamed(string root)
    {
        switch (root)
        {
            case "the repository" or "the repository's folder name":
                return Path.GetFileName(Tree.Root);
            case "the repository's full path":
                return Tree.Root;
            case "the link":
                return RepositoryLink;
            case "the directory that holds the repository, by a relative path":
                return "..";
            case "a link in the repository to a sibling of the repository":
                Directory.CreateDirectory(Sibling);
                var link = Path.Combine(Tree.Root, "escape");
                if (!Directory.Exists(link))
                {
                    Directory.CreateSymbolicLink(link, Sibling);
                }

                return "escape";
            case "a sibling of the repository" or "a sibling of the repository, by a relative path":
                Directory.CreateDirectory(Sibling);
                return "../" + Path.GetFileName(Sibling);
            case "a sibling of the repository whose name begins with the repository's, by its full path"
                or "a sibling of the repository, by its full path"
                or "a sibling of the repository by its full path":
                Directory.CreateDirectory(Sibling);
                return Sibling;
            default:
                throw new ArgumentOutOfRangeException(nameof(root), root, "No root is known by that name.");
        }
    }

    private const string RepositoryLink = "repository-link";

    private string? _start;
    private bool _offersRoots;
    private string _namedRoot = string.Empty;
}

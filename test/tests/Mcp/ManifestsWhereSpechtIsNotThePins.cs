namespace Specht.Tests.Mcp;

/// <summary>
/// Local tool manifests under which the command <c>specht</c> of <c>outer/middle/inner</c> is not the pinned package's, or that cannot be
/// read: what they show, then each file as the end of its path and its content.
/// </summary>
public sealed class ManifestsWhereSpechtIsNotThePins : TheoryData<string, string[]>
{
    public ManifestsWhereSpechtIsNotThePins()
    {
        Add("no manifest", []);
        Add("a manifest that names no tools", ["inner/.config/dotnet-tools.json", "{\"version\":1}"]);
        Add("no entry for the pin or the command", ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithOther("foo")]);
        Add(
            "another package with the command before the pin in the same file",
            ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithOther("specht").WithPin()]);
        Add(
            "another package with the command, listed nearer with another command",
            [
                "inner/.config/dotnet-tools.json", new ToolManifestFixture().WithTool("other.tool", "1.0.0", "foo"),
                "middle/.config/dotnet-tools.json", new ToolManifestFixture().WithOther("specht"),
                "outer/.config/dotnet-tools.json", new ToolManifestFixture().WithPin(),
            ]);
        Add(
            "another package with the command, listed in the first file of the folder with another command",
            [
                "inner/.config/dotnet-tools.json", new ToolManifestFixture().WithTool("other.tool", "1.0.0", "foo"),
                "inner/dotnet-tools.json", new ToolManifestFixture().WithOther("specht"),
                "outer/.config/dotnet-tools.json", new ToolManifestFixture().WithPin(),
            ]);
        Add("the pin without the command", ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin("specht.tool", "foo")]);
        foreach (var (shown, nearer) in new (string Shown, string Nearer)[]
        {
            ("another package with the command in a nearer manifest", new ToolManifestFixture().WithOther("specht")),
            ("another package with the command in capital letters", new ToolManifestFixture().WithOther("SPECHT")),
            ("another package with the command among several", new ToolManifestFixture().WithOther("foo", "specht")),
            ("the pin without the command, before one that has it", new ToolManifestFixture().WithPin("specht.tool", "foo")),
            ("the pin in capital letters without the command", new ToolManifestFixture().WithPin("SPECHT.TOOL", "foo")),
            ("the pin above a manifest that ends the lookup", new ToolManifestFixture().WithOther("foo").WithIsRoot()),
            ("a manifest that names no tools and ends the lookup", "{\"version\":1,\"isRoot\":true}"),
            ("the pin with no version", "{\"tools\":{\"specht.tool\":{\"commands\":[\"specht\"]}}}"),
            ("the pin whose version is a number", "{\"tools\":{\"specht.tool\":{\"version\":98,\"commands\":[\"specht\"]}}}"),
            (
                "the pin's commands twice, the last ones without the command",
                "{\"tools\":{\"specht.tool\":{\"version\":\"98.76.54\",\"commands\":[\"specht\"],\"commands\":[\"foo\"]}}}"),
            ("a nearer manifest that cannot be read", ScriptedManifestFiles.Unreadable),
            ("a nearer manifest that may not be read", ScriptedManifestFiles.Forbidden),
            ("a nearer manifest that is empty", string.Empty),
            ("a nearer manifest that ends early", "{\"version\":1,\"tools\":{"),
            ("a nearer manifest that is a list", "[]"),
            ("a nearer manifest whose tools are a list", "{\"version\":1,\"tools\":[]}"),
            ("a nearer manifest whose entry is a text", "{\"version\":1,\"tools\":{\"other.tool\":\"9.9.9\"}}"),
            ("a nearer manifest whose commands are a text", "{\"version\":1,\"tools\":{\"other.tool\":{\"commands\":\"specht\"}}}"),
            ("a nearer manifest whose command is a number", "{\"version\":1,\"tools\":{\"other.tool\":{\"commands\":[1]}}}"),
        })
        {
            Add(shown, ["inner/.config/dotnet-tools.json", nearer, "outer/.config/dotnet-tools.json", new ToolManifestFixture().WithPin()]);
        }
    }
}

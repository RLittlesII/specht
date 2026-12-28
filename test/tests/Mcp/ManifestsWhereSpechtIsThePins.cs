namespace Specht.Tests.Mcp;

/// <summary>
/// Local tool manifests under which the command <c>specht</c> of <c>outer/middle/inner</c> is the pinned package's: what they show, then
/// each file as the end of its path and its content.
/// </summary>
public sealed class ManifestsWhereSpechtIsThePins : TheoryData<string, string[]>
{
    public ManifestsWhereSpechtIsThePins()
    {
        Add("the pin alone", ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin()]);
        Add("the pin alone, under the second file name", ["inner/dotnet-tools.json", new ToolManifestFixture().WithPin()]);
        Add("the pin alone, two folders above", ["outer/.config/dotnet-tools.json", new ToolManifestFixture().WithPin()]);
        Add("the pin in capital letters", ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin("Specht.Tool", "SPECHT")]);
        Add("the pin with several commands", ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin("specht.tool", "foo", "specht")]);
        Add(
            "the pin of a nearer manifest before one of another version",
            [
                "inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin(),
                "outer/.config/dotnet-tools.json", new ToolManifestFixture().WithTool("specht.tool", "0.0.1", "specht"),
            ]);
        Add(
            "a nearer manifest that names no tools",
            ["inner/.config/dotnet-tools.json", "{\"version\":1}", "outer/.config/dotnet-tools.json", new ToolManifestFixture().WithPin()]);
        Add(
            "the pin's version and commands twice, the last ones its own",
            [
                "inner/.config/dotnet-tools.json",
                "{\"tools\":{\"specht.tool\":{\"version\":\"0.0.1\",\"version\":\"98.76.54\",\"commands\":[\"foo\"],\"commands\":[\"specht\"]}}}",
            ]);
        Add(
            "the tools twice, the last ones with the pin",
            [
                "inner/.config/dotnet-tools.json",
                "{\"tools\":{\"other.tool\":{\"version\":\"9.9.9\",\"commands\":[\"specht\"]}},"
                + "\"tools\":{\"specht.tool\":{\"version\":\"98.76.54\",\"commands\":[\"specht\"]}}}",
            ]);
        Add(
            "another package with another command in a nearer manifest",
            [
                "inner/.config/dotnet-tools.json", new ToolManifestFixture().WithOther("foo"),
                "outer/.config/dotnet-tools.json", new ToolManifestFixture().WithPin(),
            ]);
        Add(
            "another package with another command before the pin in the same file",
            ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithOther("foo").WithPin()]);
        Add(
            "another package with the command after the pin in the same file",
            ["inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin().WithOther("specht")]);
        Add(
            "another package with the command in a manifest above the pin's",
            [
                "inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin(),
                "outer/.config/dotnet-tools.json", new ToolManifestFixture().WithOther("specht"),
            ]);
        Add(
            "another package with the command under the second file name of the pin's folder",
            [
                "inner/dotnet-tools.json", new ToolManifestFixture().WithOther("specht"),
                "inner/.config/dotnet-tools.json", new ToolManifestFixture().WithPin(),
            ]);
    }
}

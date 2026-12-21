using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Reqnroll;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;
using Specht.Acceptance.Documentation;
using Specht.Analysis.TestEvidence;

namespace Specht.Acceptance.TestEvidence;

/// <summary>The compilation export's bindings of a named type and of its properties, fields and events (0201-F3 B-038, B-039).</summary>
[Binding]
public sealed class CompilationExportSteps
{
    [Given("a production class whose declaration documents that it implements a claim")]
    public void GivenImplementingClass()
    {
        _source = "namespace Production\n{\n    " + Implements + "\n    public class Reader { }\n}";
        _symbolId = "T:Production.Reader";
    }

    [Given("^a production (property|field|event) whose declaration documents that it implements a claim$")]
    public void GivenImplementingMember(string member)
    {
        var (declaration, symbolId) = member switch
        {
            "property" => ("public int Count { get; set; }", "P:Production.Reader.Count"),
            "field" => ("public int Count;", "F:Production.Reader.Count"),
            _ => ("public event System.EventHandler Changed;", "E:Production.Reader.Changed"),
        };
        _source = "namespace Production\n{\n    public class Reader\n    {\n        " + Implements + "\n        "
            + declaration + "\n    }\n}";
        _symbolId = symbolId;
    }

    [When("its compilation export is generated")]
    public async Task WhenExportGenerated()
    {
        var builder = GeneratorTestContextBuilder.Create().WithGenerator<TestEvidenceCompilationExporter>()
            .WithDiagnosticSeverity(null)
            .AddSource(Path.Combine(AcceptanceTestEvidence.Root, "src", "Production", "Reader.cs"), _source!)
            .AddGlobalOption("build_property.SpechtRoot", AcceptanceTestEvidence.Root)
            .AddGlobalOption("build_property.SpechtProjectPath", "src/Production/Production.csproj")
            .AddGlobalOption("build_property.TargetFramework", "net10.0")
            .AddGlobalOption("build_property.Configuration", "Debug");
        foreach (var (kind, path, text) in Inputs)
        {
            builder = builder.AddAdditionalText(path, text)
                .AddOption(path, "build_metadata.AdditionalFiles.SpechtInputKind", kind)
                .AddOption(path, "build_metadata.AdditionalFiles.SpechtRelativePath", path);
        }

        var result = await builder.GenerateAsync(CancellationToken.None);
        var literal = result.Results[typeof(TestEvidenceCompilationExporter)].SyntaxTrees.Should().ContainSingle().Subject
            .GetRoot(CancellationToken.None).DescendantNodes().OfType<LiteralExpressionSyntax>().Single();
        _export = JsonNode.Parse(literal.Token.ValueText);
    }

    [Then("the export carries that implementation binding with the class's identity and repository-relative location")]
    [Then("the export carries that implementation binding with the member's identity and repository-relative location")]
    public void ThenBindingExported()
    {
        var binding = _export!["bindings"]!.AsArray().Should().ContainSingle(item =>
            item!["symbolId"]!.GetValue<string>() == _symbolId).Subject!;
        binding["role"]!.GetValue<string>().Should().Be("implements");
        binding["attributes"]!["claim"]!.GetValue<string>().Should().Be("B-001");
        binding["location"]!["path"]!.GetValue<string>().Should().Be("src/Production/Reader.cs");
    }

    private const string Implements = "/// <implements feature=\"F1\" claim=\"B-001\" />";

    private static readonly (string Kind, string Path, string Text)[] Inputs =
    [
        ("configuration", "config/consumer.json", """
            {"schemaVersion":"0.1.0","identifiers":{"feature":"^F[0-9]+$","claim":"^B-[0-9]{3}$"},
             "claimsSection":"3. Acceptance Criteria","markers":{},"codeAnalysis":{
              "mappings":{"/schemaVersion":"/schemaVersion","/identifiers":"/identifiers","/claimsSection":"/claimsSection",
                "/policy":"/codeAnalysis","/markers":"/markers"},
              "projects":[{"path":"src/Production/Production.csproj","targetFrameworks":["net10.0"]}],"features":[{"feature":"F1"}]}}
            """),
        ("feature", "src/Production/.spec/README.md", "---\nid: F1\nspec_status: draft\n---\n## 3. Acceptance Criteria\n"
            + "| ID | Claim | Source | Status |\n| --- | --- | --- | --- |\n| B-001 | Synthetic | agreement | Active |\n"),
        ("schema:feature", "contracts/feature.json", "{\"type\":\"object\"}"),
    ];

    private string? _source;
    private string? _symbolId;
    private JsonNode? _export;
}

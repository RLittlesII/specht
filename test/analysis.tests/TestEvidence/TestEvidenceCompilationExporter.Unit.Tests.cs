using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;
using Specht.Analysis.Policy;
using Specht.Analysis.TestEvidence;
using Specht.Analysis.Tests.Policy;

namespace Specht.Analysis.Tests.TestEvidence;

/// <summary>The compiler export's method locations, required-case scope and absent catalogue (0201-F3 B-012, B-025; decision 0010), the bindings of a named type and of its properties, fields and events, without a valid spec default (0201-F3 B-038, B-039), and none from an unconfigured manifest (0201-F6 B-052).</summary>
[Trait("Tier", "Unit")]
public sealed class TestEvidenceCompilationExporterUnitTests
{
    [Fact]
    public async Task AMethodLinkedFromOutsideItsProjectDirectory_WhenExported_ShouldCarryThatFilesRepositoryRelativePath()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;

        // When
        var export = await Export(inputs);

        // Then
        export["methods"]!.AsArray().Single(static item => item!["symbolId"]!.GetValue<string>() == "M:Shared.LinkedCases.Fact")!
            ["location"]!["path"]!.GetValue<string>().Should().Be("shared/LinkedCases.cs");
    }

    [Fact]
    public async Task ProjectsDeclaringDifferentRequiredCaseScopes_WhenExported_ShouldCarryTheCompilingProjectsExpression()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["codeAnalysis"]!["projects"] = JsonNode.Parse("""
            [{"path":"other/other.csproj","targetFrameworks":["net10.0"],"requiredCaseScope":"@visual"},
             {"path":"test/tests.csproj","targetFrameworks":["net10.0"],"requiredCaseScope":"not @visual"}]
            """);
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var export = await Export(inputs);

        // Then
        export["requiredCaseScope"]!.GetValue<string>().Should().Be("not @visual");
    }

    [Theory]
    [ClassData(typeof(ClaimSourceInputs))]
    public async Task ClaimInputFromEitherSource_WhenExported_ShouldCarryNoCatalogMember(List<AnalysisInput> inputs)
    {
        // Given

        // When
        var export = await Export(inputs);

        // Then
        export.AsObject().ContainsKey("catalog").Should().BeFalse();
    }

    [Fact]
    public async Task AManifestWithNoCodeAnalysisKey_WhenExported_ShouldWriteNoTestEvidenceExport()
    {
        // Given
        var builder = GeneratorTestContextBuilder.Create().WithGenerator<TestEvidenceCompilationExporter>()
            .WithDiagnosticSeverity(null)
            .AddSource("test/Example.cs", "public class Example { public void Run() { } }")
            .AddGlobalOption("build_property.SpechtRoot", Path.GetFullPath("consumer"))
            .AddGlobalOption("build_property.SpechtProjectPath", "test/tests.csproj")
            .AddGlobalOption("build_property.TargetFramework", "net10.0")
            .AddGlobalOption("build_property.Configuration", "Debug");
        foreach (var input in new UnconfiguredAnalysisInputs().Inputs.Where(static input => input.Kind != "source"))
        {
            builder = builder.AddAdditionalText(input.RelativePath, input.Text!)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtInputKind", input.Kind)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtRelativePath", input.RelativePath);
        }

        // When
        var result = await builder.GenerateAsync(TestContext.Current.CancellationToken);

        // Then
        result.Results[typeof(TestEvidenceCompilationExporter)].SyntaxTrees.Should().BeEmpty();
    }

    [Fact]
    public async Task AClassWhoseCommentImplementsAClaim_WhenExported_ShouldCarryTheBindingWithTheTypesSymbolIdAndRepositoryRelativeLocation()
    {
        // Given
        var production = "namespace Production\n{\n    /// <implements feature=\"cap:read\" claim=\"need/7\" />\n"
            + "    public class Reader { }\n}";

        // When
        var export = await Export(new AnalysisInputs().Inputs, production);

        // Then
        var binding = export["bindings"]!.AsArray().Should().ContainSingle(static item =>
            item!["symbolId"]!.GetValue<string>() == "T:Production.Reader").Subject!;
        binding["role"]!.GetValue<string>().Should().Be("implements");
        binding["location"]!["path"]!.GetValue<string>().Should().Be("src/Production/Reader.cs");
    }

    [Theory]
    [ClassData(typeof(ImplementingMemberDeclarations))]
    public async Task AMemberWhoseCommentImplementsAClaim_WhenExported_ShouldCarryTheBindingWithTheMembersSymbolIdAndRepositoryRelativeLocation(
        string declaration, string symbolId)
    {
        // Given
        var production = "namespace Production\n{\n    public class Reader\n    {\n"
            + "        /// <implements feature=\"cap:read\" claim=\"need/7\" />\n        " + declaration + "\n    }\n}";

        // When
        var export = await Export(new AnalysisInputs().Inputs, production);

        // Then
        var binding = export["bindings"]!.AsArray().Should().ContainSingle(item =>
            item!["symbolId"]!.GetValue<string>() == symbolId).Subject!;
        binding["role"]!.GetValue<string>().Should().Be("implements");
        binding["location"]!["path"]!.GetValue<string>().Should().Be("src/Production/Reader.cs");
    }

    [Fact]
    public async Task AClassWithAValidSpecDefault_WhenExported_ShouldCarryNoSpecBindingAndKeepItsMembersBindings()
    {
        // Given
        var production = "namespace Production\n{\n    /// <spec feature=\"cap:read\" />\n    public class Reader\n    {\n"
            + "        /// <implements feature=\"cap:read\" claim=\"need/7\" />\n        public int Count { get; set; }\n    }\n}";

        // When
        var export = await Export(new AnalysisInputs().Inputs, production);

        // Then
        var bindings = export["bindings"]!.AsArray();
        bindings.Should().NotContain(static item => item!["symbolId"]!.GetValue<string>() == "T:Production.Reader");
        bindings.Should().ContainSingle(static item => item!["symbolId"]!.GetValue<string>() == "P:Production.Reader.Count")
            .Subject!["role"]!.GetValue<string>().Should().Be("implements");
    }

    [Fact]
    public async Task AClassWithAMalformedSpecDefault_WhenExported_ShouldCarryItAsShapeInvalid()
    {
        // Given
        var production = "namespace Production\n{\n    /// <spec feature=\"cap:read\" claim=\"need/7\" />\n"
            + "    public class Reader { }\n}";

        // When
        var export = await Export(new AnalysisInputs().Inputs, production);

        // Then
        var binding = export["bindings"]!.AsArray().Should().ContainSingle(static item =>
            item!["symbolId"]!.GetValue<string>() == "T:Production.Reader").Subject!;
        binding["role"]!.GetValue<string>().Should().Be("spec");
        binding["shapeValid"]!.GetValue<bool>().Should().BeFalse();
        binding["status"].Should().BeNull();
        binding["location"]!["path"]!.GetValue<string>().Should().Be("src/Production/Reader.cs");
    }

    private static async Task<JsonNode> Export(IEnumerable<AnalysisInput> inputs, string? production = null)
    {
        var root = Path.GetFullPath("consumer");
        var builder = GeneratorTestContextBuilder.Create().WithGenerator<TestEvidenceCompilationExporter>()
            .WithDiagnosticSeverity(null)
            .AddSource(Path.Combine(root, "shared", "LinkedCases.cs"), "namespace Shared { public class LinkedCases { public void Fact() { } } }")
            .AddGlobalOption("build_property.SpechtRoot", root)
            .AddGlobalOption("build_property.SpechtProjectPath", "test/tests.csproj")
            .AddGlobalOption("build_property.TargetFramework", "net10.0")
            .AddGlobalOption("build_property.Configuration", "Debug");
        if (production is not null)
        {
            builder = builder.AddSource(Path.Combine(root, "src", "Production", "Reader.cs"), production);
        }

        foreach (var input in inputs.Where(static input => input.Kind != "source"))
        {
            builder = builder.AddAdditionalText(input.RelativePath, input.Text!)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtInputKind", input.Kind)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtRelativePath", input.RelativePath);
        }

        var result = await builder.GenerateAsync(TestContext.Current.CancellationToken);
        var literal = result.Results[typeof(TestEvidenceCompilationExporter)].SyntaxTrees.Should().ContainSingle().Subject
            .GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<LiteralExpressionSyntax>().Single();
        return JsonNode.Parse(literal.Token.ValueText)!;
    }
}

using System.Reflection;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;
using Specht.Analysis.Policy;

namespace Specht.Analysis.Tests.Policy;

/// <summary>
/// The unselected-compilation diagnostic, reported by whichever of the package's analyzers owns it (<c>0201-F6</c> B-070 to
/// B-074, § 7 Unselected compilations, decision 0012).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class UnselectedCompilationUnitTests
{
    [Theory]
    [ClassData(typeof(CompilationSelections))]
    public async Task ACompilation_WhenAnalyzed_ShouldReportSpct0015OnceOnlyWhenNoProjectsEntrySelectsIt(
        string project, string framework, bool selected)
    {
        // Given
        var builder = Compilation(project, framework, new AnalysisInputs().Inputs)
            .AddSource("test/First.cs", "public class First { public void Run() { } }")
            .AddSource("test/Second.cs", "public class Second { public void Run() { } }");

        // When
        var diagnostics = Diagnostics(await builder.GenerateAsync(TestContext.Current.CancellationToken));

        // Then
        var unselected = diagnostics.Where(static diagnostic => diagnostic.Id == UnselectedRule).ToArray();
        if (selected)
        {
            unselected.Should().BeEmpty();
            return;
        }

        var diagnostic = unselected.Should().ContainSingle().Subject;
        diagnostic.Location.Should().Be(Location.None);
        diagnostic.GetMessage().Should().Contain(project).And.Contain(framework);
    }

    [Fact]
    public async Task TheUnselectedCompilationRule_WithNoSeverityOverride_ShouldReportAtInformation()
    {
        // Given
        var builder = Compilation("src/other.csproj", "net10.0", new AnalysisInputs().Inputs)
            .AddSource("src/Other.cs", "public class Other { }");

        // When
        var result = await builder.GenerateAsync(TestContext.Current.CancellationToken);

        // Then
        Analyzers().SelectMany(static type => ((DiagnosticAnalyzer) Activator.CreateInstance(type)!).SupportedDiagnostics)
            .Where(static descriptor => descriptor.Id == UnselectedRule).Should().ContainSingle()
            .Which.DefaultSeverity.Should().Be(DiagnosticSeverity.Info);
        Diagnostics(result).Where(static diagnostic => diagnostic.Id == UnselectedRule).Should().ContainSingle()
            .Which.Severity.Should().Be(DiagnosticSeverity.Info);
    }

    [Fact]
    public async Task AnEmptyProjectsArray_WhenAnalyzed_ShouldReportSpct0015AndNoInputFailure()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["codeAnalysis"]!["projects"] = new JsonArray();
        configuration["codeAnalysis"]!["enforcement"] = new JsonArray();
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        var builder = Compilation("test/tests.csproj", "net10.0", inputs).AddSource("test/Read.cs", "public class Read { }");

        // When
        var diagnostics = Diagnostics(await builder.GenerateAsync(TestContext.Current.CancellationToken));

        // Then
        diagnostics.Should().NotContain(static diagnostic => diagnostic.Id == "SPCT0001");
        diagnostics.Where(static diagnostic => diagnostic.Id == UnselectedRule).Should().ContainSingle()
            .Which.GetMessage().Should().Contain("test/tests.csproj").And.Contain("net10.0");
    }

    [Fact]
    public async Task InvalidPolicyAndAnUndeclaredProject_WhenAnalyzed_ShouldReportSpct0001AndNotSpct0015()
    {
        // Given
        var inputs = new AnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["codeAnalysis"]!["enforcement"]![0]!["role"] = "invented";
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };
        var builder = Compilation("src/other.csproj", "net10.0", inputs).AddSource("src/Other.cs", "public class Other { }");

        // When
        var diagnostics = Diagnostics(await builder.GenerateAsync(TestContext.Current.CancellationToken));

        // Then
        diagnostics.Should().Contain(static diagnostic => diagnostic.Id == "SPCT0001");
        diagnostics.Should().NotContain(static diagnostic => diagnostic.Id == UnselectedRule);
    }

    [Theory]
    [ClassData(typeof(BindingCompilations))]
    public async Task AMalformedExplicitBinding_WhenAnalyzed_ShouldReportABindingFindingOnlyInASelectedCompilation(string project, bool selected)
    {
        // Given
        var builder = Compilation(project, "net10.0", new AnalysisInputs().Inputs).AddSource("test/Example.cs",
            "public class Example\n{\n    /// <implements feature=\"cap:read\" claim=\"need/8\" />\n    public void Run() { }\n}");

        // When
        var diagnostics = Diagnostics(await builder.GenerateAsync(TestContext.Current.CancellationToken));

        // Then
        var findings = diagnostics.Where(static diagnostic => diagnostic.Id != UnselectedRule).Select(static diagnostic => diagnostic.Id);
        if (selected)
        {
            findings.Should().Equal("SPCT0004");
        }
        else
        {
            findings.Should().BeEmpty();
        }
    }

    private static GeneratorTestContextBuilder Compilation(string project, string framework, IEnumerable<AnalysisInput> inputs)
    {
        var builder = GeneratorTestContextBuilder.Create().WithDiagnosticSeverity(null)
            .AddGlobalOption("build_property.SpechtProjectPath", project)
            .AddGlobalOption("build_property.TargetFramework", framework);
        foreach (var analyzer in Analyzers())
        {
            builder = builder.WithAnalyzer(analyzer);
        }

        foreach (var input in inputs.Where(static input => input.Kind != "source"))
        {
            builder = builder.AddAdditionalText(input.RelativePath, input.Text!)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtInputKind", input.Kind)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtRelativePath", input.RelativePath);
        }

        return builder;
    }

    private static IEnumerable<Type> Analyzers() => typeof(AnalysisInputAnalyzer).Assembly.GetTypes()
        .Where(static type => !type.IsAbstract && type.GetCustomAttribute<DiagnosticAnalyzerAttribute>() is not null)
        .OrderBy(static type => type.FullName, StringComparer.Ordinal);

    private static Diagnostic[] Diagnostics(GeneratorTestResults result) =>
        result.AnalyzerResults.Values.SelectMany(static analyzer => analyzer.Diagnostics).ToArray();

    private const string UnselectedRule = "SPCT0015";
}

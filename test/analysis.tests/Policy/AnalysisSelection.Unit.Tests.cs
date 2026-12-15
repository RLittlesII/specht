using System.Reflection;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Rocket.Surgery.Extensions.Testing.SourceGenerators;
using Specht.Analysis.Policy;

namespace Specht.Analysis.Tests.Policy;

/// <summary>Analysis selected by the manifest's <c>codeAnalysis</c> key (<c>0201-F6</c> B-050 to B-054, decision 0011).</summary>
[Trait("Tier", "Unit")]
public sealed class AnalysisSelectionUnitTests
{
    [Fact]
    public void AManifestWithNoCodeAnalysisKey_WhenRead_ShouldBeNeitherAvailableNorFailed()
    {
        // Given
        var inputs = new UnconfiguredAnalysisInputs().Inputs;

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeFalse();
        snapshot.Policy.Should().BeNull();
        snapshot.Catalog.Should().BeNull();
    }

    [Fact]
    public async Task AManifestWithNoCodeAnalysisKey_WhenAnalyzed_ShouldReportSpct0014OnceAsInformationAtTheManifest()
    {
        // Given
        var inputs = new UnconfiguredAnalysisInputs().Inputs;

        // When
        var diagnostics = await Analyze(inputs, "public class Example { }", true);

        // Then
        var notice = diagnostics.Where(static diagnostic => diagnostic.Id == "SPCT0014").Should().ContainSingle().Subject;
        notice.Severity.Should().Be(DiagnosticSeverity.Info);
        notice.Location.GetLineSpan().Path.Should().Be(".specht/manifest.json");
        notice.GetMessage().Should().Be("Traceability analysis is not configured because the manifest has no codeAnalysis section.");
        notice.Descriptor.Title.ToString().Should().Be("Traceability analysis is not configured");
        notice.Descriptor.Category.Should().Be("Traceability");
        notice.Descriptor.DefaultSeverity.Should().Be(DiagnosticSeverity.Info);
        notice.Descriptor.IsEnabledByDefault.Should().BeTrue();
        notice.Descriptor.HelpLinkUri.Should().EndWith("/src/codeanalysis/docs/SPCT0014.md");
    }

    [Fact]
    public async Task AManifestWithNoCodeAnalysisKey_WhenAMalformedBindingIsAnalyzed_ShouldReportNoInputFailureAndNoBindingDiagnostic()
    {
        // Given
        var inputs = new UnconfiguredAnalysisInputs().Inputs;

        // When
        var diagnostics = await Analyze(inputs, MalformedBinding, true);

        // Then
        diagnostics.Select(static diagnostic => diagnostic.Id).Where(static id => id is not "SPCT0013" and not "SPCT0014")
            .Should().BeEmpty();
    }

    [Fact]
    public async Task AManifestWithNoCodeAnalysisKeyAndAnExplicitMappingsInput_WhenAMalformedBindingIsAnalyzed_ShouldReportOnlyTheNotice()
    {
        // Given
        var inputs = new UnconfiguredAnalysisInputs().Inputs;
        inputs.Add(new AnalysisInputs().Inputs.Single(static input => input.Kind == "mappings"));

        // When
        var snapshot = new AnalysisInputReader().Read(inputs, TestContext.Current.CancellationToken);
        var diagnostics = await Analyze(inputs, MalformedBinding, true);

        // Then
        snapshot.Failures.Should().BeEmpty();
        snapshot.Available.Should().BeFalse();
        diagnostics.Where(static diagnostic => diagnostic.Id != "SPCT0013").Select(static diagnostic => diagnostic.Id)
            .Should().Equal("SPCT0014");
    }

    [Fact]
    public async Task NoManifestAboveTheProject_WhenAMalformedBindingIsAnalyzed_ShouldReportNoInputFailureNoNoticeAndNoBindingDiagnostic()
    {
        // Given
        var inputs = new List<AnalysisInput>();

        // When
        var diagnostics = await Analyze(inputs, MalformedBinding, false);

        // Then
        diagnostics.Select(static diagnostic => diagnostic.Id).Where(static id => id != "SPCT0013").Should().BeEmpty();
    }

    [Theory]
    [ClassData(typeof(PresentCodeAnalysisValues))]
    public async Task APresentCodeAnalysisKey_WhenEmptyOrInvalid_ShouldReportOnlyAnInputFailureAtTheManifest(string value)
    {
        // Given
        var inputs = new UnconfiguredAnalysisInputs().Inputs;
        var configuration = JsonNode.Parse(inputs[0].Text!)!;
        configuration["codeAnalysis"] = JsonNode.Parse(value);
        inputs[0] = inputs[0] with { Text = configuration.ToJsonString() };

        // When
        var diagnostics = await Analyze(inputs, "public class Example { }", true);

        // Then
        var failure = diagnostics.Where(static diagnostic => diagnostic.Id != "SPCT0013").Should().ContainSingle().Subject;
        failure.Id.Should().Be("SPCT0001");
        failure.Severity.Should().Be(DiagnosticSeverity.Error);
        failure.Location.GetLineSpan().Path.Should().Be(".specht/manifest.json");
    }

    private static async Task<Diagnostic[]> Analyze(IReadOnlyList<AnalysisInput> inputs, string source, bool rootFound)
    {
        var builder = GeneratorTestContextBuilder.Create().WithDiagnosticSeverity(null).AddSource("test/Example.cs", source);
        foreach (var analyzer in typeof(AnalysisInputAnalyzer).Assembly.GetTypes()
                     .Where(static type => type.GetCustomAttribute<DiagnosticAnalyzerAttribute>() is not null))
        {
            builder = builder.WithAnalyzer(analyzer);
        }

        if (rootFound)
        {
            builder = builder.AddGlobalOption("build_property.SpechtProjectPath", "test/tests.csproj")
                .AddGlobalOption("build_property.TargetFramework", "net10.0");
        }

        foreach (var input in inputs.Where(static input => input.Kind != "source"))
        {
            builder = builder.AddAdditionalText(input.RelativePath, input.Text!)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtInputKind", input.Kind)
                .AddOption(input.RelativePath, "build_metadata.AdditionalFiles.SpechtRelativePath", input.RelativePath);
        }

        var result = await builder.GenerateAsync(TestContext.Current.CancellationToken);
        result.InputDiagnostics.Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).Should().BeEmpty();
        return [.. result.AnalyzerResults.Values.SelectMany(static analysis => analysis.Diagnostics)];
    }

    private const string MalformedBinding = "public class Example\n{\n    /// <implements claim=\"need/7\" />\n    public void Run() { }\n}";
}

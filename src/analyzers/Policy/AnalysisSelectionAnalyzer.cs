using System.Collections.Immutable;
using System.Linq;
using System.Resources;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Specht.Analysis.Policy;

/// <summary>Reports a supplied manifest that does not select analysis.</summary>
#pragma warning disable RS1004 // 0201-F2 decision 0003 limits this capability to CSharp declarations.
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AnalysisSelectionAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(NotConfigured);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
#pragma warning disable RSA1007 // Roslyn registration is a method taking an Action, not a delegate invocation.
        context.RegisterCompilationAction(Analyze);
#pragma warning restore RSA1007
    }

    private static void Analyze(CompilationAnalysisContext context)
    {
        var snapshot = new AnalysisInputAdapter().Read(context.Options.AdditionalFiles, context.Options.AnalyzerConfigOptionsProvider,
            context.Compilation.SyntaxTrees, context.CancellationToken);
        if (snapshot.Selection != AnalysisSelection.NotConfigured)
        {
            return;
        }

        var manifest = context.Options.AdditionalFiles.First(file =>
            context.Options.AnalyzerConfigOptionsProvider.GetOptions(file)
                .TryGetValue("build_metadata.AdditionalFiles.SpechtInputKind", out var kind) && kind == "configuration");
        var location = Location.Create(manifest.Path, new TextSpan(0, 0), new LinePositionSpan(new LinePosition(0, 0), new LinePosition(0, 0)));
        context.ReportDiagnostic(Diagnostic.Create(NotConfigured, location));
    }

    private static readonly ResourceManager Resources = new("Specht.Analysis.Policy.AnalysisResources", typeof(AnalysisSelectionAnalyzer).Assembly);
#pragma warning disable RS2008 // The pre-release SPCT registry is 0201-F2 § 7; package release tracking belongs to 0243.
    private static readonly DiagnosticDescriptor NotConfigured = new(
        "SPCT0014", new LocalizableResourceString("SelectionTitle", Resources, typeof(AnalysisSelectionAnalyzer)),
        new LocalizableResourceString("SelectionMessage", Resources, typeof(AnalysisSelectionAnalyzer)), "Traceability", DiagnosticSeverity.Info, true,
        description: new LocalizableResourceString("SelectionDescription", Resources, typeof(AnalysisSelectionAnalyzer)),
        helpLinkUri: "https://github.com/RLittlesII/specht/blob/main/src/codeanalysis/docs/SPCT0014.md",
        customTags: new[] { WellKnownDiagnosticTags.CompilationEnd });
}

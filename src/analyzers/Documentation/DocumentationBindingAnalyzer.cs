using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Specht.Analysis.Bindings;
using Specht.Analysis.Policy;

namespace Specht.Analysis.Documentation;

/// <summary>Checks explicit XML relationships on documentable CSharp declarations.</summary>
#pragma warning disable RS1004 // 0201-F2 decision 0003 selects CSharp declarations.
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DocumentationBindingAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => new DocumentationDiagnostics().Descriptors.Add(UnselectedRule);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
#pragma warning disable RSA1007 // Roslyn registration receives callbacks rather than invoking a delegate.
        context.RegisterCompilationStartAction(start =>
        {
            var snapshot = new AnalysisInputAdapter().Read(start.Options.AdditionalFiles, start.Options.AnalyzerConfigOptionsProvider,
                start.Compilation.SyntaxTrees, start.CancellationToken);
            if (!snapshot.Available)
            {
                return;
            }

            if (Unselected(start.Options, snapshot.Policy!) is { } unselected)
            {
                start.RegisterCompilationEndAction(end => end.ReportDiagnostic(unselected));
            }

            var resolver = new BindingResolver(snapshot.Catalog!, snapshot.Policy!.Bindings);
            var recognized = new DocumentationTestMethods().Read(start.Options, start.Compilation, start.CancellationToken);
            start.RegisterSymbolAction(symbol => Analyze(symbol, snapshot.Policy, resolver, recognized),
                SymbolKind.NamedType, SymbolKind.Method, SymbolKind.Property, SymbolKind.Field, SymbolKind.Event);
        });
#pragma warning restore RSA1007
    }

    private static Diagnostic? Unselected(AnalyzerOptions options, AnalysisPolicy policy)
    {
        var global = options.AnalyzerConfigOptionsProvider.GlobalOptions;
        if (!global.TryGetValue("build_property.SpechtProjectPath", out var project)
            || !global.TryGetValue("build_property.TargetFramework", out var framework))
        {
            return null;
        }

        string path;
        try
        {
            path = new AnalysisPaths().Normalize(project);
        }
        catch (ArgumentException)
        {
            return null;
        }

        return policy.Selects(path, framework) ? null : Diagnostic.Create(UnselectedRule, Location.None, path, framework);
    }

    private static void Analyze(SymbolAnalysisContext context, AnalysisPolicy policy, BindingResolver resolver, TestMethodRecognition recognition)
    {
        if (context.Symbol.IsImplicitlyDeclared || context.Symbol is IMethodSymbol { AssociatedSymbol: not null }
            || context.Symbol.DeclaringSyntaxReferences.Length == 0)
        {
            return;
        }

        var options = context.Options.AnalyzerConfigOptionsProvider;
        if (!options.GlobalOptions.TryGetValue("build_property.SpechtProjectPath", out var project)
            || !options.GlobalOptions.TryGetValue("build_property.TargetFramework", out var framework))
        {
            return;
        }

        var symbolId = context.Symbol.GetDocumentationCommentId() ?? context.Symbol.MetadataName;
        var recognizedTest = recognition.Methods.Contains(symbolId);
        var reference = context.Symbol.DeclaringSyntaxReferences[0];
        if (reference.GetSyntax(context.CancellationToken) is CompilationUnitSyntax or GlobalStatementSyntax)
        {
            return;
        }

        var path = reference.SyntaxTree.FilePath;
        if (options.GetOptions(reference.SyntaxTree).TryGetValue("specht_relative_path", out var relative))
        {
            path = relative;
        }

        try
        {
            if (Path.IsPathRooted(path))
            {
                if (!options.GlobalOptions.TryGetValue("build_property.SpechtRoot", out var root))
                {
                    return;
                }

                var prefix = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;
                var source = Path.GetFullPath(path);
                if (!source.StartsWith(prefix, Path.DirectorySeparatorChar == '\\'
                    ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                {
                    return;
                }

                path = source.Substring(prefix.Length);
            }

            path = new AnalysisPaths().Normalize(path);
        }
        catch (ArgumentException)
        {
            return;
        }

        var generated = path.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".generated.cs", StringComparison.OrdinalIgnoreCase)
            || reference.SyntaxTree.GetRoot(context.CancellationToken).GetLeadingTrivia().ToFullString().Contains("<auto-generated");
        var selection = policy.Select(new AnalysisDeclaration(project, framework, path, Kind(context.Symbol), symbolId,
            generated, recognizedTest));
        if (!selection.ValidateExplicit)
        {
            return;
        }

        var result = new DocumentationBindingReader().Read(context.Symbol, resolver, recognizedTest, context.CancellationToken,
            !recognition.Authoritative);
        var descriptors = new DocumentationDiagnostics().Descriptors;
        foreach (var finding in result.Findings)
        {
            context.ReportDiagnostic(Diagnostic.Create(descriptors.Single(descriptor => descriptor.Id == finding.Id),
                finding.Location, finding.Reference));
        }

        foreach (var role in selection.RequiredRoles.Where(role => !result.Relationships.Any(binding => binding.Role == role)))
        {
            context.ReportDiagnostic(Diagnostic.Create(descriptors.Single(static descriptor => descriptor.Id == "SPCT0007"),
                context.Symbol.Locations.FirstOrDefault() ?? Location.None, symbolId + " requires " + role));
        }
    }

    private static string Kind(ISymbol symbol) => symbol switch
    {
        INamedTypeSymbol { IsRecord: true } => "record",
        INamedTypeSymbol { TypeKind: TypeKind.Class } => "class",
        INamedTypeSymbol { TypeKind: TypeKind.Struct } => "struct",
        INamedTypeSymbol { TypeKind: TypeKind.Interface } => "interface",
        INamedTypeSymbol { TypeKind: TypeKind.Enum } => "enum",
        INamedTypeSymbol { TypeKind: TypeKind.Delegate } => "delegate",
        IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor } => "constructor",
        IMethodSymbol => "method",
        IPropertySymbol { IsIndexer: true } => "indexer",
        IPropertySymbol => "property",
        IFieldSymbol => "field",
        IEventSymbol => "event",
        _ => "method",
    };

#pragma warning disable RS2008 // The diagnostic contract is 0201-F6 § 7 Unselected compilations; the package keeps no release tracking files.
    private static readonly DiagnosticDescriptor UnselectedRule = new("SPCT0015", "Compilation is not selected for analysis",
        "Project '{0}' for target framework '{1}' matches no codeAnalysis projects entry; no binding in this compilation is validated or counted as coverage",
        "Traceability", DiagnosticSeverity.Info, true,
        description: "Only a project and target framework pair a codeAnalysis projects entry declares is analysed; declare the pair to analyse it.",
        helpLinkUri: "https://github.com/RLittlesII/specht/blob/main/src/codeanalysis/docs/SPCT0015.md",
        customTags: new[] { WellKnownDiagnosticTags.CompilationEnd });
}

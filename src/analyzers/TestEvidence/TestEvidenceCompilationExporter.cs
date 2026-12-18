using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Specht.Analysis.Bindings;
using Specht.Analysis.Documentation;
using Specht.Analysis.Policy;

namespace Specht.Analysis.TestEvidence;

[Generator]
public sealed class TestEvidenceCompilationExporter : IIncrementalGenerator
{
    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var inputs = context.CompilationProvider
            .Combine(context.AdditionalTextsProvider.Collect())
            .Combine(context.AnalyzerConfigOptionsProvider);
        context.RegisterSourceOutput(inputs, static (production, input) => Export(production,
            input.Left.Left, input.Left.Right, input.Right));
    }

    private static void Export(SourceProductionContext context, Compilation compilation,
        IReadOnlyList<AdditionalText> additionalFiles, AnalyzerConfigOptionsProvider options)
    {
        if (!options.GlobalOptions.TryGetValue("build_property.SpechtRoot", out var root)
            || !options.GlobalOptions.TryGetValue("build_property.SpechtProjectPath", out var projectPath)
            || !options.GlobalOptions.TryGetValue("build_property.TargetFramework", out var framework)
            || !options.GlobalOptions.TryGetValue("build_property.Configuration", out var configuration))
        {
            return;
        }

        var compilationInputs = new TestEvidenceCompilationInputs();
        root = Path.GetFullPath(root);
        projectPath = compilationInputs.NormalizeRelative(root, Path.GetFullPath(Path.Combine(root, projectPath)));
        if (projectPath is null)
        {
            return;
        }

        var snapshot = new AnalysisInputAdapter().Read(additionalFiles.ToImmutableArray(), options,
            compilation.SyntaxTrees, context.CancellationToken);
        if (!snapshot.Available)
        {
            return;
        }

        var resolver = new BindingResolver(snapshot.Catalog!, snapshot.Policy!.Bindings);
        var methodExporter = new TestEvidenceMethodExporter();
        var bindingExporter = new TestEvidenceBindingExporter();
        var methods = new List<TestEvidenceMethod>();
        var bindings = new List<TestEvidenceBinding>();

        foreach (var type in GetNamespaceTypes(compilation.Assembly.GlobalNamespace))
        {
            foreach (var symbol in type.GetMembers().Where(static member =>
                         member is IPropertySymbol or IFieldSymbol or IEventSymbol).Prepend(type))
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                var declaration = symbol.IsImplicitlyDeclared ? null : symbol.DeclaringSyntaxReferences.FirstOrDefault();
                var symbolPath = declaration is null ? null : compilationInputs.RelativeSourcePath(root, declaration.SyntaxTree, options);
                if (symbolPath is null)
                {
                    continue;
                }

                var symbolAnalysis = new DocumentationBindingReader().Read(symbol, resolver, recognizedTest: false,
                    context.CancellationToken);
                bindings.AddRange(bindingExporter.Export(WithoutValidDefaults(symbolAnalysis), symbolPath));
            }

            foreach (var method in type.GetMembers().OfType<IMethodSymbol>().Where(static method =>
                         method.MethodKind == MethodKind.Ordinary && !method.IsImplicitlyDeclared))
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                var syntax = method.DeclaringSyntaxReferences.FirstOrDefault();
                var relativePath = syntax is null ? null : compilationInputs.RelativeSourcePath(root, syntax.SyntaxTree, options);
                methods.Add(methodExporter.Export(method, relativePath));
                if (relativePath is null)
                {
                    continue;
                }

                var analysis = new DocumentationBindingReader().Read(method, resolver, recognizedTest: true,
                    context.CancellationToken);
                bindings.AddRange(bindingExporter.Export(WithoutValidDefaults(analysis), relativePath));
            }
        }

        var inputs = compilationInputs.Read(root, additionalFiles, compilation.SyntaxTrees, options, context.CancellationToken);
        var fingerprint = new TestEvidenceFingerprint();
        var sourceFingerprint = fingerprint.Source(inputs);
        var policyFingerprint = fingerprint.Policy(inputs);
        var configurationFingerprint = Hash(string.Join("\n", compilation.Options.ToString(),
            string.Join("\n", compilation.References.Select(static reference => reference.Display ?? string.Empty)
                .OrderBy(static name => name, StringComparer.Ordinal))));
        var scope = snapshot.Policy.Projects.FirstOrDefault(project => project.Path == projectPath)?.Scope.Expression;
        var payload = new CompilationEvidence(projectPath, framework, configuration, null,
            configurationFingerprint, sourceFingerprint, policyFingerprint, methods, bindings, inputs, scope);
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        var source = "// Generated by Specht.CodeAnalysis.\nnamespace Specht.Generated { "
            + "internal static class TestEvidenceCompilationExport { internal const string Json = "
            + Microsoft.CodeAnalysis.CSharp.SymbolDisplay.FormatLiteral(json, quote: true) + "; } }";
        context.AddSource("Specht.TestEvidence.CompilationExport.g.cs", source);
    }

    private static DocumentationAnalysis WithoutValidDefaults(DocumentationAnalysis analysis) => analysis with
    {
        Elements = analysis.Elements.Where(static element => element.Role != "spec" || !element.ShapeValid).ToArray(),
    };

    private static string Hash(string value)
    {
        using var sha = SHA256.Create();
        return Hex(sha.ComputeHash(Encoding.UTF8.GetBytes(value)));
    }

    private static string Hex(byte[] bytes) => string.Concat(bytes.Select(static value => value.ToString("x2")));

    private static IEnumerable<INamedTypeSymbol> GetNamespaceTypes(INamespaceSymbol root)
    {
        foreach (var member in root.GetMembers())
        {
            if (member is INamespaceSymbol child)
            {
                foreach (var type in GetNamespaceTypes(child))
                {
                    yield return type;
                }
            }
            else if (member is INamedTypeSymbol type)
            {
                yield return type;
                foreach (var nested in GetNestedTypes(type))
                {
                    yield return nested;
                }
            }
        }
    }

    private static IEnumerable<INamedTypeSymbol> GetNestedTypes(INamedTypeSymbol type)
    {
        foreach (var nested in type.GetTypeMembers())
        {
            yield return nested;
            foreach (var child in GetNestedTypes(nested))
            {
                yield return child;
            }
        }
    }

    private sealed record CompilationEvidence(string ProjectPath, string TargetFramework, string ConfigurationName,
        string? AssemblyPath, string ConfigurationFingerprint, string SourceFingerprint, string PolicyFingerprint,
        IReadOnlyList<TestEvidenceMethod> Methods, IReadOnlyList<TestEvidenceBinding> Bindings,
        IReadOnlyList<TestEvidenceInput> Inputs, string? RequiredCaseScope);
}

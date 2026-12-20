using System.IO.Abstractions.TestingHelpers;
using System.Text.Json.Nodes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Specht.TestEvidence.Mtp.Tests;

internal sealed class CollectorBaseDirectory
{
    public CollectorBaseDirectory() => FileSystem.AddFile(Directory + "/specht.test-evidence.config.json",
        new MockFileData(new JsonObject { ["outputPath"] = OutputPath, ["assemblyPath"] = AssemblyPath }.ToJsonString()));

    public MockFileSystem FileSystem { get; } = new();

    public string Directory => "App/bin/Debug/net10.0";

    public string AssemblyPath => "App/bin/Debug/net10.0/App.dll";

    public string OutputPath => "App/obj/specht-test-evidence/App-net10.0.json";

    public void Add(string assemblyName, string? exportedProjectPath, string? testMethod = null)
    {
        var source = "namespace " + assemblyName + " { public static class Library { } }";
        if (exportedProjectPath is not null)
        {
            var digest = new string('0', 64);
            var export = new JsonObject
            {
                ["projectPath"] = exportedProjectPath,
                ["targetFramework"] = "net10.0",
                ["configurationName"] = "Debug",
                ["assemblyPath"] = null,
                ["configurationFingerprint"] = new string('c', 64),
                ["sourceFingerprint"] = digest,
                ["policyFingerprint"] = digest,
                ["methods"] = testMethod is null ? new JsonArray() : new JsonArray(new JsonObject
                {
                    ["symbolId"] = "M:" + testMethod,
                    ["declaringType"] = testMethod[..testMethod.LastIndexOf('.')],
                    ["name"] = testMethod[(testMethod.LastIndexOf('.') + 1)..],
                    ["genericArity"] = 0,
                    ["parameterTypes"] = new JsonArray(),
                    ["location"] = null,
                }),
                ["bindings"] = new JsonArray(),
                ["inputs"] = new JsonArray(),
            };
            source += " namespace Specht.Generated { internal static class TestEvidenceCompilationExport { internal const string Json = "
                + SymbolDisplay.FormatLiteral(export.ToJsonString(), true) + "; } }";
        }

        var compilation = CSharpCompilation.Create(assemblyName, [CSharpSyntaxTree.ParseText(source)],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var assembly = new MemoryStream();
        if (!compilation.Emit(assembly).Success)
        {
            throw new InvalidOperationException("The synthetic assembly " + assemblyName + " did not compile.");
        }

        FileSystem.AddFile(Directory + "/" + assemblyName + ".dll", new MockFileData(assembly.ToArray()));
    }

    public JsonNode? Artifact() => FileSystem.File.Exists(OutputPath) ? JsonNode.Parse(FileSystem.File.ReadAllText(OutputPath)) : null;
}

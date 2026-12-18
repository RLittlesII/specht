using AwesomeAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Specht.Analysis.TestEvidence;

namespace Specht.Analysis.Tests.TestEvidence;

/// <summary>The export a runner reads from an assembly file's metadata, and the files it skips (0201-F3 B-042; decision 0012).</summary>
[Trait("Tier", "Unit")]
public sealed class TestEvidenceCompilationExportReaderUnitTests
{
    [Fact]
    public void AssemblyCarryingAnExport_WhenRead_ShouldReturnItsMetadataNameAndExport()
    {
        // Given
        const string export = """{"projectPath":"Production/Production.csproj","assemblyPath":null}""";
        var tree = CSharpSyntaxTree.ParseText("namespace Specht.Generated { internal static class TestEvidenceCompilationExport { "
            + "internal const string Json = " + SymbolDisplay.FormatLiteral(export, true) + "; } }",
            cancellationToken: TestContext.Current.CancellationToken);
        var compilation = CSharpCompilation.Create("Production", [tree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var assembly = new MemoryStream();
        compilation.Emit(assembly, cancellationToken: TestContext.Current.CancellationToken).Success.Should().BeTrue();
        assembly.Position = 0;

        // When
        var exported = new TestEvidenceCompilationExportReader().Read(assembly);

        // Then
        exported.Should().NotBeNull();
        exported!.AssemblyName.Should().Be("Production");
        exported.Json.Should().Be(export);
    }

    [Theory]
    [ClassData(typeof(FilesWithoutAnExport))]
    public void FileWithoutAnExport_WhenRead_ShouldReturnNull(byte[] file)
    {
        // Given
        using var stream = new MemoryStream(file);

        // When
        var exported = new TestEvidenceCompilationExportReader().Read(stream);

        // Then
        exported.Should().BeNull();
    }
}

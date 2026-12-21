using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Specht.Analysis.Tests.TestEvidence;

internal sealed class FilesWithoutAnExport : TheoryData<byte[]>
{
    public FilesWithoutAnExport()
    {
        Add(Encoding.ASCII.GetBytes("not a portable executable image"));
        var tree = CSharpSyntaxTree.ParseText("namespace Production { public static class Library { public const string Json = \"{}\"; } }");
        var compilation = CSharpCompilation.Create("Production", [tree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var assembly = new MemoryStream();
        compilation.Emit(assembly);
        Add(assembly.ToArray());
    }
}

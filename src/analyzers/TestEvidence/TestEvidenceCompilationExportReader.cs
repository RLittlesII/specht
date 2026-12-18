using System;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace Specht.Analysis.TestEvidence;

public sealed class TestEvidenceCompilationExportReader
{
    public TestEvidenceExportedAssembly? Read(Stream stream)
    {
        try
        {
            using var portable = new PEReader(stream, PEStreamOptions.LeaveOpen);
            if (!portable.HasMetadata)
            {
                return null;
            }

            var metadata = portable.GetMetadataReader();
            if (!metadata.IsAssembly)
            {
                return null;
            }

            var json = Json(metadata);
            return json is null ? null : new TestEvidenceExportedAssembly(metadata.GetString(metadata.GetAssemblyDefinition().Name), json);
        }
        catch (BadImageFormatException)
        {
            return null;
        }
    }

    private static string? Json(MetadataReader metadata)
    {
        foreach (var type in metadata.TypeDefinitions.Select(metadata.GetTypeDefinition))
        {
            if (metadata.GetString(type.Namespace) != ExportNamespace || metadata.GetString(type.Name) != ExportTypeName)
            {
                continue;
            }

            foreach (var field in type.GetFields().Select(metadata.GetFieldDefinition))
            {
                var constant = field.GetDefaultValue();
                if (metadata.GetString(field.Name) == "Json" && !constant.IsNil)
                {
                    var blob = metadata.GetBlobReader(metadata.GetConstant(constant).Value);
                    return blob.ReadUTF16(blob.Length);
                }
            }
        }

        return null;
    }

    private const string ExportNamespace = "Specht.Generated";
    private const string ExportTypeName = "TestEvidenceCompilationExport";
}

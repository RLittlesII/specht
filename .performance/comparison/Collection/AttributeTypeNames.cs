using System.IO;
using System.Reflection.Metadata;

namespace Specht.Comparison.Collection;

/// <summary>Names the argument types of a custom attribute blob from metadata alone, refusing enumerations it cannot resolve.</summary>
internal sealed class AttributeTypeNames : ICustomAttributeTypeProvider<string>
{
    /// <inheritdoc />
    public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();

    /// <inheritdoc />
    public string GetSystemType() => SystemType;

    /// <inheritdoc />
    public string GetSZArrayType(string elementType) => elementType + "[]";

    /// <inheritdoc />
    public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
    {
        var type = reader.GetTypeDefinition(handle);
        return $"{reader.GetString(type.Namespace)}.{reader.GetString(type.Name)}";
    }

    /// <inheritdoc />
    public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
    {
        var type = reader.GetTypeReference(handle);
        return $"{reader.GetString(type.Namespace)}.{reader.GetString(type.Name)}";
    }

    /// <inheritdoc />
    public string GetTypeFromSerializedName(string name) => name;

    /// <inheritdoc />
    public PrimitiveTypeCode GetUnderlyingEnumType(string type) =>
        throw new InvalidDataException("An enumeration argument cannot be decoded without loading its assembly.");

    /// <inheritdoc />
    public bool IsSystemType(string type) => type == SystemType;

    private const string SystemType = "System.Type";
}

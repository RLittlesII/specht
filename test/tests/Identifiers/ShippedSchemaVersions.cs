using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>The number of each schema version the tool ships (<c>0001-F19</c> C-28).</summary>
public sealed class ShippedSchemaVersions : TheoryData<string>
{
    /// <summary>Initializes one row per version.</summary>
    public ShippedSchemaVersions()
    {
        foreach (var version in EngineServices.Versions().Versions)
        {
            Add(version.Number.ToString());
        }
    }
}

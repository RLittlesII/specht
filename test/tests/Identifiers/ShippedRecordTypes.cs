using Specht.Identifiers;

namespace Specht.Tests.Identifiers;

/// <summary>
/// Each type schema <c>0.5.1</c> ships an <c>ids</c> record for, and the folder of the Feature a per-Feature one is minted for
/// or none (<c>0001-F19</c> B-108, C-13).
/// </summary>
public sealed class ShippedRecordTypes : TheoryData<string, string?>
{
    /// <summary>Initializes one row per type.</summary>
    public ShippedRecordTypes()
    {
        foreach (var type in IdTypes.RepositoryWide)
        {
            Add(type, null);
        }

        foreach (var type in IdTypes.PerFeature)
        {
            Add(type, "features/one");
        }
    }
}

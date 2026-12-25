using Specht.Identifiers;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A manifest that opts a type in to <c>sequence</c>, the type, the folder <c>--feature</c> names or none, and the refusal the
/// request ends on where the root lies in no git repository (<c>0001-F19</c> B-102, B-103; A-15): the manifest, the opt-in and the
/// Feature are refused as they are inside one, and only then the missing repository, before the settings are read.
/// </summary>
public sealed class SequenceRefusalsOutsideARepository : TheoryData<string, string, string?, Type>
{
    /// <summary>Initializes one row per refusal, in the order they are made.</summary>
    public SequenceRefusalsOutsideARepository()
    {
        const string Claim = """{ "schemaVersion": "0.5.1", "ids": { "claim": { "mint": { "strategy": "sequence" } } } }""";

        Add(Adr("""{ "strategy": "sequence", "encoding": "none" }"""), "adr", null, typeof(IdRefusedException));
        Add(Adr("""{ "strategy": "sequence" }""", "0.5.0"), "adr", null, typeof(IdRefusedException));
        Add(Adr("""{ "strategy": "sequence", "prefix": "ADR-" }"""), "adr", null, typeof(IdRefusedException));
        Add(Claim, "adr", null, typeof(IdNotOptedInException));
        Add(Claim, "claim", null, typeof(IdFeatureNotNamedException));
        Add(Claim, "claim", "features/two", typeof(IdFeatureNotFoundException));
        Add(Claim, "claim", "features/one", typeof(IdRepositoryNotFoundException));
        Add(Adr("""{ "strategy": "sequence" }"""), "adr", null, typeof(IdRepositoryNotFoundException));
        Add(Adr("""{ "strategy": "sequence", "sequence": { "start": 0 } }"""), "adr", null, typeof(IdRepositoryNotFoundException));
        Add(Adr("""{ "strategy": "sequence", "sequence": { "width": 0 } }"""), "adr", null, typeof(IdRepositoryNotFoundException));
        Add(Adr("""{ "strategy": "sequence", "sequence": 7 }"""), "adr", null, typeof(IdRepositoryNotFoundException));
    }

    private static string Adr(string mint, string pin = "0.5.1") =>
        $$"""{ "schemaVersion": "{{pin}}", "ids": { "adr": { "mint": {{mint}} } } }""";
}

namespace Specht.Tests.Manifest;

/// <summary>
/// A schema <c>0.5.0</c> manifest's work-item values, as JSON members, that lack the value they need, each with the
/// rejection that names them (<c>0001-F5</c> B-108, B-112; § 7 "The work-item values at schema 0.5.0").
/// </summary>
public sealed class UnpairedWorkItemValues : TheoryData<string, string>
{
    /// <summary>Initializes the globs-alone, grammar-alone and sequence-alone rows.</summary>
    public UnpairedWorkItemValues()
    {
        Add("""{ "workItemFiles": ["**/.issue/*.yml"] }""", "workItemFiles is declared without workItemGrammar");
        Add("""{ "workItemGrammar": "\\d{4}" }""", "workItemGrammar is declared without workItemFiles");
        Add("""{ "workItemSequence": ".issue/.sequence" }""", "workItemSequence is declared without workItemFiles");
    }
}

namespace Specht.Tests.Identifiers;

/// <summary>
/// A type, the <c>identifiers</c> grammar a schema <c>0.5.1</c> manifest declares for it, and the record's <c>plain</c>, none of
/// which admits the id drawn, the head and <c>aaaaaaaa</c> (<c>0001-F19</c> B-110, B-112; item <c>0512</c>): the shipped grammars,
/// one the draw matches without its head, one that matches the head or a beginning of the id alone, and one that matches inside it.
/// </summary>
public sealed class FeatureAndEpicGrammarsNotMatchingTheDraw : TheoryData<string, string, string?>
{
    /// <summary>Initializes the shipped, headless, beginning, end and inside rows.</summary>
    public FeatureAndEpicGrammarsNotMatchingTheDraw()
    {
        Add("feature", "^F[0-9]+[a-z]?$", null);
        Add("epic", "^[0-9]{4}$", null);
        Add("feature", "^[a-z]{8}$", null);
        Add("epic", "^[a-z]{8}$", "E-{id}");
        Add("feature", "F[a-z]{3}", null);
        Add("feature", "^F[a-z]{3}", null);
        Add("feature", "[a-z]{8}$", null);
        Add("epic", "[a-z]{3}", null);
        Add("epic", "^[a-z]{3}", null);
        Add("epic", "[a-z]{3}$", null);
    }
}

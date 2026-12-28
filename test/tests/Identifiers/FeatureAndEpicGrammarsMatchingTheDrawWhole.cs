namespace Specht.Tests.Identifiers;

/// <summary>
/// A type and a grammar that names no anchor, or whose first alternative matches a beginning of the id alone, and that matches
/// the whole of the id drawn, and that id (<c>0001-F19</c> B-110; item <c>0512</c>).
/// </summary>
public sealed class FeatureAndEpicGrammarsMatchingTheDrawWhole : TheoryData<string, string, string>
{
    /// <summary>Initializes the unanchored and alternative rows of each type.</summary>
    public FeatureAndEpicGrammarsMatchingTheDrawWhole()
    {
        Add("feature", "F[a-z]{8}", "Faaaaaaaa");
        Add("feature", "F[a-z]{3}|F[a-z]{8}", "Faaaaaaaa");
        Add("epic", "[a-z]{8}", "aaaaaaaa");
        Add("epic", "[a-z]{3}|[a-z]{8}", "aaaaaaaa");
    }
}

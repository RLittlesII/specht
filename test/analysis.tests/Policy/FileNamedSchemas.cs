namespace Specht.Analysis.Tests.Policy;

/// <summary>
/// A schema input's root-relative path and the kind its file name gives when no <c>frontmatterSchemas</c> entry names it
/// (<c>0201-F6</c> B-033).
/// </summary>
public sealed class FileNamedSchemas : TheoryData<string, string>
{
    /// <summary>Initializes the rows.</summary>
    public FileNamedSchemas()
    {
        Add(".specht/schema/frontmatter/feature.schema.json", "feature");
        Add(".specht/schema/configuration.schema.json", "configuration");
        Add(".specht/schema/frontmatter/adr.schema.json", "adr");
        Add(".specht/schema/frontmatter/feature.json", "feature");
        Add(".specht/schema/frontmatter/feature", "feature");
    }
}

namespace Specht.Analysis.Tests.Policy;

/// <summary>The schema kinds the analysis validates against when a manifest names a file for one (<c>0201-F6</c> B-034).</summary>
public sealed class AnalysedSchemaKinds : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public AnalysedSchemaKinds()
    {
        Add("feature");
        Add("adr");
        Add("configuration");
    }
}

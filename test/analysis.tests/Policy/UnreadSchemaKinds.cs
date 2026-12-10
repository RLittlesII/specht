namespace Specht.Analysis.Tests.Policy;

/// <summary>The schema kinds a manifest may name that the analysis never reads (<c>0201-F6</c> B-034).</summary>
public sealed class UnreadSchemaKinds : TheoryData<string>
{
    /// <summary>Initializes the rows.</summary>
    public UnreadSchemaKinds()
    {
        Add("task");
        Add("epic");
    }
}

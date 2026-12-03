namespace Specht.Tests.Model;

/// <summary>
/// The <c>workItemSequence</c> a manifest names, or none, the text of the file at <c>.issue/.sequence</c>, or none, and the
/// path and text the model holds for the sequence file, or none (<c>0101-F8</c> B-017, B-028; § 7, item <c>0473</c>): a
/// named file; a named file written through <c>./</c>, held at its resolved path; a named path with no file; and a file
/// the manifest does not name.
/// </summary>
public sealed class WorkItemSequenceReads : TheoryData<string?, string?, string?, string?>
{
    /// <summary>Initializes one row per case.</summary>
    public WorkItemSequenceReads()
    {
        Add(".issue/.sequence", "0118\n", ".issue/.sequence", "0118\n");
        Add("./.issue/.sequence", "0118\n", ".issue/.sequence", "0118\n");
        Add(".issue/.sequence", null, null, null);
        Add(null, "0118\n", null, null);
    }
}

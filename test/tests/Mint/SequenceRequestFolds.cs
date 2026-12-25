namespace Specht.Tests.Mint;

/// <summary>
/// A request for a type opted in to <c>sequence</c> that prints no id, and its exit (<c>0001-F19</c> B-015, B-017, B-060, B-103,
/// B-123, B-124; A-15; § 7): the type's <c>mint</c> member, the type, the Feature's folder or none, whether the root is a git
/// repository, the text of a file put in the clone's <c>specht/sequence/adr</c> or none, and the exit.
/// </summary>
public sealed class SequenceRequestFolds : TheoryData<string, string, string?, bool, string?, int>
{
    /// <summary>Initializes one row per source of the exit.</summary>
    public SequenceRequestFolds()
    {
        const string Sequence = """{ "strategy": "sequence" }""";
        const string StartOfZero = """{ "strategy": "sequence", "sequence": { "start": 0 } }""";

        Add(Sequence, "adr", null, false, null, 2);
        Add(StartOfZero, "adr", null, false, null, 2);
        Add("""{ "strategy": "sequence", "encoding": "none" }""", "adr", null, false, null, 3);
        Add(Sequence, "claim", null, false, null, 2);
        Add(Sequence, "claim", "absent", false, null, 4);
        Add(StartOfZero, "adr", null, true, null, 3);
        Add(Sequence, "claim", "features/one", true, null, 3);
        Add(Sequence, "adr", null, true, "forty\n", 3);
        Add(Sequence, "adr", null, true, string.Empty, 3);
    }
}

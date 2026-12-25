namespace Specht.Tests.Identifiers;

/// <summary>
/// The <c>plain</c> and <c>id</c> of an <c>item</c> record that mints in sequence, its width, the highest work item in the tree or
/// none, the clone's reserved numbers or none, and the candidate (<c>0001-F19</c> B-131, B-132; A-13; § 7). The work-item grammar is
/// <c>[0-9]{4}</c> and each <c>id</c> admits its candidate, so B-068 refuses none: a head the grammar reads nothing from, six
/// digits it reads four of, and the number after 9999, above a work item and above a reserved number.
/// </summary>
public sealed class UnreadItemCandidates : TheoryData<string, string, int, string?, string?, string>
{
    /// <summary>Initializes the head, width and outgrown rows.</summary>
    public UnreadItemCandidates()
    {
        Add("WI-{id}", "[0-9]{4}", 4, null, null, "WI-0001");
        Add("WI-{id}", "[0-9]{4}", 4, null, "0007\n", "WI-0008");
        Add("{id}", "[0-9]{6}", 6, "0497", null, "000498");
        Add("{id}", "[0-9]+", 4, "9999", null, "10000");
        Add("{id}", "[0-9]+", 4, null, "9999\n", "10000");
    }
}

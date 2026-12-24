namespace Specht.Tests.Identifiers;

/// <summary>
/// What stands in the reservation state's way, a path under the common directory and whether it is a directory
/// (<c>0001-F19</c> B-123, B-124): a file where the state's folder goes, a directory where the lock goes, and one where the
/// state itself goes. Each fails for a privileged user and on every platform, as a permission bit does not.
/// </summary>
public sealed class UnopenableSequenceStates : TheoryData<string, bool>
{
    /// <summary>Initializes one row per obstacle.</summary>
    public UnopenableSequenceStates()
    {
        Add("specht", false);
        Add("specht/sequence/adr.lock", true);
        Add("specht/sequence/adr", true);
    }
}

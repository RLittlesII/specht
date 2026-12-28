namespace Specht.Tests.Identifiers;

/// <summary>
/// A strategy and a type's <c>encoding</c>, as JSON, that is none of <c>none</c>, <c>base32</c> and <c>base32-upper</c>
/// (<c>0001-F19</c> B-054, C-15): the scenario's <c>base64</c> and <c>decimal</c>, <c>base32-upper</c> in another letter case,
/// and a number.
/// </summary>
public sealed class EncodingsNotOffered : TheoryData<string, string>
{
    /// <summary>Initializes one row per strategy and encoding.</summary>
    public EncodingsNotOffered()
    {
        foreach (var strategy in new[] { "nanoid", "snowflake" })
        {
            Add(strategy, "\"base64\"");
            Add(strategy, "\"decimal\"");
            Add(strategy, "\"BASE32-UPPER\"");
            Add(strategy, "7");
        }
    }
}

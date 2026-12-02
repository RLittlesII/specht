namespace Specht.Tests.Versioning;

/// <summary>
/// Each rule key that enters schema 0.5.0 above 0.4.0, and the four-digit id it takes there (<c>0101-F6</c> decision
/// 0004, B-012 to B-014, C-6): <c>SPEC090</c>, the duplicate constraint id rule, takes <c>SPEC3003</c>, and <c>SPEC091</c>,
/// the duplicate open-question id rule, takes <c>SPEC3004</c>.
/// </summary>
public sealed class ZeroFiveZeroRuleNames : TheoryData<string, string>
{
    /// <summary>Initializes one row per pair.</summary>
    public ZeroFiveZeroRuleNames()
    {
        Add("SPEC090", "SPEC3003");
        Add("SPEC091", "SPEC3004");
    }
}

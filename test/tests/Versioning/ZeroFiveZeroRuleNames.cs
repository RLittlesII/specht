namespace Specht.Tests.Versioning;

/// <summary>
/// Each rule key that enters schema 0.5.0 above 0.4.0, and the four-digit id it takes there (<c>0101-F6</c> decision
/// 0004, B-012 to B-014, C-6): <c>SPEC090</c>, the duplicate constraint id rule, takes <c>SPEC3003</c>, and <c>SPEC091</c>,
/// the duplicate open-question id rule, takes <c>SPEC3004</c>; <c>SPEC045</c>, the work-item id claimed-twice rule, takes
/// <c>SPEC5005</c>, and <c>SPEC046</c>, the sequence-file rule, takes <c>SPEC5006</c> (<c>0101-F8</c> decision 0008, B-030 to
/// B-032, C-10); <c>SPEC092</c>, the record number rule, takes <c>SPEC3005</c> (<c>0101-F7</c>
/// decision 0006, C-11).
/// </summary>
public sealed class ZeroFiveZeroRuleNames : TheoryData<string, string>
{
    /// <summary>Initializes one row per pair.</summary>
    public ZeroFiveZeroRuleNames()
    {
        Add("SPEC090", "SPEC3003");
        Add("SPEC091", "SPEC3004");
        Add("SPEC045", "SPEC5005");
        Add("SPEC046", "SPEC5006");
        Add("SPEC092", "SPEC3005");
    }
}

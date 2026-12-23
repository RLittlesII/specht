namespace Specht.Tests.Versioning;

/// <summary>
/// Each shipped version from 0.2.0 on, and the rule ids its vocabulary names (<c>0001-F7</c> B-014, B-151, B-152; C-1): 0.2.0
/// and 0.2.1 keep the three-digit ids, 0.3.0 and 0.3.1 take the four-digit ids of ADR-0029's map in their place, and 0.4.0,
/// which item <c>0436</c> cut from 0.3.1 with no rule id of its own (<c>0001-F5</c> A-8), adds <c>SPEC4008</c> and <c>SPEC4010</c>
/// (<c>0001-F12</c> B-011, B-012 to B-017, decision 0005, reading 1) and <c>SPEC2003</c> (<c>0001-F6</c> B-013, decisions
/// 0012 and 0013), and <c>SPEC4011</c>, <c>SPEC4012</c> and <c>SPEC4013</c> (<c>0001-F16</c> B-010, B-009, B-014 to B-016, B-018,
/// B-019, B-033, B-034, decision 0004). 0.5.0, which item <c>0465</c> cuts from 0.4.0 with no rule id of its own
/// (<c>0001-F5</c> B-102, <c>0001-F7</c> B-066), names 0.4.0's, and adds <c>SPEC3003</c> and <c>SPEC3004</c> (<c>0101-F6</c>
/// B-012 to B-014, C-6, decision 0004), and <c>SPEC5005</c> and <c>SPEC5006</c> (<c>0101-F8</c> B-030 to B-032, C-10,
/// decision 0008), and <c>SPEC3005</c> (<c>0101-F7</c> B-025, C-11,
/// decision 0006). 0.5.1, a patch of 0.5.0 with no rule id of its
/// own (<c>0001-F7</c> B-066, B-154; <c>0001-F19</c> C-26; item <c>0498</c>), names 0.5.0's.
/// </summary>
public sealed class ShippedVocabularies : TheoryData<string, string[]>
{
    /// <summary>Initializes the 0.2.0, 0.2.1, 0.3.0, 0.3.1, 0.4.0, 0.5.0 and 0.5.1 rows.</summary>
    public ShippedVocabularies()
    {
        string[] threeDigit =
        [
            "SPEC001", "SPEC002", "SPEC003", "SPEC004", "SPEC010", "SPEC011", "SPEC012", "SPEC013", "SPEC020", "SPEC021",
            "SPEC030", "SPEC031", "SPEC034", "SPEC035", "SPEC040", "SPEC041", "SPEC043", "SPEC044", "SPEC050", "SPEC051",
            "SPEC052", "SPEC060", "SPEC061",
        ];
        Add("0.2.0", threeDigit);
        Add("0.2.1", threeDigit);
        string[] fourDigit =
        [
            "SPEC1001", "SPEC1002", "SPEC1003", "SPEC1004", "SPEC2001", "SPEC2002", "SPEC3001", "SPEC3002", "SPEC4001",
            "SPEC4002", "SPEC4003", "SPEC4004", "SPEC4005", "SPEC4006", "SPEC4007", "SPEC4009", "SPEC5001", "SPEC5002", "SPEC5003", "SPEC5004",
            "SPEC6001", "SPEC6002", "SPEC6003", "SPEC7001", "SPEC7002",
        ];
        Add("0.3.0", fourDigit);
        Add("0.3.1", fourDigit);
        string[] zeroFourZero = [.. fourDigit, "SPEC2003", "SPEC4008", "SPEC4010", "SPEC4011", "SPEC4012", "SPEC4013"];
        Add("0.4.0", zeroFourZero);
        string[] zeroFiveZero = [.. zeroFourZero, "SPEC3003", "SPEC3004", "SPEC3005", "SPEC5005", "SPEC5006"];
        Add("0.5.0", zeroFiveZero);
        Add("0.5.1", zeroFiveZero);
    }
}

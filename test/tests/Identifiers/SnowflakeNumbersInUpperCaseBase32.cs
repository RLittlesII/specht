namespace Specht.Tests.Identifiers;

/// <summary>
/// Snowflake numbers written in upper-case base32 (<c>0001-F19</c> B-104, B-105; C-15): a Snowflake sub-object naming every
/// field, a reading of the clock, and the number in thirteen characters over <c>0123456789ABCDEFGHJKMNPQRSTVWXYZ</c>. The
/// numbers are those of <see cref="SnowflakeNumbersInBase32"/>, from zero, which is padding alone, to the largest number a
/// layout holds, which needs none.
/// </summary>
public sealed class SnowflakeNumbersInUpperCaseBase32 : TheoryData<string, string, string>
{
    /// <summary>Initializes ADR-0033's check value, zero, 31, a mixed number and the largest one.</summary>
    public SnowflakeNumbersInUpperCaseBase32()
    {
        Add("""{ "datacenter": 0, "worker": 0, "sequenceStart": 0 }""", "2026-11-07T12:00:00Z", "033Y1MP000000");
        Add("""{ "datacenter": 0, "worker": 0, "sequenceStart": 0 }""", "2026-01-01T00:00:00Z", "0000000000000");
        Add("""{ "datacenter": 0, "worker": 0, "sequenceStart": 31 }""", "2026-01-01T00:00:00Z", "000000000000Z");
        Add("""{ "datacenter": 3, "worker": 9, "sequenceStart": 2709 }""", "2026-10-23T12:00:00Z", "02Z3HSJ00D6MN");
        Add(
            """{ "datacenterBits": 30, "workerBits": 30, "sequenceBits": 2, "datacenter": 1073741823, "worker": 1073741823, "sequenceStart": 3 }""",
            "2026-01-01T00:00:00.001Z",
            "7ZZZZZZZZZZZZ");
    }
}

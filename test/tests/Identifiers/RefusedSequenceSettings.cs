namespace Specht.Tests.Identifiers;

/// <summary>
/// A <c>sequence</c> sub-object C-25 refuses, as JSON, and the setting the refusal names (<c>0001-F19</c> B-091, B-092, B-125,
/// B-126): a start or a width that is zero, negative, a fraction, written with a point or an exponent, or of another JSON kind;
/// a width above 255, one of them past a 32-bit integer; and a sub-object that is a number, a list or text.
/// </summary>
public sealed class RefusedSequenceSettings : TheoryData<string, string>
{
    /// <summary>Initializes one row per refused value.</summary>
    public RefusedSequenceSettings()
    {
        foreach (var value in new[] { "0", "-3", "2.5", "7.0", "1e2", "\"8\"", "true", "[8]", "{}" })
        {
            Add($$"""{ "start": {{value}} }""", "ids.adr.mint.sequence.start");
            Add($$"""{ "width": {{value}} }""", "ids.adr.mint.sequence.width");
        }

        Add("""{ "width": 256 }""", "ids.adr.mint.sequence.width");
        Add("""{ "width": 3000000000 }""", "ids.adr.mint.sequence.width");
        Add("8", "ids.adr.mint.sequence");
        Add("[1, 4]", "ids.adr.mint.sequence");
        Add("\"8\"", "ids.adr.mint.sequence");
    }
}

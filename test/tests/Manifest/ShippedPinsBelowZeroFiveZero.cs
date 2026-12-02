namespace Specht.Tests.Manifest;

/// <summary>Each shipped schema version below <c>0.5.0</c>, whose default manifest carries no record folder key (<c>0001-F5</c> B-103, B-106).</summary>
public sealed class ShippedPinsBelowZeroFiveZero : TheoryData<string>
{
    /// <summary>Initializes 0.1.0, 0.2.0, 0.2.1, 0.3.0, 0.3.1 and 0.4.0.</summary>
    public ShippedPinsBelowZeroFiveZero()
    {
        foreach (var pin in new[] { "0.1.0", "0.2.0", "0.2.1", "0.3.0", "0.3.1", "0.4.0" })
        {
            Add(pin);
        }
    }
}

namespace Specht.Tests.Identifiers;

/// <summary>Strategy names no strategy goes by (<c>0001-F19</c> B-048, C-3), the scenario's rows.</summary>
public sealed class UnknownStrategies : TheoryData<string>
{
    /// <summary>Initializes the <c>ulid</c> and <c>uuid</c> rows.</summary>
    public UnknownStrategies()
    {
        Add("ulid");
        Add("uuid");
    }
}

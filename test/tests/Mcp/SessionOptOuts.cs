namespace Specht.Tests.Mcp;

/// <summary>The telemetry opt-outs a client's environment can carry that turn nothing off: none, and one that asks for telemetry.</summary>
public sealed class SessionOptOuts : TheoryData<string?>
{
    public SessionOptOuts()
    {
        Add((string?) null);
        Add("0");
    }
}

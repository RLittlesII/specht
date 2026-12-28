namespace Specht.Tests.Check;

/// <summary>Words typed and the options the library set aside from them, none of which the interceptor refuses.</summary>
public sealed class AcceptedOptions : TheoryData<string[], string[]>
{
    public AcceptedOptions()
    {
        Add(["--strict"], []);
        Add(["--", "--bogus"], ["bogus"]);
        Add(["--strict", "--", "--strict"], ["strict"]);
        Add(["--strict", "--version"], ["version"]);
        Add(["--strict", "-v"], ["v"]);
    }
}

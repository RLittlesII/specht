namespace Specht.Tests.Check;

/// <summary>Words typed, the options the library set aside from them, and the one the interceptor refuses.</summary>
public sealed class RefusedOptions : TheoryData<string[], string[], string>
{
    public RefusedOptions()
    {
        Add(["--bogus"], ["bogus"], "bogus");
        Add(["--bogus=value"], ["bogus"], "bogus");
        Add(["--bogus:value"], ["bogus"], "bogus");
        Add(["-zy"], ["z", "y"], "z");
        Add(["--bogus", "--", "--bogus"], ["bogus", "bogus"], "bogus");
    }
}

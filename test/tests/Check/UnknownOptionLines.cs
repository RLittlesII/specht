namespace Specht.Tests.Check;

/// <summary>Command lines carrying an option the tool does not have: each as the command, the option as typed and its name.</summary>
public sealed class UnknownOptionLines : TheoryData<string[], string[], string>
{
    public UnknownOptionLines()
    {
        Add([], ["--bogus"], "bogus");
        Add([], ["--bogus", "value"], "bogus");
        Add([], ["--bogus=value"], "bogus");
        Add([], ["--bogus:value"], "bogus");
        Add([], ["--bogus", "--", "--bogus"], "bogus");
        Add([], ["-z"], "z");
        Add([], ["-zy"], "z");
        Add(["init"], ["--bogus"], "bogus");
        Add(["rules"], ["--bogus"], "bogus");
        Add(["rules", "set", "SPEC4004", "off"], ["--bogus"], "bogus");
    }
}

namespace Specht.Tests.Check;

/// <summary>Command lines the library refuses by itself, each with the text its message must carry (<c>0001-F2</c> A-5).</summary>
public sealed class RejectedCommandLines : TheoryData<string[], string>
{
    public RejectedCommandLines()
    {
        Add(["bogus"], "Unknown command 'bogus'");
        Add(["--root"], "Option 'root' is defined but no value has been provided");
        Add(["frontmatter", "--stdin", "--kind"], "Option 'kind' is defined but no value has been provided");
        Add(["--strict=yes"], "Flags cannot be assigned a value");
        Add(["mint"], "missing required argument 'type'");
        Add(["rules", "set"], "missing required argument 'id'");
        Add(["--schema-source", "nonsense"], "The schema source must be 'embedded' or 'disk'");
    }
}

namespace Specht.Tests.Mcp;

/// <summary>The ways a restored package other than the pinned one supplies the command <c>specht</c> of a root whose pin is listed and restored.</summary>
public sealed class OtherPackagesBesideThePin : TheoryData<string>
{
    public OtherPackagesBesideThePin()
    {
        Add(NearerManifest);
        Add(SameManifest);
        Add(AfterThePin);
    }

    public const string NearerManifest = "in a manifest nearer than the pin's";

    public const string SameManifest = "before the pin in the same manifest";

    public const string AfterThePin = "after the pin in the same manifest";
}

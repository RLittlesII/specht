namespace Specht.Tests.Mcp;

/// <summary>The ways a restored package other than the pinned one supplies the command <c>specht</c> of a root whose pin is listed and restored.</summary>
public sealed class OtherPackagesBeforeThePin : TheoryData<string>
{
    public OtherPackagesBeforeThePin()
    {
        Add(NearerManifest);
        Add(SameManifest);
        Add(HiddenByItsNearerEntry);
    }

    public const string NearerManifest = "in a manifest nearer than the pin's";

    public const string SameManifest = "before the pin in the same manifest";

    public const string HiddenByItsNearerEntry = "in a manifest nearer than the pin's, listed nearer still with another command";
}

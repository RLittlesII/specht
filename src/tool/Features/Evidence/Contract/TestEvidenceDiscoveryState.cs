namespace Specht.Tool.Features.Evidence.Contract;

/// <summary>How far a runner's case discovery got, as an evidence artifact's <c>discovery.state</c> records it.</summary>
/// <implements epic="0201" feature="F3" claim="B-009" />
public enum TestEvidenceDiscoveryState
{
    /// <summary>The runner enumerated every case of the bound methods, so an absent case is absent.</summary>
    Complete,

    /// <summary>The runner had not finished enumerating cases, so the cases listed are not all there are.</summary>
    Deferred,

    /// <summary>The runner supplied no case discovery, so the artifact lists methods but no cases.</summary>
    Unavailable,

    /// <summary>The artifact's format version is one the reader does not accept, such as a retired or unknown version.</summary>
    UnsupportedContract,

    /// <summary>The artifact carries one compilation's export written by a test run that loaded it, with no cases and no results.</summary>
    /// <implements epic="0201" feature="F3" claim="B-041" />
    CompilationOnly,
}

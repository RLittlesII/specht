using System.Collections.Generic;
using System.Linq;
using Specht.Tool.Features.Evidence.Contract;

namespace Specht.Tool.Features.Evidence;

/// <summary>The independent required-link and exit decisions for the evidence gate.</summary>
/// <implements epic="0201" feature="F5" claim="B-017" />
internal static class EvidenceGate
{
    /// <implements epic="0201" feature="F5" claim="B-017" />
    public static string LinkState(bool exempt, bool satisfied, bool inputsIncomplete) => exempt ? "exempt"
        : satisfied ? "satisfied" : inputsIncomplete ? "unavailable" : "missing";

    /// <implements epic="0201" feature="F5" claim="B-017" />
    public static int ExitCode(bool configurationInvalid, bool selectionMissing, bool inputsIncomplete, bool policyFailure) =>
        configurationInvalid ? 3 : selectionMissing ? 4 : inputsIncomplete ? 2 : policyFailure ? 1 : 0;

    /// <implements epic="0201" feature="F5" claim="B-017" />
    public static bool Passed(string? outcome) => outcome == "passed";

    /// <implements epic="0201" feature="F5" claim="B-017" />
    public static bool Gated(bool? owned, bool planned) => owned != false && !planned;

    /// <implements epic="0201" feature="F5" claim="B-018" />
    public static bool Planned(IReadOnlyCollection<string> linkStates) =>
        linkStates.Count > 0 && linkStates.All(static state => state == "planned");

    /// <implements epic="0201" feature="F5" claim="B-049" />
    /// <implements epic="0201" feature="F5" claim="B-050" />
    /// <implements epic="0201" feature="F5" claim="B-053" />
    /// <implements epic="0201" feature="F5" claim="B-054" />
    public static bool CompilationOnly(TestEvidenceDiscoveryState state) => state == TestEvidenceDiscoveryState.CompilationOnly;

    /// <implements epic="0201" feature="F5" claim="B-049" />
    /// <implements epic="0201" feature="F5" claim="B-050" />
    public static bool SuppliesLink(string kind, TestEvidenceDiscoveryState state) => kind != "test" || !CompilationOnly(state);

    /// <implements epic="0201" feature="F5" claim="B-053" />
    public static bool Reported(TestEvidenceDiscoveryState state, bool projectDeclared) => projectDeclared || !CompilationOnly(state);
}

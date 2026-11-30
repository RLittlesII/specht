using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Specht.Model;

/// <summary>
/// The claims, findings and Feature and epic tag values read from one Gherkin claim file, with the line of each Feature
/// tag value (<c>0001-F16</c> B-019).
/// </summary>
/// <implements epic="0201" feature="F7" claim="B-008" />
public sealed record GherkinClaimText(
    string RelativePath,
    IReadOnlyList<GherkinClaimDeclaration> Claims,
    IReadOnlyList<GherkinClaimTextFinding> Findings,
    IReadOnlyList<string> FeatureTagValues,
    IReadOnlyList<string> EpicTagValues,
    [SuppressMessage(
        "Nullability",
        "RSA0002:Do not return a nullable collection",
        Justification = "Optional positional parameter: a collection has no constant default, and readers take null as none.")]
    IReadOnlyList<int>? FeatureTagLines = null,
    [SuppressMessage(
        "Nullability",
        "RSA0002:Do not return a nullable collection",
        Justification = "Optional positional parameter: a collection has no constant default, and readers take null as none.")]
    IReadOnlyList<GherkinClaimScenario>? Scenarios = null);

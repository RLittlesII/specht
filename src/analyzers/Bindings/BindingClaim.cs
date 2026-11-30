using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Specht.Analysis.Bindings;

/// <summary>A declared claim with its original lifecycle and provenance.</summary>
public sealed record BindingClaim(
    string Id,
    string? State,
    int Line = 1,
    string? ReplacementId = null,
    string? CoverageExemption = null,
    string? RelativePath = null,
    BindingClaimElement? Element = null,
    [SuppressMessage(
        "Nullability",
        "RSA0002:Do not return a nullable collection",
        Justification = "Optional positional parameter: a collection has no constant default, and readers take null as none.")]
    IReadOnlyList<BindingClaimCase>? Cases = null);

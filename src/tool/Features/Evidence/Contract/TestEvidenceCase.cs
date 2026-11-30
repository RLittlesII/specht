using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Specht.Tool.Features.Evidence.Contract;

/// <implements epic="0201" feature="F3" claim="B-009" />
public sealed record TestEvidenceCase(string CaseId, string MethodSymbolId, string? RowId, string? DisplayName,
    [SuppressMessage(
        "Nullability",
        "RSA0002:Do not return a nullable collection",
        Justification = "Null states no case facts, which the artifact omits; an empty list states a case with no categories.")]
    IReadOnlyList<string>? Categories = null, bool? Owned = null, bool? Selected = null);

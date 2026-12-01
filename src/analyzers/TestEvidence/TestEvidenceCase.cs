using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Specht.Analysis.TestEvidence;

public sealed record TestEvidenceCase(string CaseId, string MethodSymbolId, string? RowId, string? DisplayName,
    [SuppressMessage(
        "Nullability",
        "RSA0002:Do not return a nullable collection",
        Justification = "Null states no case facts, which the artifact omits; an empty list states a case with no categories.")]
    IReadOnlyList<string>? Categories = null, bool? Owned = null, bool? Selected = null);

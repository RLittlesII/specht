using System;
using System.Collections.Generic;
using System.Linq;
using Specht.Analysis.Bindings;

namespace Specht.Analysis.Policy;

/// <summary>The immutable input verdict for one current compilation snapshot.</summary>
public sealed class AnalysisSnapshot
{
    public AnalysisSnapshot(string contentKey, AnalysisPolicy? policy, BindingCatalog? catalog, IReadOnlyList<AnalysisInputFailure> failures)
    {
        ContentKey = contentKey;
        Selection = AnalysisSelection.Selected;
        Policy = policy;
        Catalog = catalog;
        Failures = Array.AsReadOnly(failures.ToArray());
    }

    public AnalysisSnapshot(string contentKey, AnalysisSelection selection)
    {
        ContentKey = contentKey;
        Selection = selection;
        Failures = Array.AsReadOnly(Array.Empty<AnalysisInputFailure>());
    }

    public string ContentKey { get; }
    public AnalysisSelection Selection { get; }
    public AnalysisPolicy? Policy { get; }
    public BindingCatalog? Catalog { get; }
    public IReadOnlyList<AnalysisInputFailure> Failures { get; }
    public bool Available => Selection == AnalysisSelection.Selected && Failures.Count == 0 && Policy is not null && Catalog is not null;
}

namespace Specht.Analysis.Policy;

/// <summary>Whether the supplied inputs select analysis, from the manifest's <c>codeAnalysis</c> key.</summary>
public enum AnalysisSelection
{
    Selected,
    NotConfigured,
    NotSupplied,
}

using System.Text.Json.Nodes;
using Specht.Analysis.Policy;

namespace Specht.Analysis.Tests.Policy;

/// <summary>The inputs a build delivers from a manifest with no <c>codeAnalysis</c> key at <c>.specht/manifest.json</c> (<c>0201-F6</c> B-050 to B-052).</summary>
internal sealed class UnconfiguredAnalysisInputs
{
    /// <summary>Initializes the inputs.</summary>
    public UnconfiguredAnalysisInputs()
    {
        Inputs = new AnalysisInputs().Inputs;
        Inputs.RemoveAll(static input => input.Kind == "mappings");
        var configuration = JsonNode.Parse(Inputs[0].Text!)!.AsObject();
        configuration.Remove("codeAnalysis");
        Inputs[0] = Inputs[0] with { RelativePath = ".specht/manifest.json", Text = configuration.ToJsonString() };
    }

    /// <summary>Gets the inputs.</summary>
    public List<AnalysisInput> Inputs { get; }
}

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Specht.Analysis.TestEvidence;

public sealed class TestEvidenceCompilationOnlyArtifactBuilder
{
    public TestEvidenceArtifact Build(
        TestEvidenceExportedAssembly exported,
        string assemblySha256,
        string? assemblyPath,
        string adapterId,
        string adapterVersion,
        string adapterContractVersion)
    {
        var payload = JsonNode.Parse(exported.Json)!;
        return new TestEvidenceArtifact(Text(payload, "projectPath"), Text(payload, "targetFramework"),
            Text(payload, "configurationName"), Text(payload, "configurationFingerprint"), exported.AssemblyName, assemblySha256,
            assemblyPath, Text(payload, "sourceFingerprint"), Text(payload, "policyFingerprint"),
            adapterId, adapterVersion, adapterContractVersion,
            new TestEvidenceDiscovery(TestEvidenceDiscoveryState.CompilationOnly, null,
                payload["methods"].Deserialize<TestEvidenceMethod[]>(Json) ?? [], []),
            payload["bindings"].Deserialize<TestEvidenceBinding[]>(Json) ?? [],
            new TestEvidenceResults("absent", null, []),
            payload["inputs"].Deserialize<TestEvidenceInput[]>(Json) ?? [], []);
    }

    public string FileName(TestEvidenceExportedAssembly exported) =>
        exported.AssemblyName + "-" + Text(JsonNode.Parse(exported.Json)!, "targetFramework") + ".compilation.json";

    private static string Text(JsonNode payload, string name) => payload[name]!.GetValue<string>();

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
}

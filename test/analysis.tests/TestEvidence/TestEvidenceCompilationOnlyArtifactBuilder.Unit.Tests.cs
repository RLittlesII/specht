using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Analysis.TestEvidence;

namespace Specht.Analysis.Tests.TestEvidence;

/// <summary>The compilation-only artifact a test run writes for another compilation's export, and its file name (0201-F3 B-040; decision 0012).</summary>
[Trait("Tier", "Unit")]
public sealed class TestEvidenceCompilationOnlyArtifactBuilderUnitTests
{
    [Fact]
    public void ExportedAssembly_WhenBuilt_ShouldBeAVersionFourCompilationOnlyArtifactWithItsExportsIdentitiesAndPath()
    {
        // Given
        var method = new TestEvidenceMethod("M:Production.Library.Value", "Production.Library", "Value", 0, [],
            new TestEvidenceLocation("Production/Library.cs", 5, 5));
        var binding = new TestEvidenceBinding("M:Production.Library.Value", "implements",
            new Dictionary<string, string> { ["feature"] = "0201-F3", ["claim"] = "B-040" }, true, "resolved", true,
            new TestEvidenceTarget("claim", "0201", "F3", "B-040", "Active", "approved", "src/analyzers/TestEvidence/.spec/README.md", 91), [],
            new TestEvidenceLocation("Production/Library.cs", 5, 5));
        var input = new TestEvidenceInput("Production/Library.cs", new string('a', 64), "source");
        var wire = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var export = new JsonObject
        {
            ["projectPath"] = "Production/Production.csproj",
            ["targetFramework"] = "net10.0",
            ["configurationName"] = "Debug",
            ["assemblyPath"] = null,
            ["configurationFingerprint"] = new string('c', 64),
            ["sourceFingerprint"] = new string('d', 64),
            ["policyFingerprint"] = new string('e', 64),
            ["methods"] = JsonSerializer.SerializeToNode(new[] { method }, wire),
            ["bindings"] = JsonSerializer.SerializeToNode(new[] { binding }, wire),
            ["inputs"] = JsonSerializer.SerializeToNode(new[] { input }, wire),
            ["requiredCaseScope"] = null,
        };
        var exported = new TestEvidenceExportedAssembly("Production", export.ToJsonString());
        var sha256 = new string('b', 64);

        // When
        var artifact = new TestEvidenceCompilationOnlyArtifactBuilder()
            .Build(exported, sha256, "App/bin/Debug/net10.0/Production.dll", "vstest", "1.0.0", "1");

        // Then
        artifact.ProjectPath.Should().Be("Production/Production.csproj");
        artifact.TargetFramework.Should().Be("net10.0");
        artifact.ConfigurationName.Should().Be("Debug");
        artifact.ConfigurationFingerprint.Should().Be(new string('c', 64));
        artifact.SourceFingerprint.Should().Be(new string('d', 64));
        artifact.PolicyFingerprint.Should().Be(new string('e', 64));
        artifact.AssemblyName.Should().Be("Production");
        artifact.AssemblySha256.Should().Be(sha256);
        artifact.AssemblyPath.Should().Be("App/bin/Debug/net10.0/Production.dll");
        (artifact.AdapterId, artifact.AdapterVersion, artifact.AdapterContractVersion).Should().Be(("vstest", "1.0.0", "1"));
        artifact.Discovery.State.Should().Be(TestEvidenceDiscoveryState.CompilationOnly);
        artifact.Discovery.SessionId.Should().BeNull();
        artifact.Discovery.Methods.Should().BeEquivalentTo([method]);
        artifact.Discovery.Cases.Should().BeEmpty();
        artifact.Bindings.Should().BeEquivalentTo([binding]);
        artifact.Inputs.Should().BeEquivalentTo([input]);
        artifact.Results.State.Should().Be("absent");
        artifact.Results.Cases.Should().BeEmpty();
        artifact.Scenarios.Should().BeEmpty();
    }

    [Fact]
    public void ExportedAssembly_WhenNamed_ShouldTakeItsAssemblyNameTargetFrameworkAndTheCompilationSuffix()
    {
        // Given
        var export = new JsonObject
        {
            ["projectPath"] = "Production/Production.csproj",
            ["targetFramework"] = "net11.0",
            ["configurationName"] = "Debug",
            ["assemblyPath"] = null,
            ["configurationFingerprint"] = new string('c', 64),
            ["sourceFingerprint"] = new string('d', 64),
            ["policyFingerprint"] = new string('e', 64),
            ["methods"] = new JsonArray(),
            ["bindings"] = new JsonArray(),
            ["inputs"] = new JsonArray(),
        };
        var exported = new TestEvidenceExportedAssembly("Fixture.Production", export.ToJsonString());

        // When
        var fileName = new TestEvidenceCompilationOnlyArtifactBuilder().FileName(exported);

        // Then
        fileName.Should().Be("Fixture.Production-net11.0.compilation.json");
    }
}

using System.Security.Cryptography;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.TestEvidence.Mtp.Collector;

namespace Specht.TestEvidence.Mtp.Tests;

/// <summary>
/// The collector's own export read from the test assembly's file, the assembly path it records, and the compilation-only
/// artifacts of the other exports beside it (0201-F3 B-040, B-042, B-043, B-044; decision 0012).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class TestEvidenceMtpCollectorUnitTests
{
    [Fact]
    public void TestAndProductionAssembliesWithExports_WhenExported_ShouldWriteOnlyTheTestApplicationsExport()
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", "App/App.csproj");
        directory.Add("Production", "Production/Production.csproj");

        // When
        new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory).Export();

        // Then
        var artifact = directory.Artifact();
        artifact.Should().NotBeNull("the test application carries an export");
        artifact!["project"]!["path"]!.GetValue<string>().Should().Be("App/App.csproj");
        artifact["assembly"]!["name"]!.GetValue<string>().Should().Be("App");
    }

    [Fact]
    public void TestAssemblyWithoutAnExport_WhenExported_ShouldWriteNoArtifactAtTheOutputPath()
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", null);
        directory.Add("Production", "Production/Production.csproj");

        // When
        new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory).Export();

        // Then
        directory.FileSystem.File.Exists(directory.OutputPath).Should().BeFalse();
    }

    [Fact]
    public void SessionThatWritesAnArtifact_WhenExported_ShouldRecordTheConfiguredAssemblyPath()
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", "App/App.csproj");

        // When
        new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory).Export();

        // Then
        var artifact = directory.Artifact();
        artifact.Should().NotBeNull("the test application carries an export");
        artifact!["assembly"]!["path"]!.GetValue<string>().Should().Be(directory.AssemblyPath);
    }

    [Theory]
    [ClassData(typeof(TestApplicationExportRows))]
    public void ProductionAssemblyWithAnExportInTheBaseDirectory_WhenExported_ShouldWriteOnlyItsCompilationOnlyArtifactWithOrWithoutTheTestApplicationsExport(
        bool testApplicationExports)
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", testApplicationExports ? "App/App.csproj" : null);
        directory.Add("Production", "Production/Production.csproj");

        // When
        new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory).Export();

        // Then
        var folder = directory.FileSystem.Path.GetDirectoryName(directory.OutputPath)!;
        var written = directory.FileSystem.Directory.Exists(folder)
            ? directory.FileSystem.Directory.GetFiles(folder, "*.compilation.json").Select(directory.FileSystem.Path.GetFileName).ToArray()
            : [];
        written.Should().Equal("Production-net10.0.compilation.json");
        var artifact = JsonNode.Parse(directory.FileSystem.File.ReadAllText(folder + "/Production-net10.0.compilation.json"))!;
        artifact["formatVersion"]!.GetValue<int>().Should().Be(4);
        artifact["discovery"]!["state"]!.GetValue<string>().Should().Be("compilationOnly");
        artifact["project"]!["path"]!.GetValue<string>().Should().Be("Production/Production.csproj");
        artifact["assembly"]!["name"]!.GetValue<string>().Should().Be("Production");
        artifact["assembly"]!["sha256"]!.GetValue<string>().Should()
            .Be(Convert.ToHexStringLower(SHA256.HashData(directory.FileSystem.File.ReadAllBytes(directory.Directory + "/Production.dll"))));
        artifact["assembly"]!["path"]!.GetValue<string>().Should().Be("App/bin/Debug/net10.0/Production.dll");
        artifact["adapter"]!["id"]!.GetValue<string>().Should().Be("mtp");
    }
}

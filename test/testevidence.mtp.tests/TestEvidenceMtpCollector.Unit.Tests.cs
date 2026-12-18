using AwesomeAssertions;
using Specht.TestEvidence.Mtp.Collector;

namespace Specht.TestEvidence.Mtp.Tests;

/// <summary>The collector's own export read from the test assembly's file, and the assembly path it records (0201-F3 B-042, B-043, B-044; decision 0012).</summary>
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
}

using System.Security.Cryptography;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.Messages;
using Microsoft.Testing.Platform.Services;
using Microsoft.Testing.Platform.TestHost;
using Specht.TestEvidence.Mtp.Collector;

namespace Specht.TestEvidence.Mtp.Tests;

/// <summary>
/// The collector's own export read from the test assembly's file, the assembly path it records, and the compilation-only
/// artifacts of the other exports beside it, and the discovery state a session's command-line options decide (0201-F3 B-040,
/// B-042, B-043, B-044, B-045; decision 0012).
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

    [Theory]
    [ClassData(typeof(NonSelectionOptionRows))]
    public async Task RunWithNoSelectionOption_WhenExported_ShouldRecordDiscoveryComplete(string? option, string[] arguments)
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", "App/App.csproj", "App.Tests.Case");
        var collector = new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory);
        TestEvidenceMtpCollector.StartSession(new FakeCommandLineOptions(option, arguments));
        await collector.ConsumeAsync(Producer.Instance, new TestNodeUpdateMessage(new SessionUid("session"), new TestNode
        {
            Uid = new TestNodeUid("App.Tests.Case"),
            DisplayName = "Case",
            Properties = new PropertyBag(new TestMethodIdentifierProperty("App", "App", "Tests", "Case", 0, [], "System.Void"),
                PassedTestNodeStateProperty.CachedInstance),
        }), TestContext.Current.CancellationToken);

        // When
        collector.Export();

        // Then
        var artifact = directory.Artifact();
        artifact.Should().NotBeNull("the test application carries an export");
        artifact!["discovery"]!["state"]!.GetValue<string>().Should().Be("complete");
    }

    [Theory]
    [ClassData(typeof(SelectionOptionRows))]
    public async Task RunWithASelectionOption_WhenExported_ShouldRecordDiscoveryDeferred(string option, string[] arguments)
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", "App/App.csproj", "App.Tests.Case");
        var collector = new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory);
        TestEvidenceMtpCollector.StartSession(new FakeCommandLineOptions(option, arguments));
        await collector.ConsumeAsync(Producer.Instance, new TestNodeUpdateMessage(new SessionUid("session"), new TestNode
        {
            Uid = new TestNodeUid("App.Tests.Case"),
            DisplayName = "Case",
            Properties = new PropertyBag(new TestMethodIdentifierProperty("App", "App", "Tests", "Case", 0, [], "System.Void"),
                PassedTestNodeStateProperty.CachedInstance),
        }), TestContext.Current.CancellationToken);

        // When
        collector.Export();

        // Then
        var artifact = directory.Artifact();
        artifact.Should().NotBeNull("the test application carries an export");
        artifact!["discovery"]!["state"]!.GetValue<string>().Should().Be("deferred");
    }

    [Fact]
    public async Task SessionWithoutCommandLineOptions_WhenExported_ShouldRecordDiscoveryDeferred()
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", "App/App.csproj", "App.Tests.Case");
        var collector = new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory);
        TestEvidenceMtpCollector.StartSession(null);
        await collector.ConsumeAsync(Producer.Instance, new TestNodeUpdateMessage(new SessionUid("session"), new TestNode
        {
            Uid = new TestNodeUid("App.Tests.Case"),
            DisplayName = "Case",
            Properties = new PropertyBag(new TestMethodIdentifierProperty("App", "App", "Tests", "Case", 0, [], "System.Void"),
                PassedTestNodeStateProperty.CachedInstance),
        }), TestContext.Current.CancellationToken);

        // When
        collector.Export();

        // Then
        var artifact = directory.Artifact();
        artifact.Should().NotBeNull("the test application carries an export");
        artifact!["discovery"]!["state"]!.GetValue<string>().Should().Be("deferred");
    }

    [Fact]
    public async Task UnfilteredRunReportingANodeWithoutAMethodIdentifier_WhenExported_ShouldRecordDiscoveryDeferred()
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", "App/App.csproj", "App.Tests.Case");
        var collector = new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory);
        TestEvidenceMtpCollector.StartSession(new FakeCommandLineOptions(null, []));
        await collector.ConsumeAsync(Producer.Instance, new TestNodeUpdateMessage(new SessionUid("session"), new TestNode
        {
            Uid = new TestNodeUid("App.Tests.Case"),
            DisplayName = "Case",
            Properties = new PropertyBag(new TestMethodIdentifierProperty("App", "App", "Tests", "Case", 0, [], "System.Void"),
                PassedTestNodeStateProperty.CachedInstance),
        }), TestContext.Current.CancellationToken);
        await collector.ConsumeAsync(Producer.Instance, new TestNodeUpdateMessage(new SessionUid("session"), new TestNode
        {
            Uid = new TestNodeUid("App.Tests.Unidentified"),
            DisplayName = "Unidentified",
            Properties = new PropertyBag(PassedTestNodeStateProperty.CachedInstance),
        }), TestContext.Current.CancellationToken);

        // When
        collector.Export();

        // Then
        var artifact = directory.Artifact();
        artifact.Should().NotBeNull("the test application carries an export");
        artifact!["discovery"]!["state"]!.GetValue<string>().Should().Be("deferred");
    }

    [Fact]
    public async Task SessionHandlerGivenUnfilteredOptions_WhenItStartsTheSession_ShouldLetTheExportRecordDiscoveryComplete()
    {
        // Given
        var directory = new CollectorBaseDirectory();
        directory.Add("App", "App/App.csproj", "App.Tests.Case");
        var collector = new TestEvidenceMtpCollector(directory.FileSystem, directory.Directory);
        var handler = new TestEvidenceMtpSessionHandler();
        handler.UseCommandLineOptions(new FakeCommandLineOptions(null, []));

        // When
        await handler.OnTestSessionStartingAsync(Session.Instance);
        await collector.ConsumeAsync(Producer.Instance, new TestNodeUpdateMessage(Session.Instance.SessionUid, new TestNode
        {
            Uid = new TestNodeUid("App.Tests.Case"),
            DisplayName = "Case",
            Properties = new PropertyBag(new TestMethodIdentifierProperty("App", "App", "Tests", "Case", 0, [], "System.Void"),
                PassedTestNodeStateProperty.CachedInstance),
        }), TestContext.Current.CancellationToken);
        collector.Export();

        // Then
        var artifact = directory.Artifact();
        artifact.Should().NotBeNull("the test application carries an export");
        artifact!["discovery"]!["state"]!.GetValue<string>().Should().Be("complete");
    }

    private sealed class Producer : IDataProducer
    {
        public static Producer Instance { get; } = new();

        /// <inheritdoc />
        public string Uid => "fake.producer";

        /// <inheritdoc />
        public string Version => "1.0.0";

        /// <inheritdoc />
        public string DisplayName => "Fake producer";

        /// <inheritdoc />
        public string Description => "Stands for the test framework that reports the nodes.";

        /// <inheritdoc />
        public Type[] DataTypesProduced => [typeof(TestNodeUpdateMessage)];

        /// <inheritdoc />
        public Task<bool> IsEnabledAsync() => Task.FromResult(true);
    }

    private sealed class Session : ITestSessionContext
    {
        public static Session Instance { get; } = new();

        /// <inheritdoc />
        public SessionUid SessionUid { get; } = new("session");

        /// <inheritdoc />
        public CancellationToken CancellationToken => CancellationToken.None;
    }
}

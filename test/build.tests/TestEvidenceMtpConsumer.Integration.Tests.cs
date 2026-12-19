using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AwesomeAssertions;

namespace Specht.Build.Tests;

[Collection("Repository package builds")]
[Trait("Tier", "Integration")]
public sealed partial class TestEvidenceMtpConsumerIntegrationTests(TestEvidenceMtpConsumerIntegrationTests.MtpConsumers consumers)
    : IClassFixture<TestEvidenceMtpConsumerIntegrationTests.MtpConsumers>
{
    [Theory]
    [ClassData(typeof(SupportedConsumers))]
    public async Task SupportedFrameworkAndPlatform_WhenTestsRunWithThePackage_ShouldRunThemAndWriteAnArtifactRecordingTheirOutcomes(
        string framework, string xunit)
    {
        // Given
        var shape = new ConsumerShape(framework, xunit, Package: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Test.ExitCode.Should().Be(0, consumer.Because);
        consumer.Test.Total.Should().Be(1, consumer.Because);
        consumer.Test.Succeeded.Should().Be(1, consumer.Because);
        consumer.Artifact.Should().NotBeNull(consumer.Because);
        var artifact = consumer.Artifact!.Value;
        var caseId = artifact.GetProperty("discovery").GetProperty("cases").EnumerateArray()
            .Should().ContainSingle(record => record.GetProperty("methodSymbolId").GetString() == PassingMethod, consumer.Because)
            .Subject.GetProperty("caseId").GetString();
        artifact.GetProperty("results").GetProperty("cases").EnumerateArray()
            .Should().ContainSingle(result => result.GetProperty("caseId").GetString() == caseId, consumer.Because)
            .Subject.GetProperty("outcome").GetString().Should().Be("passed", consumer.Because);
    }

    [Theory]
    [ClassData(typeof(OlderPlatformConsumers))]
    public async Task OlderSupportedPlatform_WhenBuiltWithThePackage_ShouldReportNoCompilerErrorAndNoAssemblyVersionConflict(
        string framework, string xunit)
    {
        // Given
        var shape = new ConsumerShape(framework, xunit, Package: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Build.ExitCode.Should().Be(0, consumer.Because);
        consumer.Build.Output.Should().NotMatchRegex(@"error CS\d+", consumer.Because);
        consumer.Build.Output.Should().NotContain("MSB3277", consumer.Because);
        consumer.Build.Output.Should().NotContain("CS1701", consumer.Because);
        consumer.Build.Output.Should().NotContain("CS1702", consumer.Because);
    }

    [Theory]
    [ClassData(typeof(TwinConsumers))]
    public async Task SupportedTestApplication_WhenBuiltWithThePackage_ShouldGainOnlyTheRegistrationAssemblyAsACompileReference(
        string framework, string xunit)
    {
        // Given
        var bare = await Consumer(new ConsumerShape(framework, xunit, Package: false));

        // When
        var consumer = await Consumer(new ConsumerShape(framework, xunit, Package: true));

        // Then
        var added = consumer.References.Keys.Except(bare.References.Keys, StringComparer.OrdinalIgnoreCase);
        added.Should().BeEquivalentTo([RegistrationAssembly], consumer.Because);
    }

    [Theory]
    [ClassData(typeof(TwinConsumers))]
    public async Task SupportedTestApplication_WhenBuiltWithThePackage_ShouldResolveTheSameSystemTextJsonAndPlatformVersionsAsWithout(
        string framework, string xunit)
    {
        // Given
        var bare = await Consumer(new ConsumerShape(framework, xunit, Package: false));

        // When
        var consumer = await Consumer(new ConsumerShape(framework, xunit, Package: true));

        // Then
        foreach (var assembly in new[] { "System.Text.Json.dll", "Microsoft.Testing.Platform.dll" })
        {
            bare.References.Should().ContainKey(assembly, bare.Because);
            consumer.References.Should().ContainKey(assembly, consumer.Because);
            consumer.References[assembly].Should().Be(bare.References[assembly], consumer.Because);
            consumer.RuntimeLibraries.Where(library => library.StartsWith(Path.GetFileNameWithoutExtension(assembly) + "/", StringComparison.Ordinal))
                .Should().BeEquivalentTo(bare.RuntimeLibraries.Where(library =>
                    library.StartsWith(Path.GetFileNameWithoutExtension(assembly) + "/", StringComparison.Ordinal)), consumer.Because);
        }
    }

    [Theory]
    [ClassData(typeof(RegistrationConsumers))]
    public async Task RegistrationAssembly_WhenCopiedToASupportedConsumersOutput_ShouldReferenceThePlatformAtTwoZeroZeroAndNoCollectorAssembly(
        string framework, int frameworkMajor)
    {
        // Given
        var consumer = await Consumer(new ConsumerShape(framework, NewestXunit, Package: true));
        var registration = Path.Combine(consumer.Output, RegistrationAssembly);
        File.Exists(registration).Should().BeTrue(consumer.Because);

        // When
        using var stream = File.OpenRead(registration);
        using var reader = new PEReader(stream);
        var metadata = reader.GetMetadataReader();
        var references = metadata.AssemblyReferences.Select(handle => metadata.GetAssemblyReference(handle))
            .Select(reference => (Name: metadata.GetString(reference.Name), reference.Version)).ToArray();

        // Then
        references.Should().ContainSingle(reference => reference.Name == "Microsoft.Testing.Platform", consumer.Because)
            .Which.Version.Should().Be(new Version(2, 0, 0, 0), consumer.Because);
        references.Select(static reference => reference.Name).Should().NotContain("Specht.Analysis", consumer.Because);
        references.Where(static reference => reference.Name.StartsWith("System.", StringComparison.Ordinal))
            .Should().OnlyContain(reference => reference.Version.Major <= frameworkMajor, consumer.Because);
    }

    [Fact]
    public async Task UnsupportedTargetFramework_WhenBuiltAndRunWithThePackage_ShouldRegisterNoCollectorAndRunItsTestsAsWithout()
    {
        // Given
        var bare = await Consumer(new ConsumerShape(UnsupportedFramework, NewestXunit, Package: false));

        // When
        var consumer = await Consumer(new ConsumerShape(UnsupportedFramework, NewestXunit, Package: true));

        // Then
        bare.Build.ExitCode.Should().Be(0, bare.Because);
        consumer.Build.ExitCode.Should().Be(0, consumer.Because);
        consumer.RegisteringSources.Should().BeEmpty(consumer.Because);
        consumer.Test.ExitCode.Should().Be(bare.Test.ExitCode, consumer.Because);
        consumer.Test.Total.Should().Be(bare.Test.Total, consumer.Because).And.Be(1, consumer.Because);
        consumer.Test.Succeeded.Should().Be(bare.Test.Succeeded, consumer.Because);
        consumer.Artifact.Should().BeNull(consumer.Because);
    }

    [Fact]
    public async Task CollectorThatCannotBeLoaded_WhenTestsRun_ShouldLeaveTheTestsAndTheSessionOutcomeUnchanged()
    {
        // Given
        var bare = await Consumer(new ConsumerShape(BrokenFramework, NewestXunit, Package: false));

        // When
        var consumer = await Consumer(new ConsumerShape(BrokenFramework, NewestXunit, Package: true, BreakCollector: true));

        // Then
        consumer.Build.ExitCode.Should().Be(0, consumer.Because);
        consumer.Broken.Should().NotBeEmpty(consumer.Because);
        consumer.Test.ExitCode.Should().Be(bare.Test.ExitCode, consumer.Because).And.Be(0, consumer.Because);
        consumer.Test.Total.Should().Be(bare.Test.Total, consumer.Because).And.Be(1, consumer.Because);
        consumer.Test.Succeeded.Should().Be(bare.Test.Succeeded, consumer.Because);
    }

    [Fact]
    public async Task CollectorThatCannotBeLoaded_WhenTestsRun_ShouldWriteNoEvidenceArtifact()
    {
        // Given
        var shape = new ConsumerShape(BrokenFramework, NewestXunit, Package: true, BreakCollector: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Build.ExitCode.Should().Be(0, consumer.Because);
        consumer.Broken.Should().NotBeEmpty(consumer.Because);
        consumer.Artifact.Should().BeNull(consumer.Because);
    }

    [Fact]
    public async Task TestApplicationAndProductionProjectWithExports_WhenTestsRun_ShouldWriteOnlyTheTestApplicationsCompilation()
    {
        // Given
        var shape = new ConsumerShape("net11.0", NewestXunit, Package: true, Production: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        using (var production = new PEReader(File.OpenRead(Path.Combine(consumer.Output, "Production.dll"))))
        {
            var metadata = production.GetMetadataReader();
            metadata.TypeDefinitions.Select(metadata.GetTypeDefinition)
                .Should().Contain(type => metadata.GetString(type.Namespace) == "Specht.Generated"
                    && metadata.GetString(type.Name) == "TestEvidenceCompilationExport", consumer.Because);
        }

        consumer.Test.ExitCode.Should().Be(0, consumer.Because);
        consumer.TestArtifact.Should().NotBeNull(consumer.Because);
        var artifact = consumer.TestArtifact!.Value;
        artifact.GetProperty("project").GetProperty("path").GetString().Should().Be("App/App.csproj", consumer.Because);
        artifact.GetProperty("assembly").GetProperty("name").GetString().Should().Be("App", consumer.Because);
    }

    [Fact]
    public async Task SupportedTestApplication_WhenTestsRun_ShouldRecordTheTestAssemblysRepositoryRelativePath()
    {
        // Given
        var shape = new ConsumerShape("net11.0", NewestXunit, Package: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Test.ExitCode.Should().Be(0, consumer.Because);
        consumer.TestArtifact.Should().NotBeNull(consumer.Because);
        consumer.TestArtifact!.Value.GetProperty("assembly").TryGetProperty("path", out var path).Should().BeTrue(consumer.Because);
        path.GetString().Should().Be("App/bin/Debug/net11.0/App.dll", consumer.Because);
    }

    [Fact]
    public async Task TestApplicationReferencingAnExportingProductionProject_WhenTestsRun_ShouldWriteTheProductionCompilationOnlyArtifact()
    {
        // Given
        var shape = new ConsumerShape("net11.0", NewestXunit, Package: true, Production: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Test.ExitCode.Should().Be(0, consumer.Because);
        consumer.CompilationArtifact.Should().NotBeNull(consumer.Because);
        var artifact = consumer.CompilationArtifact!.Value;
        artifact.GetProperty("formatVersion").GetInt32().Should().Be(4, consumer.Because);
        artifact.GetProperty("discovery").GetProperty("state").GetString().Should().Be("compilationOnly", consumer.Because);
        artifact.GetProperty("project").GetProperty("path").GetString().Should().Be("Production/Production.csproj", consumer.Because);
        artifact.GetProperty("assembly").GetProperty("name").GetString().Should().Be("Production", consumer.Because);
        artifact.GetProperty("assembly").GetProperty("path").GetString().Should().Be("App/bin/Debug/net11.0/Production.dll", consumer.Because);
    }

    [Fact]
    public async Task
        TestApplicationWithoutAnExportBesideAnExportingProductionProject_WhenTestsRun_ShouldWriteNoTestArtifactAndTheProductionCompilationOnlyArtifact()
    {
        // Given
        var shape = new ConsumerShape("net11.0", NewestXunit, Package: true, Production: true, AppExport: false);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Test.ExitCode.Should().Be(0, consumer.Because);
        consumer.TestArtifact.Should().BeNull(consumer.Because);
        consumer.CompilationArtifact.Should().NotBeNull(consumer.Because);
        var artifact = consumer.CompilationArtifact!.Value;
        artifact.GetProperty("discovery").GetProperty("state").GetString().Should().Be("compilationOnly", consumer.Because);
        artifact.GetProperty("project").GetProperty("path").GetString().Should().Be("Production/Production.csproj", consumer.Because);
    }

    [Fact]
    public async Task SupportedTestApplication_WhenRunWithNoTestFilter_ShouldRecordDiscoveryComplete()
    {
        // Given
        var shape = new ConsumerShape("net11.0", NewestXunit, Package: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Test.ExitCode.Should().Be(0, consumer.Because);
        consumer.TestArtifact.Should().NotBeNull(consumer.Because);
        consumer.TestArtifact!.Value.GetProperty("discovery").GetProperty("state").GetString().Should().Be("complete", consumer.Because);
    }

    [Fact]
    public async Task TestApplicationWithTwoTests_WhenRunWithAFilterNamingOne_ShouldRecordDiscoveryDeferred()
    {
        // Given
        var shape = new ConsumerShape("net11.0", NewestXunit, Package: true, Filter: true);

        // When
        var consumer = await Consumer(shape);

        // Then
        consumer.Test.ExitCode.Should().Be(0, consumer.Because);
        consumer.Test.Total.Should().Be(1, consumer.Because);
        consumer.TestArtifact.Should().NotBeNull(consumer.Because);
        consumer.TestArtifact!.Value.GetProperty("discovery").GetProperty("state").GetString().Should().Be("deferred", consumer.Because);
    }

    public sealed class SupportedConsumers : TheoryData<string, string>
    {
        public SupportedConsumers()
        {
            Add("net10.0", NewestXunit);
            Add("net11.0", NewestXunit);
            Add("net10.0", PatchBelowXunit);
            Add("net11.0", PatchBelowXunit);
            Add("net10.0", LowestXunit);
            Add("net11.0", LowestXunit);
        }
    }

    public sealed class OlderPlatformConsumers : TheoryData<string, string>
    {
        public OlderPlatformConsumers()
        {
            Add("net10.0", PatchBelowXunit);
            Add("net11.0", PatchBelowXunit);
            Add("net10.0", LowestXunit);
            Add("net11.0", LowestXunit);
        }
    }

    public sealed class TwinConsumers : TheoryData<string, string>
    {
        public TwinConsumers()
        {
            Add("net10.0", NewestXunit);
            Add("net11.0", NewestXunit);
            Add("net10.0", LowestXunit);
        }
    }

    public sealed class RegistrationConsumers : TheoryData<string, int>
    {
        public RegistrationConsumers()
        {
            Add("net10.0", 10);
            Add("net11.0", 11);
        }
    }

    public sealed record ConsumerShape(string Framework, string Xunit, bool Package, bool BreakCollector = false, bool Production = false,
        bool AppExport = true, bool Filter = false)
    {
        public string Name =>
            $"{Framework}-xunit{Xunit}-{(Package ? "package" : "bare")}{(BreakCollector ? "-broken" : "")}{(Production ? "-production" : "")}"
            + (AppExport ? "" : "-noexport") + (Filter ? "-filtered" : "");
    }

    public sealed record Step(int ExitCode, string Output);

    public sealed record TestStep(int ExitCode, string Output, int? Total, int? Succeeded);

    public sealed record ConsumerRun(
        Step Build,
        TestStep Test,
        IReadOnlyDictionary<string, string> References,
        IReadOnlyList<string> RuntimeLibraries,
        string Output,
        IReadOnlyList<string> OutputFiles,
        IReadOnlyList<string> RegisteringSources,
        IReadOnlyList<string> Broken,
        JsonElement? Artifact,
        JsonElement? TestArtifact,
        JsonElement? CompilationArtifact,
        string Because);

    public sealed partial class MtpConsumers : IAsyncDisposable
    {
        public MtpConsumers()
        {
            _work = Path.Combine(_root, ".artifacts", "testevidence-mtp", Guid.NewGuid().ToString("N"));
            _feed = Path.Combine(_work, "feed");
            _package = new Lazy<Task<string>>(Pack);
        }

        public Task<ConsumerRun> Run(ConsumerShape shape) =>
            _runs.GetOrAdd(shape.Name, _ => new Lazy<Task<ConsumerRun>>(() => Arrange(shape))).Value;

        /// <inheritdoc />
        public ValueTask DisposeAsync()
        {
            if (Directory.Exists(_consumers))
            {
                Directory.Delete(_consumers, recursive: true);
            }

            if (Directory.Exists(_feed))
            {
                Directory.Delete(_feed, recursive: true);
            }

            return ValueTask.CompletedTask;
        }

        private static async Task<Step> Dotnet(StringBuilder log, string directory, params string[] arguments)
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = directory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var argument in arguments)
            {
                process.StartInfo.ArgumentList.Add(argument);
            }

            process.Start();
            var stdout = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
            var stderr = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
            await process.WaitForExitAsync(TestContext.Current.CancellationToken);
            var output = await stdout + await stderr;
            log.AppendLine($"== dotnet {string.Join(' ', arguments.Take(2))} exited {process.ExitCode}").AppendLine(output);
            return new Step(process.ExitCode, output);
        }

        private static string FindRepositoryRoot()
        {
            for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, "specht.slnx")))
                {
                    return directory.FullName;
                }
            }

            throw new DirectoryNotFoundException("Could not locate the repository root.");
        }

        private static int? Count(string output, Regex pattern)
        {
            var match = pattern.Match(output);
            return match.Success ? int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : null;
        }

        private static IReadOnlyDictionary<string, string> References(string resultFile)
        {
            var references = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(resultFile))
            {
                return references;
            }

            using var document = JsonDocument.Parse(File.ReadAllText(resultFile));
            if (!document.RootElement.TryGetProperty("Items", out var items) || !items.TryGetProperty("ReferencePath", out var paths))
            {
                return references;
            }

            foreach (var item in paths.EnumerateArray())
            {
                var name = Path.GetFileName(item.GetProperty("Identity").GetString()!);
                var fusion = item.TryGetProperty("FusionName", out var value) ? value.GetString() ?? "" : "";
                references[name] = fusion;
            }

            return references;
        }

        private static IReadOnlyList<string> RuntimeLibraries(string assetsFile)
        {
            if (!File.Exists(assetsFile))
            {
                return [];
            }

            using var document = JsonDocument.Parse(File.ReadAllText(assetsFile));
            return document.RootElement.TryGetProperty("libraries", out var libraries)
                ? libraries.EnumerateObject().Select(static library => library.Name).Order(StringComparer.Ordinal).ToArray()
                : [];
        }

        private static string[] Break(string output, IReadOnlyList<string> files, IReadOnlyList<string> bare, StringBuilder log)
        {
            var broken = files.Except(bare, StringComparer.Ordinal)
                .Where(static file => file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
                    && !Path.GetFileName(file).Equals(RegistrationAssembly, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            foreach (var file in broken)
            {
                File.WriteAllBytes(Path.Combine(output, file), Encoding.ASCII.GetBytes("not an assembly"));
            }

            log.AppendLine("== collector assemblies made unloadable: " + string.Join(", ", broken));
            return broken;
        }

        private static JsonElement? Artifact(string consumer, StringBuilder log)
        {
            var folder = Path.Combine(consumer, "App", "obj", "specht-test-evidence");
            var files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.json") : [];
            log.AppendLine($"== artifact: {files.Length} file(s) under App/obj/specht-test-evidence");
            if (files.Length != 1)
            {
                return null;
            }

            var text = File.ReadAllText(files[0]);
            log.AppendLine(text);
            using var document = JsonDocument.Parse(text);
            return document.RootElement.Clone();
        }

        private static JsonElement? EvidenceFile(string consumer, string name, StringBuilder log)
        {
            var file = Path.Combine(consumer, "App", "obj", "specht-test-evidence", name);
            log.AppendLine($"== evidence file: App/obj/specht-test-evidence/{name} {(File.Exists(file) ? "present" : "absent")}");
            if (!File.Exists(file))
            {
                return null;
            }

            using var document = JsonDocument.Parse(File.ReadAllText(file));
            return document.RootElement.Clone();
        }

        [GeneratedRegex(@"total:\s*(\d+)")]
        private static partial Regex TotalPattern();

        [GeneratedRegex(@"succeeded:\s*(\d+)")]
        private static partial Regex SucceededPattern();

        private async Task<string> Pack()
        {
            var log = new StringBuilder();
            Directory.CreateDirectory(_feed);
            var pack = await Dotnet(log, _root, "pack", "src/codeanalysis/codeanalysis.csproj", "--configuration", "Debug", "--output", _feed,
                "--no-restore");
            var record = await Record("pack", log);
            pack.ExitCode.Should().Be(0, "the analyzer package must pack before any consumer restores it; the pack is recorded in {0}", record);
            var package = Directory.GetFiles(_feed, "Specht.CodeAnalysis.*.nupkg").Should().ContainSingle(record).Subject;
            return Path.GetFileNameWithoutExtension(package)["Specht.CodeAnalysis.".Length..];
        }

        private async Task<ConsumerRun> Arrange(ConsumerShape shape)
        {
            var version = await _package.Value;
            var twin = shape.BreakCollector ? await Run(shape with { Package = false, BreakCollector = false }) : null;
            var log = new StringBuilder();
            var consumer = Path.Combine(_consumers, shape.Name);
            await Write(consumer, shape, version);
            var diag = Path.Combine(consumer, ".diag");
            Directory.CreateDirectory(diag);
            await Dotnet(log, consumer, "restore", "App/App.csproj", "--packages", Path.Combine(_consumers, "packages"));
            var referencesFile = Path.Combine(diag, "references.json");
            await Dotnet(log, consumer, "msbuild", "App/App.csproj", "-t:ResolveReferences", "-getItem:ReferencePath",
                $"-getResultOutputFile:{referencesFile}", "-nologo");
            var build = await Dotnet(log, consumer, "build", "App/App.csproj", "--no-restore");
            var output = Path.Combine(consumer, "App", "bin", "Debug", shape.Framework);
            var outputFiles = Directory.Exists(output)
                ? Directory.GetFiles(output, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(output, file).Replace('\\', '/'))
                    .Order(StringComparer.Ordinal).ToArray()
                : [];
            var broken = twin is null ? [] : Break(output, outputFiles, twin.OutputFiles, log);
            var test = await Dotnet(log, consumer, shape.Filter
                ? ["test", "--project", "App/App.csproj", "--no-build", "--filter-method", "Fixture.App.Cases.Passing"]
                : ["test", "--project", "App/App.csproj", "--no-build"]);
            var registering = Directory.Exists(Path.Combine(consumer, "App", "obj"))
                ? Directory.GetFiles(Path.Combine(consumer, "App", "obj"), "*.cs", SearchOption.AllDirectories)
                    .Where(static file => File.ReadAllText(file).Contains("Specht.TestEvidence", StringComparison.Ordinal))
                    .Select(file => Path.GetRelativePath(consumer, file).Replace('\\', '/')).ToArray()
                : [];
            var artifact = Artifact(consumer, log);
            var testArtifact = EvidenceFile(consumer, $"App-{shape.Framework}.json", log);
            var compilationArtifact = EvidenceFile(consumer, $"Production-{shape.Framework}.compilation.json", log);
            var record = await Record(shape.Name, log);
            return new ConsumerRun(build,
                new TestStep(test.ExitCode, test.Output, Count(test.Output, TotalPattern()), Count(test.Output, SucceededPattern())),
                References(referencesFile), RuntimeLibraries(Path.Combine(consumer, "App", "obj", "project.assets.json")), output, outputFiles, registering,
                broken,
                artifact, testArtifact, compilationArtifact, $"the {shape.Name} consumer run is recorded in {record}");
        }

        private async Task Write(string consumer, ConsumerShape shape, string version)
        {
            using var sdk = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(_root, "global.json"), TestContext.Current.CancellationToken));
            var package = shape.Package
                ? $"""<PackageReference Include="Specht.CodeAnalysis" Version="{version}" PrivateAssets="all" />"""
                : "";
            var rollForward = shape.Framework == UnsupportedFramework ? "<RollForward>Major</RollForward>" : "";
            var productionReference = shape.Production ? """<ProjectReference Include="../Production/Production.csproj" />""" : "";
            var appExport = shape.AppExport ? "" : """<CompilerVisibleProperty Remove="SpechtProjectPath" />""";
            var productionCall = shape.Production ? "_ = Fixture.Production.Library.Value();" : "";
            var secondCase = shape.Filter ? "[Xunit.Fact] public void Second() { }" : "";
            var productionProject = shape.Production
                ? $$""", { "path": "Production/Production.csproj", "targetFrameworks": ["{{shape.Framework}}"] }"""
                : "";
            var files = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["global.json"] = $$"""
                    {
                      "sdk": {{sdk.RootElement.GetProperty("sdk").GetRawText()}},
                      "test": { "runner": "Microsoft.Testing.Platform" }
                    }
                    """,
                ["nuget.config"] = $"""
                    <?xml version="1.0" encoding="utf-8"?>
                    <configuration>
                      <packageSources>
                        <clear />
                        <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
                        <add key="fixture" value="{_feed}" />
                      </packageSources>
                      <packageSourceMapping>
                        <clear />
                        <packageSource key="nuget.org"><package pattern="*" /></packageSource>
                        <packageSource key="fixture"><package pattern="Specht.CodeAnalysis" /></packageSource>
                      </packageSourceMapping>
                    </configuration>
                    """,
                ["Directory.Build.props"] = "<Project />",
                ["Directory.Build.targets"] = "<Project />",
                ["Directory.Packages.props"] =
                    "<Project><PropertyGroup><ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally></PropertyGroup></Project>",
                ["App/App.csproj"] = $"""
                    <Project Sdk="Microsoft.NET.Sdk">
                      <PropertyGroup>
                        <TargetFramework>{shape.Framework}</TargetFramework>
                        <OutputType>Exe</OutputType>
                        <IsPackable>false</IsPackable>
                        {rollForward}
                      </PropertyGroup>
                      <ItemGroup>
                        <PackageReference Include="xunit.v3.mtp-v2" Version="{shape.Xunit}" />
                        {package}
                        {productionReference}
                        {appExport}
                      </ItemGroup>
                    </Project>
                    """,
                ["App/Cases.cs"] = $$"""
                    namespace Fixture.App;

                    public sealed class Cases
                    {
                        [Xunit.Fact]
                        public void Passing()
                        {
                            {{productionCall}}
                        }

                        {{secondCase}}
                    }
                    """,
                [".specht/manifest.json"] = $$"""
                    {
                      "revision": "fixture-r1",
                      "idPatterns": { "feature": "^F[0-9]+$", "claim": "^B-[0-9]+$", "adr": "^ADR-[0-9]+$" },
                      "claimHeading": "Claims",
                      "lifecycleMarkers": { "approved": "approved", "withdrawn": "Withdrawn", "superseded": "Superseded" },
                      "codeAnalysis": {
                        "projects": [{ "path": "App/App.csproj", "targetFrameworks": ["{{shape.Framework}}"] }{{productionProject}}],
                        "features": [{ "feature": "F1" }],
                        "mappings": {
                          "/schemaVersion": "/revision",
                          "/identifiers": "/idPatterns",
                          "/claimsSection": "/claimHeading",
                          "/markers": "/lifecycleMarkers",
                          "/policy": "/codeAnalysis"
                        }
                      }
                    }
                    """,
                [".specht/schema/frontmatter/feature.schema.json"] = """
                    {"type":"object","required":["id","spec_status"],"properties":{"id":{"type":"string"},"spec_status":{"type":"string"}}}
                    """,
                ["claims/.spec/README.md"] = """
                    ---
                    id: F1
                    spec_status: draft
                    ---
                    ## Claims
                    | ID | Status |
                    | --- | --- |
                    | B-001 | Active |
                    """,
            };
            if (shape.Production)
            {
                files["Production/Production.csproj"] = $"""
                    <Project Sdk="Microsoft.NET.Sdk">
                      <PropertyGroup>
                        <TargetFramework>{shape.Framework}</TargetFramework>
                        <IsPackable>false</IsPackable>
                      </PropertyGroup>
                      <ItemGroup>
                        {package}
                      </ItemGroup>
                    </Project>
                    """;
                files["Production/Library.cs"] = """
                    namespace Fixture.Production;

                    public static class Library
                    {
                        public static int Value() => 1;
                    }
                    """;
            }

            foreach (var (relative, content) in files)
            {
                var path = Path.Combine(consumer, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                await File.WriteAllTextAsync(path, content, TestContext.Current.CancellationToken);
            }
        }

        private async Task<string> Record(string name, StringBuilder log)
        {
            Directory.CreateDirectory(_work);
            var path = Path.Combine(_work, name + ".txt");
            await File.WriteAllTextAsync(path, Relativized(log.ToString()), TestContext.Current.CancellationToken);
            return Path.GetRelativePath(_root, path).Replace('\\', '/');
        }

        private string Relativized(string text)
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            foreach (var (path, placeholder) in new[] { (_consumers, "<consumers>"), (_root, "<repository>"), (home, "<home>") })
            {
                foreach (var form in new[] { "/private" + path, path, path.Replace('\\', '/') })
                {
                    text = text.Replace(form, placeholder, StringComparison.Ordinal);
                }
            }

            return text;
        }

        private readonly string _root = FindRepositoryRoot();
        private readonly string _consumers = Path.Combine(Path.GetTempPath(), "specht-mtp-consumers-" + Guid.NewGuid().ToString("N"));
        private readonly string _work;
        private readonly string _feed;
        private readonly Lazy<Task<string>> _package;
        private readonly ConcurrentDictionary<string, Lazy<Task<ConsumerRun>>> _runs = new(StringComparer.Ordinal);
    }

    private async Task<ConsumerRun> Consumer(ConsumerShape shape)
    {
        if (!AppContext.TargetFrameworkName!.EndsWith("v11.0", StringComparison.Ordinal))
        {
            Assert.Skip("The MTP consumer fixtures run once in the .NET 11 test gate.");
        }

        return await consumers.Run(shape);
    }

    private const string RegistrationAssembly = "Specht.TestEvidence.Mtp.dll";
    private const string PassingMethod = "M:Fixture.App.Cases.Passing";
    private const string NewestXunit = "4.0.4";
    private const string PatchBelowXunit = "4.0.3";
    private const string LowestXunit = "3.2.0";
    private const string UnsupportedFramework = "net9.0";
    private const string BrokenFramework = "net11.0";
}

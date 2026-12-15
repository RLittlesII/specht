using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using AwesomeAssertions;

namespace Specht.Build.Tests;

[Collection("Repository package builds")]
[Trait("Tier", "Integration")]
public sealed class CodeAnalysisPackageIntegrationTests
{
    [Fact]
    public async Task DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies()
    {
        if (!AppContext.TargetFrameworkName!.EndsWith("v11.0", StringComparison.Ordinal))
        {
            Assert.Skip("The package integration test runs once in the .NET 11 test gate.");
        }

        // Given
        var root = FindRepositoryRoot();
        var output = Path.Combine(root, ".artifacts", "codeanalysis-package-tests", Guid.NewGuid().ToString("N"));
        var consumer = Path.Combine(Path.GetTempPath(), "specht-codeanalysis-consumer-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);

        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            process.StartInfo.ArgumentList.Add("pack");
            process.StartInfo.ArgumentList.Add("src/codeanalysis/codeanalysis.csproj");
            process.StartInfo.ArgumentList.Add("--configuration");
            process.StartInfo.ArgumentList.Add("Debug");
            process.StartInfo.ArgumentList.Add("--output");
            process.StartInfo.ArgumentList.Add(output);
            process.StartInfo.ArgumentList.Add("--no-restore");

            // When
            process.Start();
            var stdout = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
            var stderr = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
            await process.WaitForExitAsync(TestContext.Current.CancellationToken);
            var result = await stdout + await stderr;

            // Then
            process.ExitCode.Should().Be(0, result);
            var package = Directory.GetFiles(output, "Specht.CodeAnalysis.*.nupkg").Should().ContainSingle().Subject;
            var version = Path.GetFileNameWithoutExtension(package)["Specht.CodeAnalysis.".Length..];
            using var archive = ZipFile.OpenRead(package);
            var entries = archive.Entries.Select(static entry => entry.FullName).ToArray();
            entries.Should().Contain("analyzers/dotnet/cs/Specht.Analysis.dll");
            entries.Should().Contain("analyzers/dotnet/cs/Specht.Codefixes.dll");
            entries.Should().Contain("analyzers/dotnet/cs/JsonSchema.Net.dll");
            entries.Should().NotContain(static entry => entry.StartsWith("analyzers/dotnet/cs/Microsoft.CodeAnalysis", StringComparison.Ordinal));
            entries.Should().Contain("build/Specht.CodeAnalysis.props");
            entries.Should().Contain("build/Specht.CodeAnalysis.targets");

            var nuspec = archive.Entries.Single(static entry => entry.FullName.EndsWith(".nuspec", StringComparison.Ordinal));
            using var stream = nuspec.Open();
            var metadata = XDocument.Load(stream).Descendants().Single(static element => element.Name.LocalName == "metadata");
            var icon = metadata.Element(metadata.Name.Namespace + "icon")?.Value;
            icon.Should().Be("specht-book-avatar.png");
            entries.Should().Contain("specht-book-avatar.png");
            metadata.Descendants().Where(static element => element.Name.LocalName == "dependency").Should().BeEmpty();
            entries.Should().NotContain(static entry => entry.StartsWith("lib/", StringComparison.Ordinal));

            // And the version remains aligned with the tool release.
            var toolPackage = await Pack(root, "src/tool/tool.csproj", output, "specht.tool");
            Path.GetFileNameWithoutExtension(toolPackage)["specht.tool.".Length..].Should().Be(version);

            // And a consumer build receives real manifest, Feature and schema contents through AdditionalFiles.
            Directory.CreateDirectory(Path.Combine(consumer, ".specht", "schema", "frontmatter"));
            Directory.CreateDirectory(Path.Combine(consumer, "src", "Feature", ".spec"));
            Directory.CreateDirectory(Path.Combine(consumer, ".spec", "adr"));
            await File.WriteAllTextAsync(Path.Combine(consumer, "Consumer.csproj"), $"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup>
                  <ItemGroup><PackageReference Include="Specht.CodeAnalysis" Version="{version}" /></ItemGroup>
                  <ItemGroup><SpechtTestEvidence Include="evidence/Sample.json" /></ItemGroup>
                  <ItemGroup><SpechtAdditionalRecords Include="decisions/ADR-0002.md" SpechtInputKind="adr" /></ItemGroup>
                  <Target Name="PrintSpechtInputs" BeforeTargets="CoreCompile">
                    <Message Importance="high" Text="SPECHT-ROOT=$(SpechtRoot)" />
                    <Message Importance="high" Text="SPECHT-INPUT:%(AdditionalFiles.SpechtInputKind)|%(AdditionalFiles.SpechtRelativePath)" />
                    <Message Importance="high" Text="SPECHT-ANALYZER:%(Analyzer.Identity)" />
                  </Target>
                </Project>
                """, TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(Path.Combine(consumer, ".specht", "manifest.json"), """
                {
                  "revision":"consumer-r7",
                  "idPatterns":{"feature":"^F[0-9]+$","claim":"^B-[0-9]+$","adr":"^ADR-[0-9]+$"},
                  "claimHeading":"Claims",
                  "lifecycleMarkers":{"approved":"approved","withdrawn":"Withdrawn","superseded":"Superseded"},
                  "codeAnalysis":{
                    "projects":[{"path":"Consumer.csproj","targetFrameworks":["net10.0"]}],
                    "features":[{"feature":"F1"}],
                    "records":{
                      "adrProfiles":[{
                        "glob":".spec/adr/*.md","owner":"repository",
                        "identity":{"headingLevel":1,"separator":": "},
                        "lifecycle":{"section":"Status","firstWord":true}
                      }]
                    },
                    "mappings":{"/schemaVersion":"/revision","/identifiers":"/idPatterns","/claimsSection":"/claimHeading","/markers":"/lifecycleMarkers"}
                  }
                }
                """, TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(Path.Combine(consumer, ".specht", "schema", "frontmatter", "feature.schema.json"), """
                {"type":"object","required":["id","spec_status"],"properties":{"id":{"type":"string"},"spec_status":{"type":"string"}}}
                """, TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(Path.Combine(consumer, "src", "Feature", ".spec", "README.md"), """
                ---
                id: F1
                spec_status: draft
                ---
                ## Claims
                | ID | Status |
                | --- | --- |
                | B-001 | Active |
                """, TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(Path.Combine(consumer, "Consumer.cs"), "internal sealed class Consumer;", TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(
                Path.Combine(consumer, "src", "Feature", ".spec", "adoption.feature"), "Feature: Consumer adoption\n",
                TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(
                Path.Combine(consumer, ".spec", "adr", "ADR-0001.md"), "# ADR-0001: Package inputs\n\n## Status\n\nAccepted.\n",
                TestContext.Current.CancellationToken);
            Directory.CreateDirectory(Path.Combine(consumer, "evidence"));
            await File.WriteAllTextAsync(Path.Combine(consumer, "evidence", "Sample.json"), "{}", TestContext.Current.CancellationToken);
            Directory.CreateDirectory(Path.Combine(consumer, "decisions"));
            await File.WriteAllTextAsync(
                Path.Combine(consumer, "decisions", "ADR-0002.md"), "# ADR-0002: Declared records\n\n## Status\n\nAccepted.\n",
                TestContext.Current.CancellationToken);

            var (ExitCode, Output) = await Run(root, "restore", Path.Combine(consumer, "Consumer.csproj"), "--source", output, "--packages",
                Path.Combine(consumer, "packages"), "--source",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages"));
            ExitCode.Should().Be(0, Output);
            var designTime = await Run(root, "msbuild", Path.Combine(consumer, "Consumer.csproj"), "-target:PrintSpechtInputs",
                "-property:DesignTimeBuild=true");
            designTime.ExitCode.Should().Be(0, designTime.Output);
            designTime.Output.Should().Contain($"SPECHT-ROOT={consumer}");
            designTime.Output.Should().Contain("SPECHT-INPUT:configuration|.specht/manifest.json");
            designTime.Output.Should().Contain("SPECHT-INPUT:feature|src/Feature/.spec/README.md");
            designTime.Output.Should().Contain("SPECHT-INPUT:schema|.specht/schema/frontmatter/feature.schema.json");
            designTime.Output.Should().Contain("SPECHT-INPUT:scenario|src/Feature/.spec/adoption.feature");
            designTime.Output.Should().Contain("SPECHT-INPUT:adr|.spec/adr/ADR-0001.md");
            designTime.Output.Should().Contain("SPECHT-ANALYZER:").And.Contain("JsonSchema.Net.dll");

            // And declared test evidence is delivered under the input kind the analyzer's test-method recognition reads.
            designTime.Output.Should().Contain("SPECHT-INPUT:test-evidence|evidence/Sample.json");

            // And a record declared in the project body is delivered under the kind the consumer sets.
            designTime.Output.Should().Contain("SPECHT-INPUT:adr|decisions/ADR-0002.md");

            // And standard compiler suppression controls presentation without changing input delivery.
            await File.WriteAllTextAsync(Path.Combine(consumer, "src", "Feature", ".spec", "README.md"), "invalid frontmatter\n",
                TestContext.Current.CancellationToken);
            var overridden = await Run(root, "build", Path.Combine(consumer, "Consumer.csproj"), "--no-restore", "--verbosity", "normal",
                "-p:UseSharedCompilation=false", "-p:NoWarn=SPCT0001");
            overridden.ExitCode.Should().Be(0, overridden.Output);
            overridden.Output.Should().NotContain("error SPCT0001");
            overridden.Output.Should().NotContain("AD0001");
            overridden.Output.Should().Contain("SPECHT-INPUT:feature|src/Feature/.spec/README.md");
        }
        finally
        {
            Directory.Delete(output, recursive: true);
            if (Directory.Exists(consumer))
            {
                Directory.Delete(consumer, recursive: true);
            }
        }
    }

    [Fact]
    public async Task DeploymentProject_WhenPacked_ShouldCarryTheVsTestLoggerFilesPerTargetFrameworkAndNoTestPlatformAssembly()
    {
        if (!AppContext.TargetFrameworkName!.EndsWith("v11.0", StringComparison.Ordinal))
        {
            Assert.Skip("The package integration test runs once in the .NET 11 test gate.");
        }

        // Given
        var root = FindRepositoryRoot();
        var output = Path.Combine(root, ".artifacts", "codeanalysis-package-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);

        try
        {
            // When
            var package = await Pack(root, "src/codeanalysis/codeanalysis.csproj", output, "Specht.CodeAnalysis");

            // Then
            using var archive = ZipFile.OpenRead(package);
            var entries = archive.Entries.Select(static entry => entry.FullName).ToArray();
            entries.Where(static entry => entry.StartsWith("build/vstest/", StringComparison.Ordinal)).Should().BeEquivalentTo(
                from framework in new[] { "net10.0", "net11.0" }
                from file in new[]
                {
                    "Specht.TestEvidence.VsTest.TestLogger.dll", "Specht.Analysis.dll", "TestableIO.System.IO.Abstractions.Wrappers.dll",
                    "Testably.Abstractions.FileSystem.Interface.dll",
                }
                select $"build/vstest/{framework}/{file}");
            entries.Select(static entry => entry[(entry.LastIndexOf('/') + 1)..]).Should().NotContain(static file =>
                file.StartsWith("Microsoft.TestPlatform.", StringComparison.Ordinal)
                || file.StartsWith("Microsoft.VisualStudio.TestPlatform.", StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    [Fact]
    public async Task McpProject_WhenPacked_ShouldCarryTheSpechtMcpToolSettingsAtTheVersionOfTheToolAndTheAnalyzerPackages()
    {
        if (!AppContext.TargetFrameworkName!.EndsWith("v11.0", StringComparison.Ordinal))
        {
            Assert.Skip("The package integration test runs once in the .NET 11 test gate.");
        }

        // Given
        var root = FindRepositoryRoot();
        var output = Path.Combine(root, ".artifacts", "codeanalysis-package-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);

        try
        {
            // When
            var mcp = await Pack(root, "src/mcp/mcp.csproj", output, "specht.mcp");
            var tool = await Pack(root, "src/tool/tool.csproj", output, "specht.tool");
            var analysis = await Pack(root, "src/codeanalysis/codeanalysis.csproj", output, "Specht.CodeAnalysis");

            // Then
            var version = Path.GetFileNameWithoutExtension(mcp)["specht.mcp.".Length..];
            Path.GetFileNameWithoutExtension(tool)["specht.tool.".Length..].Should().Be(version);
            Path.GetFileNameWithoutExtension(analysis)["Specht.CodeAnalysis.".Length..].Should().Be(version);
            using var archive = ZipFile.OpenRead(mcp);
            var settings = archive.Entries.Where(static entry => entry.Name == "DotnetToolSettings.xml").ToArray();
            settings.Should().NotBeEmpty();
            foreach (var entry in settings)
            {
                using var stream = entry.Open();
                XDocument.Load(stream).Descendants().Single(static element => element.Name.LocalName == "Command")
                    .Attribute("Name")!.Value.Should().Be("specht-mcp");
            }
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    [Fact]
    public async Task ConsumerRoot_WhenItSetsNoScenarioInputProperty_ShouldDeliverTheCentralFeatureTreeAsScenarioInputs()
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-central-tree-").FullName;

        try
        {
            WriteCentralTree(consumer);

            // When
            var output = await EvaluateScenarioInputs(consumer);

            // Then
            output.Should().Contain("SPECHT-INPUT:scenario|.spec/features/central.feature");
            output.Should().Contain("SPECHT-INPUT:scenario|.spec/features/nested/deeper.feature");
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Fact]
    public async Task ConsumerRoot_WhenItNarrowsTheScenarioInputProperty_ShouldReplaceTheDefaultAndOmitTheCentralFeatureTree()
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-central-tree-").FullName;

        try
        {
            WriteCentralTree(consumer);

            // When
            var output = await EvaluateScenarioInputs(consumer, "-property:SpechtScenarioInputs=src/**/*.feature");

            // Then
            output.Should().Contain("SPECHT-INPUT:scenario|src/Feature/.spec/narrow.feature");
            output.Should().NotContain(".spec/features/");
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Fact]
    public async Task ConsumerRoot_WhenItSetsAnInputExclusionBeforeTheImport_ShouldKeepItAndAppendTheGeneratedAndToolFolderDefaults()
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-input-exclude-").FullName;

        try
        {
            Directory.CreateDirectory(Path.Combine(consumer, ".specht"));
            File.WriteAllText(Path.Combine(consumer, ".specht", "manifest.json"), "{}");
            foreach (var folder in new[] { "src/Feature", "drafts/old", ".artifacts/generated", ".claude/worktrees/copy", "tools/bin/copy" })
            {
                Directory.CreateDirectory(Path.Combine(consumer, folder, ".spec"));
                File.WriteAllText(Path.Combine(consumer, folder, ".spec", "README.md"), "# Specification\n");
            }

            File.WriteAllText(Path.Combine(consumer, "Probe.proj"), $"""
                <Project>
                  <PropertyGroup>
                    <SpechtInputExclude>$(MSBuildThisFileDirectory)drafts/**</SpechtInputExclude>
                  </PropertyGroup>
                  <Import Project="{Path.Combine(FindRepositoryRoot(), "src", "codeanalysis", "build", "Specht.CodeAnalysis.props")}" />
                  <Target Name="PrintSpechtInputs">
                    <Message Importance="high" Text="SPECHT-INPUT:%(AdditionalFiles.SpechtInputKind)|%(AdditionalFiles.SpechtRelativePath)" />
                  </Target>
                </Project>
                """);

            // When
            var output = await EvaluateScenarioInputs(consumer);

            // Then
            output.Should().Contain("SPECHT-INPUT:feature|src/Feature/.spec/README.md");
            output.Should().NotContain("drafts/old/.spec/README.md");
            output.Should().NotContain(".artifacts/generated/.spec/README.md");
            output.Should().NotContain(".claude/worktrees/copy/.spec/README.md");
            output.Should().NotContain("tools/bin/copy/.spec/README.md");
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Fact]
    public async Task SchemaFile_WhenUnderAPathTheInputExclusionMatches_ShouldNotBeDelivered()
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-schema-exclude-").FullName;

        try
        {
            Directory.CreateDirectory(Path.Combine(consumer, ".specht", "schema", "frontmatter", "legacy"));
            File.WriteAllText(Path.Combine(consumer, ".specht", "manifest.json"), "{}");
            File.WriteAllText(Path.Combine(consumer, ".specht", "schema", "frontmatter", "feature.schema.json"), "{}");
            File.WriteAllText(Path.Combine(consumer, ".specht", "schema", "frontmatter", "legacy", "feature.schema.json"), "{}");
            File.WriteAllText(Path.Combine(consumer, "Probe.proj"), $"""
                <Project>
                  <Import Project="{Path.Combine(FindRepositoryRoot(), "src", "codeanalysis", "build", "Specht.CodeAnalysis.props")}" />
                  <PropertyGroup>
                    <SpechtInputExclude>$(SpechtInputExclude);$(SpechtRoot)/.specht/schema/frontmatter/legacy/**</SpechtInputExclude>
                  </PropertyGroup>
                  <Target Name="PrintSpechtInputs">
                    <Message Importance="high" Text="SPECHT-INPUT:%(AdditionalFiles.SpechtInputKind)|%(AdditionalFiles.SpechtRelativePath)" />
                  </Target>
                </Project>
                """);

            // When
            var output = await EvaluateScenarioInputs(consumer);

            // Then
            output.Should().Contain("SPECHT-INPUT:schema|.specht/schema/frontmatter/feature.schema.json");
            output.Should().NotContain(".specht/schema/frontmatter/legacy/");
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Fact]
    public async Task MtpTestProject_WhenItDoesNotSetCollectTestEvidence_ShouldRegisterTheBuilderHookReferenceTheCollectorAndWriteTheRunnerConfiguration()
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-runner-integration-").FullName;

        try
        {
            WriteRunnerProbe(consumer, "MTP", null);

            // When
            var evaluated = await EvaluateRunnerIntegration(consumer);

            // Then
            Identities(evaluated, "TestingPlatformBuilderHook").Should().Contain("D8CB5E70-324E-42A5-9A61-75B6D2AC1084");
            Identities(evaluated, "Reference").Should()
                .Contain(static reference => reference.EndsWith("Specht.TestEvidence.Mtp.dll", StringComparison.Ordinal));
            TargetPaths(evaluated).Should().Contain("specht-collector/Specht.TestEvidence.Collector.dll");
            File.Exists(Path.Combine(consumer, "bin", "specht.test-evidence.config.json")).Should().BeTrue();
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Fact]
    public async Task VsTestProject_WhenItDoesNotSetCollectTestEvidence_ShouldRegisterTheSpechtLoggerItsAdapterPathAndWriteTheRunnerConfiguration()
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-runner-integration-").FullName;

        try
        {
            WriteRunnerProbe(consumer, "VSTest", null);

            // When
            var evaluated = await EvaluateRunnerIntegration(consumer);

            // Then
            Property(evaluated, "VSTestLogger").Split(';').Should().Contain("specht");
            Property(evaluated, "VSTestTestAdapterPath").Split(';').Should()
                .Contain(static path => path.EndsWith("build/vstest/net10.0", StringComparison.Ordinal));
            File.Exists(Path.Combine(consumer, "bin", "specht.test-evidence.config.json")).Should().BeTrue();
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Theory]
    [ClassData(typeof(CollectTestEvidenceOptOuts))]
    public async Task TestProject_WhenItSetsCollectTestEvidenceToFalse_ShouldRegisterNoEvidenceCollectorWithItsRunner(string runner, string value)
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-runner-opt-out-").FullName;

        try
        {
            WriteRunnerProbe(consumer, runner, value);

            // When
            var evaluated = await EvaluateRunnerIntegration(consumer);

            // Then
            Identities(evaluated, "TestingPlatformBuilderHook").Should().NotContain("D8CB5E70-324E-42A5-9A61-75B6D2AC1084");
            Identities(evaluated, "Reference").Should().NotContain(static reference => reference.Contains("build/runner/", StringComparison.Ordinal));
            TargetPaths(evaluated).Should().NotContain(static path => path.StartsWith("specht-collector/", StringComparison.Ordinal));
            Property(evaluated, "VSTestLogger").Split(';').Should().NotContain("specht");
            Property(evaluated, "VSTestTestAdapterPath").Should().NotContain("build/vstest/");
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Theory]
    [ClassData(typeof(CollectTestEvidenceOptOuts))]
    public async Task TestProject_WhenItSetsCollectTestEvidenceToFalse_ShouldWriteNoRunnerConfiguration(string runner, string value)
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-runner-opt-out-").FullName;

        try
        {
            WriteRunnerProbe(consumer, runner, value);

            // When
            await EvaluateRunnerIntegration(consumer);

            // Then
            File.Exists(Path.Combine(consumer, "bin", "specht.test-evidence.config.json")).Should().BeFalse();
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    [Fact]
    public async Task TestProject_WhenItSetsCollectTestEvidenceToFalse_ShouldStillDeliverSuppliedEvidenceRecordsAndTheDefaultInputs()
    {
        // Given
        var consumer = Directory.CreateTempSubdirectory("specht-runner-opt-out-").FullName;

        try
        {
            WriteRunnerProbe(consumer, "VSTest", "false", $"""
                <Import Project="{Path.Combine(FindRepositoryRoot(), "src", "codeanalysis", "build", "Specht.CodeAnalysis.props")}" />
                <ItemGroup>
                  <SpechtTestEvidence Include="evidence/Sample.json" />
                  <SpechtAdditionalRecords Include="decisions/ADR-0002.md" SpechtInputKind="adr" />
                </ItemGroup>
                """);
            Directory.CreateDirectory(Path.Combine(consumer, ".specht", "schema", "frontmatter"));
            Directory.CreateDirectory(Path.Combine(consumer, "src", "Feature", ".spec"));
            Directory.CreateDirectory(Path.Combine(consumer, "evidence"));
            Directory.CreateDirectory(Path.Combine(consumer, "decisions"));
            File.WriteAllText(Path.Combine(consumer, ".specht", "manifest.json"), "{}");
            File.WriteAllText(Path.Combine(consumer, ".specht", "schema", "frontmatter", "feature.schema.json"), "{}");
            File.WriteAllText(Path.Combine(consumer, "src", "Feature", ".spec", "README.md"), "# Specification\n");
            File.WriteAllText(Path.Combine(consumer, "src", "Feature", ".spec", "adoption.feature"), "Feature: Adoption\n");
            File.WriteAllText(Path.Combine(consumer, "evidence", "Sample.json"), "{}");
            File.WriteAllText(Path.Combine(consumer, "decisions", "ADR-0002.md"), "# ADR-0002: Declared records\n");
            // When
            var evaluated = await EvaluateRunnerIntegration(consumer);

            // Then
            var inputs = evaluated["Items"]!["AdditionalFiles"]!.AsArray()
                .Select(static item => $"{item!["SpechtInputKind"]}|{item["SpechtRelativePath"]}").ToArray();
            inputs.Should().Contain("test-evidence|evidence/Sample.json");
            inputs.Should().Contain("adr|decisions/ADR-0002.md");
            inputs.Should().Contain("configuration|.specht/manifest.json");
            inputs.Should().Contain("feature|src/Feature/.spec/README.md");
            inputs.Should().Contain("scenario|src/Feature/.spec/adoption.feature");
            inputs.Should().Contain("schema|.specht/schema/frontmatter/feature.schema.json");
        }
        finally
        {
            Directory.Delete(consumer, recursive: true);
        }
    }

    private static void WriteRunnerProbe(string consumer, string runner, string? collect, string imports = "")
    {
        var build = Path.Combine(consumer, "build");
        Directory.CreateDirectory(Path.Combine(build, "runner", "net10.0", "collector"));
        Directory.CreateDirectory(Path.Combine(build, "vstest", "net10.0"));
        File.Copy(Path.Combine(FindRepositoryRoot(), "src", "codeanalysis", "build", "Specht.CodeAnalysis.targets"),
            Path.Combine(build, "Specht.CodeAnalysis.targets"));
        File.WriteAllText(Path.Combine(build, "runner", "net10.0", "Specht.TestEvidence.Mtp.dll"), string.Empty);
        File.WriteAllText(Path.Combine(build, "runner", "net10.0", "collector", "Specht.TestEvidence.Collector.dll"), string.Empty);
        File.WriteAllText(Path.Combine(build, "vstest", "net10.0", "Specht.TestEvidence.VsTest.TestLogger.dll"), string.Empty);
        var setting = collect is null ? string.Empty : $"<SpechtCollectTestEvidence>{collect}</SpechtCollectTestEvidence>";
        File.WriteAllText(Path.Combine(consumer, "Probe.proj"), $"""
            <Project>
              <PropertyGroup>
                <SpechtRoot>$(MSBuildThisFileDirectory)</SpechtRoot>
                <TargetFramework>net10.0</TargetFramework>
                <IsTestProject>true</IsTestProject>
                <IsTestingPlatformApplication>{(runner == "MTP" ? "true" : "false")}</IsTestingPlatformApplication>
                <TargetDir>$(MSBuildThisFileDirectory)bin/</TargetDir>
                <TargetPath>$(MSBuildThisFileDirectory)bin/Probe.dll</TargetPath>
                {setting}
              </PropertyGroup>
              {imports}
              <Import Project="build/Specht.CodeAnalysis.targets" />
              <Target Name="ResolveAssemblyReferences" />
              <Target Name="Build" />
            </Project>
            """);
    }

    private static async Task<JsonNode> EvaluateRunnerIntegration(string consumer)
    {
        var result = Path.Combine(consumer, "evaluation.json");
        var (ExitCode, Output) = await Run(consumer, "msbuild", Path.Combine(consumer, "Probe.proj"), "-target:ResolveAssemblyReferences;Build",
            "-getItem:TestingPlatformBuilderHook", "-getItem:Reference", "-getItem:ContentWithTargetPath", "-getItem:AdditionalFiles",
            "-getProperty:VSTestLogger", "-getProperty:VSTestTestAdapterPath", $"-getResultOutputFile:{result}", "-nologo");
        ExitCode.Should().Be(0, Output);
        return JsonNode.Parse(File.ReadAllText(result))!;
    }

    private static string[] Identities(JsonNode evaluated, string item) =>
        evaluated["Items"]?[item]?.AsArray().Select(static node => node!["Identity"]!.GetValue<string>().Replace('\\', '/')).ToArray() ?? [];

    private static string[] TargetPaths(JsonNode evaluated) =>
        evaluated["Items"]?["ContentWithTargetPath"]?.AsArray()
            .Select(static node => node!["TargetPath"]!.GetValue<string>().Replace('\\', '/')).ToArray() ?? [];

    private static string Property(JsonNode evaluated, string property) =>
        evaluated["Properties"]![property]!.GetValue<string>().Replace('\\', '/');

    private static void WriteCentralTree(string consumer)
    {
        Directory.CreateDirectory(Path.Combine(consumer, ".specht"));
        Directory.CreateDirectory(Path.Combine(consumer, ".spec", "features", "nested"));
        Directory.CreateDirectory(Path.Combine(consumer, "src", "Feature", ".spec"));
        File.WriteAllText(Path.Combine(consumer, ".specht", "manifest.json"), "{}");
        File.WriteAllText(Path.Combine(consumer, ".spec", "features", "central.feature"), "Feature: Central\n");
        File.WriteAllText(Path.Combine(consumer, ".spec", "features", "nested", "deeper.feature"), "Feature: Deeper\n");
        File.WriteAllText(Path.Combine(consumer, "src", "Feature", ".spec", "narrow.feature"), "Feature: Narrow\n");
        File.WriteAllText(Path.Combine(consumer, "Probe.proj"), $"""
            <Project>
              <Import Project="{Path.Combine(FindRepositoryRoot(), "src", "codeanalysis", "build", "Specht.CodeAnalysis.props")}" />
              <Target Name="PrintSpechtInputs">
                <Message Importance="high" Text="SPECHT-INPUT:%(AdditionalFiles.SpechtInputKind)|%(AdditionalFiles.SpechtRelativePath)" />
              </Target>
            </Project>
            """);
    }

    private static async Task<string> EvaluateScenarioInputs(string consumer, params string[] properties)
    {
        var (ExitCode, Output) = await Run(consumer, ["msbuild", Path.Combine(consumer, "Probe.proj"), "-target:PrintSpechtInputs", .. properties]);
        ExitCode.Should().Be(0, Output);
        return Output;
    }

    private static async Task<string> Pack(string root, string project, string output, string packageId)
    {
        var (ExitCode, Output) = await Run(root, "pack", project, "--configuration", "Debug", "--output", output, "--no-restore");
        ExitCode.Should().Be(0, Output);
        return Directory.GetFiles(output, packageId + ".*.nupkg").Should().ContainSingle().Subject;
    }

    private static async Task<(int ExitCode, string Output)> Run(string root, params string[] arguments)
    {
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = root,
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
        return (process.ExitCode, await stdout + await stderr);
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
}

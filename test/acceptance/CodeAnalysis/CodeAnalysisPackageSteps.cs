using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using AwesomeAssertions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Reqnroll;
using Specht.Model;
using Specht.Tool.Features.Evidence;
using Specht.Tool.Features.Evidence.Contract;
using YamlDotNet.RepresentationModel;

namespace Specht.Acceptance.CodeAnalysis;

[Binding]
[Scope(Feature = "Consumer analysis adoption")]
public sealed partial class CodeAnalysisPackageSteps(PackedTool tool) : IDisposable
{
    /// <inheritdoc />
    public void Dispose()
    {
        if (_consumer is not null && Directory.Exists(_consumer))
        {
            Directory.Delete(_consumer, recursive: true);
        }
    }

    [Given("a consumer installing Specht.CodeAnalysis through a private PackageReference")]
    public void GivenPrivatePackageReference() => _privateReference = true;

    [When("the package is consumed")]
    public async Task WhenPackageIsConsumed()
    {
        _privateReference.Should().BeTrue();
        _analysisPackage = await tool.CodeAnalysisPackageAsync();
    }

    [Then("analyzers, code fixes and build integration are available")]
    public void ThenPackageAssetsAreAvailable()
    {
        using var archive = OpenAnalysisPackage();
        var entries = archive.Entries.Select(static entry => entry.FullName).ToArray();
        entries.Should().Contain("analyzers/dotnet/cs/Specht.Analysis.dll");
        entries.Should().Contain("analyzers/dotnet/cs/Specht.Codefixes.dll");
        entries.Should().Contain("build/Specht.CodeAnalysis.props");
        entries.Should().Contain("build/Specht.CodeAnalysis.targets");
    }

    [Then("no application runtime dependency is introduced")]
    public void ThenNoApplicationRuntimeDependency()
    {
        using var archive = OpenAnalysisPackage();
        var metadata = Metadata(archive);
        metadata.Descendants().Where(static element => element.Name.LocalName == "dependency").Should().BeEmpty();
        archive.Entries.Should().NotContain(static entry => entry.FullName.StartsWith("lib/", StringComparison.Ordinal));
    }

    [Given("a repository release")]
    public void GivenRepositoryRelease() => _repositoryRelease = true;

    [When("analysis and tool packages are produced")]
    public async Task WhenBothPackagesAreProduced()
    {
        _repositoryRelease.Should().BeTrue();
        _analysisPackage = await tool.CodeAnalysisPackageAsync();
        _toolPackage = await tool.PackageAsync();
    }

    [Then("both use the repository release version")]
    public void ThenPackageVersionsMatch()
    {
        VersionOf(_analysisPackage!, "Specht.CodeAnalysis.").Should().Be(VersionOf(_toolPackage!, "specht.tool."));
    }

    [Then("both are published to nuget.org")]
    public void ThenBothPackagesArePublishedToNuGetOrg()
    {
        var stream = new YamlStream();
        using var workflow = File.OpenText(Path.Combine(tool.Repository, ".github", "workflows", "release.yml"));
        stream.Load(workflow);
        var root = (YamlMappingNode) stream.Documents[0].RootNode;
        var jobs = (YamlMappingNode) root["jobs"];
        var publish = (YamlMappingNode) jobs["publish"];
        var steps = ((YamlSequenceNode) publish["steps"]).Cast<YamlMappingNode>().ToArray();
        steps.Should().Contain(static step => step.Children.ContainsKey("uses") && step["uses"].ToString() == "NuGet/login@v1");
        steps.Should().ContainSingle(static step => step["name"].ToString() == "Push release packages")
            .Which["run"].ToString().TrimEnd().Should().Be("./build.cmd --target PushReleasePackages");
    }

    [Given("different installed package versions with compatible schema and evidence contracts")]
    public void GivenCompatibleContracts() => _compatibleContracts = true;

    [When("interoperability is evaluated")]
    public async Task WhenInteroperabilityIsEvaluated()
    {
        _compatibleContracts.Should().BeTrue();
        _analysisPackage = await tool.CodeAnalysisPackageAsync();
    }

    [Then("exact package-version equality is not required")]
    public void ThenPackageVersionEqualityIsNotRequired()
    {
        using var archive = OpenAnalysisPackage();
        Metadata(archive).Descendants().Where(static element => element.Name.LocalName == "dependency").Should().BeEmpty();
        archive.Entries.Select(static entry => entry.FullName).Should().Contain("analyzers/dotnet/cs/JsonSchema.Net.dll");
    }

    [Given(@"MSBuild root\/input configuration and standard Roslyn reporting configuration")]
    public void GivenRootAndReportingConfiguration() => _reportingConfiguration = true;

    [When("analysis is configured")]
    public async Task WhenAnalysisIsConfigured()
    {
        _reportingConfiguration.Should().BeTrue();
        _analysisPackage = await tool.CodeAnalysisPackageAsync();
    }

    [Then("MSBuild determines the repository root and supplied inputs")]
    public void ThenMsBuildSuppliesInputs()
    {
        using var archive = OpenAnalysisPackage();
        using var reader = new StreamReader(archive.GetEntry("build/Specht.CodeAnalysis.props")!.Open());
        var props = reader.ReadToEnd();
        props.Should().Contain("SpechtRoot");
        props.Should().Contain("<AdditionalFiles Include=");
        props.Should().Contain("CompilerVisibleItemMetadata");
    }

    [Then("severity and suppression use standard Roslyn controls")]
    public void ThenSeverityAndSuppressionAreStandard()
    {
        using var archive = OpenAnalysisPackage();
        using var reader = new StreamReader(archive.GetEntry("README.md")!.Open());
        reader.ReadToEnd().Should().Contain("standard Roslyn configuration");
    }

    [Given("a consumer installing Specht.CodeAnalysis")]
    public async Task GivenConsumerInstallingThePackage()
    {
        _analysisPackage = await tool.CodeAnalysisPackageAsync();
        var created = Directory.CreateTempSubdirectory("specht-codeanalysis-consumer-").FullName;
        _consumer = Path.GetPathRoot(created)!;
        foreach (var segment in created[_consumer.Length..].Split(Path.DirectorySeparatorChar))
        {
            _consumer = Path.Combine(_consumer, segment);
            var target = new DirectoryInfo(_consumer).LinkTarget;
            _consumer = target is null ? _consumer : Path.GetFullPath(target, Path.GetDirectoryName(_consumer)!);
        }

        Directory.CreateDirectory(Path.Combine(_consumer, ".specht", "schema", "frontmatter"));
        Directory.CreateDirectory(Path.Combine(_consumer, "src", "Feature", ".spec"));
        Directory.CreateDirectory(Path.Combine(_consumer, "test"));
        await File.WriteAllTextAsync(Path.Combine(_consumer, ".specht", "manifest.json"), """
            {
              "revision":"consumer-r7",
              "idPatterns":{"feature":"^F[0-9]+$","claim":"^B-[0-9]+$","adr":"^ADR-[0-9]+$"},
              "claimHeading":"Claims",
              "lifecycleMarkers":{"approved":"approved","withdrawn":"Withdrawn","superseded":"Superseded"},
              "codeAnalysis":{
                "projects":[{"path":"Consumer.csproj","targetFrameworks":["net10.0"]}],
                "features":[{"feature":"F1"}],
                "enforcement":[{"project":"Consumer.csproj","include":["test/**/*.cs"],"exclude":[],
                  "role":"verifies","declarationKinds":["testMethod"]}],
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
            """);
        await File.WriteAllTextAsync(Path.Combine(_consumer, ".specht", "schema", "frontmatter", "feature.schema.json"), """
            {"type":"object","required":["id","spec_status"],"properties":{"id":{"type":"string"},"spec_status":{"type":"string"}}}
            """);
        await File.WriteAllTextAsync(Path.Combine(_consumer, "src", "Feature", ".spec", "README.md"), """
            ---
            id: F1
            spec_status: draft
            ---
            ## Claims
            | ID | Status |
            | --- | --- |
            | B-001 | Active |
            """);
        await File.WriteAllTextAsync(Path.Combine(_consumer, "test", "Sample.cs"), "public sealed class Sample { public void Run() { } }");
    }

    [Given("a consumer keeping its Gherkin scenarios in a central specification tree under its root")]
    public async Task GivenCentralScenarioTree()
    {
        await GivenConsumerInstallingThePackage();
        Directory.CreateDirectory(Path.Combine(_consumer!, ".spec", "features"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, ".spec", "features", "central.feature"), "Feature: Central scenarios\n");
    }

    [Given("the consumer sets no scenario input property")]
    public void GivenNoScenarioInputProperty()
    {
    }

    [Given("the consumer declares a test evidence file for its build")]
    public async Task GivenConsumerDeclaresTestEvidence()
    {
        Directory.CreateDirectory(Path.Combine(_consumer!, "evidence"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "evidence", "Sample.json"), """
            {
              "format": "specht.test-evidence",
              "formatVersion": 1,
              "project": {"path": "Consumer.csproj", "targetFramework": "net10.0"},
              "configuration": {"name": "Debug", "fingerprint": "cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc"},
              "assembly": {"name": "Consumer", "sha256": "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb", "path": "bin/Consumer.dll"},
              "sourceFingerprint": "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
              "policyFingerprint": "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
              "adapter": {"id": "custom.runner", "version": "1.2.3", "contractVersion": "1"},
              "discovery": {
                "state": "complete",
                "sessionId": "session-1",
                "methods": [{
                  "symbolId": "M:Sample.Run", "declaringType": "Sample", "name": "Run", "genericArity": 0, "parameterTypes": [],
                  "location": {"path": "test/Sample.cs", "line": 1, "column": 42}
                }],
                "cases": [{"caseId": "case-1", "methodSymbolId": "M:Sample.Run", "rowId": null, "displayName": "Sample.Run"}]
              },
              "bindings": [{
                "symbolId": "M:Sample.Run",
                "role": "verifies",
                "attributes": {"feature": "F1", "claim": "B-001"},
                "shapeValid": true,
                "status": "resolved",
                "isEligible": true,
                "target": {
                  "kind": "claim", "epic": null, "feature": "F1", "id": "B-001", "state": "Active", "featureState": "draft",
                  "relativePath": "src/Feature/.spec/README.md", "line": 8
                },
                "matches": [],
                "location": {"path": "test/Sample.cs", "line": 1, "column": 42}
              }],
              "results": {"state": "absent"},
              "inputs": []
            }
            """);
        _evidence = "evidence/Sample.json";
    }

    [When("the consumer's project is analyzed")]
    [When("the consumer's project is built")]
    [When("the project is built")]
    public async Task WhenConsumerProjectIsAnalyzed()
    {
        var evidence = _evidence is null ? string.Empty : $"<ItemGroup><SpechtTestEvidence Include=\"{_evidence}\" /></ItemGroup>";
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "Consumer.csproj"), $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup>
              <ItemGroup><PackageReference Include="Specht.CodeAnalysis" Version="{VersionOf(_analysisPackage!, "Specht.CodeAnalysis.")}" /></ItemGroup>
              {evidence}
              {_items}
              <Target Name="PrintSpechtInputs" BeforeTargets="CoreCompile">
                <Message Importance="high" Text="SPECHT-INPUT:%(AdditionalFiles.SpechtInputKind)|%(AdditionalFiles.SpechtRelativePath)" />
              </Target>
            </Project>
            """);
        var project = Path.Combine(_consumer!, "Consumer.csproj");
        var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("restore", project, "--source", Path.GetDirectoryName(_analysisPackage)!,
            "--source", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages"),
            "--packages", Path.Combine(_consumer!, "packages"));
        ExitCode.Should().Be(0, Stdout + Stderr);
        if (_evidence is not null)
        {
            await MatchEvidenceToTheCompilation(project);
        }

        (_analysis, _exitCode) = await Build();
    }

    [Then("the test methods that evidence identifies are recognised as tests")]
    public void ThenEvidenceMethodsAreRecognisedAsTests()
    {
        _exitCode.Should().Be(0, _analysis);
        _analysis.Should().NotContain("SPCT0001");
        _analysis.Should().Contain("warning SPCT0007: M:Sample.Run requires verifies");
    }

    [Then("the scenarios in that tree are delivered as scenario inputs")]
    public void ThenCentralScenariosAreDelivered()
    {
        _exitCode.Should().Be(0, _analysis);
        _analysis.Should().Contain("SPECHT-INPUT:scenario|.spec/features/central.feature");
    }

    [Given("a consumer whose manifest names its own file for the Feature schema")]
    [Given("a consumer whose manifest names one file for the Feature schema")]
    public async Task GivenAManifestNamedFeatureSchema()
    {
        await GivenConsumerInstallingThePackage();
        File.Delete(Path.Combine(_consumer!, DefaultFeatureSchema));
        await NameSchemas("""{"feature":"capability.schema.json"}""");
        _named = ".specht/schema/frontmatter/capability.schema.json";
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _named), FeatureSchema);
    }

    [Given("the consumer sets no input kind on that file")]
    public void GivenNoInputKind() => _items.Should().BeEmpty();

    [Given("the consumer explicitly marks a different schema file as the Feature schema")]
    public async Task GivenADifferentExplicitFeatureSchema()
    {
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _named!), RejectingSchema);
        _explicit = "contracts/feature.json";
        Directory.CreateDirectory(Path.Combine(_consumer!, "contracts"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _explicit), FeatureSchema);
        _items = """<ItemGroup><SpechtAdditionalRecords Include="contracts/feature.json" SpechtInputKind="schema:feature" /></ItemGroup>""";
    }

    [Given("the consumer explicitly marks that same file as the Feature schema")]
    public void GivenTheNamedFileExplicitlyMarked()
    {
        _explicit = _named;
        _items = """
            <ItemGroup>
              <AdditionalFiles Update="$(SpechtRoot)/.specht/schema/frontmatter/capability.schema.json" SpechtInputKind="schema:feature" />
            </ItemGroup>
            """;
    }

    [Given("a consumer explicitly marking two schema files as the Feature schema")]
    public async Task GivenTwoExplicitFeatureSchemas()
    {
        await GivenConsumerInstallingThePackage();
        Directory.CreateDirectory(Path.Combine(_consumer!, "contracts"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "contracts", "feature.json"), FeatureSchema);
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "contracts", "other-feature.json"), FeatureSchema);
        _items = """
            <ItemGroup>
              <SpechtAdditionalRecords Include="contracts/feature.json" SpechtInputKind="schema:feature" />
              <SpechtAdditionalRecords Include="contracts/other-feature.json" SpechtInputKind="schema:feature" />
            </ItemGroup>
            """;
    }

    [Given("the default-named Feature schema file is still present")]
    public async Task GivenAStaleDefaultNamedFeatureSchema() =>
        await File.WriteAllTextAsync(Path.Combine(_consumer!, DefaultFeatureSchema), RejectingSchema);

    [Given("the default-named Feature schema file is present")]
    public async Task GivenADefaultNamedFeatureSchema() =>
        await File.WriteAllTextAsync(Path.Combine(_consumer!, DefaultFeatureSchema), FeatureSchema);

    [Given("that file is not delivered")]
    public void GivenTheNamedFileIsNotDelivered() => File.Delete(Path.Combine(_consumer!, _named!));

    [Given("a consumer whose manifest names its own file for the task schema")]
    public async Task GivenAManifestNamedTaskSchema()
    {
        await GivenConsumerInstallingThePackage();
        await NameSchemas("""{"task":"work.schema.json"}""");
        _named = ".specht/schema/frontmatter/work.schema.json";
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _named), "{}");
    }

    [Given("a consumer whose manifest names no schema files")]
    public async Task GivenNoManifestNamedSchemas()
    {
        await GivenConsumerInstallingThePackage();
        Directory.CreateDirectory(Path.Combine(_consumer!, ".spec", "adr"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, ".spec", "adr", "ADR-0001.md"), "# ADR-0001: Package inputs\n\n## Status\n\nAccepted.\n");
    }

    [Given("a schema file named {string}")]
    public async Task GivenASchemaFileNamed(string file)
    {
        _named = ".specht/schema/frontmatter/" + file;
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _named), "{}");
    }

    [Then("the consumer's Feature records are validated against that file")]
    [Then("the consumer's Feature records are validated against the file the manifest names")]
    public async Task ThenValidatedAgainstTheNamedFile() => await ValidatedAgainst(_named!, "src/Feature/.spec/README.md");

    [Then("the consumer's Feature records are validated against the explicitly marked file")]
    public async Task ThenValidatedAgainstTheExplicitFile() => await ValidatedAgainst(_explicit!, "src/Feature/.spec/README.md");

    [Then("the schema is read where the consumer keeps it, with no copy and no fetch")]
    public void ThenReadInPlace() => _analysis!.Split('\n').Select(static line => line.Trim())
        .Where(static line => line.StartsWith("SPECHT-INPUT:schema", StringComparison.Ordinal)).Distinct()
        .Should().Equal("SPECHT-INPUT:schema|" + _named);

    [Then("that file is read as the {word} schema")]
    public async Task ThenReadAsTheKind(string kind) => await ValidatedAgainst(_named!, kind switch
    {
        "Feature" => "src/Feature/.spec/README.md",
        "configuration" => ".specht/manifest.json",
        "ADR" => ".spec/adr/ADR-0001.md",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    });

    [Then("no input failure is reported")]
    [Then("no input failure is reported for the task schema")]
    public void ThenNoInputFailure()
    {
        _analysis.Should().NotContain("SPCT0001");
        _exitCode.Should().Be(0, _analysis);
    }

    [Then("analysis reports an input failure")]
    public void ThenAnInputFailure() => _analysis.Should().Contain("error SPCT0001");

    [Then("analysis reports an input failure for the missing Feature schema")]
    [Then("analysis reports an input failure on the manifest")]
    public void ThenAnInputFailureOnTheManifest() =>
        _analysis.Should().MatchRegex(@"\.specht/manifest\.json\([^\r\n]*error SPCT0001");

    [Then("the default-named file is not used in its place")]
    public void ThenTheDefaultNamedFileIsNotUsed()
    {
        _analysis.Should().Contain("|" + DefaultFeatureSchema);
        _analysis.Should().Contain("error SPCT0001");
    }

    [Given("a consumer whose manifest excludes every directory named {string}")]
    [Given("a consumer whose manifest excludes the root-relative directory {string}")]
    public async Task GivenAManifestExclusion(string entry)
    {
        await GivenConsumerInstallingThePackage();
        _excluded = entry;
        await Exclude(new JsonArray(entry));
    }

    [Given("an otherwise invalid specification delivered from a nested {string} directory")]
    public async Task GivenAnInvalidSpecificationInANestedDirectory(string name) =>
        await WriteSpecification($"docs/{name}/old/.spec/README.md", RejectedSpecification);

    [Given("an otherwise invalid specification delivered from that directory")]
    public async Task GivenAnInvalidSpecificationInTheExcludedDirectory() =>
        await WriteSpecification($"{_excluded!.TrimStart('/')}/old/.spec/README.md", RejectedSpecification);

    [Given("an invalid specification delivered from a nested {string} directory elsewhere")]
    public async Task GivenAnInvalidSpecificationElsewhere(string name) =>
        await WriteSpecification($"docs/{name}/.spec/README.md", RejectedSpecification);

    [Given("^an otherwise invalid specification in a \"([^\"]+)\" directory that the project delivers through "
        + "(an additional record item|an additional file marked as a specification)$")]
    public async Task GivenAnExplicitlyDeliveredInvalidSpecification(string name, string delivery)
    {
        var record = delivery == "an additional record item";
        await WriteSpecification(record ? $"{name}/records/record.md" : $"{name}/notes/specification.md", RejectedSpecification);
        _items = record
            ? $"""<ItemGroup><SpechtAdditionalRecords Include="{_specification}" SpechtInputKind="feature" /></ItemGroup>"""
            : $"""<ItemGroup><AdditionalFiles Include="{_specification}" SpechtInputKind="feature" SpechtRelativePath="{_specification}" /></ItemGroup>""";
    }

    [Given("a scenario file and an ADR delivered from a {string} directory")]
    public async Task GivenAScenarioAndAnAdrInADirectory(string name)
    {
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        manifest["codeAnalysis"]!["records"]!["adrProfiles"] = JsonNode.Parse($$$"""
            [{"glob":"{{{name}}}/.spec/adr/*.md","owner":"repository","identity":{"headingLevel":1,"separator":": "},
              "lifecycle":{"section":"Status","firstWord":true}}]
            """);
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
        _scenario = $"{name}/.spec/drafted.feature";
        _adr = $"{name}/.spec/adr/ADR-0002.md";
        Directory.CreateDirectory(Path.Combine(_consumer!, name, ".spec", "adr"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _scenario), "Feature: Drafted scenarios\n");
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _adr), "# ADR-0002: Drafted decision\n\n## Status\n\nAccepted.\n");
    }

    [Then("that specification is not analyzed")]
    public void ThenTheSpecificationIsNotAnalyzed()
    {
        _analysis.Should().Contain("SPECHT-INPUT:feature|" + _specification);
        _analysis.Should().NotContain(_specification + "(");
    }

    [Then("that specification is analyzed")]
    public async Task ThenTheSpecificationIsAnalyzed()
    {
        _analysis.Should().Contain("SPECHT-INPUT:feature|" + _specification);
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _specification!), RejectedSpecification);
        var (rejected, _) = await Build();
        rejected.Should().Contain(_specification + "(1,1): error SPCT0001");
    }

    [Then("the scenario file and the ADR are analyzed as delivered")]
    public async Task ThenTheScenarioAndTheAdrAreAnalyzed()
    {
        _analysis.Should().Contain("SPECHT-INPUT:scenario|" + _scenario);
        _analysis.Should().Contain("SPECHT-INPUT:adr|" + _adr);
        _analysis.Should().NotContain("SPCT0001");
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _adr!), "# ADR-0002: Drafted decision\n\n## Status\n\nPending.\n");
        var (rejected, _) = await Build();
        rejected.Should().Contain(_adr + "(1,1): error SPCT0001");
    }

    [Given("a consumer project that sets its own input exclusion before the package's build integration is imported")]
    public async Task GivenAnInputExclusionBeforeTheImport()
    {
        await GivenConsumerInstallingThePackage();
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "Directory.Build.props"), """
            <Project>
              <PropertyGroup><SpechtInputExclude>$(MSBuildThisFileDirectory)excluded/**</SpechtInputExclude></PropertyGroup>
            </Project>
            """);
        await WriteSpecification("excluded/.spec/README.md", RejectedSpecification);
        await WriteGeneratedAndToolFolderSpecifications();
    }

    [Then("a file under the consumer's excluded path is not delivered")]
    public void ThenTheExcludedFileIsNotDelivered()
    {
        _analysis.Should().Contain("SPECHT-INPUT:feature|src/Feature/.spec/README.md");
        _analysis.Should().NotContain(_specification!);
    }

    [Then("a file under a generated or tool folder is not delivered")]
    [Then("files under generated and tool folders are still not delivered")]
    public void ThenGeneratedAndToolFoldersAreNotDelivered()
    {
        _analysis.Should().Contain("SPECHT-INPUT:feature|src/Feature/.spec/README.md");
        foreach (var path in GeneratedAndToolFolderSpecifications)
        {
            _analysis.Should().NotContain(path);
        }
    }

    [Given("a consumer project whose input exclusion matches a schema file")]
    public async Task GivenAnInputExclusionMatchingASchema()
    {
        await GivenConsumerInstallingThePackage();
        _named = ".specht/schema/frontmatter/legacy/old.schema.json";
        Directory.CreateDirectory(Path.Combine(_consumer!, ".specht", "schema", "frontmatter", "legacy"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _named), "{}");
        _items = """
            <PropertyGroup>
              <SpechtInputExclude>$(SpechtInputExclude);$(SpechtRoot)/.specht/schema/frontmatter/legacy/**</SpechtInputExclude>
            </PropertyGroup>
            """;
    }

    [Then("that schema file is not delivered as an analysis input")]
    public void ThenTheSchemaIsNotDelivered()
    {
        _analysis.Should().Contain("SPECHT-INPUT:schema|" + DefaultFeatureSchema);
        _analysis.Should().NotContain(_named!);
    }

    [Given("^a consumer whose manifest exclusions are (not a list of directory entries|a list holding a path with no leading slash)$")]
    public async Task GivenMalformedExclusions(string malformed)
    {
        await GivenConsumerInstallingThePackage();
        await Exclude(malformed == "not a list of directory entries" ? JsonValue.Create("drafts") : new JsonArray("docs/drafts"));
    }

    [Given("a consumer whose manifest declares no exclusions")]
    public async Task GivenNoExclusions()
    {
        await GivenConsumerInstallingThePackage();
        await WriteGeneratedAndToolFolderSpecifications();
    }

    [Given("a specification delivered from a {string} directory")]
    public async Task GivenASpecificationInADirectory(string name) => await WriteSpecification($"{name}/.spec/README.md", """
        ---
        id: F2
        spec_status: draft
        ---
        ## Claims
        | ID | Status |
        | --- | --- |
        | B-001 | Active |
        """);

    [Given("a consumer whose analysis policy selects a Feature")]
    public async Task GivenASelectedFeature() => await GivenConsumerInstallingThePackage();

    [Given("a consumer whose native Gherkin claim file set names a Feature as its record")]
    public async Task GivenANativeClaimFileSetWithARecord()
    {
        await GivenConsumerInstallingThePackage();
        await ReadClaimsFromGherkin();
    }

    [Then("analysis reports an input failure on that Feature's specification")]
    public void ThenAnInputFailureOnTheFeatureSpecification() =>
        _analysis.Should().MatchRegex(@"src/Feature/\.spec/README\.md\([^\r\n]*error SPCT0001");

    [Given("the manifest excludes the directory holding that Feature's specification")]
    public async Task GivenTheSelectedFeatureExcluded() => await Exclude(new JsonArray("/src/Feature"));

    [Then("analysis reports an input failure for the missing selected Feature")]
    public void ThenAnInputFailureForTheMissingSelectedFeature() =>
        _analysis.Should().MatchRegex(@"\.specht/manifest\.json\([^\r\n]*error SPCT0001: Required consumer input is missing");

    [Then("analysis is unavailable rather than clean")]
    public void ThenUnavailable() => _exitCode.Should().NotBe(0, _analysis);

    [Given("a consumer whose analysis policy declares one project")]
    [Given("a consumer whose analysis policy declares a project for one target framework")]
    public async Task GivenAPolicyDeclaringOneProject()
    {
        await GivenConsumerInstallingThePackage();
        _framework = await BundledFramework();
        await DeclareConsumerFrameworks(_framework);
    }

    [Given("another of the consumer's projects that the policy does not declare")]
    public void GivenAnUndeclaredProject() => _undeclared = UndeclaredProject;

    [Given("a compilation the consumer's analysis policy does not select")]
    public async Task GivenAnUnselectedCompilation()
    {
        await GivenAPolicyDeclaringOneProject();
        GivenAnUndeclaredProject();
    }

    [Given("no severity override for the unselected-compilation rule")]
    public void GivenNoUnselectedSeverityOverride() =>
        File.Exists(Path.Combine(_consumer!, ".editorconfig")).Should().BeFalse();

    [Given("a consumer whose analysis policy declares no projects")]
    public async Task GivenAPolicyDeclaringNoProjects()
    {
        await GivenConsumerInstallingThePackage();
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        manifest["codeAnalysis"]!["projects"] = new JsonArray();
        manifest["codeAnalysis"]!["enforcement"] = new JsonArray();
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
    }

    [Given("a malformed binding in that compilation")]
    public async Task GivenAMalformedBindingInTheUnselectedCompilation()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(_consumer!, _undeclared!))!);
        await File.WriteAllTextAsync(Path.Combine(Path.GetDirectoryName(Path.Combine(_consumer!, _undeclared!))!, "Malformed.cs"),
            "public sealed class Malformed\n{\n    /// <implements feature=\"F1\" claim=\"B-009\" />\n    public void Run() { }\n}\n");
    }

    [Given("a test in it bound to a selected claim")]
    public async Task GivenATestInTheUnselectedCompilationBoundToASelectedClaim()
    {
        var directory = Path.GetDirectoryName(_undeclared!)!.Replace('\\', '/');
        var source = directory + "/OtherTests.cs";
        var assembly = directory + "/bin/Other.dll";
        Directory.CreateDirectory(Path.Combine(_consumer!, directory, "bin"));
        await File.WriteAllTextAsync(Path.Combine(_consumer!, source), "public sealed class OtherTests { public void Run() { } }");
        await File.WriteAllBytesAsync(Path.Combine(_consumer!, assembly), [7]);
        var inputs = new[]
        {
            new TestEvidenceInput(".specht/manifest.json", Sha256(".specht/manifest.json"), "manifest"),
            new TestEvidenceInput("src/Feature/.spec/README.md", Sha256("src/Feature/.spec/README.md"), "record"),
            new TestEvidenceInput(source, Sha256(source), "source"),
        };
        var fingerprint = new TestEvidenceFingerprint();
        var location = new JsonObject { ["path"] = source, ["line"] = 1, ["column"] = 45 };
        var artifact = new JsonObject
        {
            ["format"] = "specht.test-evidence",
            ["formatVersion"] = 1,
            ["project"] = new JsonObject { ["path"] = _undeclared, ["targetFramework"] = _framework },
            ["configuration"] = new JsonObject { ["name"] = "Debug", ["fingerprint"] = new string('c', 64) },
            ["assembly"] = new JsonObject { ["name"] = "Other", ["sha256"] = Sha256(assembly), ["path"] = assembly },
            ["sourceFingerprint"] = fingerprint.ComputeDigests(inputs.Where(static input => input.Kind == "source")),
            ["policyFingerprint"] = fingerprint.ComputeDigests(inputs.Where(static input => input.Kind != "source")),
            ["adapter"] = new JsonObject { ["id"] = "custom.runner", ["version"] = "1.2.3", ["contractVersion"] = "1" },
            ["discovery"] = new JsonObject
            {
                ["state"] = "complete",
                ["sessionId"] = "session-other",
                ["methods"] = new JsonArray(new JsonObject
                {
                    ["symbolId"] = "M:OtherTests.Run",
                    ["declaringType"] = "OtherTests",
                    ["name"] = "Run",
                    ["genericArity"] = 0,
                    ["parameterTypes"] = new JsonArray(),
                    ["location"] = location.DeepClone(),
                }),
                ["cases"] = new JsonArray(new JsonObject
                {
                    ["caseId"] = "case-other",
                    ["methodSymbolId"] = "M:OtherTests.Run",
                    ["rowId"] = null,
                    ["displayName"] = "OtherTests.Run",
                }),
            },
            ["bindings"] = new JsonArray(new JsonObject
            {
                ["symbolId"] = "M:OtherTests.Run",
                ["role"] = "verifies",
                ["attributes"] = new JsonObject { ["feature"] = "F1", ["claim"] = "B-001" },
                ["shapeValid"] = true,
                ["status"] = "resolved",
                ["isEligible"] = true,
                ["target"] = new JsonObject
                {
                    ["kind"] = "claim",
                    ["epic"] = null,
                    ["feature"] = "F1",
                    ["id"] = "B-001",
                    ["state"] = "Active",
                    ["featureState"] = "draft",
                    ["relativePath"] = "src/Feature/.spec/README.md",
                    ["line"] = 8,
                },
                ["matches"] = new JsonArray(),
                ["location"] = location.DeepClone(),
            }),
            ["results"] = new JsonObject
            {
                ["state"] = "available",
                ["runId"] = "run-other",
                ["cases"] = new JsonArray(new JsonObject { ["caseId"] = "case-other", ["outcome"] = "passed", ["detail"] = null }),
            },
            ["inputs"] = new JsonArray(inputs.Select(static input => (JsonNode?) new JsonObject
            {
                ["path"] = input.Path,
                ["sha256"] = input.Sha256,
                ["kind"] = input.Kind,
            }).ToArray()),
        };
        Directory.CreateDirectory(Path.Combine(_consumer!, "evidence"));
        _evidence = "evidence/Other.json";
        await File.WriteAllTextAsync(Path.Combine(_consumer!, _evidence), artifact.ToJsonString());
    }

    [When("the undeclared project is compiled")]
    [When("the consumer is told the compilation is not selected")]
    [When("the compilation is analyzed")]
    public async Task WhenTheUndeclaredProjectIsCompiled() => await Compile(_undeclared!);

    [When("that project is compiled for that target framework")]
    public async Task WhenTheDeclaredProjectIsCompiledForItsFramework() => await Compile(DeclaredProject);

    [When("that project is compiled for a target framework the policy does not list")]
    public async Task WhenTheDeclaredProjectIsCompiledForAnUnlistedFramework()
    {
        var major = int.Parse(_framework!["net".Length.._framework!.IndexOf('.', StringComparison.Ordinal)], CultureInfo.InvariantCulture);
        await DeclareConsumerFrameworks($"net{major - 1}.0");
        await Compile(DeclaredProject);
    }

    [When("each of the consumer's projects is compiled")]
    public async Task WhenEachProjectIsCompiled()
    {
        await Compile(DeclaredProject);
        await Compile(UndeclaredProject);
    }

    [When("the consumer's evidence is reconciled")]
    public void WhenTheConsumersEvidenceIsReconciled() =>
        _reconciled = new EvidenceReconciler(new SpechtDocumentParser(new FrontmatterReader())).Reconcile(_consumer!, [_evidence!], null);

    [Then("the consumer is told once that this project and target framework are not selected")]
    public void ThenToldOnceTheCompilationIsUnselected() => ThenUnselected(_compilations[^1]);

    [Then("that no binding in it is validated or counted as coverage")]
    public void ThenToldNoBindingIsValidatedOrCounted() =>
        Unselected(_compilations[^1]).Message.Should().ContainEquivalentOf("validated").And.ContainEquivalentOf("coverage");

    [Then("the consumer is not told that the compilation is unselected")]
    public void ThenNotToldTheCompilationIsUnselected()
    {
        _exitCode.Should().Be(0, _analysis);
        _compilations[^1].Results.Should().NotContain(static result => result.Id == UnselectedRule);
    }

    [Then("the finding's default severity is information")]
    public void ThenTheUnselectedFindingIsInformation() => Unselected(_compilations[^1]).Level.Should().Be("note");

    [Then("the consumer is told for each compilation that it is not selected")]
    public void ThenToldForEachCompilation()
    {
        _compilations.Select(static compilation => compilation.Project).Should().Equal(DeclaredProject, UndeclaredProject);
        foreach (var compilation in _compilations)
        {
            ThenUnselected(compilation);
        }
    }

    [Then("that binding does not count toward the claim's coverage")]
    public void ThenTheBindingIsNotCoverage()
    {
        var claim = _reconciled!.Report["claims"]!.AsArray().Single(static claim => claim!["id"]!.GetValue<string>() == "B-001")!;
        claim["cases"]!.AsArray().Should().BeEmpty();
        claim["links"]!["test"]!["state"]!.GetValue<string>().Should().NotBe("satisfied");
        _reconciled.Report["summary"]!["coveredClaims"]!.GetValue<int>().Should().Be(0);
        _reconciled.Report["summary"]!["passed"]!.GetValue<int>().Should().Be(0);
    }

    private static SarifResult Unselected(CompiledProject compilation) =>
        compilation.Results.Where(static result => result.Id == UnselectedRule).Should().ContainSingle().Subject;

    private static XElement Metadata(ZipArchive archive)
    {
        var manifest = archive.Entries.Single(static entry => entry.FullName.EndsWith(".nuspec", StringComparison.Ordinal));
        using var stream = manifest.Open();
        return XDocument.Load(stream).Descendants().Single(static element => element.Name.LocalName == "metadata");
    }

    private static string VersionOf(string path, string prefix) => Path.GetFileNameWithoutExtension(path)[prefix.Length..];

    private void NoFindingInTheUnselectedCompilation()
    {
        _compilations.Should().NotBeEmpty();
        _compilations[^1].Project.Should().Be(_undeclared);
        _exitCode.Should().Be(0, _analysis);
        _compilations[^1].Results.Where(static result => result.Id.StartsWith("SPCT", StringComparison.Ordinal) && result.Id != UnselectedRule)
            .Should().BeEmpty();
    }

    private void ThenUnselected(CompiledProject compilation)
    {
        _exitCode.Should().Be(0, _analysis);
        var unselected = Unselected(compilation);
        unselected.Located.Should().BeFalse();
        unselected.Message.Should().Contain(compilation.Project).And.Contain(compilation.Framework);
        unselected.Message.Should().NotContain(_consumer!);
    }

    private async Task<string> BundledFramework()
    {
        var probe = Path.Combine(_consumer!, "obj", "probe", "Probe.csproj");
        var result = Path.Combine(_consumer!, "obj", "probe", "bundled.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(probe)!);
        await File.WriteAllTextAsync(probe, "<Project Sdk=\"Microsoft.NET.Sdk\" />");
        var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("msbuild", probe, "-getProperty:BundledNETCoreAppTargetFrameworkVersion",
            $"-getResultOutputFile:{result}", "-nologo");
        ExitCode.Should().Be(0, Stdout + Stderr);
        return "net" + (await File.ReadAllTextAsync(result)).Trim();
    }

    private async Task DeclareConsumerFrameworks(string framework)
    {
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        manifest["codeAnalysis"]!["projects"]![0]!["targetFrameworks"] = new JsonArray(framework);
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
    }

    private async Task Compile(string project)
    {
        var path = Path.Combine(_consumer!, project);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net$(BundledNETCoreAppTargetFrameworkVersion)</TargetFramework>
                <GenerateDocumentationFile>true</GenerateDocumentationFile>
                <NoWarn>$(NoWarn);CS1591</NoWarn>
              </PropertyGroup>
              <ItemGroup><PackageReference Include="Specht.CodeAnalysis" Version="{VersionOf(_analysisPackage!, "Specht.CodeAnalysis.")}" /></ItemGroup>
              <ItemGroup><Compile Remove="tools/**" /></ItemGroup>
              <Target Name="PrintSpechtCompilation" BeforeTargets="CoreCompile">
                <Message Importance="high" Text="SPECHT-COMPILATION:$(TargetFramework)" />
              </Target>
            </Project>
            """);
        var restore = await tool.DotNetAsync("restore", path, "--source", Path.GetDirectoryName(_analysisPackage)!,
            "--source", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages"),
            "--packages", Path.Combine(_consumer!, "packages"));
        restore.ExitCode.Should().Be(0, restore.Stdout + restore.Stderr);
        var log = Path.Combine(Path.GetDirectoryName(path)!, "obj", "specht.sarif");
        var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("build", path, "--no-restore", "-p:UseSharedCompilation=false", $"-p:ErrorLog={log}");
        _analysis += Stdout + Stderr;
        _exitCode = Math.Max(_exitCode, ExitCode);
        ExitCode.Should().Be(0, Stdout + Stderr);
        var compiled = Stdout.Split('\n').Select(static line => line.Trim())
            .Single(static line => line.StartsWith("SPECHT-COMPILATION:", StringComparison.Ordinal))["SPECHT-COMPILATION:".Length..];
        var results = JsonNode.Parse(await File.ReadAllTextAsync(log))!["runs"]!.AsArray()
            .SelectMany(static run => run!["results"]?.AsArray() ?? new JsonArray())
            .Select(static result => new SarifResult(result!["ruleId"]!.GetValue<string>(), result["level"]?.GetValue<string>() ?? "warning",
                result["message"] is JsonValue text ? text.GetValue<string>() : result["message"]!["text"]!.GetValue<string>(),
                result["locations"] is JsonArray { Count: > 0 }))
            .ToArray();
        _compilations.Add(new CompiledProject(project, compiled, results));
    }

    private string Sha256(string relativePath) =>
        Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(_consumer!, relativePath))));

    private async Task MatchEvidenceToTheCompilation(string project)
    {
        var generated = Directory.CreateTempSubdirectory("specht-codeanalysis-generated-").FullName;
        try
        {
            var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("build", project, "--no-restore", "-p:UseSharedCompilation=false",
                "-p:EmitCompilerGeneratedFiles=true", $"-p:CompilerGeneratedFilesOutputPath={generated}");
            ExitCode.Should().Be(0, Stdout + Stderr);
            var file = Directory.GetFiles(generated, "Specht.TestEvidence.CompilationExport.g.cs", SearchOption.AllDirectories).Single();
            var export = JsonNode.Parse(CSharpSyntaxTree.ParseText(await File.ReadAllTextAsync(file)).GetRoot()
                .DescendantNodes().OfType<LiteralExpressionSyntax>().Single().Token.ValueText)!;
            var path = Path.Combine(_consumer!, _evidence!);
            var artifact = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
            artifact["sourceFingerprint"] = export["sourceFingerprint"]!.DeepClone();
            artifact["policyFingerprint"] = export["policyFingerprint"]!.DeepClone();
            artifact["inputs"] = export["inputs"]!.DeepClone();
            await File.WriteAllTextAsync(path, artifact.ToJsonString());
        }
        finally
        {
            Directory.Delete(generated, recursive: true);
        }
    }

    private async Task ReadClaimsFromGherkin()
    {
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        manifest["claimTag"] = new JsonObject { ["tag"] = "@{claim}" };
        manifest["codeAnalysis"]!["mappings"]!["/claim"] = "/claimTag";
        manifest["codeAnalysis"]!["records"]!["claimSource"] = "gherkin";
        manifest["codeAnalysis"]!["records"]!["claimFileSets"] = JsonNode.Parse("""
            [{"glob":"src/Feature/.spec/*.feature","feature":"F1","record":"src/Feature/.spec/README.md"}]
            """);
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
        await File.WriteAllTextAsync(Path.Combine(_consumer!, "src", "Feature", ".spec", "feature.feature"), """
            Feature: Sample

              @B-001
              Scenario: Run
                Given a sample
            """);
    }

    private async Task ValidatedAgainst(string path, string rejectedRecord)
    {
        _analysis.Should().NotContain("SPCT0001");
        _exitCode.Should().Be(0, _analysis);
        var schema = Path.Combine(_consumer!, path);
        var original = await File.ReadAllTextAsync(schema);
        await File.WriteAllTextAsync(schema, RejectingSchema);
        try
        {
            var (rejected, _) = await Build();
            rejected.Should().Contain(rejectedRecord + "(1,1): error SPCT0001");
        }
        finally
        {
            await File.WriteAllTextAsync(schema, original);
        }
    }

    private async Task Exclude(JsonNode value)
    {
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        manifest["exclusions"] = value;
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
    }

    private async Task WriteSpecification(string path, string text)
    {
        _specification = path;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(_consumer!, path))!);
        await File.WriteAllTextAsync(Path.Combine(_consumer!, path), text);
    }

    private async Task WriteGeneratedAndToolFolderSpecifications()
    {
        foreach (var path in GeneratedAndToolFolderSpecifications)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(_consumer!, path))!);
            await File.WriteAllTextAsync(Path.Combine(_consumer!, path), RejectedSpecification);
        }
    }

    private async Task NameSchemas(string names)
    {
        var path = Path.Combine(_consumer!, ".specht", "manifest.json");
        var manifest = JsonNode.Parse(await File.ReadAllTextAsync(path))!;
        manifest["frontmatterSchemas"] = JsonNode.Parse(names);
        await File.WriteAllTextAsync(path, manifest.ToJsonString());
    }

    private async Task<(string Output, int ExitCode)> Build()
    {
        var (Stdout, Stderr, ExitCode) = await tool.DotNetAsync("build", Path.Combine(_consumer!, "Consumer.csproj"), "--no-restore",
            "-p:UseSharedCompilation=false");
        return (Stdout + Stderr, ExitCode);
    }

    private ZipArchive OpenAnalysisPackage() =>
        ZipFile.OpenRead(_analysisPackage ?? throw new InvalidOperationException("No analysis package was produced."));

    private sealed record CompiledProject(string Project, string Framework, IReadOnlyList<SarifResult> Results);

    private sealed record SarifResult(string Id, string Level, string Message, bool Located);

    private const string FeatureSchema = """
        {"type":"object","required":["id","spec_status"],"properties":{"id":{"type":"string"},"spec_status":{"type":"string"}}}
        """;

    private const string RejectedSpecification = """
        ---
        id: F9
        ---
        ## Claims
        | ID | Status |
        | --- | --- |
        | B-009 | Active |
        """;

    private const string RejectingSchema = """{"not":{}}""";
    private const string UnselectedRule = "SPCT0015";
    private const string DeclaredProject = "Consumer.csproj";
    private const string UndeclaredProject = "tools/Other/Other.csproj";
    private const string DefaultFeatureSchema = ".specht/schema/frontmatter/feature.schema.json";

    private static readonly string[] GeneratedAndToolFolderSpecifications =
        [".artifacts/generated/.spec/README.md", ".claude/worktrees/copy/.spec/README.md", "tools/bin/copy/.spec/README.md"];

    private readonly List<CompiledProject> _compilations = [];

    private bool _privateReference;
    private bool _repositoryRelease;
    private bool _compatibleContracts;
    private bool _reportingConfiguration;
    private string? _analysisPackage;
    private string? _toolPackage;
    private string? _consumer;
    private string? _evidence;
    private string? _analysis;
    private int _exitCode;
    private string _items = string.Empty;
    private string? _named;
    private string? _explicit;
    private string? _excluded;
    private string? _specification;
    private string? _scenario;
    private string? _adr;
    private string? _undeclared;
    private string? _framework;
    private EvidenceResult? _reconciled;
}

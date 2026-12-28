using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Specht.Composition;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Model;
using Specht.Report;
using Specht.Rules;
using Specht.Tests.Manifest;
using Specht.Tests.Shared;
using Specht.Tool;
using Specht.Tool.Features.Check;
using Specht.Versioning;
using Spectre.Console.Cli.Testing;
using Spectre.Console.Testing;


namespace Specht.Tests.Check;

/// <summary>
/// The command through Spectre's command tester (<c>0001-F2</c> B-001, B-002, B-003, B-004, B-005, B-006, B-007, B-008, B-009, B-013,
/// B-016; C-7; <c>0001-F5</c> B-022, B-023; <c>0001-F7</c> B-003, B-032, B-039, B-069 to B-073, B-077, B-080, B-126, B-127): over a runner returning a report
/// built in memory, and over the real runner and a synthetic tree on disk. The runner is the seam: the engine emits no
/// warning until <c>0001-F5</c>'s rule settings exist, so a warning-only report is reachable only in memory. The tester
/// captures stdout alone; the command writes a rejection through <see cref="Console.Error"/>, so a rejected manifest's stderr
/// is read by swapping that writer for the run. Other test classes write to the same process-wide writer, so the read holds
/// the rejection rather than equals it; that it is the run's only stderr is the launched tool's to pin.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class CheckCommandIntegrationTests
{
    /// <summary>Gets reports whose lines must come out one per violation, in the runner's order, unwrapped, then the summary.</summary>
    public static TheoryData<string, SpechtReport> Reports =>
        new()
        {
            { "no violation prints the summary alone", new SpechtReportFixture() },
            {
                "two violations keep the runner's order, and a violation with no line has no position",
                new SpechtReportFixture().WithViolations(
                    new SpechtViolationFixture().WithFile("b/spec.md").WithLine(9),
                    new SpechtViolationFixture().WithSeverity(SpechtSeverity.Warning).WithLine(0))
            },
            {
                "a violation wider than the 80-column console is not wrapped",
                new SpechtReportFixture().WithViolations(
                    new SpechtViolationFixture().WithFile(string.Join('/', Enumerable.Repeat("a-long-directory-name", 10)) + "/spec.md"))
            },
        };

    /// <summary>Gets a violation, and what its printed line must carry after its message.</summary>
    public static TheoryData<string, SpechtViolation, string> Endings =>
        new()
        {
            {
                "a violation with an identifier ends with it in square brackets (B-001)",
                new SpechtViolationFixture().WithIdentifier("B-002"),
                " [B-002]"
            },
            { "a violation with no identifier ends at its message (B-016)", new SpechtViolationFixture().WithIdentifier(null), string.Empty },
        };

    /// <summary>Gets the severities a report carries, the arguments, and the exit code the claim states for them.</summary>
    public static TheoryData<SpechtSeverity[], string[], int> Verdicts =>
        new()
        {
            { [SpechtSeverity.Error], [], 1 },
            { [], [], 0 },
            { [SpechtSeverity.Warning], [], 0 },
            { [SpechtSeverity.Warning], ["--strict"], 1 },
        };

    /// <summary>Gets the arguments, and the root the runner must be handed for them.</summary>
    public static TheoryData<string[], string> Roots =>
        new()
        {
            { [], Directory.GetCurrentDirectory() },
            { ["--root", "some/where"], Path.GetFullPath("some/where") },
        };

    /// <summary>Gets the input failures whose claimed code is the invalid-manifest code, each a manifest the engine rejects.</summary>
    public static TheoryData<string, Func<SpechtTree, string>> InvalidManifests =>
        new(InputFailures
            .Where(static row => row.Data.Item3 == ExitCodes.InvalidManifest)
            .Select(static row => (row.Data.Item1, row.Data.Item2)));

    /// <summary>Gets input failures, each arranged on an otherwise clean tree, returning the root to name, and the claimed code.</summary>
    public static TheoryData<string, Func<SpechtTree, string>, int> InputFailures =>
        new()
        {
            { "a root that does not exist (B-005)", static tree => Path.Combine(tree.Root, "no-such-root"), 2 },
            { "a root that is a file (B-005)", static tree => tree.WriteRaw("a-file", string.Empty), 2 },
            {
                "a root with no manifest (B-006)",
                static tree =>
                {
                    File.Delete(Path.Combine(tree.Root, SpechtTree.ManifestPath));
                    return tree.Root;
                },
                2
            },
            {
                "a manifest at the retired manifest path and none at the manifest path (B-037)",
                static tree =>
                {
                    var retired = Path.Combine(tree.Root, SpechtTree.RetiredManifestPath);
                    Directory.CreateDirectory(Path.GetDirectoryName(retired)!);
                    File.Move(Path.Combine(tree.Root, SpechtTree.ManifestPath), retired);
                    return tree.Root;
                },
                2
            },
            {
                "a manifest that is not well-formed JSON (B-007)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"sections\": ");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose top level is an array (B-007)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "[]");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose sections are not an array of strings (B-007)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"sections\": [1, 2] }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest that is the JSON literal null (B-007)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "null");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose sections hold a null (B-007)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"sections\": [null] }");
                    return tree.Root;
                },
                3
            },
            {
                "a well-formed manifest carrying a key the engine does not know (0001-F5 B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"glossary\": \"synthetic\" }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose claims role names a title its sections lack (0001-F5 B-015, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"roles\": { \"claims\": \"3. Nowhere\" } }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose table headers are keyed by a section title (0001-F5 B-039, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"tables\": { \"9. Traceability Matrix\": [\"Claim ID\", \"Test\"] } }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose missing marker is empty (0001-F5 B-040, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"markers\": { \"missing\": \"\" } }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose companion file list is empty (0001-F5 B-041, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"companionFiles\": [] }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose exclusion entry has a slash inside it and no leading slash (0001-F5 B-021, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"exclusions\": [\"build/output\"] }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest setting a rule id outside the pinned vocabulary (0001-F5 B-013, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"rules\": { \"SPEC999\": \"warning\" } }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest setting a rule id to a level outside the three (0001-F5 B-045, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, "{ \"rules\": { \"SPEC010\": \"loud\" } }");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.1.0 and declaring tests, a key that version does not know (0001-F5 B-055, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.1.0", "tests": { "files": ["test/**/*.cs"] } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose declaration form holds no test placeholder (0001-F5 B-056, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """{ "schemaVersion": "0.2.0", "tests": { "files": ["test/**/*.cs"], "declarations": ["void Test("] } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose owners name a title its sections lack (0001-F5 B-059, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.2.0", "owners": { "3. Claims": ["spec-author"] } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose owners give a section an empty list of roles (0001-F5 B-059, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.2.0", "owners": { "3. Acceptance Criteria": [] } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose layout declares a path identity that is not a segment position (0001-F5 B-043, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """{ "layouts": [{ "name": "epics", "glob": "epics/**/spec.md", "identity": { "epic": "second", "feature": 2 } }] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.3.0 whose done marker is empty (0001-F5 B-064, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.3.0", "markers": { "done": "" } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.3.0 whose draft marker is white space alone (0001-F5 B-073, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.3.0", "markers": { "draft": " " } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.3.0 whose Feature schema file name is empty (0001-F5 B-075, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.3.0", "frontmatterSchemas": { "feature": "" } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.3.0 whose claim grammar does not compile (0001-F5 B-014, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.3.0", "identifiers": { "claim": "[" } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.4.0 whose ids key is a list (0001-F5 B-083, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.4.0", "ids": [] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.4.0 whose claim record's plain text does not end with its id (0001-F5 B-084, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.4.0", "ids": { "claim": { "plain": "{id}-B" } } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.4.0 whose claim record's id does not compile (0001-F5 B-085, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.4.0", "ids": { "claim": { "id": "[0-9" } } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.4.0 whose claim and scenario records share a head (0001-F5 B-094, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.4.0", "ids": { "claim": { "plain": "S-{id}" } } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.4.0 that declares work-item files (0001-F5 B-106, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """
                        { "schemaVersion": "0.4.0", "workItemFiles": ["**/.issue/*.yml"],
                          "workItemGrammar": "\\d{4}" }
                        """);
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose work-item files have no id grammar (0001-F5 B-108, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.0", "workItemFiles": ["**/.issue/*.yml"] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose work-item id grammar has no files (0001-F5 B-108, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.0", "workItemGrammar": "\\d{4}" }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 that names a sequence file and no work-item files (0001-F5 B-112, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.0", "workItemSequence": ".issue/.sequence" }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose list of work-item files is empty (0001-F5 B-113, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.0", "workItemFiles": [], "workItemGrammar": "\\d{4}" }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose sequence file path is absolute (0001-F5 B-114, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """
                        { "schemaVersion": "0.5.0", "workItemFiles": ["**/.issue/*.yml"],
                          "workItemGrammar": "\\d{4}", "workItemSequence": "/.issue/.sequence" }
                        """);
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose sequence file path leaves the root (0001-F5 B-114, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """
                        { "schemaVersion": "0.5.0", "workItemFiles": ["**/.issue/*.yml"],
                          "workItemGrammar": "\\d{4}", "workItemSequence": "../.issue/.sequence" }
                        """);
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose sequence file sits beside a grammar that is not digits only (0001-F5 B-115, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """
                        { "schemaVersion": "0.5.0", "workItemFiles": ["**/.issue/*.yml"],
                          "workItemGrammar": "[A-Z]\\d{4}", "workItemSequence": ".issue/.sequence" }
                        """);
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.4.0 that declares its record folders (0001-F5 B-106, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.4.0", "recordFolders": ["decisions"] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose list of record folder names is empty (0001-F5 B-104, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.0", "recordFolders": [] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose repository-wide record folder is absolute (0001-F5 B-105, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """{ "schemaVersion": "0.5.0", "rootRecordFolders": [{ "name": "/.spec/adr", "type": "adr" }] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose repository-wide record folder leaves the root (0001-F5 B-105, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """{ "schemaVersion": "0.5.0", "rootRecordFolders": [{ "name": "../.spec/adr", "type": "adr" }] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 that adds a record folder with no record type (0001-F5 B-110, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.0", "recordFolders": ["decisions", "rfcs"] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 that adds a record folder of a type outside the three (0001-F5 B-110, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(
                        SpechtTree.ManifestPath,
                        """{ "schemaVersion": "0.5.0", "recordFolders": [{ "name": "rfcs", "type": "rfc" }] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.0 whose list of repository-wide record folders is empty (0001-F5 B-111, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.0", "rootRecordFolders": [] }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.1 whose item ids record has no plain text (0001-F5 B-125, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.1", "ids": { "item": { "id": "[0-9]{4}" } } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.1 whose Feature ids record holds an id (0001-F5 B-122, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.1", "ids": { "feature": { "id": "[0-9]+" } } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning schema 0.5.1 whose epic ids record holds a form (0001-F5 B-122, B-022, B-023)",
                static tree =>
                {
                    tree.WriteRaw(SpechtTree.ManifestPath, """{ "schemaVersion": "0.5.1", "ids": { "epic": { "form": "{prefix}-{id}" } } }""");
                    return tree.Root;
                },
                3
            },
            {
                "a manifest pinning a schema version the tool does not ship (0001-F7 B-003)",
                static tree =>
                {
                    var path = Path.Combine(tree.Root, SpechtTree.ManifestPath);
                    var manifest = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
                    var newest = EngineServices.Versions().Versions.Max(static version => version.Number);
                    manifest["schemaVersion"] = new SemanticVersion(newest.Major + 1, 0, 0).ToString();
                    File.WriteAllText(path, manifest.ToJsonString());
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose schema version is the integer 1, not major.minor.patch (0001-F7 B-039)",
                static tree =>
                {
                    var path = Path.Combine(tree.Root, SpechtTree.ManifestPath);
                    var manifest = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
                    manifest["schemaVersion"] = 1;
                    File.WriteAllText(path, manifest.ToJsonString());
                    return tree.Root;
                },
                3
            },
            {
                "a manifest whose upstream schema source lacks its version (0001-F7 B-069)",
                static tree => RecordingAnUpstreamSchemaSource(tree, static source => source.Remove("version")),
                3
            },
            {
                "a manifest whose upstream schema source is at an address that is not https (0001-F7 B-070)",
                static tree => RecordingAnUpstreamSchemaSource(tree, static source => source["location"] = "http://schemas.example/specht/"),
                3
            },
            {
                "a manifest whose upstream schema source has an empty version (0001-F7 B-071)",
                static tree => RecordingAnUpstreamSchemaSource(tree, static source => source["version"] = string.Empty),
                3
            },
            {
                "a manifest whose upstream schema source holds no hash for the item kind (0001-F7 B-072)",
                static tree => RecordingAnUpstreamSchemaSource(tree, static source => source["hashes"]!.AsObject().Remove("task")),
                3
            },
            {
                "a manifest whose upstream schema source holds a hash written without its algorithm (0001-F7 B-073)",
                static tree => RecordingAnUpstreamSchemaSource(tree, static source => source["hashes"]!["task"] = new string('b', 64)),
                3
            },
            {
                "a manifest whose upstream schema source holds a template hash written without its algorithm (0001-F7 B-126)",
                static tree => RecordingAnUpstreamSchemaSource(
                    tree, static source => source["templates"] = new JsonObject { ["feature.md"] = new string('d', 64) }),
                3
            },
            {
                "a manifest whose upstream schema source hashes a template the pinned version does not ship (0001-F7 B-127)",
                static tree => RecordingAnUpstreamSchemaSource(
                    tree, static source => source["templates"] = new JsonObject { ["runbook.md"] = "sha256:" + new string('d', 64) }),
                3
            },
            {
                "an upstream schema source recorded and the item schema's file absent under the root (0001-F7 B-077)",
                static tree =>
                {
                    RecordingAnUpstreamSchemaSource(tree, static _ => { });
                    File.Delete(Path.Combine(tree.Root, SpechtTree.ItemSchemaPath));
                    return tree.Root;
                },
                3
            },
            {
                "an upstream schema source recorded and the item schema's file edited after its hash was recorded (0001-F7 B-080)",
                static tree =>
                {
                    RecordingAnUpstreamSchemaSource(tree, static _ => { });
                    File.AppendAllText(Path.Combine(tree.Root, SpechtTree.ItemSchemaPath), "\n");
                    return tree.Root;
                },
                3
            },
        };

    [Theory]
    [MemberData(nameof(Reports))]
    public void AReport_WhenChecked_ShouldPrintOneUnwrappedLinePerViolationInTheRunnersOrderThenTheSummary(string because, SpechtReport report)
    {
        // Given
        var expected = string.Join(
            '\n',
            report.Violations.Select(static violation => violation.ToString()).Concat(new SpechtReportDocumentMapper().Map(report).SummaryLines()));

        // When
        var result = Check(_ => report);

        // Then
        result.Output.Should().Be(expected, because);
    }

    [Theory]
    [MemberData(nameof(Endings))]
    public void AViolation_WhenChecked_ShouldPrintItsLineEndingWithItsIdentifierInSquareBracketsOrAtItsMessage(
        string because,
        SpechtViolation violation,
        string ending)
    {
        // Given
        SpechtReport report = new SpechtReportFixture().WithViolations(violation);

        // When
        var result = Check(_ => report);

        // Then
        result.Output.Split('\n')[0].Should().EndWith(violation.Message + ending, because);
    }

    [Theory]
    [MemberData(nameof(Verdicts))]
    public void AReportOfSeverities_WhenChecked_ShouldExitWithTheClaimedCode(SpechtSeverity[] severities, string[] args, int expected)
    {
        // Given
        SpechtReport report = new SpechtReportFixture().WithViolations(
            [.. severities.Select(static severity => (SpechtViolation) new SpechtViolationFixture().WithSeverity(severity))]);

        // When
        var result = Check(_ => report, args);

        // Then
        result.ExitCode.Should().Be(expected);
    }

    [Theory]
    [MemberData(nameof(Roots))]
    public void ARootOption_WhenChecked_ShouldRunTheRootItResolvesTo(string[] args, string expected)
    {
        // Given
        string? checkedRoot = null;

        // When
        Check(
            root =>
            {
                checkedRoot = root;
                return new SpechtReportFixture();
            },
            args);

        // Then
        checkedRoot.Should().Be(expected);
    }

    [Fact]
    public void ATreeWithViolations_WhenChecked_ShouldPrintTheRunnersViolationsAsRootRelativeLines()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1", new Dictionary<string, string> { ["spec_status"] = "nearly" });
        tree.WriteFeature("0001", "F2", sections: SpechtTree.SectionsWith("3. Acceptance Criteria", TwoClaims));
        var report = tree.Run();
        var violations = report.Violations.Select(static violation => violation.ToString()).ToArray();

        // When
        var result = Check(static directory => EngineServices.Check().Run(directory, null), "--root", tree.Root);

        // Then
        violations.Should().HaveCountGreaterThan(1);
        result.Output.Should().Be(string.Join('\n', violations.Concat(new SpechtReportDocumentMapper().Map(report).SummaryLines())));
        result.Output.Should().NotContain(tree.Root).And.NotContain("\\");
        result.ExitCode.Should().Be(1);
    }

    [Fact]
    public void ACleanTree_WhenChecked_ShouldPrintOnlyTheSummaryAndExitZero()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1");
        var report = tree.Run();

        // When
        var result = Check(static directory => EngineServices.Check().Run(directory, null), "--root", tree.Root);

        // Then
        report.Violations.Should().BeEmpty();
        result.Output.Should().Be(string.Join('\n', new SpechtReportDocumentMapper().Map(report).SummaryLines()));
        result.ExitCode.Should().Be(0);
    }

    [Theory]
    [MemberData(nameof(Reports))]
    public void AReport_WhenCheckedWithJson_ShouldPrintOnlyItsDocument(string because, SpechtReport report)
    {
        // Given
        var expected = new SpechtReportSerializer().Serialize(new SpechtReportDocumentMapper().Map(report));

        // When
        var result = Check(_ => report, "--json");

        // Then
        result.Output.Should().Be(expected, because);
        result.Invoking(static parsed => JsonDocument.Parse(parsed.Output).Dispose()).Should().NotThrow(because);
    }

    [Fact]
    public void ATreeWithViolations_WhenCheckedWithJson_ShouldPrintTheDocumentAndNoLine()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1", new Dictionary<string, string> { ["spec_status"] = "nearly" });
        tree.WriteFeature("0001", "F2", sections: SpechtTree.SectionsWith("3. Acceptance Criteria", TwoClaims));
        var report = tree.Run();
        var document = new SpechtReportDocumentMapper().Map(report);

        // When
        var result = Check(static directory => EngineServices.Check().Run(directory, null), "--root", tree.Root, "--json");

        // Then
        report.Violations.Should().HaveCountGreaterThan(1);
        result.Output.Should().Be(new SpechtReportSerializer().Serialize(document));
        foreach (var line in report.Violations.Select(static violation => violation.ToString()).Concat(document.SummaryLines()))
        {
            result.Output.Should().NotContain(line);
        }
    }

    [Theory]
    [MemberData(nameof(InputFailures))]
    public void AnInputFailure_WhenChecked_ShouldPrintNothingOnStdoutAndExitWithTheClaimedCode(
        string because,
        Func<SpechtTree, string> arrange,
        int expected)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1");
        var root = arrange(tree);

        // When
        var result = Check(static directory => EngineServices.Check().Run(directory, null), "--root", root);

        // Then
        result.Output.Should().BeEmpty(because);
        result.ExitCode.Should().Be(expected, because);
    }

    [Theory]
    [MemberData(nameof(InvalidManifests))]
    public void AnInvalidManifest_WhenChecked_ShouldWriteTheEnginesRejectionOnStderr(string because, Func<SpechtTree, string> arrange)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1");
        var root = arrange(tree);
        var rejection = Record.Exception(() => EngineServices.Check().Run(root, null));
        var stderr = new StringWriter();
        var original = Console.Error;

        // When
        Console.SetError(stderr);
        try
        {
            Check(static directory => EngineServices.Check().Run(directory, null), "--root", root);
        }
        finally
        {
            Console.SetError(original);
        }

        // Then
        rejection.Should().NotBeNull(because);
        stderr.ToString().Should().Contain($"specht: {rejection!.Message}{Environment.NewLine}", because);
    }

    [Fact]
    public void ATreeRecordingAnUpstreamSchemaSourceItsLocalCopyMatches_WhenCheckedWithJson_ShouldExitZeroAndSayTheSchemasCameFromTheUpstreamCopy()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1");
        RecordingAnUpstreamSchemaSource(tree, static _ => { });

        // When
        var result = Check(static directory => EngineServices.Check().Run(directory, null), "--root", tree.Root, "--json");

        // Then
        result.ExitCode.Should().Be(0);
        JsonNode.Parse(result.Output)!["schemaSource"]!.GetValue<string>().Should().Be("upstream");
    }

    [Fact]
    public void AHelpRequest_WhenChecked_ShouldNameTheRootAndStrictOptionsAndExitZero()
    {
        // Given
        SpechtReport report = new SpechtReportFixture();

        // When
        var result = Check(_ => report, "--help");

        // Then
        result.Output.Should().Contain("--root").And.Contain("--strict");
        result.ExitCode.Should().Be(0);
    }

    [Theory]
    [InlineData(null, null, 1)]
    [InlineData("0.1.0", null, 1)]
    [InlineData("0.2.0", null, 0)]
    [InlineData("0.2.0", "OlderMissing", 1)]
    public void APinnedMissingTestDefault_WhenChecked_ShouldDetermineTheVerdictWithoutInheritingRuleLevels(
        string? pin, string? explicitMarker, int expectedExit)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1", new Dictionary<string, string> { ["spec_status"] = "approved" },
            SpechtTree.SectionsWith("9. Traceability Matrix",
                "## 9. Traceability Matrix\n\n| Claim ID | Scenario | Test | Status |\n| --- | --- | --- | --- |\n"
                + "| B-001 | It does the thing | OlderMissing | Covered |\n")
                .Select(static section => section.Replace("🟡", "🟢", StringComparison.Ordinal)).ToArray());
        var path = Path.Combine(tree.Root, SpechtTree.ManifestPath);
        var manifest = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        manifest.Remove("schemaVersion");
        if (pin is not null)
        {
            manifest["schemaVersion"] = pin;
        }

        manifest["identifiers"]!["claim"] = "^B-[0-9]{3}[a-z]?$";
        manifest.Remove("rules");
        manifest["markers"]!.AsObject().Remove("missing");
        if (explicitMarker is not null)
        {
            manifest["markers"]!["missing"] = explicitMarker;
        }

        File.WriteAllText(path, manifest.ToJsonString());
        var data = new PinnedDefaultsData();

        // When
        var result = Check(directory => EngineServices.Check(data.Versions).Run(directory, null), "--root", tree.Root);

        // Then
        result.ExitCode.Should().Be(expectedExit);
        if (expectedExit == 1)
        {
            result.Output.Should().Contain(": error SPEC060:");
        }
        else
        {
            result.Output.Should().NotContain("SPEC060");
        }
    }

    [Theory]
    [ClassData(typeof(ReadOnlyCheckData))]
    public void ACheckWithoutAReportPath_WhenRun_ShouldLeaveEveryFileUnderTheRootUnchanged(string input, int expectedExit)
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1");
        tree.WriteRaw(".hidden/keep.bin", "unchanged hidden content");
        tree.WriteRaw("unrelated.txt", "unchanged unrelated content");
        if (input == "violation")
        {
            tree.WriteFeature("0001", "F1", new Dictionary<string, string> { ["spec_status"] = "nearly" });
        }
        else if (input == "missing manifest")
        {
            File.Delete(Path.Combine(tree.Root, SpechtTree.ManifestPath));
        }
        else if (input == "invalid manifest")
        {
            tree.WriteRaw(SpechtTree.ManifestPath, "{");
        }

        var before = Snapshot();

        // When
        var result = Check(static directory => EngineServices.Check().Run(directory, null), "--root", tree.Root);

        // Then
        result.ExitCode.Should().Be(expectedExit);
        Snapshot().Should().BeEquivalentTo(before);

        Dictionary<string, string> Snapshot() => Directory.EnumerateFiles(tree.Root, "*",
                new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = 0 })
            .ToDictionary(file => Path.GetRelativePath(tree.Root, file).Replace(Path.DirectorySeparatorChar, '/'),
                static file => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))), StringComparer.Ordinal);
    }

    [Fact]
    public void ARuleThatThrows_WhenCheckedWithoutStrict_ShouldReportItsFailureAndExitOne()
    {
        // Given
        using var tree = new SpechtTree();
        tree.WriteFeature("0001", "F1");
        tree.WriteRaw(SpechtTree.ManifestPath, """{ "rules": { "SPEC030": "warning" } }""");

        // When
        var result = Check(static root => new SpechtEvaluator([new FaultIsolatedRule(new ThrowingRule())], new SpechtViolationOrder())
            .Evaluate(EngineServices.Reader().Read(root, null)), "--root", tree.Root);

        // Then
        result.ExitCode.Should().Be(1);
        result.Output.Should().Contain($"{SpechtTree.ManifestPath}: error SPEC030:").And.Contain(nameof(FormatException));
        result.Output.Should().NotContain("sensitive detail").And.NotContain("Exception:");
    }

    private static CommandAppResult Check(Func<string, SpechtReport> run, params string[] args)
    {
        var services = new ServiceCollection().AddSpechtEngine();
        services.AddSingleton<Func<string, SchemaSourceSelection?, SpechtReport>>((root, _) => run(root));

        var app = new CommandAppTester(new TypeRegistrar(services), console: new TestConsole().Width(80));
        app.SetDefaultCommand<CheckCommand>();

        return app.Run(args);
    }

    private static string RecordingAnUpstreamSchemaSource(SpechtTree tree, Action<JsonObject> fault)
    {
        var path = Path.Combine(tree.Root, SpechtTree.ManifestPath);
        var manifest = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        var source = new JsonObject
        {
            ["location"] = "https://schemas.example/specht/",
            ["version"] = "2026.10",
            ["hashes"] = new JsonObject
            {
                ["feature"] = HashOf(tree, SpechtTree.FeatureSchemaPath),
                ["task"] = HashOf(tree, SpechtTree.ItemSchemaPath),
                ["epic"] = HashOf(tree, SpechtTree.EpicSchemaPath),
            },
        };
        fault(source);
        manifest["spechtSchema"] = source;
        File.WriteAllText(path, manifest.ToJsonString());

        return tree.Root;
    }

    private static string HashOf(SpechtTree tree, string schemaPath) =>
        "sha256:" + Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(tree.Root, schemaPath))));

    private sealed class ThrowingRule : ISpechtRule
    {
        /// <inheritdoc />
        public string Id => "SPEC030";
        /// <inheritdoc />
        public IEnumerable<SpechtFinding> Evaluate(SpechtModel model) => throw new FormatException("sensitive detail");
    }

    private const string TwoClaims =
        "## 3. Acceptance Criteria\n\n| ID | Claim | Source | Status |\n| -- | ----- | ------ | ------ |\n"
            + "| B-001 | It does the thing. | brd | Active |\n| B-002 | It does another thing. | brd | Active |\n";
}

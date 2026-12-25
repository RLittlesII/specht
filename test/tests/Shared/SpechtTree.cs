using System.IO.Abstractions;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Specht.Evaluation;
using Specht.Tree;

namespace Specht.Tests.Shared;

/// <summary>
/// Builds a synthetic specification tree under a temporary root, so a rule can
/// be exercised without reading this repository's real specifications.
/// </summary>
/// <remarks>
/// The manifest and the frontmatter schemas are the exception: they are copied
/// from the build output, which links this repository's live copy under
/// <c>.specht/</c> at the paths it has there. They are the contract under
/// enforcement, so a forked copy would test the wrong thing. The manifest's repository-owned rule settings are
/// removed: a synthetic consumer keeps each rule's own severity unless its test sets a level (0001-F5 B-044).
/// Tag, test-file, owner, key-role, form, id-record and work-item settings are omitted too: a test declares what it needs,
/// and fixtures selecting an older pin do not accidentally declare newer keys (0001-F5 B-019, B-049, B-082, B-107). The constraints and
/// open-questions roles schema 0.5.0 adds are taken out of <c>roles</c> for the same reason, and a 0.5.0 pin fills them
/// from its default (0001-F5 B-102, B-072).
/// </remarks>
public sealed class SpechtTree : IDisposable
{
    /// <summary>A tree whose root is a fresh temporary directory, or <paramref name="nesting"/> below one.</summary>
    /// <param name="nesting">Folders between the temporary directory and the root, outermost first; none by default.</param>
    public SpechtTree(IReadOnlyList<string>? nesting = null)
    {
        _temporary = Path.Combine(Path.GetTempPath(), "specht-spec-" + Guid.NewGuid().ToString("N"));
        Root = Path.Combine([_temporary, .. nesting ?? []]);

        var live = Path.Combine(AppContext.BaseDirectory, ConfigurationFolder);

        foreach (var file in Directory.EnumerateFiles(live, "*.json", SearchOption.AllDirectories))
        {
            Write(Path.Combine(Root, ConfigurationFolder, Path.GetRelativePath(live, file)), File.ReadAllBytes(file));
        }

        var manifestPath = Path.Combine(Root, ManifestPath);
        var manifest = JsonNode.Parse(File.ReadAllText(manifestPath))!.AsObject();
        manifest.Remove("rules");
        manifest.Remove("claim");
        manifest.Remove("tests");
        manifest.Remove("owners");
        manifest.Remove("keys");
        manifest.Remove("forms");
        manifest.Remove("ids");
        manifest.Remove("recordFolders");
        manifest.Remove("rootRecordFolders");
        manifest.Remove("recordFile");
        manifest.Remove("workItemFiles");
        manifest.Remove("workItemGrammar");
        manifest.Remove("workItemSequence");
        if (manifest["roles"] is JsonObject roles)
        {
            roles.Remove("constraints");
            roles.Remove("openQuestions");
        }

        Write(manifestPath, manifest.ToJsonString());
    }

    /// <summary>The folder under a root that holds the tool's configuration (ADR-0011).</summary>
    public const string ConfigurationFolder = ".specht";

    /// <summary>The manifest path under a root (<c>0001-F2</c> A-3; <c>0001-F5</c> C-6, decision 0011).</summary>
    public const string ManifestPath = ConfigurationFolder + "/manifest.json";

    /// <summary>The folder under a root where the on-disk frontmatter schemas are read (<c>0001-F5</c> B-008, decision 0011).</summary>
    public const string FrontmatterSchemaFolder = ConfigurationFolder + "/schema/frontmatter";

    /// <summary>The Feature frontmatter schema under a root, by the default manifest's file name.</summary>
    public const string FeatureSchemaPath = FrontmatterSchemaFolder + "/feature.schema.json";

    /// <summary>The item frontmatter schema under a root, by the default manifest's file name.</summary>
    public const string ItemSchemaPath = FrontmatterSchemaFolder + "/task.schema.json";

    /// <summary>The epic frontmatter schema under a root, by the default manifest's file name.</summary>
    public const string EpicSchemaPath = FrontmatterSchemaFolder + "/epic.schema.json";

    /// <summary>The templates folder under a root, where the tool writes the templates it ships (ADR-0011).</summary>
    public const string TemplatesFolder = ConfigurationFolder + "/templates";

    /// <summary>The retired manifest path under a root, where no manifest is read (<c>0001-F2</c> A-3, B-037).</summary>
    public const string RetiredManifestPath = ".spec/schema/spec-structure.schema.json";

    /// <summary>The canonical section bodies a valid specification carries.</summary>
    public static IReadOnlyList<string> Sections { get; } =
    [
        "## 1. Business Goal\n\nRemoves a failure state.\n",
        "## 2. User Needs\n\n| # | Persona | Need | Pain Point Today |\n| - | ------- | ---- | ---------------- |\n| 1 | Operator | Wants it | Has none |\n",
        "## 3. Acceptance Criteria\n\n| ID | Claim | Source | Status |\n| -- | ----- | ------ | ------ |\n| B-001 | It does the thing. | brd | Active |\n",
        "## 4. Constraints\n\n| ID | Constraint | Rules Out |\n| -- | ---------- | --------- |\n| C-1 | Must be fast. | Slow things |\n",
        "## 5. Out of Scope\n\n| # | Item | Exclusion Reason |\n| - | ---- | ---------------- |\n| 1 | Other things | Owned elsewhere |\n",
        "## 6. Concern Separation\n\nNone.\n",
        "## 7. Technical Design\n\nNone.\n",
        "## 8. Testing Strategy\n\nNone.\n",
        "## 9. Traceability Matrix\n\n| Claim ID | Scenario | Test | Status |\n"
            + "| -------- | -------- | ---- | ------ |\n"
            + "| B-001 | It does the thing | Missing | Missing |\n",
        "## 10. Lessons / Spec Deltas\n\nNone.\n",
        "## 11. Open Questions\n\nNone.\n",
        "## 12. Sign-off\n\n| Section | Status | Reviewer | Note |\n| ------- | ------ | -------- | ---- |\n| 1-5 | \U0001F7E1 | spec-reviewer | Draft |\n",
        "## Tasks\n\nNone.\n",
        "## Scoring\n\n| Field | Value | Basis |\n| ----- | ----- | ----- |\n| value | 4 | guess |\n",
    ];

    /// <summary>The temporary repository root.</summary>
    public string Root { get; }

    /// <summary>The canonical sections with one replaced by title, or appended when absent.</summary>
    public static IReadOnlyList<string> SectionsWith(string title, string replacement)
    {
        var sections = Sections.ToList();
        var index = sections.FindIndex(section => section.StartsWith($"## {title}\n", StringComparison.Ordinal));

        if (index < 0)
        {
            sections.Add(replacement);
        }
        else
        {
            sections[index] = replacement;
        }

        return sections;
    }

    /// <summary>Overwrites the Gherkin file beside the Feature at <paramref name="specPath"/>.</summary>
    public void WriteFeatureFile(string specPath, string content) =>
        Write(Path.Combine(Path.GetDirectoryName(specPath)!, "feature.feature"), content);

    /// <summary>Runs every rule against the tree.</summary>
    public SpechtReport Run() => EngineServices.Check().Run(Root, null);

    /// <summary>
    /// Pins the tree's manifest to <paramref name="version"/>, so a test whose claim names a schema version runs on it
    /// whatever version this repository's live manifest pins.
    /// </summary>
    public void Pin(string version)
    {
        var path = Path.Combine(Root, ManifestPath);
        var manifest = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        manifest["schemaVersion"] = version;
        Write(path, manifest.ToJsonString());
    }

    /// <summary>Deletes the frontmatter schema folder, so the root holds no schema file on disk.</summary>
    public void DeleteFrontmatterSchemas() => Directory.Delete(Path.Combine(Root, FrontmatterSchemaFolder), recursive: true);

    /// <summary>
    /// Records in the manifest an upstream schema source, <c>spechtSchema</c>, whose hashes are those of the three schema
    /// files the root holds, so the files are the upstream copy it names.
    /// </summary>
    public void RecordUpstreamSchemaSource()
    {
        var path = Path.Combine(Root, ManifestPath);
        var manifest = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        manifest["spechtSchema"] = new JsonObject
        {
            ["location"] = "https://schemas.example/specht/",
            ["version"] = "v1",
            ["hashes"] = new JsonObject
            {
                ["feature"] = HashOf(FeatureSchemaPath),
                ["task"] = HashOf(ItemSchemaPath),
                ["epic"] = HashOf(EpicSchemaPath),
            },
        };
        Write(path, manifest.ToJsonString());
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_temporary))
        {
            Directory.Delete(_temporary, recursive: true);
        }
    }

    /// <summary>Writes a Feature specification, with optional frontmatter and section overrides.</summary>
    public string WriteFeature(
        string epic,
        string id,
        IReadOnlyDictionary<string, string>? frontmatter = null,
        IReadOnlyList<string>? sections = null,
        string? featureFile = "feature")
    {
        var directory = Path.Combine(Root, "epics", $"{epic}-epic", $"{id}-feature");

        var body = new StringBuilder();

        body.Append(Frontmatter(epic, id, frontmatter))
            .Append($"# Specification: {id}\n\n")
            .Append(string.Join('\n', sections ?? Sections));

        var path = Path.Combine(directory, "spec.md");

        Write(path, body.ToString());

        if (featureFile is not null)
        {
            Write(
                Path.Combine(directory, featureFile + ".feature"),
                "Feature: it\n\n  @B-001\n  Scenario: It does the thing\n    Given a thing\n");
        }

        return path;
    }

    /// <summary>Writes a co-located Feature specification under <paramref name="area"/>, with optional frontmatter and section overrides.</summary>
    public string WriteCoLocatedFeature(
        string area,
        string epic,
        string id,
        IReadOnlyDictionary<string, string>? frontmatter = null,
        IReadOnlyList<string>? sections = null)
    {
        var directory = Path.Combine(Root, area.Replace('/', Path.DirectorySeparatorChar), ".spec");

        var body = new StringBuilder();

        body.Append(Frontmatter(epic, id, frontmatter))
            .Append($"# Specification: {id}\n\n")
            .Append(string.Join('\n', sections ?? Sections));

        var path = Path.Combine(directory, "README.md");

        Write(path, body.ToString());
        Write(
            Path.Combine(directory, "feature.feature"),
            "Feature: it\n\n  @B-001\n  Scenario: It does the thing\n    Given a thing\n");

        return path;
    }

    /// <summary>
    /// Writes a Feature specification at <paramref name="relativePath"/> under the root, a place no method above names,
    /// with no companion beside it.
    /// </summary>
    public string WriteSpecification(
        string relativePath,
        string epic,
        string id,
        IReadOnlyDictionary<string, string>? frontmatter = null,
        IReadOnlyList<string>? sections = null) =>
        WriteRaw(relativePath, Frontmatter(epic, id, frontmatter) + $"# Specification: {id}\n\n" + string.Join('\n', sections ?? Sections));

    /// <summary>Writes a child item beside the Feature at <paramref name="specPath"/>.</summary>
    public void WriteItem(
        string specPath,
        string id,
        string parent,
        string type = "task",
        string? idOverride = null,
        string slug = "item",
        IReadOnlyDictionary<string, string>? frontmatter = null)
    {
        var directory = Path.GetDirectoryName(specPath)!;
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["id"] = $"\"{idOverride ?? id}\"",
            ["parent"] = $"\"{parent}\"",
            ["type"] = type,
            ["status"] = "ready",
            ["priority"] = "med",
            ["created"] = "\"2026-10-07\"",
            ["updated"] = "\"2026-10-07\"",
            ["github_issue"] = "null",
        };

        Write(Path.Combine(directory, $"{id}-{slug}.md"), Render(values, frontmatter) + "# Item\n");
    }

    /// <summary>Writes an <c>epic.md</c> for <paramref name="epic"/>, with optional frontmatter overrides.</summary>
    public void WriteEpic(string epic, IReadOnlyDictionary<string, string>? frontmatter = null)
    {
        var directory = Path.Combine(Root, "epics", $"{epic}-epic");

        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["id"] = $"\"{epic}\"",
            ["type"] = "epic",
            ["status"] = "ready",
            ["priority"] = "med",
            ["milestone"] = "null",
            ["children"] = "[]",
            ["created"] = "\"2026-10-07\"",
            ["updated"] = "\"2026-10-07\"",
            ["github_issue"] = "null",
        };

        Write(Path.Combine(directory, "epic.md"), Render(values, frontmatter) + "# Epic\n");
    }

    /// <summary>Writes an arbitrary file at <paramref name="relativePath"/> under the root.</summary>
    public string WriteRaw(string relativePath, string content)
    {
        var path = Path.Combine(Root, relativePath.Replace('/', Path.DirectorySeparatorChar));

        Write(path, content);

        return path;
    }

    private static string Render(Dictionary<string, string> values, IReadOnlyDictionary<string, string>? overrides)
    {
        if (overrides is not null)
        {
            foreach (var (key, value) in overrides)
            {
                values[key] = value;
            }
        }

        var text = new StringBuilder("---\n");

        foreach (var (key, value) in values)
        {
            text.Append($"{key}: {value}\n");
        }

        return text.Append("---\n\n").ToString();
    }

    private static string Frontmatter(string epic, string id, IReadOnlyDictionary<string, string>? overrides)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["id"] = $"\"{id}\"",
            ["epic"] = $"\"{epic}\"",
            ["type"] = "feature",
            ["spec_status"] = "draft",
            ["status"] = "ready",
            ["priority"] = "med",
            ["value"] = "4",
            ["risk"] = "3",
            ["rank"] = "50",
            ["scored_by"] = "\"groomed\"",
            ["scored_on"] = "\"2026-10-07\"",
            ["domain"] = "\"Testing\"",
            ["author"] = "\"spec-author\"",
            ["milestone"] = "null",
            ["children"] = "[]",
            ["depends_on"] = "[]",
            ["blocks"] = "[]",
            ["spikes"] = "[]",
            ["created"] = "\"2026-10-07\"",
            ["updated"] = "\"2026-10-07\"",
            ["github_issue"] = "null",
            ["synced_at"] = "null",
        };

        if (overrides is not null)
        {
            foreach (var (key, value) in overrides)
            {
                values[key] = value;
            }
        }

        var text = new StringBuilder("---\n");

        foreach (var (key, value) in values)
        {
            text.Append($"{key}: {value}\n");
        }

        return text.Append("---\n\n").ToString();
    }

    private void Write(string path, string content) => Write(path, Encoding.UTF8.GetBytes(content));

    private void Write(string path, byte[] content) =>
        Store.Save(new Specht.Tree.SpechtTree([new SpechtTreeFile(Path.GetRelativePath(Root, path).Replace(Path.DirectorySeparatorChar, '/'), content)]), Root);

    private string HashOf(string schemaPath) =>
        "sha256:" + Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(Root, schemaPath))));

    private static readonly SpechtTreeStore Store = EngineServices.Store(new FileSystem());

    private readonly string _temporary;
}

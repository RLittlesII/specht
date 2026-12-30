using System.Text.Json.Nodes;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;

namespace Specht.Tests.Shared;

/// <summary>
/// Builds the text of a manifest pinned to schema <c>0.5.1</c> that declares work-item files of four digits and no
/// <c>ids</c> record, until a test overrides what it depends on. It is text, so a theory row holds it and stays serializable.
/// </summary>
internal sealed class WorkItemManifestFixture : AutoFixtureBase<WorkItemManifestFixture>
{
    /// <summary>The <c>mint</c> member that opts a type in to the sequence strategy with no settings of its own.</summary>
    public const string Sequence = """{ "strategy": "sequence" }""";

    /// <summary>Sets the schema version the manifest pins.</summary>
    /// <param name="schemaVersion">The version, or <see langword="null"/> for a manifest that names none.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithSchemaVersion(string? schemaVersion) => With(ref _schemaVersion, schemaVersion);

    /// <summary>Leaves out the work-item files and their grammar.</summary>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithNoWorkItemFiles() => With(ref _workItemGrammar, null);

    /// <summary>Sets the grammar of a work item's id.</summary>
    /// <param name="workItemGrammar">The expression.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithWorkItemGrammar(string workItemGrammar) => With(ref _workItemGrammar, workItemGrammar);

    /// <summary>Names the file holding the last work-item id claimed.</summary>
    /// <param name="workItemSequence">The path, relative to the root.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithWorkItemSequence(string workItemSequence) => With(ref _workItemSequence, workItemSequence);

    /// <summary>Sets the grammar of an epic's id.</summary>
    /// <param name="epicGrammar">The expression, or <see langword="null"/> for a manifest that declares none.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithEpicGrammar(string? epicGrammar) => With(ref _epicGrammar, epicGrammar);

    /// <summary>Names the epic files.</summary>
    /// <param name="epicFiles">The glob.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithEpicFiles(string epicFiles) => With(ref _epicFiles, epicFiles);

    /// <summary>Sets the folders the check skips.</summary>
    /// <param name="exclusions">The folders.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithExclusions(params string[] exclusions) => With(ref _exclusions, exclusions);

    /// <summary>Adds the <c>item</c> record, opted in to the sequence strategy unless the test says otherwise.</summary>
    /// <param name="plain">The record's <c>plain</c>.</param>
    /// <param name="id">The record's <c>id</c>.</param>
    /// <param name="mint">The record's <c>mint</c>, as JSON, or <see langword="null"/> for a record that holds none.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithItem(string plain = "{id}", string id = "[0-9]{4}", string? mint = Sequence)
    {
        var item = new JsonObject { ["plain"] = plain, ["id"] = id };
        if (mint is not null)
        {
            item["mint"] = JsonNode.Parse(mint);
        }

        return With(ref _item, item);
    }

    /// <summary>Adds the <c>epic</c> record, opted in to the sequence strategy.</summary>
    /// <param name="plain">The record's <c>plain</c>.</param>
    /// <param name="mint">The record's <c>mint</c>, as JSON.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithEpic(string plain = "{id}", string mint = Sequence) =>
        With(ref _epic, new JsonObject { ["plain"] = plain, ["mint"] = JsonNode.Parse(mint) });

    /// <summary>Adds an <c>adr</c> record that holds a <c>mint</c> member alone.</summary>
    /// <param name="mint">The record's <c>mint</c>, as JSON.</param>
    /// <returns>The fixture.</returns>
    public WorkItemManifestFixture WithAdr(string mint = Sequence) => With(ref _adr, new JsonObject { ["mint"] = JsonNode.Parse(mint) });

    public static implicit operator string(WorkItemManifestFixture fixture) => fixture.Build();

    private string Build()
    {
        var manifest = new JsonObject();
        if (_schemaVersion is not null)
        {
            manifest["schemaVersion"] = _schemaVersion;
        }

        if (_epicGrammar is not null)
        {
            manifest["identifiers"] = new JsonObject { ["epic"] = _epicGrammar };
        }

        if (_exclusions is not null)
        {
            manifest["exclusions"] = new JsonArray([.. _exclusions.Select(static folder => JsonValue.Create(folder))]);
        }

        if (_epicFiles is not null)
        {
            manifest["epicFiles"] = new JsonArray(_epicFiles);
        }

        if (_workItemGrammar is not null)
        {
            manifest["workItemFiles"] = new JsonArray("**/.issue/*.yml");
            manifest["workItemGrammar"] = _workItemGrammar;
        }

        if (_workItemSequence is not null)
        {
            manifest["workItemSequence"] = _workItemSequence;
        }

        var ids = new JsonObject();
        if (_item is not null)
        {
            ids["item"] = _item.DeepClone();
        }

        if (_epic is not null)
        {
            ids["epic"] = _epic.DeepClone();
        }

        if (_adr is not null)
        {
            ids["adr"] = _adr.DeepClone();
        }

        if (ids.Count > 0)
        {
            manifest["ids"] = ids;
        }

        return manifest.ToJsonString();
    }

    private string? _schemaVersion = "0.5.1";

    private string? _workItemGrammar = "[0-9]{4}";

    private string? _workItemSequence;

    private string? _epicGrammar;

    private string? _epicFiles;

    private string[]? _exclusions;

    private JsonObject? _item;

    private JsonObject? _epic;

    private JsonObject? _adr;
}

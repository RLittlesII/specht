using System.Text.Json.Nodes;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Identifiers;

namespace Specht.Tests.Shared;

/// <summary>
/// Builds the text of a manifest pinned to schema <c>0.5.1</c> that opts no type in, until a test adds an entry. An entry is a
/// type's <c>mint</c> member: in its <c>ids</c> record from schema <c>0.4.0</c>, and under the top-level <c>mint</c> key below
/// it, with a grammar in <c>identifiers</c> for each type that is minted. It is text, so a theory row holds it and stays
/// serializable.
/// </summary>
internal sealed class IdSettingsManifestFixture : AutoFixtureBase<IdSettingsManifestFixture>
{
    /// <summary>Sets the schema version the manifest pins.</summary>
    /// <param name="schemaVersion">The version.</param>
    /// <returns>The fixture.</returns>
    public IdSettingsManifestFixture WithSchemaVersion(string schemaVersion) => With(ref _schemaVersion, schemaVersion);

    /// <summary>Adds a type's entry, in place of one the manifest already holds for it.</summary>
    /// <param name="type">The type.</param>
    /// <param name="mint">The entry, as JSON.</param>
    /// <param name="id">
    /// The expression its ids match after the head, or <see langword="null"/> for the shipped record's, or any text below
    /// schema <c>0.4.0</c>.
    /// </param>
    /// <param name="plain">The record's <c>plain</c>, or <see langword="null"/> for the shipped record's.</param>
    /// <returns>The fixture.</returns>
    public IdSettingsManifestFixture WithEntry(string type, string mint, string? id = null, string? plain = null) =>
        With(ref _entries, [.. _entries, new Entry(type, mint, id, plain)]);

    /// <summary>Adds an entry that names the encoding <c>base32-upper</c>, in place of one the manifest already holds for the type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="strategy">The strategy the entry names, or <see langword="null"/> for none.</param>
    /// <param name="id">The expression its ids match after the head, as <see cref="WithEntry"/> takes it.</param>
    /// <param name="plain">The record's <c>plain</c>, or <see langword="null"/> for the shipped record's.</param>
    /// <returns>The fixture.</returns>
    public IdSettingsManifestFixture WithUpperCaseEntry(string type, string? strategy, string? id = null, string? plain = null)
    {
        var mint = new JsonObject { ["encoding"] = "base32-upper" };
        if (strategy is not null)
        {
            mint["strategy"] = strategy;
        }

        return WithEntry(type, mint.ToJsonString(), id, plain);
    }

    /// <summary>Adds a Nano ID entry whose alphabet is the lower-case letters, in place of one the manifest already holds for the type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="plain">The record's <c>plain</c>, or <see langword="null"/> for the shipped record's.</param>
    /// <returns>The fixture.</returns>
    public IdSettingsManifestFixture WithLetterEntry(string type, string? plain = null) =>
        WithEntry(type, """{ "strategy": "nanoid", "nanoid": { "alphabet": "abcdefghijklmnopqrstuvwxyz" } }""", plain: plain);

    /// <summary>Sets a type's grammar in <c>identifiers</c>, which the manifest declares none of until a test adds one.</summary>
    /// <param name="type">The type.</param>
    /// <param name="grammar">The expression its whole id matches.</param>
    /// <returns>The fixture.</returns>
    public IdSettingsManifestFixture WithGrammar(string type, string grammar) => With(ref _grammars, [.. _grammars, (type, grammar)]);

    /// <summary>Declares the work-item files, and the grammar their ids are read by.</summary>
    /// <param name="grammar">The expression.</param>
    /// <returns>The fixture.</returns>
    public IdSettingsManifestFixture WithWorkItemFiles(string grammar) => With(ref _workItemGrammar, grammar);

    /// <summary>Reads claims from the Gherkin files under <c>claims/</c>, listed for one Feature.</summary>
    /// <param name="feature">The id of the Feature the files are listed for.</param>
    /// <param name="epic">The id of its epic, or <see langword="null"/> for a Feature that names none.</param>
    /// <returns>The fixture.</returns>
    public IdSettingsManifestFixture WithClaimFiles(string feature, string? epic) => With(ref _claimFiles, (feature, epic));

    public static implicit operator string(IdSettingsManifestFixture fixture) => fixture.Build();

    private string Build()
    {
        var records = Version.Parse(_schemaVersion) >= new Version(0, 4, 0);
        var identifiers = new JsonObject();
        var settings = new JsonObject();
        foreach (var (type, mint, id, plain) in _entries)
        {
            var entry = JsonNode.Parse(mint);
            if (!records)
            {
                settings[type] = entry;
                if (IdTypes.RepositoryWide.Contains(type) || IdTypes.PerFeature.Contains(type))
                {
                    identifiers[type] = id ?? "^.+$";
                }

                continue;
            }

            var record = new JsonObject { ["mint"] = entry };
            if (id is not null)
            {
                record["id"] = id;
            }

            if (plain is not null)
            {
                record["plain"] = plain;
            }

            settings[type] = record;
        }

        var manifest = new JsonObject { ["schemaVersion"] = _schemaVersion, [records ? "ids" : "mint"] = settings };
        foreach (var (type, grammar) in _grammars)
        {
            identifiers[type] = grammar;
        }

        if (!records || identifiers.Count > 0)
        {
            manifest["identifiers"] = identifiers;
        }

        if (_workItemGrammar is not null)
        {
            manifest["workItemFiles"] = new JsonArray("**/.issue/*.yml");
            manifest["workItemGrammar"] = _workItemGrammar;
        }

        if (_claimFiles is var (feature, epic))
        {
            var files = new JsonObject { ["glob"] = "claims/*.feature", ["feature"] = feature };
            if (epic is not null)
            {
                files["epic"] = epic;
            }

            manifest["claim"] = new JsonObject { ["source"] = "gherkin", ["files"] = new JsonArray(files) };
        }

        return manifest.ToJsonString();
    }

    private sealed record Entry(string Type, string Mint, string? Id, string? Plain);

    private string _schemaVersion = "0.5.1";

    private IReadOnlyList<Entry> _entries = [];

    private IReadOnlyList<(string Type, string Grammar)> _grammars = [];

    private string? _workItemGrammar;

    private (string Feature, string? Epic)? _claimFiles;
}

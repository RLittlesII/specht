using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest, the type requested, a file and its text that hold the first candidate as no id a request
/// compares, and that candidate (<c>0001-F19</c> B-133, B-118; A-13, A-14; item <c>0512</c>): a longer id that begins with it in
/// every place an id is held, and a work item that has it whole where the manifest declares no work-item files.
/// </summary>
public sealed class FeatureAndEpicFirstCandidatesNotHeld : TheoryData<string, string, string, string, string>
{
    /// <summary>Initializes one row per place a longer id is held, and the undeclared work-item row.</summary>
    public FeatureAndEpicFirstCandidatesNotHeld()
    {
        const string NanoId = """{ "strategy": "nanoid", "nanoid": { "alphabet": "abcdefghijklmnopqrstuvwxyz" } }""";
        const string Claims = "Feature: it\n\n  Scenario: It is held\n    Given a thing\n";
        var features = new IdSettingsManifestFixture().WithEntry("feature", NanoId).WithGrammar("feature", "^F[a-z]+$");
        Add(features, "feature", "features/one/.spec/README.md", "---\nid: \"Faaaaaaaab\"\n---\n# Specification: It\n", "Faaaaaaaa");
        Add(features.WithClaimFiles("Faaaaaaaab", null), "feature", "claims/it.feature", Claims, "Faaaaaaaa");

        var epics = new IdSettingsManifestFixture().WithEntry("epic", NanoId).WithGrammar("epic", "^[a-z]+$");
        Add(epics, "epic", "epics/it/epic.md", "---\nid: \"aaaaaaaab\"\n---\n# Epic: It\n", "aaaaaaaa");
        Add(epics, "epic", "features/one/.spec/README.md", "---\nid: \"F1\"\nepic: \"aaaaaaaab\"\n---\n# Specification: It\n", "aaaaaaaa");
        Add(epics, "epic", ".issue/aaaaaaaa-it.yml", "title: It\n", "aaaaaaaa");
        Add(epics.WithWorkItemFiles("[a-z]+"), "epic", ".issue/aaaaaaaab-it.yml", "title: It\n", "aaaaaaaa");
        Add(
            new IdSettingsManifestFixture().WithEntry("epic", NanoId).WithGrammar("epic", "^[a-z]+$").WithClaimFiles("F1", "aaaaaaaab"),
            "epic",
            "claims/it.feature",
            Claims,
            "aaaaaaaa");
    }
}

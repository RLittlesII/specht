using Specht.Tests.Shared;

namespace Specht.Tests.Identifiers;

/// <summary>
/// A schema <c>0.5.1</c> manifest, the type requested, the file that holds the first candidate (<c>Faaaaaaaa</c>, or
/// <c>aaaaaaaa</c> for an epic) and its text, and the next candidate (<c>0001-F19</c> B-116 to B-118; A-13, A-14; item
/// <c>0512</c>): a specification of any epic or of none, an epic file, a specification that names an epic with no file, a claim
/// file set, and a work item, each with the candidate in the letters drawn and in another case. The type's grammar does not match
/// the other case, except for a claim file set, whose ids the manifest is refused for unless their grammars match them.
/// </summary>
public sealed class FeatureAndEpicFirstCandidatesHeld : TheoryData<string, string, string, string, string>
{
    /// <summary>Initializes one row per holder and letter case.</summary>
    public FeatureAndEpicFirstCandidatesHeld()
    {
        const string NanoId = """{ "strategy": "nanoid", "nanoid": { "alphabet": "abcdefghijklmnopqrstuvwxyz" } }""";
        const string Claims = "Feature: it\n\n  Scenario: It is held\n    Given a thing\n";
        foreach (var held in new[] { "Faaaaaaaa", "FAAAAAAAA", "faaaaaaaa" })
        {
            string manifest = new IdSettingsManifestFixture().WithEntry("feature", NanoId)
                .WithGrammar("feature", "^F[a-z]{8}$").WithGrammar("epic", "^[0-9]{4}$");
            Add(manifest, "feature", "features/two/.spec/README.md", $"---\nid: \"{held}\"\nepic: \"0002\"\n---\n# Specification: It\n", "Fbbbbbbbb");
            Add(manifest, "feature", "features/two/.spec/README.md", $"---\nid: \"{held}\"\n---\n# Specification: It\n", "Fbbbbbbbb");
            Add(manifest, "feature", "epics/0002-two/f1-it/spec.md", $"---\nid: \"{held}\"\nepic: \"0002\"\n---\n# Specification: It\n", "Fbbbbbbbb");
            Add(
                new IdSettingsManifestFixture().WithEntry("feature", NanoId).WithGrammar("feature", "^[fF][a-zA-Z]{8}$").WithClaimFiles(held, null),
                "feature",
                "claims/it.feature",
                Claims,
                "Fbbbbbbbb");
        }

        foreach (var held in new[] { "aaaaaaaa", "AAAAAAAA" })
        {
            var fixture = new IdSettingsManifestFixture().WithEntry("epic", NanoId).WithGrammar("epic", "^[a-z]{8}$");
            Add(fixture, "epic", "epics/it/epic.md", $"---\nid: \"{held}\"\n---\n# Epic: It\n", "bbbbbbbb");
            Add(fixture, "epic", "features/one/.spec/README.md", $"---\nid: \"F1\"\nepic: \"{held}\"\n---\n# Specification: It\n", "bbbbbbbb");
            Add(fixture.WithWorkItemFiles("[a-zA-Z]{8}"), "epic", $"src/one/.issue/{held}-it.yml", "title: It\n", "bbbbbbbb");
            Add(
                new IdSettingsManifestFixture().WithEntry("epic", NanoId).WithGrammar("epic", "^[a-zA-Z]{8}$").WithClaimFiles("F1", held),
                "epic",
                "claims/it.feature",
                Claims,
                "bbbbbbbb");
        }
    }
}

using Specht.Tests.Shared;

namespace Specht.Tests.Mint;

/// <summary>
/// A request the mint command folds, and the exit the <c>0001-F19</c> § 7 exit-code table gives it: the manifest text or
/// none, the type, the folder <c>--feature</c> names or none, whether the root exists, and the exit. One row per table row's
/// source: the minted id (B-003, B-004), <c>--feature</c> with each repository-wide type (B-016), a missing root or manifest,
/// an unreadable manifest and <c>mint</c> under a pin before <c>0.3.1</c> (B-015), the minter's refusal of a type not opted
/// in or an entry naming no strategy, exit <c>4</c> (B-001, B-002, B-047), and its refusal of a type with no grammar
/// (B-043). A <c>mint</c> member with no grammar that opts no C-13 type in, one naming none of C-13's types or a
/// <c>lesson</c> entry naming no strategy, beside an opted-in <c>adr</c>, leaves the <c>adr</c> request its id (B-003). A per-Feature
/// type the manifest opts in, requested without <c>--feature</c>, exits <c>2</c> (B-058), and for a folder that holds no
/// Feature's <c>.spec/</c>, exits <c>4</c> (B-060; item <c>0418</c>). A manifest opting in an <c>epic</c> type exits <c>3</c>
/// for an <c>epic</c> request and for an <c>adr</c> request beside it (B-061), a <c>task</c> request of a manifest that does
/// not opt it in exits <c>4</c> with nothing on standard output (B-018), and an <c>adr</c> request beside a <c>feature</c>
/// entry naming no strategy mints its id (item <c>0421</c>). From schema <c>0.5.1</c> an opted-in <c>item</c> requested for a
/// folder exits <c>2</c> (B-129) and one not opted in exits <c>4</c>, <c>--feature</c> or none; an <c>item</c> record naming another
/// strategy (B-128), or opted in with no work-item files (B-130), exits <c>3</c> for an <c>item</c> request, named a folder or not,
/// and for a <c>lesson</c> request (item <c>0501</c>). An <c>adr</c> entry naming the encoding <c>base32-upper</c> exits <c>3</c>
/// for a <c>lesson</c> request below schema <c>0.5.1</c> (B-107), for its own request beside Nano ID (B-106) and for its own
/// beside Snowflake under the shipped record (B-108), and leaves an opted-in <c>lesson</c> its id from <c>0.5.1</c>
/// (item <c>0511</c>). From <c>0.5.1</c> an opted-in <c>feature</c> or <c>epic</c> prints its id (B-109), exits <c>2</c> for a
/// folder (B-115), <c>4</c> where it is not opted in, and <c>3</c> under a grammar that does not match the id (B-110), and an
/// <c>epic</c> opt-in with no grammar exits <c>3</c> for a <c>lesson</c> request (B-114; item <c>0512</c>).
/// </summary>
public sealed class MintRequestFolds : TheoryData<string?, string, string?, bool, int>
{
    /// <summary>Initializes one row per source of the exit.</summary>
    public MintRequestFolds()
    {
        Add(
            """{"schemaVersion":"0.3.1","identifiers":{"adr":"^z{3}$"},"mint":{"adr":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "adr", null, true, 0);
        Add(
            """{"schemaVersion":"0.3.1","identifiers":{"lesson":"^z{3}$"},"mint":{"lesson":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "lesson", null, true, 0);
        Add(
            """{"schemaVersion":"0.3.1","identifiers":{"adr":"^z{3}$"},"mint":{"adr":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "adr", "features/one", true, 2);
        Add(
            """{"schemaVersion":"0.3.1","identifiers":{"lesson":"^z{3}$"},"mint":{"lesson":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "lesson", "absent", true, 2);
        Add(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^z{3}$" },
              "mint": {
                "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } },
                "foo": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } }
              }
            }
            """,
            "adr", null, true, 0);
        Add(null, "adr", null, false, 2);
        Add(null, "adr", null, true, 2);
        Add("{", "adr", null, true, 3);
        Add(
            """{"schemaVersion":"0.3.0","identifiers":{"adr":"^z{3}$"},"mint":{"adr":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "adr", null, true, 3);
        Add("""{"schemaVersion":"0.3.1"}""", "adr", null, true, 4);
        Add("""{"schemaVersion":"0.3.1","mint":{"adr":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""", "adr", null, true, 3);
        Add("""{"schemaVersion":"0.3.1","identifiers":{"adr":"^z{3}$"},"mint":{"adr":{"nanoid":{"alphabet":"z","size":3}}}}""", "adr", null, true, 4);
        Add(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^z{3}$" },
              "mint": {
                "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } },
                "lesson": { "nanoid": { "alphabet": "z", "size": 3 } }
              }
            }
            """,
            "adr", null, true, 0);
        Add(
            """{"schemaVersion":"0.3.1","identifiers":{"claim":"^B-z{3}$"},"mint":{"claim":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "claim", null, true, 2);
        Add(
            """{"schemaVersion":"0.3.1","identifiers":{"claim":"^B-z{3}$"},"mint":{"claim":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "claim", "absent", true, 4);
        Add(
            """{"schemaVersion":"0.3.1","identifiers":{"epic":"^z{3}$"},"mint":{"epic":{"strategy":"nanoid","nanoid":{"alphabet":"z","size":3}}}}""",
            "epic", null, true, 3);
        Add(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^z{3}$" },
              "mint": {
                "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } },
                "epic": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } }
              }
            }
            """,
            "adr", null, true, 3);
        Add("""{"schemaVersion":"0.3.1","identifiers":{"task":"^(?<epic>z)(?<sequence>zz)$"}}""", "task", null, true, 4);
        Add(
            """
            {
              "schemaVersion": "0.3.1",
              "identifiers": { "adr": "^z{3}$" },
              "mint": {
                "adr": { "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } },
                "feature": { "nanoid": { "alphabet": "z", "size": 3 } }
              }
            }
            """,
            "adr", null, true, 0);

        string sequenced = new WorkItemManifestFixture().WithItem();
        string notOptedIn = new WorkItemManifestFixture().WithNoWorkItemFiles();
        Add(sequenced, "item", "features/one", true, 2);
        Add(sequenced, "item", "absent", true, 2);
        Add(notOptedIn, "item", "features/one", true, 4);
        Add(notOptedIn, "item", null, true, 4);
        foreach (string refused in new[]
        {
            new WorkItemManifestFixture().WithItem(mint: """{ "strategy": "nanoid" }"""),
            new WorkItemManifestFixture().WithNoWorkItemFiles().WithItem(),
        })
        {
            Add(refused, "item", null, true, 3);
            Add(refused, "item", "features/one", true, 3);
            Add(refused, "lesson", null, true, 3);
        }

        const string NanoId = """{ "strategy": "nanoid", "nanoid": { "alphabet": "z", "size": 3 } }""";
        Add(
            new IdSettingsManifestFixture().WithSchemaVersion("0.5.0").WithUpperCaseEntry("adr", "snowflake").WithEntry("lesson", NanoId, "z{3}"),
            "lesson", null, true, 3);
        Add(new IdSettingsManifestFixture().WithUpperCaseEntry("adr", "nanoid"), "adr", null, true, 3);
        Add(new IdSettingsManifestFixture().WithUpperCaseEntry("adr", "nanoid").WithEntry("lesson", NanoId, "z{3}"), "lesson", null, true, 0);
        Add(new IdSettingsManifestFixture().WithUpperCaseEntry("adr", "snowflake"), "adr", null, true, 3);

        foreach (var type in new[] { "feature", "epic" })
        {
            string optedIn = new IdSettingsManifestFixture().WithEntry(type, NanoId, plain: "{id}").WithGrammar(type, "^z{3}$");
            Add(optedIn, type, null, true, 0);
            Add(optedIn, type, "features/one", true, 2);
            Add(optedIn, type, "absent", true, 2);
            Add("""{ "schemaVersion": "0.5.1" }""", type, null, true, 4);
            Add(new IdSettingsManifestFixture().WithEntry(type, NanoId, plain: "{id}").WithGrammar(type, "^y{3}$"), type, null, true, 3);
        }

        Add(new IdSettingsManifestFixture().WithEntry("epic", NanoId).WithEntry("lesson", NanoId, "z{3}"), "lesson", null, true, 3);
    }
}

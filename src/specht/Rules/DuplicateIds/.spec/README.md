---
title: "Specification: In-specification id uniqueness"
description: "Rules SPEC3003 and SPEC3004 of schema 0.5.0, reporting, as errors by default, a constraint id declared twice in a specification's constraints table and an open-question id declared twice in its open-questions table"
type: feature
id: "F6"
epic: "0101"
spec_status: approved
status: done
priority: med
value: 0
risk: 0
rank: 0
scored_by: null
scored_on: null
domain: "Specification governance"
author: "spec-author"
milestone: null
children: []
depends_on: ["0001/F5", "0001/F7"]
blocks: []
spikes: []
created: "2026-10-09"
updated: "2026-12-03"
github_issue: null
synced_at: null
---

# Specification: In-specification id uniqueness

## 1. Business Goal

<!-- last written by: spec-author, 2026-10-09 (after review round 1: the versions named by `0.1.0` and by what the later one adds), 2026-11-30 (item 0460: the version is no longer called a major), 2026-12-01 (decision 0004: schema 0.5.0) -->

A constraint or open-question id is a citation target: `0001-F5 C-12` must name one row. Two branches cut from the same trunk each take the next free number, and git merges both rows without a conflict ([lesson 0005](../../../../../.spec/lessons/0005-an-id-is-not-reserved-until-it-merges.md)); the check says nothing, because schema version `0.1.0` reads a claim id for uniqueness (`SPEC030`) and no constraint or open-question id at all. Every citation of the doubled id then names two rows, and only a reader finds it. This Feature removes that failure state: from schema `0.5.0`, the version that adds these rules (decision 0004), the check reports, as an error, each constraint id declared twice in § 4 and each open-question id declared twice in § 11, with both rows located.

## 2. User Needs

<!-- last written by: spec-author, 2026-10-09 (after review round 1: A-4 amended), 2026-12-01 (decisions 0004 and 0005: A-2 and A-4 amended) -->

| #   | Persona                                      | Need                                                                        | Pain Point Today                                                        |
| --- | -------------------------------------------- | --------------------------------------------------------------------------- | ----------------------------------------------------------------------- |
| 1   | Whoever follows a citation such as `C-3`     | The citation names exactly one row                                          | A doubled id passes the check, and the citation names two rows          |
| 2   | The agent merging two branches               | Be told which id is declared twice and where both rows are, from the report | Two rows sharing an id merge cleanly; the clash is found by reading     |
| 3   | The reviewer of a specification pull request | Not carry id uniqueness in their head                                       | Review is the only thing that enforces it for constraints and questions |
| 4   | The maintainer of four repositories          | Lower or switch off the rule per repository                                 | A tree written before the rule may already carry a doubled id           |

### Assumptions

| ID  | Assumption                                                                                                                                                                                    |
| --- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| A-1 | An error is printed, counted and fails the run; a manifest's rule settings lower a rule to a warning or disable it (`0001-F5` B-010, B-011).                                                  |
| A-2 | § 4 and § 11 are found by the constraints and open-questions section roles `0001-F5` B-102 adds (decision 0005); this specification names them by their default titles.                       |
| A-3 | An id is read through the manifest's grammar for its table, `constraint` or `openQuestion`, as `0001-F5` C-2 requires of every rule.                                                          |
| A-4 | Schema `0.5.0`, which adds these rules (decision 0004), has not been published, so its rule vocabulary can still take them; a version freezes at its first publish (`0001-F7` decision 0002). |
| A-5 | A first cell that is empty, or is not exactly one id of its table's grammar, is reported by `0101-F3` (B-004, B-005), so this Feature can leave such a row unjudged without it going unseen.  |

## 3. Acceptance Criteria

<!-- last written by: spec-author, 2026-11-02 (item 0169, ADR-0029: rule ids renamed to schema 0.3.0's), 2026-12-01 (decisions 0004 and 0005: B-005, B-012 and B-013 amended) -->

| ID    | Claim                                                                                                                                                            | Source                                        | Status |
| ----- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------- | ------ |
| B-001 | Given a § 4 in which two rows' first cells are the same constraint id, this Feature reports that constraint id as declared twice.                                | decision 0002; C-11                           | Active |
| B-002 | Given a § 11 in which two rows' first cells are the same open-question id, this Feature reports that open-question id as declared twice.                         | decision 0002; C-11                           | Active |
| B-003 | Given an id declared on two or more rows of one table, this Feature reports one finding for each row after the first, on that row's line.                        | `SPEC4003`; Must-5                            | Active |
| B-004 | Given a finding of this Feature, its message names the id and the line of the first row that declares it.                                                        | `SPEC4003`; Must-5                            | Active |
| B-005 | Given a row carrying the manifest's withdrawn marker and a second row carrying the same id, this Feature reports the second row as it does any other duplicate.  | AGENTS.md § "Stable IDs"; C-3; decision 0005  | Active |
| B-006 | Given an id declared once in a first cell and cited again in another cell or in prose, this Feature reports nothing.                                             | C-2                                           | Active |
| B-007 | Given two § 4 rows whose first cells are the same text and not a constraint id, such as a bare `3`, this Feature reports nothing, leaving the rows to `0101-F3`. | A-5; C-2                                      | Active |
| B-008 | Given a claim id declared twice in § 3, this Feature reports nothing, leaving the one finding to `SPEC4003`.                                                     | decision 0002; C-8                            | Active |
| B-009 | Given two specifications that each declare `C-1` once, this Feature reports nothing.                                                                             | C-1                                           | Active |
| B-010 | Given a § 4 or a § 11 that holds no table, this Feature reports nothing for that section.                                                                        | C-2                                           | Active |
| B-011 | Given a § 4 and a § 11 in which every id is declared once, this Feature reports nothing.                                                                         | decision 0002                                 | Active |
| B-012 | Given a manifest that pins schema `0.5.0` or later and sets no severity for `SPEC3003` and `SPEC3004`, their violations are errors.                              | decision 0001; decision 0004                  | Active |
| B-013 | Given a manifest that pins schema `0.5.0` or later and disables `SPEC3003` and `SPEC3004`, this Feature reports nothing.                                         | decision 0001; decision 0004; `0001-F5` B-011 | Active |
| B-014 | Given a manifest pinning schema version `0.1.0`, this Feature reports nothing.                                                                                   | decision 0002; C-6                            | Active |
| B-015 | Given two ids of one table whose text differs only by leading zeros, such as `C-1` and `C-01`, this Feature reports nothing.                                     | decision 0003; C-11                           | Active |

## 4. Constraints

<!-- last written by: spec-author, 2026-10-09 (after review round 2: C-6 names the version by the rules it adds), 2026-11-30 (item 0460: C-6 no longer calls the version a major), 2026-12-01 (decisions 0004 and 0005: C-3, C-6 and C-10 amended) -->

| ID   | Constraint                                                                                                                             | Rules Out                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| ---- | -------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| C-1  | Uniqueness is judged per table, inside one specification file.                                                                         | Comparing ids across specifications or Features, where `C-1` recurs by design; comparing § 4 against § 11; reading any file but the specification being judged.                                                                                                                                                                                                                                                                                |
| C-2  | An id is declared only by a row's first cell, and only when that cell is exactly one id matching the manifest's grammar for the table. | A second id grammar in C# (`0001-F5` C-2); counting an id cited in another cell or in prose; a second finding beside `0101-F3` B-004 and B-005 for one row.                                                                                                                                                                                                                                                                                    |
| C-3  | A row's status or retired marker never exempts it.                                                                                     | A withdrawn id taken again by a new row (AGENTS.md § "Stable IDs"); reading the manifest's withdrawn marker (`0001-F5` B-058; decision 0005) to decide a duplicate.                                                                                                                                                                                                                                                                            |
| C-4  | A finding never proposes a replacement id.                                                                                             | "Renumber to `C-7`" in a message or an `expected`: the tool cannot know which row is already cited, or which numbers an unmerged branch holds (lesson 0005).                                                                                                                                                                                                                                                                                   |
| C-5  | The rules report; they never rewrite a file.                                                                                           | A fix applied by the check; `format` renumbering or removing a row (`0101-F5` decision 0001).                                                                                                                                                                                                                                                                                                                                                  |
| C-6  | The rules belong to schema `0.5.0` and to every later version (decision 0004).                                                         | Reporting under a manifest pinning a version below `0.5.0`, `0.1.0` included; adding the rules in place to a version a published package carries (`0001-F7` C-1); the rules as an opt-in patch of `0.4.0` (decision 0004). Amended 2026-11-30 (item 0460): was "the major schema version", which ruled out a minor or a patch. Amended 2026-12-01 (decision 0004): was "the schema version that adds them (OQ-4), numbered by `0001-F7` C-11". |
| C-7  | The default severity is error, declared where `0101-F1` C-6 puts a rule's default; `0001-F5`'s rule settings override it.              | Warning by default (decision 0001); a switch for these rules outside the manifest's rule settings.                                                                                                                                                                                                                                                                                                                                             |
| C-8  | Claim-id uniqueness stays `SPEC030`; this Feature adds no finding on § 3 or § 9.                                                       | Two findings for one doubled claim id; moving `SPEC030`'s duplicate half into a rule of a later schema version.                                                                                                                                                                                                                                                                                                                                |
| C-9  | The rules read the one tree the check was given.                                                                                       | A base, diff or pull-request input; a network call; any comparison against another revision (decision 0002).                                                                                                                                                                                                                                                                                                                                   |
| C-10 | § 4 and § 11 are read by the constraints and open-questions section roles of `0001-F5` B-102, and this Feature declares no role.       | A section title literal in a rule; a second declaration of the roles `0101-F1`, `0101-F2` and `0101-F3` read the same sections by (decision 0005). Amended 2026-12-01 (decision 0005): was "read by manifest role", the role's owner being OQ-2.                                                                                                                                                                                               |
| C-11 | Two ids are the same only when their text is the same, as `SPEC030` compares claim ids.                                                | Comparing by number, so that `C-1` and `C-01` are one id declared twice; dropping or padding zeros before comparing (decision 0003).                                                                                                                                                                                                                                                                                                           |

## 5. Out of Scope

<!-- last written by: spec-author, 2026-10-09 (after review round 2: row 5 cites `0055-F2` B-017 and C-7), 2026-12-01 (decisions 0004 to 0006: rows 2, 3, 6 and 11 amended, row 12 withdrawn) -->

| #   | Item                                                                        | Exclusion Reason                                                                                                                  |
| --- | --------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| 1   | A claim id declared twice in § 3, and § 9's one row per claim               | `SPEC030`, `SPEC031` (C-8; B-008).                                                                                                |
| 2   | Two files sharing a number in one `decisions/`, `adr/` or `lessons/` folder | `0101-F7`: it reads file names, not a parsed specification.                                                                       |
| 3   | Two work items sharing an id, and `.issue/.sequence` disagreeing with them  | `0101-F8`.                                                                                                                        |
| 4   | The same id in two specifications                                           | Not a duplicate: a constraint or open-question id is scoped to its Feature (C-1; B-009).                                          |
| 5   | An id a pull request adds that its base already holds                       | Seen only in the merge tree; `specht` takes one tree (C-9; `0055-F2` C-7), and the second run is `0055-F2` B-017 (decision 0002). |
| 6   | A missing id, and the order of rows                                         | `0101-F2`, `0101-F1`; equal ids are in order, so a doubled id is this Feature's finding alone (decision 0006).                    |
| 7   | A first cell that is empty, or not exactly one id                           | `0101-F3` B-004, B-005 (C-2; B-007).                                                                                              |
| 8   | Duplicate assumption ids, § 2 need numbers, § 5 row numbers and § 12 rows   | Not in the decided scope (decision 0002).                                                                                         |
| 9   | Choosing the replacement id, and renumbering                                | The author's, by the delivery rule for a clash; never the tool's (C-4, C-5).                                                      |
| 10  | Per-rule severity and disable                                               | `0001-F5` B-010, B-011; this Feature sets a default (C-7).                                                                        |
| 11  | Declaring the § 4 and § 11 section roles                                    | `0001-F5` B-102 (C-10; decision 0005).                                                                                            |
| 12  | The rule ids                                                                | Withdrawn 2026-12-01: the ids are this Feature's, `SPEC3003` and `SPEC3004` (decision 0004). Was: OQ-1; `0101-F1` OQ-1.           |
| 13  | Treating `C-1` and `C-01` as one id                                         | Not a duplicate: ids are compared by text (decision 0003; C-11; B-015).                                                           |

## 6. Concern Separation

<!-- last written by: implementer, 2026-12-01 (item 0468 built: SPEC3003 and SPEC3004) -->

| Concern                                                                                                           | Classification | Where                                                                                                                                                                                        |
| ----------------------------------------------------------------------------------------------------------------- | -------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Which section is § 4 and which is § 11 (C-10; A-2)                                                                | Business       | The manifest's `constraints` and `openQuestions` roles, read through `SpechtStructure.Roles`; no title literal in a rule                                                                     |
| What a declaration is: a row's first cell, trimmed, matching the table's grammar whole (C-2; B-006, B-007, B-010) | Business       | `DuplicateRowIdCheck.Evaluate`, over `SpechtSection.Rows` and the `constraint` or `openQuestion` record's `SpechtIdRecord.Grammar(null)`                                                     |
| Two ids are one id only when their text is the same (C-11; decision 0003; B-015)                                  | Business       | `DuplicateRowIdCheck.Evaluate`: a `Dictionary<string, int>` under `StringComparer.Ordinal`, as `SpechtClaims` keeps claim ids                                                                |
| Uniqueness per table and per file (C-1; B-009)                                                                    | Business       | `DuplicateRowIdCheck.Evaluate`: one dictionary per section of one Feature document                                                                                                           |
| One finding per row after the first, on that row's line, naming the id and the first row's line (B-001 to B-004)  | Business       | `DuplicateRowIdCheck.Evaluate`, its message and `Expected`                                                                                                                                   |
| A status or withdrawn marker exempts nothing (C-3; B-005)                                                         | Business       | Nothing: the check reads the first cell alone and never `Markers`                                                                                                                            |
| No replacement id is proposed, and nothing is rewritten (C-4, C-5)                                                | Business       | The message and `Expected` hold the id, the grammar and a line; the rules return findings only                                                                                               |
| Claim ids stay `SPEC4003`'s (C-8; B-008)                                                                          | Business       | The check reads only the two roles' sections; `ClaimIdRule` is untouched                                                                                                                     |
| The rule ids, and their absence below `0.5.0` (C-6; decision 0004; B-014)                                         | Both           | `SchemaVersions.Shipped`'s `0.5.0` arm maps `SPEC090` to `SPEC3003` and `SPEC091` to `SPEC3004`; `SpechtEvaluator` runs only the ids the pinned vocabulary holds                             |
| Error by default; the manifest's rule settings lower or disable each id (C-7; decision 0001; B-012, B-013)        | Both           | `ISpechtRule.DefaultLevel`'s default, `Error`; `"SPEC3003": "error"` and `"SPEC3004": "error"` in the shipped `0.5.0` manifest's `rules`; the evaluator's existing level selection           |
| One rule per id, sharing one check (ADR-0010 § "One rule per id")                                                 | Technical      | `DuplicateConstraintIdRule` and `DuplicateOpenQuestionIdRule`, each taking the registered `DuplicateRowIdCheck`, as `DeclaredChildrenRule` and `DeclaredSpikesRule` take `DeclaredItemCheck` |
| Registration in ordinal key order, wrapped by `FaultIsolatedRule`                                                 | Technical      | `AddSpechtEngine`, after `ApprovalSignOffRule` (`SPEC061`)                                                                                                                                   |
| The one tree, offline and deterministic (C-9)                                                                     | Technical      | The check reads `SpechtModel.Features` only; Features in model order, rows in document order, and the evaluator's order sorts the report                                                     |
| The published contract: rule pages, the lock and the reference page (`0001-F3` B-031; `0001-F7` C-1, C-17)        | Technical      | `docs/rules/v0.5.0/SPEC3003.md` and `SPEC3004.md`; `src/tool/schema/versions.lock.json` relocked by `LockSchemaVersion`; `docs/what-it-checks.md`                                            |

## 7. Technical Design

<!-- last written by: implementer, 2026-12-03 (close-out of milestone 0.8.0: the registration order as it now is; Testability no longer promises an untested `warning` level); before: implementer, 2026-12-01 (item 0468 built: SPEC3003 and SPEC3004) -->

### A constraint or open-question id declared twice, `SPEC3003` and `SPEC3004` (item `0468`)

Built. B-001 to B-015: from schema `0.5.0`, each § 4 row whose
first cell repeats the constraint id of an earlier § 4 row of the same
specification is a `SPEC3003` error, and each § 11 row whose first cell
repeats the open-question id of an earlier § 11 row is a `SPEC3004` error
(decision 0004). Item `0465` added the two section roles and the `0.5.0`
vocabulary arm this build fills.

**The shared check.** `DuplicateRowIdCheck`, a sealed class in
`src/specht/Rules/DuplicateIds/DuplicateRowIdCheck.cs`, namespace
`Specht.Rules.DuplicateIds`, registered as a singleton. The two rules differ
only by its arguments, the shape `DeclaredItemCheck` gives `SPEC040` and
`SPEC041`. It holds no state. One method, `Evaluate`, declared in
`DuplicateRowIdCheck.cs`, takes the model and three arguments:

| Argument | `SPEC3003`      | `SPEC3004`        |
| -------- | --------------- | ----------------- |
| `role`   | `"constraints"` | `"openQuestions"` |
| `idType` | `"constraint"`  | `"openQuestion"`  |
| `noun`   | `"constraint"`  | `"open question"` |

It reads, once per call:

1. `structure = model.Schemas.Structure` and `structure.Ids`, returning no
   finding when `Ids` is null. That is a pin below `0.4.0`, which the
   vocabulary already keeps the rules from running under (B-014); the branch
   exists because the member is nullable, not for a claim.
2. `grammar = Ids[idType].Grammar(null)`, compiled once with
   `RegexOptions.CultureInvariant` (A-3; C-2; `0001-F5` C-2). Neither record
   takes a `form` (`SpechtManifestParser` rejects one), so a Feature's claim
   prefix never changes it. A pattern that does not compile is already a
   manifest fault, exit `3`, before any rule runs.
3. `title = structure.Roles[role]`, the title the role names (C-10). From
   `0.5.0` the parser fills both roles from the shipped default (`0001-F5`
   B-102), so the key is there under every pin the rules run at.
4. `reference = structure.SectionReference(role)`: `§ 4` and `§ 11` by
   default, `## <title>` for a title with no leading number (`0001-F5` B-009).

Then, for each `feature` in `model.Features` in model order, it takes
`section = feature.Document.Section(title)`. No section, or one with no table
body rows, gives nothing (B-010). Otherwise it walks `section.Rows` with
`section.RowLines` in document order, keeping a new
`Dictionary<string, int>(StringComparer.Ordinal)` per section, from an id to
the line of its first declaration:

- `id = row.Count == 0 ? "" : row[0].Trim()`, the reading `SpechtClaims` gives
  a claim id.
- An empty `id`, or one the grammar does not match whole, is not a
  declaration: skipped, not recorded, not reported (C-2; B-007; A-5). A bare
  `3` repeated is `0101-F3`'s.
- A first match is recorded with its line.
- A match already recorded yields one finding, and the record keeps the
  first line (B-003): three `C-1` rows give two findings, each naming the
  first row's line.

Only the first cell is read. An id in another cell, in prose, in a list or in
another section is never a declaration (B-006). A row's other cells, its
Status or Resolution, and the manifest's `markers.withdrawn` and
`markers.superseded` are never read, so a withdrawn row's id taken again is
reported as any other (C-3; B-005). Comparison is ordinal on the trimmed
text: `C-1` and `C-01` are two ids (C-11; decision 0003; B-015). The record
is per section of one document, so the same id in two specifications, or a
§ 4 id beside a § 11 id, is never compared (C-1; B-009).

**Which documents.** Every Feature in `model.Features`, through
`feature.Document`, as `ClaimIdRule` reads them. A native Feature's document
is its `record` parsed, or an empty document when its set names no record
(`SpechtModelBuilder.NativeFeatures`), so a record holding § 4 or § 11 is
checked the same way and one without reports nothing. Epic files and items
carry no parsed sections and are not read; no claim names them.

**The finding.**

| Member       | Value                                                                                                     |
| ------------ | --------------------------------------------------------------------------------------------------------- |
| `File`       | `feature.RelativePath`, repository-relative                                                               |
| `Line`       | the repeating row's line, from `RowLines`                                                                 |
| `Identifier` | the id, as the cell holds it, trimmed                                                                     |
| `Message`    | `{noun} '{id}' is declared twice in {reference} (also at line {first})`                                   |
| `Expected`   | `{ "grammar": <the table's anchored pattern>, "firstDeclarationLine": <first> }`, as `SPEC4003` gives one |

With the default manifest the two messages read, for example:

- `constraint 'C-2' is declared twice in § 4 (also at line 41)`
- `open question 'OQ-2' is declared twice in § 11 (also at line 77)`

and a printed line reads
`src/a/.spec/README.md(42): error SPEC3003: constraint 'C-2' is declared twice in § 4 (also at line 41) [C-2]`.
The `grammar` member is
`^C-(?:[0-9]+|[0-9a-hjkmnp-tv-z]{6}|[0-9a-hjkmnp-tv-z]{13})$` for § 4 and
`^OQ-(?:[0-9]+|[0-9a-hjkmnp-tv-z]{6}|[0-9a-hjkmnp-tv-z]{13})$` for § 11 under
the default manifest, exactly what `SpechtIdRecord.Grammar(null)` returns. The
message holds the id, the section and a line, and `Expected` the grammar and
a line: no replacement id and no renumbering advice (C-4; lesson 0005).
"Twice" is the wording for a third or later row as well, as `SPEC4003`'s is.

**The rules.** Two sealed classes beside the check, one per id (ADR-0010 §
"One rule per id"), each taking `DuplicateRowIdCheck` by its primary
constructor and returning `check.Evaluate(model, ...)` with its arguments:

| Class                         | File                                                           | `Id` (key) | Public id at `0.5.0` |
| ----------------------------- | -------------------------------------------------------------- | ---------- | -------------------- |
| `DuplicateConstraintIdRule`   | `src/specht/Rules/DuplicateIds/DuplicateConstraintIdRule.cs`   | `SPEC090`  | `SPEC3003`           |
| `DuplicateOpenQuestionIdRule` | `src/specht/Rules/DuplicateIds/DuplicateOpenQuestionIdRule.cs` | `SPEC091`  | `SPEC3004`           |

Neither overrides `DefaultLevel`, so both are `Error` (C-7). Neither reads a
file, the network or another revision (C-5, C-9).

**The id and the vocabulary.** The keys are the working names `0101-F6` OQ-1
proposed, in the `SPEC09x` block ADR-0029 reserves for epic `0101`; the
rules that entered `0.4.0` are keyed the same way (`SPEC023` to `SPEC027`).
`SchemaVersions.Shipped`'s `{ Major: 0, Minor: 5, Patch: 0 }` arm, today
`new(Shipped(0.4.0))` with nothing added, gains `["SPEC090"] = "SPEC3003"`
and `["SPEC091"] = "SPEC3004"`. No lower arm holds either key, so below
`0.5.0` the evaluator neither runs nor counts them (C-6; B-014; `0001-F7`
B-014). `AddSpechtEngine` registers `DuplicateRowIdCheck` as a singleton,
then the two rules in ordinal key order directly after `ApprovalSignOffRule`
(`SPEC061`); `DuplicateRecordNumberRule` (`SPEC092`, item `0469`) registers
after them; the `FaultIsolatedRule` decoration wraps every rule.
`0.5.0` is a minor above `0.4.0`, so `0001-F7` B-066's numbering holds with no
`opt_in` mark.

**The level.** Written in two places, each read by its own path, as
`SPEC4011`'s warning is:

| Where                                                                                                                                         | Read by                                                                                                |
| --------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------ |
| `ISpechtRule.DefaultLevel`, not overridden: `Error`                                                                                           | the evaluator, when the manifest's `rules` names neither id (B-012)                                    |
| `"SPEC3003": "error"` and `"SPEC3004": "error"` in `src/tool/manifest/v0.5.0/manifest.json`'s `rules`, after `SPEC3002` and before `SPEC4001` | `init` and `specht rules`; `InitRuleDefaultsUnitTests` holds each level to its page's Default severity |

A manifest that sets either id to `off` stops it running (B-013; `0001-F5`
B-011); a `warning` entry goes through the same level selection (`0001-F5`
B-010), which no claim of this Feature states and no test here exercises. This repository's live
`.specht/manifest.json` holds `"rules": {}`, consumer settings `0001-F4` B-004
excludes from the mirror, so it does not change.

**The rule pages.** `docs/rules/v0.5.0/SPEC3003.md` and `SPEC3004.md`, in the
shape of `SPEC4003.md`:

- Frontmatter: `title` (`SPEC3003: Constraint ids are unique`; `SPEC3004:
Open-question ids are unique`), a `description`, `type: rule`.
- Metadata: Rule ID, Family `Identity` (the `3xxx` group, decision 0004),
  Default severity `Error`, Schema version `0.5.0`.
- Cause: the section is the one the `constraints` (`openQuestions`) role
  names, `## 4. Constraints` (`## 11. Open Questions`) by default, cited as
  § 4 (§ 11) whatever its title; one condition row, "The id is also that of
  an earlier row", reported at the row, with the message above.
- Rule description: only a first cell that matches the `ids.constraint`
  (`ids.openQuestion`) grammar whole declares an id; ids compare by text; a
  withdrawn row is not exempt; uniqueness is per specification; a malformed
  first cell is not this rule's.
- An example violation, the corrected table, and how to fix: give the later
  row a number no one holds, on the trunk or in an open pull request, and
  correct its citations; the rule names neither.

`0001-F3` B-031 holds `0.5.0`'s pages to its vocabulary, one each, so the
pages and the map entries land in one commit. `specht --explain SPEC3003`
prints its page under a `0.5.0` pin.

**The relock.** No published package carries `0.5.0`. The pages and the
manifest lines change its digest, so by `0001-F7` decision 0014's procedure
`0.5.0`'s entry in `src/tool/schema/versions.lock.json` is removed by hand
and `./build.sh LockSchemaVersion` records the newest version again
(`0001-F7` C-17, B-092). The `0.1.0` to `0.4.0` entries and files stay
byte-identical (`0001-F7` C-1).

**The docs.** `docs/what-it-checks.md` holds a row after `SPEC3002`'s:
`` `SPEC3003`, `SPEC3004` `` - "Constraint and open-question ids. From schema
`0.5.0`, no constraint id is declared twice in a specification's § 4 and no
open-question id twice in its § 11." Its sentence naming the sections the
roles name adds § 4 and § 11 from `0.5.0`. `docs/cli.md` and
`docs/configuration.md` name no rule this adds and do not change.

**Counts.** Under `0.5.0` every tree counts two more rules evaluated: the
vocabulary growing, not a verdict. No test or golden report pins a `0.5.0`
count. This repository's tree, pinned at `0.5.0`, holds no doubled constraint
or open-question id, so its self-check gains the count and no violation.

**Determinism (C-9).** Features in model order, rows in document order, and
the evaluator's ordering sorts the report. No clock, network or second
revision.

**Testability.** The mechanisms that prove B-001 to B-015, for
`test-writer`'s § 8 and § 9:

- Unit, through the composed rule set and `SpechtEvaluator`, over a model
  `SpechtModelReader.Read` builds from a `MockFileSystem` tree pinned at
  `0.5.0`, as the `0001-F16` rule tests do. The stamped id, level, path,
  line, identifier, message and `Expected` are all observable:

  | Case                                                   | Expected                                                                       |
  | ------------------------------------------------------ | ------------------------------------------------------------------------------ |
  | § 4 rows `C-1`, `C-2`, `C-2`                           | one `SPEC3003` error on the second `C-2` row, `[C-2]`, naming the first's line |
  | § 11 rows `OQ-1`, `OQ-2`, `OQ-2`                       | one `SPEC3004` error on the second `OQ-2` row                                  |
  | § 4 rows `C-1`, `C-1`, `C-1`                           | two findings, on rows 2 and 3, both naming row 1's line                        |
  | the first `C-2` row's last cell holding `Withdrawn`    | still one finding, on the second row                                           |
  | `C-1` cited in the `C-2` row's text and in a paragraph | none                                                                           |
  | first cells `3` and `3`; two empty first cells         | none                                                                           |
  | § 3 rows `B-001`, `B-002`, `B-002`                     | no `SPEC3003` or `SPEC3004`; `SPEC4003` once                                   |
  | two specifications each declaring `C-1` once           | none                                                                           |
  | § 4 or § 11 holding prose and no table                 | none                                                                           |
  | `C-1`, `C-2`, `C-3` and `OQ-1`, `OQ-2`                 | none                                                                           |
  | `C-1` and `C-01`                                       | none                                                                           |
  | a manifest renaming the constraints role's title       | the renamed section read, the message citing it by `SectionReference`          |

- The level: both rules' `DefaultLevel` is `Error` (B-012); a manifest `rules`
  entry of `off` for each id gives no finding (B-013).
- The pin: a `0.1.0` manifest over a doubled `C-2` evaluates and counts
  neither id (B-014); so does `0.4.0`.
- The vocabulary: `ShippedVocabularies`' `0.5.0` row gains `SPEC3003` and
  `SPEC3004` beside `0.4.0`'s ids; a `ZeroFiveZeroRuleNames` theory data class,
  `SPEC090` to `SPEC3003` and `SPEC091` to `SPEC3004`, is read by a
  `SchemaVersions` unit test shaped as the `0.4.0` one; the composition id
  list in `SpechtEngineServiceCollectionExtensions.Unit.Tests` gains
  `SPEC090` and `SPEC091`, and its ordinal-order test holds. The rule-page
  tests (`0001-F3` B-031), `InitRuleDefaultsUnitTests`, the numbering test
  (`0001-F7` B-066) and the lock tests take the pages, the manifest lines and
  the relock without a new test. `RetitledSectionMessages` (`0001-F5` B-009)
  may gain a `0.5.0` row for each id.
- Acceptance: the `.feature`'s scenarios, in a step class for this Feature
  under `test/acceptance`.

**Reuse.** `SpechtDocument.Section`, `SpechtSection.Rows` and `RowLines`,
`SpechtIdRecord.Grammar`, `SpechtStructure.Roles` and `SectionReference`, the
evaluator's vocabulary gate and level selection, `FaultIsolatedRule`,
`SchemaVersions.Shipped` and `LockSchemaVersion` carry the work. Added: one
check, two rules, two pages, two manifest lines and two map entries.

**Rejected.**

- One rule for both tables: decision 0004 gives each its own id, so a
  repository lowers or disables each alone.
- One class registered twice with different arguments: registration is by
  type, and a factory registration would be the only one among the rules.
- A static helper for the shared walk: the engine shares a check between two
  rules through a registered class (`DeclaredItemCheck`).
- An abstract base rule: an inheritance seam for one method two rules call
  with different arguments; the composed check says the same with less.
- Reading the sections through `FactsDocument.ByRole`: it serves
  `specht facts`, and the role lookup it wraps is one line here.
- Reusing `SpechtClaims` for § 4 and § 11: it carries claim tags, the claim
  prefix and native claim files, none of which a constraint or an open
  question has.
- Reporting the first row of a doubled id too: B-003 reports each row after
  the first, as `SPEC4003` does.
- Comparing by number, or ignoring case: decision 0003; C-11.
- Skipping a row the withdrawn marker marks: C-3.

## 8. Testing Strategy

<!-- last written by: test-writer, 2026-12-03 (close-out of milestone 0.8.0: the no-section and null-`Ids` tests named; B-010's verdict row); before: test-writer, 2026-12-02 (item 0468: the tests of SPEC3003 and SPEC3004 green after the build); before: test-writer, 2026-12-01 (red before the build) -->

### The duplicate constraint and open-question id rules (item `0468`)

The tests were written red, before any rule existed, and every one passes
since the build of item `0468`; each "Red before the build" below is the
failure it gave until then. A test names a rule by the id it is
reported under, `SPEC3003` or `SPEC3004`, so it compiles before the classes
exist; a finding under the keys `SPEC090` or `SPEC091` counts as a
duplicate-id finding too, so a rule reported under its key is not missed.

**Unit.** `DuplicateIdRulesUnitTests`, in
`test/tests/Rules/DuplicateIds/DuplicateIdRules.Unit.Tests.cs`, writes a
synthetic tree to a `MockFileSystem`: a manifest pinning `0.5.0` and excluding
`obj` alone, and one or two specifications at `src/a/.spec/README.md` and
`src/b/.spec/README.md`. `SpechtModelReader.Read` builds the model and a
`SpechtEvaluator` over the composed rule set evaluates it, as the `0001-F16`
rule tests do, so the vocabulary gate, the level selection and the stamped id
are the shipped ones.

- `ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`,
  over `DuplicateRowIdTables`, one row per case of § 7's table that one tree
  states. Each finding is compared whole: severity, rule id, path, line,
  identifier, message, and `Expected`'s `grammar` and `firstDeclarationLine`;
  a row's line is found in the specification's own text. Rows: `C-1`, `C-2`,
  `C-2` (B-001); `OQ-1`, `OQ-2`, `OQ-2` (B-002); `C-1` three times, two
  findings both naming the first line (B-003); a withdrawn first `C-2` row
  (B-005); `C-1` cited in a cell and a paragraph (B-006); first cells `3`, `3`
  and two empty (B-007); two specifications each declaring `C-1` (B-009); § 4,
  then § 11, holding prose (B-010); every id once (B-011); `C-1` and `C-01`
  (B-015). Red before the build: the four reporting rows found an empty
  collection; the seven rows that expect none passed, as a boundary does.
- `AClaimIdDeclaredTwice_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedOnceBySpec4003AndByNoDuplicateIdRule`:
  § 3 rows `B-001`, `B-002`, `B-002` give one `SPEC4003` for `B-002` and no
  duplicate-id finding (B-008, C-8). Passes before the build.
- `DoubledConstraintAndOpenQuestionIds_WhenTheManifestSetsBothDuplicateIdRulesOff_ShouldReportNoDuplicateIdFinding`:
  `"rules": { "SPEC3003": "off", "SPEC3004": "off" }` over a doubled `C-2` and
  `OQ-2` (B-013). Red before the build: the manifest was rejected, `rules`
  naming ids `0.5.0` did not hold.
- `ADoubledConstraintId_WhenEvaluatedUnderAPinBelowZeroFiveZero_ShouldNeitherBeReportedNorCountTheDuplicateIdRules`,
  over `PinsBeforeDuplicateIdRules`: `0.1.0` (B-014) and `0.4.0` (C-6), each
  with the rules-evaluated count measured before the build, `21` and `29`, so
  a rule run or counted below `0.5.0` fails it. Passes before the build.
- `ADoubledConstraintIdUnderARetitledConstraintsRole_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedInTheSectionTheRoleNamesCitedByItsReference`:
  a manifest retitling § 4 `Limits` and naming it in the `constraints` role;
  the finding cites `## Limits` (C-10; `0001-F5` B-009). Red before the
  build: an empty collection.
- `ADoubledConstraintIdInASpecificationWithNoOpenQuestionsSection_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedBySpec3003Alone`:
  one specification with a doubled `C-2` in § 4 and no § 11 at all gives one
  `SPEC3003` and nothing from `SPEC3004`, so the no-section branch of § 7's
  `feature.Document.Section(title)` gives nothing while the other rule still
  reports. B-010 states a section that holds no table, which theory rows 8
  and 9 pin; an absent section is the same branch of the mechanism and no
  claim's stated case, so § 9 does not cite this test.
- `TheSharedCheck_WhenTheModelIsReadUnderAPinThatDeclaresNoIdRecords_ShouldReportNothing`:
  `DuplicateRowIdCheck.Evaluate` called directly over a model read under
  `0.1.0`, whose `Structure.Ids` is null, returns no finding. It pins § 7
  step 1's null-`Ids` branch, which § 7 says exists because the member is
  nullable and serves no claim: B-014 is pinned through the vocabulary gate
  above, so § 9 does not cite this test.

**Vocabulary and composition.**

- `SchemaVersionsUnitTests.ARuleKeyEnteringVersionZeroFiveZero_WhenNamedUnderIt_ShouldTakeTheFourDigitIdTheMapPairsItWith`,
  over `ZeroFiveZeroRuleNames`: `SPEC090` to `SPEC3003`, `SPEC091` to
  `SPEC3004` at `0.5.0` (B-012 to B-014, decision 0004). Red before the build: the key
  was returned unmapped.
- `SchemaVersionsUnitTests.AnEmbeddedVersion_WhenItsVocabularyIsRead_ShouldNameEachRuleByThatVersionsId`,
  whose `ShippedVocabularies` `0.5.0` row gains `SPEC3003` and `SPEC3004`
  beside `0.4.0`'s ids (C-6). Red before the build: the two ids were missing.
- `SpechtEngineServiceCollectionExtensionsUnitTests.EveryRuleInTheEngine_WhenItsIdIsRead_ShouldNameEachShippedRuleIdExactlyOnce`
  gains `SPEC090` and `SPEC091`. Red before the build: neither was registered. The
  ordinal-order test beside it holds them once they are.
- The rule-page tests (`SchemaVersionRulePagesUnitTests`, `0001-F3` B-031)
  read the `0.5.0` vocabulary and gather its pages, so they take
  `SPEC3003.md` and `SPEC3004.md` with no new data; `InitRuleDefaultsUnitTests`
  reads the manifest's `rules` the same way.

**Acceptance.** `DuplicateIdSteps`, in
`test/acceptance/DuplicateIds/DuplicateIdSteps.cs`, binds every step of
`in-specification-id-uniqueness.feature`, linked by one literal
`ReqnrollFeatureFile` entry: 17 scenarios, the B-010 outline giving two.
A `SpechtTree` holds the default manifest pinned to `0.5.0` in memory, the
two roles left to the parser's default fill, and the Feature `F1` at
`src/sample` with the canonical sections, § 3, § 4 or § 11 replaced by the
rows a step names; "the check runs" is the engine's check over the root. Red
before the build: the eight scenarios of B-001 to B-005, B-012 and B-013
failed on an empty finding list, B-013's on the rejected manifest, and the nine
boundary scenarios passed. All 17 pass since the build.

**Testability verdict.** One line per claim: the mechanism, then the test.

| Claim | Mechanism                                                                   | Unit test                                                                                                                                   |
| ----- | --------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- |
| B-001 | `DuplicateRowIdCheck.Evaluate` over the `constraints` role's rows           | `ConstraintAndOpenQuestionTables_…` row 1; the retitled-role test                                                                           |
| B-002 | the same check over the `openQuestions` role's rows                         | `ConstraintAndOpenQuestionTables_…` row 2                                                                                                   |
| B-003 | the ordinal `Dictionary<string, int>` keeping the first line, one per row   | `ConstraintAndOpenQuestionTables_…` rows 1 to 4                                                                                             |
| B-004 | the message and `Expected` of the finding                                   | `ConstraintAndOpenQuestionTables_…` rows 1 to 4, compared whole                                                                             |
| B-005 | the check reading the first cell alone, never `Markers`                     | `ConstraintAndOpenQuestionTables_…` row 4                                                                                                   |
| B-006 | only a trimmed first cell matching the grammar whole declares               | `ConstraintAndOpenQuestionTables_…` row 5                                                                                                   |
| B-007 | a first cell the grammar does not match is skipped                          | `ConstraintAndOpenQuestionTables_…` row 6                                                                                                   |
| B-008 | the check reading only the two roles' sections; `ClaimIdRule` untouched     | `AClaimIdDeclaredTwice_…`                                                                                                                   |
| B-009 | one dictionary per section of one document                                  | `ConstraintAndOpenQuestionTables_…` row 7                                                                                                   |
| B-010 | no section, or no body rows, gives nothing                                  | `ConstraintAndOpenQuestionTables_…` rows 8 and 9; the no-section branch: `ADoubledConstraintIdInASpecificationWithNoOpenQuestionsSection_…` |
| B-011 | the check over tables of distinct ids                                       | `ConstraintAndOpenQuestionTables_…` row 10                                                                                                  |
| B-012 | `ISpechtRule.DefaultLevel` left `Error`; the evaluator's level selection    | `ConstraintAndOpenQuestionTables_…` rows 1 to 4, severity `Error`; the map and composition tests                                            |
| B-013 | the evaluator's `off` selection from the manifest's `rules`                 | `DoubledConstraintAndOpenQuestionIds_…`                                                                                                     |
| B-014 | `SchemaVersions.Shipped`: no arm below `0.5.0` holds `SPEC090` or `SPEC091` | `ADoubledConstraintId_WhenEvaluatedUnderAPinBelowZeroFiveZero_…`; `AnEmbeddedVersion_…`                                                     |
| B-015 | `StringComparer.Ordinal` on the trimmed text                                | `ConstraintAndOpenQuestionTables_…` row 11                                                                                                  |

What the design makes hard to test: nothing found. A claim that the check
reports nothing cannot fail before the rules exist; each such test is paired
with a reporting row of the same theory, so the harness is shown to see a
finding when there is one. The two rules-evaluated counts are measured values,
as `ScenarioWithoutClaimRuleUnitTests` pins `0.3.1`'s; a rule entering
`0.4.0` or below changes them in the same pull request.

## 9. Traceability Matrix

<!-- last written by: test-writer, 2026-12-03 (close-out of milestone 0.8.0: confirmed; the no-section and null-`Ids` tests pin mechanism branches no claim states, so no Test cell changes); before: test-writer, 2026-12-02 (item 0468: Covered, the cited tests green after the build); before: test-writer, 2026-12-01 (item 0468: the Test cells, Partial until the build); before: spec-author, 2026-10-09 (after review round 1: B-003 and B-014 titles follow their scenarios, B-015 row added; test-writer owns the Test cells) -->

| Claim ID | Scenario                                                                          | Test                                                                                                                                                                                                                                                                                                                                                                                                                                                 | Status  |
| -------- | --------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------- |
| B-001    | A constraint id declared twice is reported                                        | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`; `DuplicateIdRulesUnitTests.ADoubledConstraintIdUnderARetitledConstraintsRole_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedInTheSectionTheRoleNamesCitedByItsReference`                                                                                 | Covered |
| B-002    | An open-question id declared twice is reported                                    | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-003    | Every row after the first is reported; The second of two rows carries the finding | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-004    | The finding names the id and where it was first declared                          | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-005    | A withdrawn id taken again is a duplicate                                         | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-006    | An id cited outside a first cell is not a declaration                             | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-007    | Repeated first cells that are not ids are left to the form rule                   | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-008    | A claim id declared twice is left to the claim rule                               | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.AClaimIdDeclaredTwice_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedOnceBySpec4003AndByNoDuplicateIdRule`                                                                                                                                                                                                                                                                                            | Covered |
| B-009    | The same id in two specifications is not a duplicate                              | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-010    | A section with no table reports nothing                                           | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-011    | Ids each declared once report nothing                                             | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |
| B-012    | Duplicate-id findings are errors by default                                       | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`; `SchemaVersionsUnitTests.ARuleKeyEnteringVersionZeroFiveZero_WhenNamedUnderIt_ShouldTakeTheFourDigitIdTheMapPairsItWith`; `SpechtEngineServiceCollectionExtensionsUnitTests.EveryRuleInTheEngine_WhenItsIdIsRead_ShouldNameEachShippedRuleIdExactlyOnce` | Covered |
| B-013    | Disabled duplicate-id rules report nothing                                        | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.DoubledConstraintAndOpenQuestionIds_WhenTheManifestSetsBothDuplicateIdRulesOff_ShouldReportNoDuplicateIdFinding`                                                                                                                                                                                                                                                                                      | Covered |
| B-014    | A repository pinned to 0.1.0 is not checked for duplicate ids                     | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ADoubledConstraintId_WhenEvaluatedUnderAPinBelowZeroFiveZero_ShouldNeitherBeReportedNorCountTheDuplicateIdRules`; `SchemaVersionsUnitTests.AnEmbeddedVersion_WhenItsVocabularyIsRead_ShouldNameEachRuleByThatVersionsId`                                                                                                                                                                              | Covered |
| B-015    | Ids that differ only by leading zeros are two ids                                 | `DuplicateIdSteps`; `DuplicateIdRulesUnitTests.ConstraintAndOpenQuestionTables_WhenEvaluatedUnderZeroFiveZero_ShouldReportAnErrorOnEachRowWhoseFirstCellRepeatsAnEarlierRowsIdOfThatTable`                                                                                                                                                                                                                                                           | Covered |

## 10. Lessons / Spec Deltas

<!-- last written by: spec-author, 2026-11-02 (item 0169, ADR-0029: rule ids renamed to schema 0.3.0's), 2026-11-30 (item 0460) -->

- 2026-10-09, after review round 1, with the specification still `draft`: claims, constraints and scenarios name the existing schema version as `0.1.0` and the later one by what it adds, its number being OQ-4 (`0001-F7` decision 0005, OQ-18); B-003 covers two rows as well as three. The owner answered OQ-3: ids are compared by text (decision 0003; C-11; B-015). OQ-4 to OQ-6 raised. No id changed.
- 2026-10-09, after review round 2 (approved), with the specification still `draft`: C-6 and the description name the version by the rules it adds, as § 1 and A-4 do, the shared major being OQ-4's unasked default; § 5 row 5 and decision 0002 cite `0055-F2` B-017 and C-7, merged since; OQ-5 is raised in `0101-F1` § 11 as `0101-F1` OQ-3; OQ-2's Blocks gains B-009 and OQ-4's names C-6, A-4 and the Background; decision 0003 sets the owner's answer apart from the question's `SPEC030` comparison. No claim's text and no id changed.

- 2026-11-02, item `0169` ([ADR-0029](../../../../../.spec/adr/0029-rule-ids-take-four-digits-in-schema-0-3-0-and-published-versions-keep-theirs.md)): the shipped rules this Feature's claims and scenarios name take schema `0.3.0`'s four-digit ids, each claim keeping its id; under a pin below `0.3.0` each reads as the three-digit id brief § 4 maps it from.

- 2026-11-30, item `0460`, with the specification still `draft`: C-6, § 1 and the description name the version as the schema version that adds these rules, numbered by `0001-F7` C-11, in place of "the major schema version"; `0001-F7` C-11 has let a `0.minor` step add a rule id since 2026-10-11 (`0001-F7` decision 0007) and made an opt-in addition below `1.0.0` a patch on 2026-11-06 (`0001-F7` decision 0022). OQ-4 says so and stays open. No claim's text and no id changed.

- 2026-12-01, the repository owner answered OQ-1, OQ-2, OQ-4, OQ-5 and OQ-6 (decisions 0004 to 0006), with the specification still `draft`: the rules are `SPEC3003` and `SPEC3004` in schema `0.5.0`, which carries `0101-F7` and `0101-F8` too; § 4 and § 11 are read by the section roles `0001-F5` B-102 adds; a row is marked withdrawn by the manifest's withdrawn marker; and a doubled id is this Feature's finding alone. B-005, B-012, B-013, C-3, C-6, C-10, A-2, A-4, § 1, the description, § 5 rows 2, 3, 6 and 11, and the `.feature` Background and B-005 Given are amended; § 5 row 12 is withdrawn. No id changed.

## 11. Open Questions

<!-- last written by: spec-author, 2026-10-09 (after review round 2: OQ-2 Blocks gains B-009; OQ-4 Blocks narrowed; OQ-5 cites `0101-F1` OQ-3), 2026-11-30 (item 0460: OQ-4 amended), 2026-12-01 (OQ-1, OQ-2, OQ-4, OQ-5 and OQ-6 resolved) -->

| ID   | Question                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Blocks                                | Resolution                                                                                                                                                                                                                                                                                                                                                                                                   |
| ---- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| OQ-1 | Which rule ids does this Feature take, and is it one id for both tables or one each? `0101-F1` OQ-1 is open and proposes a `SPEC08x` block for `0101-F1` to `0101-F4`. The proposal here, not put to the owner, is a `SPEC09x` block for the uniqueness Features: `SPEC090` for a constraint id and `SPEC091` for an open-question id, so a repository can lower or disable each alone.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | B-012, B-013                          | Resolved 2026-12-01, repository owner, recorded by spec-author: selected "Identity + Work items" - a constraint id declared twice is `SPEC3003` and an open-question id declared twice is `SPEC3004` (decision 0004; B-012, B-013). Not selected: all five new ids in the Identity group; fewer ids, one `0101-F6` id for both tables. `0101-F1` OQ-1 stays open; this Feature's ids no longer depend on it. |
| OQ-2 | Which Feature declares the section roles for § 4 and § 11? The manifest's `roles` holds `claims`, `matrix` and `signOff` (`0001-F5` B-001) and no role for constraints or open questions, though both grammars exist; `0101-F1`, `0101-F2` and `0101-F3` read the same two sections. The proposed default is a `0001-F5` delta adding both roles once, for all four Features; `0001-F5` OQ-10 is the adjacent question.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | B-001 to B-007, B-009 to B-011, B-015 | Resolved 2026-12-01, repository owner, recorded by spec-author: selected "0001-F5 delta" - one `0001-F5` manifest delta adds the § 4 Constraints and § 11 Open Questions section roles once, default-filled, for all four `0101` Features that need them (decision 0005; `0001-F5` B-102; C-10). Not selected: `0101-F6` owns them.                                                                          |
| OQ-3 | Are two ids the same when their text is the same, or when their number is? The constraint and open-question grammars accept leading zeros, so `C-1` and `C-01` can both be written. By text, as `SPEC030` compares claim ids, they are two ids and `0101-F1` C-1 gives them one position; by number they are one id declared twice. The proposed default is by text, mirroring `SPEC030`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | B-001 to B-005                        | Resolved 2026-10-09 by the repository owner: by text. `C-1` and `C-01` are different ids, as `SPEC030` compares claim ids (decision 0003; C-11; B-015).                                                                                                                                                                                                                                                      |
| OQ-4 | Which schema version number do this Feature's rules take, and is it the one `0101-F1` to `0101-F5` take? A new `SPEC###` is a major (`0001-F7` C-11), and the number epic `0101`'s rules take is `0001-F7` OQ-18, open. This specification names that version by what it adds, so no claim's wording waits on the number; every scenario but B-014's pins it. The proposed default, not put to the owner, is the same major as the rest of the epic. Owner not asked. Amended 2026-11-30 (item 0460): `0001-F7` C-11, as amended 2026-10-11 (`0001-F7` decision 0007) and 2026-11-06 (`0001-F7` decision 0022), no longer makes a new rule id a major below `1.0.0`: a `0.minor` step may add one, and an opt-in addition is a patch. This specification now names the version as the schema version that adds these rules, numbered by that constraint, and the proposed default is the same version as the rest of epic `0101`, not a major. Owner not asked; still open. | C-6; A-4; the Background              | Resolved 2026-12-01, repository owner, recorded by spec-author: selected "All in 0.5.0" - one `0.minor` step, schema `0.5.0`, carries `0101-F6`, `0101-F7` and `0101-F8` together (decision 0004; C-6; A-4). Not selected: `0101-F6` and `0101-F7` in `0.5.0` with `0101-F8` as an opt-in `0.4.x` patch; all three opt-in as one patch. Recorded in `0001-F7` OQ-18 as a partial answer.                     |
| OQ-5 | Is an id declared twice in § 4 or § 11 also an ordering finding of `0101-F1`? `0101-F1` B-002 and B-003 report rows "not in ascending order" and do not say whether two equal ids are in order; if they are not, one doubled id is an error here and a warning there. C-2 rules out a second finding beside `0101-F3` and is silent on `0101-F1`. The proposed default, not put to the owner, is that equal ids are in order, so the doubled id is this Feature's finding alone; that is a `0101-F1` delta, not made here, and the question is raised there as `0101-F1` OQ-3. Owner not asked.                                                                                                                                                                                                                                                                                                                                                                             | C-2; § 5 row 6                        | Resolved 2026-12-01, repository owner, recorded by spec-author: selected "No, F6 only" - equal ids are in order; a doubled id is `0101-F6`'s finding alone (decision 0006; § 5 row 6; `0101-F1` OQ-3). Not selected: leave open.                                                                                                                                                                             |
| OQ-6 | What marks a § 4 or § 11 row withdrawn? This Feature never reads the marker (C-3), so any answer gives the same finding, but B-005's Given needs a row so marked, and the marker is `0101-F2` OQ-1, open.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | B-005                                 | Resolved 2026-12-01, repository owner, recorded by spec-author: selected "Manifest marker role" - a manifest `markers` role declares the withdrawn vocabulary, default-filled with `Withdrawn` and `Superseded` (decision 0005; B-005; `0101-F2` OQ-1). Not selected: a Resolution or status word; a dated text prefix.                                                                                      |

## 12. Sign-off

<!-- last written by: spec-reviewer, 2026-10-09 (round 2), 2026-12-03 (the round 1 row moved to the review history) -->

| Section | Status | Reviewer      | Note                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| ------- | ------ | ------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1-5     | 🟢     | spec-reviewer | Round 2 (2026-10-09) - approved, reviewing `a36965f` and `6565a5a`. Round-1 blocker cleared: § 1, A-4, B-012 to B-014, C-6, the Background and decision 0002 name `0.1.0` and the major that adds the rules, and OQ-4 cites `0001-F7` OQ-18. That question's Blocks cell gaining `0101-F6` is a § 11 edit, the blocked role's to make, and touches nothing `0001-F7` § 12 signed. Round-1 non-blocking findings closed: B-003 and its second scenario, the dated narrowing in `0101-F1` decision 0001's Reversal, OQ-5, B-010's outline, `SPEC030` in B-008's Then, the wider Blocks cells, and the owner's words set apart from the author's in decisions 0001 and 0002. Decision 0003, C-11, B-015 and § 5 row 13 state the owner's answer to OQ-3: `ClaimRule` compares claim ids ordinally, and both grammars accept `C-01`. B-015, C-11, OQ-4 to OQ-6, decision 0003 and § 5 row 13 are next-free on `main` and in #78; no id moved. § 9 carries B-001 to B-015 once each and every tag resolves; the author's `Missing` row for B-015 stands, since `SPEC031` requires it, and the Test cells stay `test-writer`'s. `Active` stands on the amended claims: no round had agreed them. Format passes, and the self-check reports 317 errors, as `main` does, none on a line this diff wrote. Non-blocking (spec-author): C-6 and the description say "the major that adds epic `0101`'s rules", OQ-4's unasked default, where § 1, A-4 and B-012 say "these rules"; decision 0002's Affects dates `0055-F2` as open pull request #85, merged since as `c86f814`, so cite `0055-F2` B-017 and C-7 there and in § 5 row 5; OQ-5 asks about `0101-F1` B-002 and B-003, and `0101-F1` § 11 does not carry it; OQ-2's Blocks omits B-009, which reads § 4 as B-011 does; OQ-4's Blocks could name C-6 and the Background in place of fourteen claims; decision 0003's Why gives the `SPEC030` comparison as the owner's words, to confirm or relabel. The epic's "schema version 1" and "2" wait on `0001-F7` OQ-18 with `0101-F1` to `0101-F5`. No open question blocks this row: OQ-1, OQ-2, OQ-4 and OQ-6 are answered before items are cut, OQ-5 before `0101-F1` is signed off. `spec_status` is left `draft`.                                                                                                                                                                                                                                                                                                             |
| 6-9     | 🟢     | spec-reviewer | Round 3 (2026-12-03) - approved, close-out of milestone `0.8.0`, reviewing item `0468` as merged in `7a8782e` (#969) and read on `6b4b114`. Holds: § 9 carries B-001 to B-015 once each, every Scenario cell names a scenario of `in-specification-id-uniqueness.feature` carrying that claim's tag (17 scenarios, the B-010 outline giving two), and every Test cell names a method that exists and exercises the claim - `DuplicateRowIdTables` compares each finding whole (severity, id, path, line, identifier, message, `grammar`, `firstDeclarationLine`), the withdrawn row carries the default `Withdrawn` marker, and `PinsBeforeDuplicateIdRules` pins the `0.1.0` and `0.4.0` counts. § 7 matches the code: `DuplicateRowIdCheck` reads the role's section, takes the trimmed first cell, matches the anchored `Grammar(null)` pattern, compares under `StringComparer.Ordinal` per section, and keeps the first line; both rules keep `DefaultLevel` `Error`; `SchemaVersions` maps `SPEC090`/`SPEC091` in the `0.5.0` arm alone; the shipped `0.5.0` manifest, the two rule pages and the `what-it-checks.md` row are as § 7 states, and no page proposes a replacement id (C-4). § 6 places each concern where the code puts it. Every delivery commit carries `Delivers 0468`. Delivery changed neither § 10 nor § 11; OQ-1 to OQ-6 are resolved, so none blocks a delivered claim, and the 2026-12-01 amendments to § 2 to § 5 read true against the built rules. Non-blocking (test-writer): § 8 omits two tests in `DuplicateIdRules.Unit.Tests.cs`, `TheSharedCheck_WhenTheModelIsReadUnderAPinThatDeclaresNoIdRecords_ShouldReportNothing` (the null-`Ids` branch of § 7 step 1) and `ADoubledConstraintIdInASpecificationWithNoOpenQuestionsSection_WhenEvaluatedUnderZeroFiveZero_ShouldBeReportedBySpec3003Alone` (the no-section path), and its B-010 verdict row cites only theory rows 8 and 9, the no-table path; name both. Non-blocking (implementer): § 7's Testability says a `warning` entry stamps a warning (B-013), and no test does; B-013 claims only `off`, so drop the sentence or leave it untested by choice. Non-blocking (implementer): § 7 calls `ApprovalSignOffRule` "the last today"; `DuplicateRecordNumberRule` (`SPEC092`, item `0469`) now registers after these two. Non-blocking (spec-author): the frontmatter still reads `status: blocked` and `spec_status: draft`; with every § 12 row's latest round 🟢, `spec_status: approved` and `status: done` are justified. |

### Review history

| Section | Status | Reviewer      | Note                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| ------- | ------ | ------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1-5     | 🔴     | spec-reviewer | Round 1 (2026-10-09) - blocked, reviewing `6c763f4`. Blocking: B-012 to B-014, C-6, A-4, the Background and decision 0002 say "schema version 1" and "schema version 2"; `0001-F7` decision 0005 makes a version `major.minor.patch` from `0.1.0`, B-039 rejects a manifest pinning `1` with exit 3, and the number epic `0101` takes is `0001-F7` OQ-18, owner not asked - item `0128` records "a new major schema version", not 2. Word them by the major that adds the rules and cite OQ-18 in § 11. Non-blocking: B-003 covers three or more rows, so no claim locates the finding for two; `0101-F1` decision 0001 is narrowed with no note on that record; whether a doubled id is also a `0101-F1` ordering finding is unstated (C-2, § 5 row 6); B-010's scenario covers § 11 only; B-008's Then should name `SPEC030`; OQ-2 and OQ-3 block more claims than listed; decision 0001's second reason and its cost are the author's and unlabelled. Holds: B-001 to B-014 each have one § 9 row and one tagged scenario; `0101-F6` and decisions 0001 and 0002 are free on `main` and in #78, #82, #83 and #85; `SPEC090` and `SPEC091` are proposed only; `depends_on` and both `blocks` agree; the decisions match item `0128`. |

## Tasks

Not cut on 2026-11-30 by item `0460`: § 12's approving round has OQ-1, OQ-2, OQ-4 and OQ-6 answered before items are cut, and none is answered.

Cut 2026-12-01, after the repository owner answered OQ-1, OQ-2, OQ-4, OQ-5 and OQ-6 (decisions 0004 to 0006): [0468 — Report a constraint or open-question id declared twice](../.issue/0468-report-a-constraint-or-open-question-id-declared-twice.yml), B-001 to B-015, which waits on `0001-F5`'s `0465`, the cut of schema `0.5.0` with the section roles. It replaces item `0128` for case (e).

## Scoring

| Field | Value | Basis          |
| ----- | ----- | -------------- |
| value | 0     | Not yet scored |
| risk  | 0     | Not yet scored |

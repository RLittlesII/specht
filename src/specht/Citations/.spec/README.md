---
title: "Specification: Citation resolution"
description: "One resolver answers a qualified key - a specification, a claim, a constraint, an open question, or a repository-wide or Feature-local ADR, decision or lesson - as resolved with its root-relative path, line, text and status, as missing, or as ambiguous with every candidate; a read-only command gives the answer as text or one JSON document, and, under a schema version carrying it, the check warns on a qualified citation that resolves to nothing"
type: feature
id: "F4"
epic: "0228"
spec_status: draft
status: ready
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
depends_on: ["F2"]
blocks: []
spikes: []
created: "2026-12-01"
updated: "2026-12-01"
github_issue: null
synced_at: null
---

# Specification: Citation resolution

## 1. Business Goal

<!-- last written by: spec-author, 2026-12-01 -->

A specification cites other Features' claims, constraints, open questions and records by key, such as `0001-F2` B-044 or `0228-F2` decision 0001, and nothing resolves one: the reviewer's first step, that a cited claim exists and is Active, is a search by hand, and a key that names nothing, or names two things, is found only when someone follows it (epic `0228` R4, R5). This Feature removes that failure state: one resolver answers any qualified key with the authoritative root-relative location, line, text and status of what it names, or says explicitly that it names nothing or names several, and the same resolver serves a read-only lookup command and the check's warning on a qualified citation that resolves to nothing.

## 2. User Needs

<!-- last written by: spec-author, 2026-12-01 -->

| #   | Persona                                         | Need                                                                   | Pain Point Today                                      |
| --- | ----------------------------------------------- | ---------------------------------------------------------------------- | ----------------------------------------------------- |
| 1   | The reviewer of a change                        | What a cited key names, its text and its status, in one call           | Opens the cited specification and searches its tables |
| 2   | An agent authoring or repairing a specification | A key resolved before it is written, and a stale one found where it is | Writes a hyperlink web, or a key it cannot check      |
| 3   | A script or CI step                             | The same answer as one document, with an exit code for each outcome    | Scrapes Markdown                                      |
| 4   | `0228-F2` and `0228-F7`                         | One resolver to read through, so a key resolves one way wherever it is | N/A (internal dependency; candidate C's invariant)    |

### Assumptions

| ID  | Assumption                                                                                                                                                                                                                                                  |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| A-1 | A Feature key is the identity the check assigns a specification from its frontmatter, the one `SPEC3002` judges unique, not its path (`specht-conventions` specs reference).                                                                                |
| A-2 | The record folders and the record file shape are the ones `0101-F7` reads: `decisions`, `adr` and `lessons` beside a specification, `.spec/adr` and `.spec/lessons` at the root, and a file named by its number (`0101-F7` B-018 to B-020, B-026 to B-028). |
| A-3 | A citation in a specification's text is read by `0228-F2`'s citation reader, a Feature key qualifying the ids up to the end of its clause (`0228-F2` B-011, B-012, C-4).                                                                                    |

### Key forms

The keys this Feature resolves. Every id and number is read through the pinned manifest's grammar for its kind; the examples use this repository's defaults.

| Form                                                    | Example                  | Names                                                              |
| ------------------------------------------------------- | ------------------------ | ------------------------------------------------------------------ |
| A Feature key                                           | `0001-F2`                | The specification the check assigns that identity                  |
| A Feature key and a claim id                            | `0001-F2 B-044`          | The § 3 row of that specification declaring the id                 |
| A Feature key and a constraint id                       | `0001-F2 C-3`            | The § 4 row declaring it                                           |
| A Feature key and an open-question id                   | `0001-F2 OQ-8`           | The § 11 row declaring it                                          |
| A Feature key, `decision` and a number                  | `0228-F2 decision 0001`  | The record in that specification's `decisions` folder              |
| A Feature key and an ADR id                             | `0001-F7 ADR-0002`       | The record in that specification's `adr` folder                    |
| A Feature key, `lesson` and a number                    | `0001-F7 lesson 0001`    | The record in that specification's `lessons` folder                |
| An ADR id alone                                         | `ADR-0029`               | The repository-wide record in `.spec/adr`                          |
| `lesson` and a number alone                             | `lesson 0001`            | The repository-wide record in `.spec/lessons`                      |
| A claim, constraint, open-question or decision id alone | `B-044`, `decision 0001` | A row or record of a citing specification, and nothing without one |

## 3. Acceptance Criteria

<!-- last written by: spec-author, 2026-12-01 -->

| ID    | Claim                                                                                                                                                                                                                                                                                    | Source                                                                                  | Status |
| ----- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------- | ------ |
| B-001 | Given a Feature key, this Feature resolves it to the specification that carries that identity, giving its root-relative path, line 1, its frontmatter title, its `spec_status` and its `status`.                                                                                         | epic `0228` R4; item `0307`; A-1                                                        | Active |
| B-002 | Given a claim key, this Feature resolves it to the § 3 row declaring that id in the keyed specification, giving the path, the row's line, the claim text and the row's Status cell.                                                                                                      | epic `0228` R4; item `0307`; as `0132-F2` B-005                                         | Active |
| B-003 | Given a constraint key, this Feature resolves it to the § 4 row declaring that id, giving the path, the row's line, the constraint and what it rules out.                                                                                                                                | epic `0228` R4; item `0307`; as `0132-F2` B-006                                         | Active |
| B-004 | Given an open-question key, this Feature resolves it to the § 11 row declaring that id, giving the path, the row's line, the question, the Resolution and whether it is resolved as `0132-F2` B-008 reads it.                                                                            | epic `0228` R4; item `0307`; as `0132-F2` B-008                                         | Active |
| B-005 | Given a Feature-qualified decision, ADR or lesson key, this Feature resolves it to the file directly in that kind's folder beside the keyed specification whose name opens with the number, giving its path and its kind.                                                                | epic `0228` R4; item `0307`; A-2                                                        | Active |
| B-006 | Given an ADR or lesson key with no Feature key, this Feature resolves it only among the repository-wide records in `.spec/adr` or `.spec/lessons`.                                                                                                                                       | item `0307`; AGENTS.md § "Stable IDs"; OQ-5 proposed default                            | Active |
| B-007 | Given an unqualified claim, constraint, open-question or decision key and a citing specification named by its root-relative path, this Feature resolves the key within that specification only.                                                                                          | `0228-F2` C-1; item `0307`; OQ-1 proposed default                                       | Active |
| B-008 | Given an unqualified claim, constraint, open-question or decision key and no citing specification, this Feature answers missing.                                                                                                                                                         | `0228-F2` C-1; spec-author's reading                                                    | Active |
| B-009 | Given a resolved decision, ADR or lesson, this Feature gives its frontmatter title and its status as `0132-F2` B-011 reads them.                                                                                                                                                         | epic `0228` R4; OQ-3 proposed default                                                   | Active |
| B-010 | Given a resolved claim, this Feature gives the Status cell of its § 9 row as written, or no § 9 status when no row names the claim.                                                                                                                                                      | item `0307`; OQ-4 proposed default                                                      | Active |
| B-011 | Given a claim whose § 3 Status is the withdrawn or the superseded marker, this Feature resolves its key, giving that status.                                                                                                                                                             | AGENTS.md § "Stable IDs"; as `0132-F2` B-012                                            | Active |
| B-012 | Given a manifest whose grammar for a kind admits a minted id, such as a claim id of six base32 characters, and a row or record carrying one, this Feature resolves a key carrying that id.                                                                                               | `0001-F5` decision 0024; ADR-0036; OQ-11 proposed default for records                   | Active |
| B-013 | Given a key whose id differs from a declared one only by leading zeros, such as `0001-F2 C-01` beside a row declaring C-1, this Feature answers missing.                                                                                                                                 | as `0101-F6` B-015 and `0101-F7` B-010; spec-author's reading                           | Active |
| B-014 | Given a key that names nothing in the tree, this Feature answers missing, naming the key, and exits `4`.                                                                                                                                                                                 | epic `0228` R4; item `0307`                                                             | Active |
| B-015 | Given a qualified key whose Feature key resolves and whose id or number names nothing in that specification, the missing answer gives the specification's path.                                                                                                                          | item `0307`; spec-author's reading                                                      | Active |
| B-016 | Given text that matches no key form, this Feature answers missing, saying the text is no key, and exits `4`.                                                                                                                                                                             | epic `0228` R9; spec-author's reading; OQ-2                                             | Active |
| B-017 | Given a Feature key that two specifications carry, this Feature answers ambiguous, giving every candidate's path in the ordinal order of the paths.                                                                                                                                      | item `0307`; `SPEC3002`                                                                 | Active |
| B-018 | Given an id that two rows of the keyed specification declare, this Feature answers ambiguous, giving each row's line.                                                                                                                                                                    | item `0307`; `SPEC4003`; `0101-F6` B-001, B-002                                         | Active |
| B-019 | Given a number that two files in one record folder open with, this Feature answers ambiguous, giving both paths.                                                                                                                                                                         | item `0307`; `0101-F7` B-001                                                            | Active |
| B-020 | Given an ambiguous answer, this Feature exits `1`.                                                                                                                                                                                                                                       | OQ-2 proposed default                                                                   | Active |
| B-021 | Given a repository-wide record and a Feature-local record with the same number, such as `ADR-0002` and `0001-F7 ADR-0002`, this Feature resolves each key to its own record and answers neither as ambiguous.                                                                            | item `0307`; AGENTS.md § "Stable IDs"; OQ-5 proposed default                            | Active |
| B-022 | Given a specification moved to another folder with its frontmatter identity unchanged, this Feature resolves its keys, and its records' keys, to the new paths.                                                                                                                          | item `0307`; A-1                                                                        | Active |
| B-023 | Given a specification discovered under the legacy `epics/<epic>/<feature>/spec.md` layout, this Feature resolves its keys as it resolves a co-located one's.                                                                                                                             | AGENTS.md § "Where a specification lives"; as `0228-F2` B-019                           | Active |
| B-024 | Given `--json`, this Feature writes one document carrying the key, the outcome, and each candidate's kind, path, line, text and status, and it validates against the published resolution schema.                                                                                        | epic `0228` R4, OQ-3; OQ-8 proposed default                                             | Active |
| B-025 | Given `--json` and a missing or ambiguous answer, this Feature writes the document with that outcome, never an empty output.                                                                                                                                                             | item `0307`                                                                             | Active |
| B-026 | Given no `--json`, this Feature prints one line per candidate, beginning with its root-relative path and line, or one line naming the key and the outcome when there is no candidate.                                                                                                    | spec-author's reading; OQ-10                                                            | Active |
| B-027 | Given a tree the check reports violations for, this Feature resolves the key and exits with the outcome's code, never the verdict's.                                                                                                                                                     | as `0132-F2` B-013; C-7                                                                 | Active |
| B-028 | Given a missing root or manifest this Feature exits `2`, and given a manifest the check rejects it exits `3`, as the check does.                                                                                                                                                         | `0001-F2` B-006, B-007; as `0132-F2` B-021                                              | Active |
| B-029 | Given the same tree and arguments, this Feature gives byte-identical output.                                                                                                                                                                                                             | brief § 9; as `0132-F2` B-022                                                           | Active |
| B-030 | Given a resolution, no file under the root or elsewhere is created, modified or deleted.                                                                                                                                                                                                 | brief § 9; AGENTS.md § Invariants                                                       | Active |
| B-031 | Given the same tree under two shipped pins, this Feature's two `--json` documents for one key carry the same members.                                                                                                                                                                    | C-7; as `0132-F2` B-017                                                                 | Active |
| B-032 | Given a claim, constraint or open-question id that `0228-F2`'s reader reads as qualified by a Feature key, and a key that resolves missing, under a pin carrying this Feature's rule, the check reports the dangling-citation rule at the citing line, its identifier the qualified key. | epic `0228` R5; `0228-F2` decision 0001 call 5; OQ-7                                    | Active |
| B-033 | Given a record citation in a specification's text, repository-wide or Feature-qualified, that resolves missing, under a pin carrying this Feature's rule, the check reports the dangling-citation rule at the citing line.                                                               | epic `0228` R5; OQ-9 proposed default                                                   | Active |
| B-034 | Given a citation in a specification's text that resolves ambiguous, this Feature's rule reports nothing for it.                                                                                                                                                                          | one finding per fault, as `0228-F2` B-008; `SPEC3002`, `SPEC4003`, `0101-F6`, `0101-F7` | Active |
| B-035 | Given a record file whose body is empty, a citation of its number in a specification's text resolves, and the rule reports nothing for it.                                                                                                                                               | epic `0228` § Constraints: no rule reads record content; C-3                            | Active |
| B-036 | Given a manifest pinning a schema version that carries this Feature's rule and setting no level for it, the rule reports warnings.                                                                                                                                                       | epic `0228` R5 (owner, 2026-10-15); OQ-6                                                | Active |
| B-037 | Given a manifest pinning a schema version that does not carry this Feature's rule, the rule does not run, and the report is byte-identical to the one the tool gives that tree without this Feature.                                                                                     | `0001-F7` C-1, C-11; as `0228-F2` B-021                                                 | Active |

## 4. Constraints

<!-- last written by: spec-author, 2026-12-01 -->

| ID   | Constraint                                                                                                                                                                                  | Rules Out                                                                                                           |
| ---- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------- |
| C-1  | One resolver answers the command, this Feature's rule, `0228-F2`'s rule and `0228-F7`'s commit-message check; a key the command resolves is one the rules accept (epic `0228` candidate C). | A second key parser or lookup in a rule, a command or the commit-message check; two readers disagreeing on one key. |
| C-2  | A key resolves by identity: a specification's frontmatter identity, a row's first cell and a record file's name.                                                                            | Resolving by a hyperlink, a path written beside the key, a title or heading text, or git history.                   |
| C-3  | A record is resolved by its file name alone; the command may read a resolved record's title and status, and the rule opens no record (epic `0228` § Constraints; `0101-F7` C-2).            | Matching a record by its title or body; the rule reading a decision, an ADR or a lesson.                            |
| C-4  | Every id grammar, section, marker, record folder and record file shape is read from the pinned manifest (brief § 5; `0001-F5` C-2; `0228-F2` C-2).                                          | A key regex, a section title, a folder name or `"Withdrawn"` written in the resolver.                               |
| C-5  | The resolver reads the tree through the discovery and the parse the check uses (`0132-F2` C-1), and needs no index or database (`0132-F1` C-1; ADR-0028).                                   | A database as a prerequisite; a cache or index file beside the tree; an answer that differs from the Markdown.      |
| C-6  | Resolution is offline, read-only and deterministic, and every path is relative to the root with `/` separators (brief § 9; AGENTS.md § Invariants).                                         | A network or git call, any write, an absolute path, or a timestamp in an answer.                                    |
| C-7  | The command is not a rule: it has no rule id, its answer does not vary with the pinned vocabulary, and it ships with no schema version step.                                                | Gating the command on a schema version; a verdict, count or violation in its answer.                                |
| C-8  | This Feature's rule joins the vocabulary at a schema version no published package carries, or at a new one, and this specification allocates it no id (`0001-F7` C-1, C-11; ADR-0029).      | The rule in a published version; a rule id named here before the owner assigns it.                                  |
| C-9  | An answer states what the tree holds; it never proposes a replacement key or rewrites a citation (`0228-F2` C-5).                                                                           | "Did you mean" in an answer or a finding; qualifying, renumbering or rewriting a citation.                          |
| C-10 | A command parses, calls the engine and folds the answer into an exit code (`0001-F2` C-4).                                                                                                  | Resolution logic in the command's folder.                                                                           |
| C-11 | Within a tool major version the resolution document changes only by addition (as `0132-F2` C-3; `0001-F3` C-4).                                                                             | Renaming or removing a member of a published resolution document.                                                   |

Placement: `src/specht/Citations/.spec/`, in the engine, because the Feature's invariant is the one resolver every host and rule reads through (C-1), and the command beside it is a thin host (C-10).

## 5. Out of Scope

<!-- last written by: spec-author, 2026-12-01 -->

| #   | Item                                                                       | Exclusion Reason                                                                                         |
| --- | -------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- |
| 1   | An unqualified id resolved within its own specification by the check       | `0228-F2`; this Feature gives the command the same reading (B-007) and leaves the rule there.            |
| 2   | Building the resolver, the command or the rule                             | Items cut from this agreement once § 11 is answered (item `0307`).                                       |
| 3   | A database, a persistent index or a cache of keys                          | `0132-F1` and ADR-0028; item `0307` infers no database (C-5).                                            |
| 4   | Serving resolution through MCP                                             | Epic `0132`; MCP serves the command-line answer (epic `0228` § Constraints).                             |
| 5   | Replacement ids, a "did you mean", or rewriting links into keys            | Item `0307`; C-9.                                                                                        |
| 6   | Activating new checks in agents                                            | The owner, 2026-10-27 (item `0307`): request the capability, enable no check.                            |
| 7   | Changing the tracker's specification paths                                 | Item `0307`.                                                                                             |
| 8   | Reworking the storage evaluation or the index agreement                    | Spike `0252` (ADR-0028) and `0132-F1`.                                                                   |
| 9   | Citations in a commit message                                              | `0228-F7`, candidate G, which reads through this Feature's resolver (C-1).                               |
| 10  | An item's claims held against its specification                            | `0228-F6`, candidate F.                                                                                  |
| 11  | Epic keys, work-item ids, assumption ids, need numbers and § 5 row numbers | Not in item `0307`'s decided forms; work-item ids are `0101-F8`'s.                                       |
| 12  | Reporting a duplicate key as a violation                                   | `SPEC3002`, `SPEC4003`, `0101-F6` and `0101-F7`; this Feature answers ambiguous (B-017 to B-019, B-034). |
| 13  | Several keys in one call, or keys read from standard input                 | Not asked for: epic `0228` R4 is one citation per call.                                                  |
| 14  | A claim's scenarios and tests                                              | `0001-F13`; B-010 gives the § 9 cell as written and resolves nothing behind it.                          |
| 15  | A specification's other facts                                              | `0132-F2`.                                                                                               |
| 16  | Citations in epics, items, records and companion `.feature` files          | Only specifications are read (`0228-F2` B-015, B-016; epic `0228` § Constraints).                        |
| 17  | The rule's id and the schema version that carries it                       | The owner (OQ-7); `0001-F7`.                                                                             |
| 18  | Any network call, any write, any absolute path                             | AGENTS.md § Invariants; C-6.                                                                             |

## 6. Concern Separation

<!-- last written by: spec-author, 2026-12-01 -->

Pending: owned by `implementer`, written after agreement.

## 7. Technical Design

<!-- last written by: spec-author, 2026-12-01 -->

Pending: owned by `implementer`, written after agreement.

## 8. Testing Strategy

<!-- last written by: spec-author, 2026-12-01 -->

Pending: owned by `test-writer`, written after agreement.

## 9. Traceability Matrix

<!-- last written by: spec-author, 2026-12-01 -->

| Claim ID | Scenario                                                          | Test    | Status  |
| -------- | ----------------------------------------------------------------- | ------- | ------- |
| B-001    | A Feature key resolves to its specification                       | Missing | Missing |
| B-002    | A claim key resolves to its row                                   | Missing | Missing |
| B-003    | A constraint key resolves to its row                              | Missing | Missing |
| B-004    | An open-question key resolves to its row                          | Missing | Missing |
| B-005    | A Feature-local record key resolves to its file                   | Missing | Missing |
| B-006    | A record key without a Feature key names a repository-wide record | Missing | Missing |
| B-007    | A local key resolves within the citing specification              | Missing | Missing |
| B-008    | A local key without a citing specification is missing             | Missing | Missing |
| B-009    | A resolved record carries its title and status                    | Missing | Missing |
| B-010    | A resolved claim carries its traceability status                  | Missing | Missing |
| B-011    | A withdrawn claim resolves with its status                        | Missing | Missing |
| B-012    | A minted id resolves                                              | Missing | Missing |
| B-013    | Leading zeros make another id                                     | Missing | Missing |
| B-014    | A key naming nothing is missing                                   | Missing | Missing |
| B-015    | A missing id names the specification that was found               | Missing | Missing |
| B-016    | Text that is no key is missing                                    | Missing | Missing |
| B-017    | A Feature key two specifications carry is ambiguous               | Missing | Missing |
| B-018    | An id declared twice is ambiguous                                 | Missing | Missing |
| B-019    | A record number taken twice is ambiguous                          | Missing | Missing |
| B-020    | An ambiguous answer fails                                         | Missing | Missing |
| B-021    | A repository-wide and a Feature-local record share a number       | Missing | Missing |
| B-022    | A moved specification resolves at its new path                    | Missing | Missing |
| B-023    | A legacy-layout specification resolves the same                   | Missing | Missing |
| B-024    | The JSON answer validates against the published schema            | Missing | Missing |
| B-025    | A missing or ambiguous JSON answer is still a document            | Missing | Missing |
| B-026    | The text answer gives one line per candidate                      | Missing | Missing |
| B-027    | The verdict does not change the exit code                         | Missing | Missing |
| B-028    | A broken root fails as the check does                             | Missing | Missing |
| B-029    | The same tree gives the same answer                               | Missing | Missing |
| B-030    | Resolution writes nothing                                         | Missing | Missing |
| B-031    | The answer has one shape under every pin                          | Missing | Missing |
| B-032    | A qualified citation naming nothing is reported                   | Missing | Missing |
| B-033    | A record citation naming nothing is reported                      | Missing | Missing |
| B-034    | An ambiguous citation is left to the duplicate rules              | Missing | Missing |
| B-035    | A record citation resolves by file name alone                     | Missing | Missing |
| B-036    | The qualified-citation rule is a warning by default               | Missing | Missing |
| B-037    | Under a pin without the rule nothing changes                      | Missing | Missing |

## 10. Lessons / Spec Deltas

<!-- last written by: spec-author, 2026-12-01 -->

None.

## 11. Open Questions

<!-- last written by: spec-author, 2026-12-01 -->

| ID    | Question                                                                                                                                                  | Blocks                     | Resolution                                                                                                                                                                                                                                                                                                                                       |
| ----- | --------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| OQ-1  | What is the command's name, and how is the key and a citing specification given?                                                                          | B-007, B-024 to B-031      | Open. Proposed default: `specht resolve <key> [--in <path>] [--root <dir>] [--json]`, the key as one argument and `--in` naming the citing specification's root-relative path. Who answers: the owner, as `0001-F11` decision 0003 recorded a working name. Rejected by the default: an option per kind.                                         |
| OQ-2  | Which exit code does an ambiguous answer take, and is text that is no key missing or a usage error?                                                       | B-016, B-020               | Open. Proposed default: ambiguous exits `1`, since the tree holds a fault the check reports; text that is no key is missing, `4`. Who answers: the owner. Rejected by the default: `4` for ambiguous, which hides it among missing keys; a separate usage code, which AGENTS.md does not define.                                                 |
| OQ-3  | Does the command's answer for a resolved record carry its title and status, read from the record after it is resolved by file name?                       | B-009                      | Open. Proposed default: yes, as `0132-F2` B-011 and its OQ-3 read them; the rule reads none (C-3). Who answers: the owner, since epic `0228` § Constraints names candidate C. Rejected by the default: path and number only, which leaves epic `0228` R4's "text and status" unanswered for a record.                                            |
| OQ-4  | Does a resolved claim carry its § 9 Status, or only its § 3 Status?                                                                                       | B-010                      | Open. Proposed default: both, the § 9 cell as written, with scenarios and tests left to `0001-F13`. Who answers: the owner, as `0132-F2` decision 0001 call 2 kept coverage out of the facts. Rejected by the default: § 3 only, which sends the reviewer to `specht trace` for the second half of one question.                                 |
| OQ-5  | Does an ADR or lesson key with no Feature key name only the repository-wide record, even when read in a specification whose own folder holds that number? | B-006, B-021               | Open. Proposed default: only the repository-wide record; a Feature cites its own record with its Feature key or a link, as the feature template says. Measured 2026-12-01: `src/tool/.spec/adr` and `.spec/adr` both hold `0002`. Who answers: the owner. Rejected by the default: the citing Feature's folder first; ambiguous when both exist. |
| OQ-6  | Is the rule a warning by default, or opt-in, reporting only when the manifest sets its level?                                                             | B-036                      | Open. Proposed default: a warning by default, epic `0228` R5's word (owner, 2026-10-15), entering at a `0.minor` step. Item `0307`'s summary says "opt-in citation validation"; opt-in could enter as a patch (`0001-F7` decision 0022). Who answers: the owner.                                                                                 |
| OQ-7  | Which rule id carries B-032 and B-033, and which schema version?                                                                                          | B-032, B-033, B-036, B-037 | Open. Proposed default: `0228-F2`'s dangling-citation id, one fault for a qualified and an unqualified citation, in the version that carries `0228-F2` (its OQ-1, OQ-2); `SPEC070` is the name it is cited by until then. Who answers: the owner, under `0001-F7` C-11. Rejected by the default: a second id, which splits one fault.            |
| OQ-8  | Is the resolution document published with a schema, and at which path?                                                                                    | B-024                      | Open. Proposed default: published, at `docs/schema/resolution.schema.json`, as `0132-F2` OQ-1 and `0001-F13` B-002 place theirs; epic `0228` OQ-3. Who answers: the spec-author, then the owner.                                                                                                                                                 |
| OQ-9  | Which word forms in a specification's text cite a record?                                                                                                 | B-033                      | Open. Proposed default: `ADR-` and a number, `decision`, `decisions`, `lesson` and `lessons` followed by numbers, first letter in either case, with `0228-F2` B-012's reach, as in `0001-F7` decisions 0001, 0005 and 0006. Who answers: the spec-author, then the owner.                                                                        |
| OQ-10 | What is the text form's exact line shape?                                                                                                                 | B-026                      | Open. Proposed default: tab-separated path, line, kind, key, status and text, as `0132-F2` B-024. Who answers: the spec-author, then the owner.                                                                                                                                                                                                  |
| OQ-11 | Is a record named by a minted id resolved by that id?                                                                                                     | B-012                      | Open. Proposed default: yes, a record's number is what its kind's `ids` grammar admits; it follows `0101-F7` OQ-9 when that is answered. Who answers: the owner.                                                                                                                                                                                 |

## 12. Sign-off

<!-- last written by: spec-author, 2026-12-01 -->

| Section | Status | Reviewer      | Note                     |
| ------- | ------ | ------------- | ------------------------ |
| 1-5     | 🟡     | spec-reviewer | Agreement review pending |

## Tasks

None cut; the agreement awaits review and the owner's answers to § 11.

## Scoring

| Field | Value | Basis          |
| ----- | ----- | -------------- |
| value | 0     | Not yet scored |
| risk  | 0     | Not yet scored |

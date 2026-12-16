---
title: "Decision 0007: the sequence strategy is `sequence` in schema 0.5.1, kept per Feature, with an item type"
description: "The owner's selections of December 16 2026 on OQ-25 to OQ-31: the strategy is named sequence with start and width; schema 0.5.1 first accepts it as an opt-in patch; per-Feature types keep their reservation state per Feature, a Feature's own adr and lessons number apart, and scenario is offered it; a new item type shares one sequence with epics; the highest id is read in the current worktree from whole decimal numbers; a root in no git repository exits 2; and no command or MCP argument is added"
type: decision
---

# Decision 0007: the sequence strategy is `sequence` in schema 0.5.1, kept per Feature, with an item type

**Date:** 2026-12-16
**Decided by:** the repository owner, in session, by selecting options an agent offered for OQ-25 to OQ-31; only the selected labels are the owner's words; the claims, constraints and readings below are spec-author's on those selections; recorded by spec-author

## The call

The owner's selections, 2026-12-16, one per open question decision 0006 left:

1. **OQ-25, "`sequence`, start + width".** The strategy's name in the id settings is `sequence`. Its sub-object holds `start`, the first number when the tree holds no id of the type, default 1, and `width`, the zero-pad width, default 4. It takes no prefix, encoding or attempts.
2. **OQ-26, "Patch 0.5.1".** Schema `0.5.1` first accepts the strategy, as an opt-in addition under `0001-F7` decision 0022. Every pin below `0.5.1` refuses it, every pin below `0.4.0` among them. The newest shipped schema on the day is `0.5.0`.
3. **OQ-27, "Per Feature, scenario too".** The reservation state of a `decision`, `claim`, `constraint` or `openQuestion` type is kept per Feature, the Feature `--feature` names. A Feature's own `adr/` and `lessons/` number apart from the repository-wide `.spec/adr/` and `.spec/lessons/`. `scenario` is offered the strategy.
4. **OQ-28, "New `item` type, epics share".** A new id type covers this repository's work-item grammar, `.issue/<id>-<slug>.yml`, and shares one sequence with epics. B-061 still refuses `task`. A follow-up item retires `.issue/.sequence`.
5. **OQ-29, "Current worktree, decimals only".** A-11 is accepted as written: the places A-4 names, in the worktree the request runs in, counting only ids whose part after the head is a whole decimal number.
6. **OQ-30, "Refuse, exit 2".** Where the root lies in no git repository, a request for a type opted in to the sequence strategy mints nothing and exits `2`.
7. **OQ-31, "No new argument".** Neither `specht mint` nor the MCP `mint` tool gains an argument; the strategy is reached through the manifest alone.

Spec-author's reading of those selections, not the owner's words:

- From `0.5.1` the strategy is an `ids` record's `mint` naming `sequence`, with a `sequence` sub-object holding `start` and `width` (C-21 as amended, C-25). A `sequence` entry beside `encoding` or `attempts` is id settings the pin does not accept (B-093, under B-015). `start` and `width` are each a whole number above zero (B-091, B-092).
- `0.5.1` also first accepts the `item` record in `ids` (C-26). The record's shape, the strategies it takes and the places its ids are read are raised as OQ-32, with a proposed default.
- The sequence an `item` shares with epics is one reservation state and one highest id over the tree's work items and epics (C-27, A-13); minting an `epic` id stays refused (B-018, B-061) and is item `0479`'s question.
- A Feature's own `adr/` and `lessons/` numbering apart means a repository-wide `adr` or `lesson` request under the sequence strategy reads and reserves the repository-wide folder alone (A-11 as amended, B-098, B-099), and B-038 and B-039 hold for the other strategies. How a request mints for a Feature's own `adr/` or `lessons/`, when B-016 refuses `--feature` for those types, is raised as OQ-33.
- `scenario` state is kept per Feature as the four types' is, since a scenario id is numbered per Feature (C-18).

## Why

The owner's selections are the reason. Spec-author's reading: `start` and `width` cover a consumer whose ids are padded, such as four-digit ADR and item numbers, and one whose first id is not 1; a patch keeps every tree that does not set the strategy on its verdicts, as decision 0022 requires of an opt-in addition; per-Feature state matches the per-Feature numbering C-18 and B-040 to B-042 already read; an `item` type serves this repository's own work items without lifting B-061 for the consumer schema's `task` id; and refusing a tree outside git keeps C-22's one place for the state.

## Rejected

Spec-author's account of the options the owner did not select, each with its cost:

- **A strategy taking no settings, or a prefix, encoding or attempts of its own.** A padded number would need a grammar change; a prefix from `0.4.0` is the record's head (C-21); attempts mean nothing to a number fixed by C-24.
- **The next `0.minor` for the strategy.** It would move every consumer's verdicts for an addition that reports only when set.
- **One reservation state per type for the clone.** A Feature's decision, claim, constraint and question numbers would skip by every other Feature's reservations.
- **A `task` record for the sequence strategy alone.** It lifts B-061 for the consumer schema's `000X-NN` id, which this repository does not use.
- **Reading the highest id across every worktree or branch of the clone.** It reads branches the request does not run in; the reservation state already carries every number a worktree of the clone was given (C-24).
- **Falling back to a state file in the worktree where there is no git repository.** It would put the state in a tracked tree, which C-22 rules out.
- **A `--sequence` or `--strategy` argument.** It would let a request disagree with the manifest that opts the type in (C-2).

## Affects

A-11 (confirmed, amended for `adr`, `lesson` and `item`), A-12 (amended), A-13 (added); B-038, B-039 and B-048 (amended); B-087 to B-103 (added); C-12, C-13 and C-21 (amended); C-25 to C-27 (added); § 5 row 8 (amended) and rows 28 to 31 (added); OQ-25 to OQ-31 (resolved); OQ-32 and OQ-33 (raised); § 9 rows B-087 to B-103; the `.feature` file; items `0498` to `0502`.

## Reversal

None. It answers the questions decision 0006 left open and reverses no earlier call.

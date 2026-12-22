---
title: "Decision 0009: Feature and epic ids are minted from schema 0.5.1 under their identifiers grammars"
description: "The owner's four selections of December 22 2026 for item 0479: an ids record for feature and epic holds plain and mint alone and the whole minted id must match the identifiers grammar; both take Nano ID and Snowflake and epic also the sequence it shares with item; the records join the unpublished schema 0.5.1 patch with no shipped shape widened; and a new Feature id is unique across the tree"
type: decision
---

# Decision 0009: Feature and epic ids are minted from schema 0.5.1 under their identifiers grammars

**Date:** 2026-12-22
**Decided by:** the repository owner, in session, by selecting four options an agent wrote for item `0479`; only the selections are the owner's, and the quoted option text is the agent's; the claims, constraints and readings below are spec-author's on those selections; recorded by spec-author

## The call

1. **Record shape: "ids record, grammar stays (Recommended)".** The option read: "`ids.feature` and `ids.epic` hold only `plain` and `mint`. The whole minted id must match the existing `identifiers` grammar, so there is one grammar per type and no migration. Naming an `id` or `form` there is an invalid manifest." Its preview showed `identifiers.feature` and `identifiers.epic` as `^[A-Z]{6}$`, and an `ids.feature` record with `"plain": "{id}"` and `"mint": {"strategy": "nanoid", "nanoid": {"alphabet": "ABCDEFGHIJKLMNOPQRSTUVWXYZ", "size": 6}}`, with `ids.epic` likewise.
2. **Strategies: "Both random, epic sequence (Recommended)".** The option read: "Both types take `nanoid` and `snowflake`. `epic` also takes `sequence`, drawing from the one sequence it already shares with `item`. `feature` does not: F1, F2 number within an epic, and a request has no way to name the epic."
3. **Schema: "0.5.1, consumer widens (Recommended)".** The option read: "An opt-in addition to the unpublished 0.5.1. Shipped grammars and frontmatter schemas do not change. A consumer opting in to other shapes writes its `identifiers` grammar and keeps its own frontmatter schemas on disk, as issue 988's consumer must today."
4. **Uniqueness: "Every Feature in the tree (Recommended)".** The option read: "The guard reads every specification's id, whatever its epic. No new argument, and a new Feature has no folder to name yet, so `--feature` is refused as it is for `adr`. Stricter than the check requires, at no cost for random ids."

Spec-author's reading of those selections, not the owner's words:

- The shipped `0.5.1` manifest carries both records with a `plain` alone, `F{id}` and `{id}`, as it carries the seven others (`0001-F5` B-121). A literal stays out of the engine (`0001-F5` C-1), and with no `mint` neither record opts its type in.
- The shipped `epic` record is not the sign of an epic tier. `identifiers.epic` alone is (`0001-F5` C-10, B-123), so a manifest that opts `epic` in without it is refused (B-114).
- The grammar is matched against the whole minted id, head included (B-110), because `identifiers` grammars spell the whole id. A record's `id` is matched after the head (B-068).
- The shipped grammars admit almost no drawn id: an epic id is four digits, and a Feature id is `F`, digits and at most one closing letter (B-112).
- Both ids are repository-wide in the guard, so an unnamed Nano ID size is 8, as for `adr` and `lesson` (B-111).
- The guard reads the ids claim file sets name as well as frontmatter (A-14), since a Feature may be declared there alone (`0001-F16` B-027). A drawn epic id is held against work-item ids too, because `0101-F8` B-008 reports an id both carry (B-118).
- `item` and `epic` share one reservation state, so a number given to either is not given to the other (B-121, B-122), each written at its own `width` (B-089).
- `sequence` for `feature` ends the request with exit `3`, as B-061 ends an opt-in of a type that is not minted (B-113), whatever the request names (A-15). The check reads no `mint`, so it accepts the manifest (`0001-F5` § 5 row 27).

## Why

The owner's selections are the reason. Spec-author's reading: one grammar per type means mint and the check cannot disagree on an id, and an opt-in addition in a patch leaves every tree that does not opt in on its verdicts (`0001-F7` C-11, decision 0022).

It continues decision 0003, which left `epic`, `feature` and `task` to a later slice. ADR-0033 is not superseded: its strategies, decorators and per-type opt-in stand.

## Rejected

The options the owner did not select; the costs are spec-author's account:

- **"Full ids record, moved".** The grammars would move into `ids.*.id`, which needs schema `0.6.0`, an `upgrade` migration and a new home for the epic tier's switch.
- **"Build nothing".** The consumer of #988 keeps its own generator, with no collision guard.
- **"Nano ID and Snowflake only".** A repository that numbers its epics, as this one does, would mint work items from the shared sequence and still number epics by hand.
- **"All three for both types".** A Feature sequence restarts within each epic, and a request would need an argument to name the epic.
- **"0.6.0, shipped shapes widened".** It changes verdicts for trees that never opt in.
- **"Within one epic".** It needs the same argument, for ids that are random anyway.

## Consequences

- A consumer opting in changes three things together: the `identifiers` grammar, the `ids` record, and its on-disk frontmatter schemas' `id`, `epic`, `parent`, `children` and edge patterns. A consumer with task ids also changes the epic part of the task grammar (§ 5 row 34).
- A grammar that replaces the shipped one must still admit the ids the tree already holds, or the check reports them.
- `0.5.1` must gain the records before a published package carries that version (`0001-F7` C-1). Items `0512` and `0513` are on the same finish line as item `0498` for that reason.
- OQ-34 is open: a randomly drawn epic id that is all digits becomes the highest number the shared sequence follows.

## Affects

Need 8; A-4, A-6, A-9, A-11 and A-13 (amended); A-14 and A-15 (added); B-018, B-061 and B-068 (amended); B-109 to B-122 (added); C-4, C-13, C-19, C-21 and C-27 (amended); C-29 and C-30 (added); § 5 rows 10, 15, 17 and 30 (amended), 34 to 37 (added); OQ-34 (raised); § 9 rows B-109 to B-122; the `.feature` file; `0001-F5` A-9, B-022, B-023, B-083, B-120 to B-123, C-14 and § 5 row 26; items `0479`, `0512` and `0513`.

## Reversal

Narrows decision 0003, whose first slice left `epic` and `feature` unminted, from schema `0.5.1`; `task` stays as it left it.

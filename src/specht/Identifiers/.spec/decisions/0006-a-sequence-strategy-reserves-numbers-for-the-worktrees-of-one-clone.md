---
title: "Decision 0006: a sequence strategy reserves numbers for the worktrees of one clone"
description: "The owner's ruling of December 7 2026: sequential numeric ids may be minted as an opt-in third strategy, whose reservation state lives untracked in the clone's git common directory, so sessions in worktrees of one clone never take the same number; the next number is one above the greater of the stored value and the tree's highest id, an abandoned number is never reissued, and this repository's .issue/.sequence is to be retired"
type: decision
---

# Decision 0006: a sequence strategy reserves numbers for the worktrees of one clone

**Date:** 2026-12-07
**Decided by:** the repository owner, in session, in their own words and by selecting options an agent offered; the claims, constraints and readings below are spec-author's on that ruling; recorded by spec-author

## The call

The owner, 2026-12-07:

> "I want to be able to SAFELY use sequenced numeric values across AI sessions in a single repository. If that means the MCP needs to keep a file/database to track state, fine. The key is to REDUCE MERGE CONFLICTS between AI sessions that have no knowldge and no source of truth for sequential values!"

On which types: "Just like the other minting options. I want to be able to offer it as AN option for minting. I think this option will just cover more conerns." The owner selected all of: work items (`.issue/.sequence`), ADRs and lessons, and the per-Feature records (decisions, claims, constraints, open questions).

The owner's selections among the options offered:

1. **"Worktrees of one clone"**: the reservation state sits in the clone's shared git common directory, untracked, so every worktree session of that clone sees it. Separate clones, other machines and cloud sessions are not covered.
2. **"Gaps are fine"**: a reserved number is burned forever and never reissued.
3. Each reservation takes the next number as one above the greater of the stored value and the highest id the tree holds, and writes it to the state as it is reserved.
4. **"Retire .issue/.sequence"**: the tracked counter is itself the conflict source.

**The rule.** Sequential numeric ids may be kept. A machine-local, untracked authority may hold reservation state, so that sessions with no shared source of truth never take the same number. Reading the highest id and printing the next one without reserving it does not satisfy the rule (epic `0324` § "Document sequence allocation" says the same).

Spec-author's design on that ruling, not the owner's words:

- A third built-in strategy, the sequence strategy, opted in per type like Nano ID and Snowflake (C-2, C-3 as amended). It is never a default and never a fallback; § 5 row 2 keeps both out.
- Two requests from worktrees of one clone print different ids (B-081). The next number is one above the greater of the reservation state and the tree's highest id of the type (B-082, B-083). A number once printed is never printed again for the type (B-084).
- The reservation state is the only write a request makes, and only under the clone's git common directory (C-1 as amended, B-085, C-22); a request for a type not opted in to the sequence strategy still writes nothing (B-013 as amended). A request in one clone leaves every other clone's state unchanged (B-086).
- The state is a file the request itself reads and writes on the machine. No process, service or network sits between two requests, so C-7 holds as amended.
- The MCP `mint` tool reaches the strategy through the pinned `specht mint` it already runs; the MCP keeps no state of its own (ADR-0031; C-9; § 5 row 21). The owner allowed for the MCP keeping a file; under ADR-0031 the command keeps it.
- The settings, the schema version, the per-Feature keying of the state, the work-item type, where the tree's highest id is read, a tree with no git common directory and the command's surface are open (OQ-25 to OQ-31).

## Why

The owner's words above are the reason. Spec-author's reading: a random id stops a collision but gives up the sequential number authors cite and sort by; a reservation shared by every worktree of the clone keeps the number and removes the collision for the case lesson 0005 records, sessions on one machine cut from one `main`. Taking the greater of the state and the tree means a number that reached the tree another way, through a merge from another clone, is never issued again.

## Rejected

Spec-author's account of the options not taken, each with its cost:

- **Random minting as the only answer** (Nano ID and Snowflake, as decisions 0001 and 0003 left it): ids stop being sequential, and a consumer that cites and orders by number keeps its hand-numbering and its collisions.
- **Reading the highest id and printing the next one, without reserving it**: two sessions read the same highest id and print the same number; it is the race lesson 0005 records.
- **Reservation state across clones, machines or cloud sessions**: needs a shared, online authority, which ADR-0028 (proposed) leaves to epic `0324` and C-7 rules out here.
- **Releasing a reservation on request**: more state to keep, and a released number issued again breaks "ids are never reused" (AGENTS.md § Stable IDs).
- **Keeping a tracked counter, such as `.issue/.sequence`, that the authority updates**: two branches still change the same line of a tracked file, so the counter still conflicts on merge.

## Affects

§ 1; § 2 need 6, A-10 to A-12; B-013 and B-048 (amended); B-081 to B-086; C-1, C-3 and C-7 (amended); C-22 to C-24; § 5 rows 2, 3, 7 and 8 (amended) and rows 24 to 27; OQ-25 to OQ-31; the `.feature` file's B-048 example; AGENTS.md § Invariants; epic `0324` § "Document sequence allocation" and § "Features"; ADR-0033 § Consequences' follow-up item for this repository's own adoption, which now retires `.issue/.sequence`.

## Reversal

Reverses, for an opt-in sequence strategy only, the owner's exclusion of 2026-11-06 recorded in § 5 row 2 and C-3 ("This replaces the sequence"). A sequence default and a fallback to the sequence stay ruled out (C-2).

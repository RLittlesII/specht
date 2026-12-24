---
title: "ADR-0038: the sequence strategy's reservation state has a store of its own"
description: "A fifth engine type, SequenceStateStore, may hold IFileSystem beside the four stores ADR-0010 names, because the owner's decision 0006 of 0001-F19 requires state that a request reads and writes and none of the four covers it. Supersedes ADR-0010 only in the count and list of stores. Proposed pending the owner's ratification, 0001-F1 OQ-3."
type: adr
---

# ADR-0038: the sequence strategy's reservation state has a store of its own

## Status

proposed - 2026-12-24, by spec-author, from item `0499`'s design pass. Decider:
the repository owner, who has not ruled; `0001-F1` OQ-3 asks. The owner's own
choice is the state (`0001-F19` decision 0006), not the type that holds it.
Supersedes, in
[ADR-0010](0010-layered-engine-boundaries-with-io-at-the-edge-and-a-mediator.md),
the count and list of stores in § "I/O is confined" and § "The guard", and
nothing else. ADR-0010 is an accepted record and is not edited; its Status
gains a pointer here when the owner accepts this one.

## Context

- ADR-0010 lets four types touch the file system: the manifest's store, the
  discovery walk, the tree's store and the report's. `0001-F1` C-12 states it
  and a test holds it.
- On 2026-12-07 the owner chose sequential ids reserved in the clone's git
  common directory (`0001-F19` decision 0006). A request reads that state,
  holds it against other requests and writes it (`0001-F19` C-7, C-22 to C-24).
- None of the four does that. The state is no manifest, no listing, no file of
  a tree and no report, and in a linked worktree it lies outside the root.

## Decision drivers

1. The owner's decision 0006 needs state the engine reads and writes.
2. I/O stays at the edge: the fewest types hold `IFileSystem`.
3. A store has one subject, so its name says what it reads and writes.

## Considered options

1. A fifth store, `SequenceStateStore`, for the reservation state alone.
2. The state read and written through `SpechtTreeStore`.
3. The minter or the strategy holding `IFileSystem`.

## Decision

Option 1, spec-author's choice.

1. `SequenceStateStore` may hold `IFileSystem`, and reads and writes the
   sequence strategy's reservation state and nothing else.
2. No other type is admitted. `SpechtDiscovery`, already admitted, finds the
   clone's git common directory.
3. Every other clause of ADR-0010 stands, among them that a store parses
   nothing and decides nothing: what the text means and which number comes next
   are not the store's.

Option 2 gives the store of a tree's files a file outside the tree, and a lock
no other tree file needs. Option 3 puts I/O inside the logic ADR-0010 keeps
free of it.

## Consequences

Gained:

- The strategy's arithmetic is tested on values, with no file system.
- C-12 and its guard name every type that touches the file system.

Paid:

- One more type holds `IFileSystem`, and the next that asks needs a record of
  its own.
- If the owner declines, C-12 returns to four stores and item `0499` waits for
  another home for the state.

---
title: "Decision 0008: withdraw the pre-gating merge-tree claim"
description: "B-022, a merge-tree violation that does not fail the macOS check while the self-check does not yet gate, is withdrawn as satisfied by history, as B-009 and B-016 were; B-023 covers the gating that replaced it"
type: decision
---

# Decision 0008: withdraw the pre-gating merge-tree claim

**Date:** 2026-12-03
**Decided by:** the repository owner, 2026-12-03; recorded by spec-author

## The call

The owner answered OQ-7 by selecting "Withdraw B-022": retire B-022 as
satisfied by history, as B-009 and B-016 were; B-023 already covers the
gating that replaced it (C-10).

- B-022 is withdrawn. Its number stays retired and is never reused.
- Its `@B-022` scenario is removed and its § 9 row is marked `Withdrawn`,
  as B-009's and B-016's were.

## Why

The author's reading, not the owner's words: B-022's Given, a merge-tree
violation while `Specht` does not yet gate a run (C-4), can no longer
occur. `0001-F5` has landed, C-4 is met and the `Specht` target asserts a
zero exit code, so no test can pin B-022. The merge-tree run gates exactly
as `Specht` does (C-10), which B-023 states.

## Rejected

**Keeping B-022 Active with its § 9 row `Missing` and item 0464's
criterion narrowed.** Cost of rejecting, the author's reading: none in
behaviour; the claim described a state the repository has left.

## Affects

- B-022 (Withdrawn); OQ-7 (resolved).
- C-4 and C-10 unchanged; B-023 unchanged.
- Item 0464: its § 9 criterion is met by B-017 to B-021, B-023 and B-024.

## Reversal

None.

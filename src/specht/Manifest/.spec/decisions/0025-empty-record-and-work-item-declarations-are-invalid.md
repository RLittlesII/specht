---
title: "Decision 0025: empty record and work-item declarations are invalid"
description: "An empty repository-wide record folder list, a sequence path with no work-item glob, an empty work-item glob list and an absolute sequence path each make the manifest invalid"
type: decision
---

# Decision 0025: empty record and work-item declarations are invalid

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering OQ-34 and OQ-35); recorded by spec-author

## The call

Each of these makes the manifest invalid, exit `3`: an empty list of
repository-wide record folders; a sequence path with no work-item glob; an
empty list of work-item globs; an absolute sequence path.

## Why

Stated by the owner, by selecting the option "All invalid".

## Rejected

**An empty list turns the feature off.** Not selected by the owner.

## Affects

- OQ-34 (resolved); OQ-35 (resolved in part: a sequence path that leaves
  the root was not among the cases answered).
- B-111 to B-114 (added); B-022 and B-023 (listed).

## Reversal

None.

Note, 2026-12-01: the repository owner answered the rest of OQ-35 the same day, selecting "Invalid" for a sequence path that leaves the root (decision 0026). The sections above are unchanged.

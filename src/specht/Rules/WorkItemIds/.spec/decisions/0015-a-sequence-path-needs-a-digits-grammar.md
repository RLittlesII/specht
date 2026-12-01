---
title: "Decision 0015: a sequence path needs a digits grammar"
description: "A manifest that names a sequence path with a work-item grammar that is not a single run of digits is invalid; the claimed-twice rule works without a sequence path"
type: decision
---

# Decision 0015: a sequence path needs a digits grammar

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering what A-5 left unstated, asked as a follow-up to decision 0010); recorded by spec-author

## The call

Naming a sequence path with a work-item grammar that is not a single run of
digits makes the manifest invalid. The claimed-twice rule still works
without a sequence path.

## Why

Stated by the owner, by selecting the option "Invalid manifest".

## Rejected

**The sequence rule skips silently.** Not selected by the owner.

## Affects

- `0101-F8` A-5 (amended).
- `0001-F5` B-115 (added) and its OQ-36 (raised: how the check tells that a
  grammar admits only a single run of digits).

## Reversal

None.

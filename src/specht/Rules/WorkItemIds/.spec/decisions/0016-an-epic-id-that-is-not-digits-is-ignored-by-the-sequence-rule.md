---
title: "Decision 0016: an epic id that is not digits is ignored by the sequence rule"
description: "Where the epic grammar is declared, an epic whose id that grammar matches but is not a single run of digits is not counted toward the highest id and gets no SPEC5006 finding"
type: decision
---

# Decision 0016: an epic id that is not digits is ignored by the sequence rule

**Date:** 2026-12-02
**Decided by:** the repository owner (2026-12-02, answering the case § 7 raised for spec-author in item 0473's design); recorded by spec-author

## The call

"Keep it ignored": where the epic grammar is declared, an epic whose id that
grammar matches but is not a single run of digits is not counted toward the
highest id, and `SPEC5006` reports no finding for it.

## Why

Stated by the owner: "Keep it ignored".

## Rejected

**A `SPEC5006` finding on such an epic.** Not selected by the owner.

**An invalid manifest, as decision 0015 makes one for a work-item grammar.**
Not selected by the owner.

## Affects

- `0101-F8` B-035 (added), its `@B-035 @boundary` scenario and § 5 row 24.
- `0101-F8` § 7, whose reading of this case it decides.

## Reversal

None.

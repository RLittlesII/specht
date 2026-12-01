---
title: "Decision 0001: the retired vocabulary is a manifest marker role"
description: "A manifest markers role declares the withdrawn vocabulary, default-filled with Withdrawn and Superseded; whether a marker on a constraints row needs a column of its own was not asked"
type: decision
---

# Decision 0001: the retired vocabulary is a manifest marker role

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F6` OQ-6, which `0101-F6` delegated to `0101-F2` OQ-1); recorded by spec-author

## The call

The vocabulary that marks a row retired is declared by a manifest `markers`
role, default-filled with `Withdrawn` and `Superseded`.

## Why

Stated by the owner, by selecting the option "Manifest marker role".

The rest is the author's reading, not the owner's words: `0001-F5` B-058
already declares `withdrawn` and `superseded` markers, default-filled with
those words, from schema `0.2.0`.

## Rejected

**A Resolution or status word.** Not selected by the owner.

**A dated text prefix.** Not selected by the owner.

## Affects

- `0101-F2` OQ-1 (answered in part: whether a marker on a § 4 row needs a
  column of its own stays open); § 5 row 4.
- `0101-F6` decision 0005; `0001-F5` § 5 row 30.

## Reversal

None.

Note, 2026-12-01: the repository owner confirmed the reading above by selecting "Yes, reuse B-058": the role is `0001-F5` B-058's `withdrawn` and `superseded` markers, and no manifest key is added. Not selected: a new role. On a constraints or open-questions row the marker opens the text cell (`0101-F2` decision 0002). The sections above are unchanged.

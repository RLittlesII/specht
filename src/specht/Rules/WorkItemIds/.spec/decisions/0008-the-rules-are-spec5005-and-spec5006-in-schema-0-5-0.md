---
title: "Decision 0008: the rules are SPEC5005 and SPEC5006 in schema 0.5.0"
description: "A work-item id claimed twice is SPEC5005 and the sequence file rule is SPEC5006, both in the Work items group, and they enter schema 0.5.0, the one 0.minor step that carries 0101-F6, 0101-F7 and 0101-F8 together"
type: decision
---

# Decision 0008: the rules are SPEC5005 and SPEC5006 in schema 0.5.0

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F8` OQ-1 and OQ-3); recorded by spec-author

## The call

A work-item id claimed twice is `SPEC5005`. The sequence file rule is
`SPEC5006`. Both enter schema `0.5.0`, the one `0.minor` step that carries
`0101-F6`, `0101-F7` and `0101-F8` together, and every later version. They
are not an opt-in patch of `0.4.0`.

## Why

Stated by the owner, by selecting the option "All in 0.5.0" for the schema
version and the option "Identity + Work items" for the rule ids, which named
`SPEC5005` for an id claimed twice and `SPEC5006` for the sequence file.

The rest is the author's reading, not the owner's words: `5xxx` is the Work
items group (ADR-0029), beside `SPEC5001` to `SPEC5004` of schema `0.4.0`.

## Rejected

**`0101-F6` and `0101-F7` in `0.5.0`, with `0101-F8` an opt-in `0.4.x`
patch.** Not selected by the owner.

**All three Features opt-in, as one patch.** Not selected by the owner.

**All five new ids in the Identity group.** Not selected by the owner.

**Fewer ids: one `0101-F6` id for both of its tables.** Not selected by the
owner.

## Affects

- `0101-F8` OQ-1 and OQ-3 (resolved); C-10, A-4, § 1, the description and
  § 5 row 17; B-030 and B-031.
- `0001-F7` OQ-18 (answered in part).

## Reversal

None while `0.5.0` is unpublished. Once a package carries them, the ids are
fixed in it (`0001-F7` C-1).

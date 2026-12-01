---
title: "Decision 0004: the rules are SPEC3003 and SPEC3004 in schema 0.5.0"
description: "A constraint id declared twice is SPEC3003 and an open-question id declared twice is SPEC3004, both in the Identity group, and they enter schema 0.5.0, the one 0.minor step that carries 0101-F6, 0101-F7 and 0101-F8 together"
type: decision
---

# Decision 0004: the rules are SPEC3003 and SPEC3004 in schema 0.5.0

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F6` OQ-1 and OQ-4); recorded by spec-author

## The call

A constraint id declared twice is `SPEC3003`. An open-question id declared
twice is `SPEC3004`. Both enter schema `0.5.0`, the one `0.minor` step that
carries `0101-F6`, `0101-F7` and `0101-F8` together, and every later version.

## Why

Stated by the owner, by selecting the option "All in 0.5.0" for the schema
version and the option "Identity + Work items" for the rule ids, which named
`SPEC3003` for a constraint id declared twice and `SPEC3004` for an
open-question id declared twice.

The rest is the author's reading, not the owner's words:

- `3xxx` is the Identity group (ADR-0029); `SPEC3001` and `SPEC3002` are
  schema `0.4.0`'s, and `SPEC3003` and `SPEC3004` are free on `main`.
- A `0.minor` step may add a rule id (`0001-F7` C-11), so `0.5.0` can take
  both.

## Rejected

**`0101-F6` and `0101-F7` in `0.5.0`, with `0101-F8` an opt-in `0.4.x`
patch.** Not selected by the owner.

**All three Features opt-in, as one patch.** Not selected by the owner.

**All five new ids in the Identity group.** Not selected by the owner.

**Fewer ids: one `0101-F6` id for both tables.** Not selected by the owner.

## Affects

- `0101-F6` OQ-1 and OQ-4 (resolved); C-6, A-4, § 1, the description, § 5
  row 12 and the `.feature` Background (amended); B-012 and B-013 (Source).
- `0001-F7` OQ-18 (answered in part).
- `0101-F1` OQ-1 stays open; this Feature's ids no longer wait on it.

## Reversal

None while `0.5.0` is unpublished. Once a package carries it, the ids are
fixed in it (`0001-F7` C-1).

---
title: "Decision 0006: the rule is SPEC3005 in schema 0.5.0"
description: "A record number claimed twice is SPEC3005, one id for every record folder, in the Identity group, and the rule enters schema 0.5.0, the one 0.minor step that carries 0101-F6, 0101-F7 and 0101-F8 together"
type: decision
---

# Decision 0006: the rule is SPEC3005 in schema 0.5.0

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F7` OQ-1 and OQ-3); recorded by spec-author

## The call

A record number claimed twice is `SPEC3005`, one id for every record
folder. The rule enters schema `0.5.0`, the one `0.minor` step that carries
`0101-F6`, `0101-F7` and `0101-F8` together, and every later version.

## Why

Stated by the owner, by selecting the option "All in 0.5.0" for the schema
version and the option "Identity + Work items" for the rule ids, which named
`SPEC3005` for a shared record number, one id for all record folders.

The rest is the author's reading, not the owner's words: `3xxx` is the
Identity group (ADR-0029), and a `0.minor` step may add a rule id
(`0001-F7` C-11).

## Rejected

**`0101-F6` and `0101-F7` in `0.5.0`, with `0101-F8` an opt-in `0.4.x`
patch.** Not selected by the owner.

**All three Features opt-in, as one patch.** Not selected by the owner.

**All five new ids in the Identity group.** Not selected by the owner.

**Fewer ids: one `0101-F6` id for both of its tables.** Not selected by the
owner.

## Affects

- `0101-F7` OQ-1 and OQ-3 (resolved); C-11, A-4, § 1, the description and
  § 5 row 18; B-023 and B-024 (Source).
- `0001-F7` OQ-18 (answered in part).

## Reversal

None while `0.5.0` is unpublished. Once a package carries it, the id is
fixed in it (`0001-F7` C-1).

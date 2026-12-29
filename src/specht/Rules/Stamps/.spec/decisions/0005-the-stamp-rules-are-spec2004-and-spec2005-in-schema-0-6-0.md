---
title: "Decision 0005: the stamp rules are SPEC2004 and SPEC2005, in schema 0.6.0"
description: "The form rule is SPEC2004 and the section-owner rule SPEC2005, and both enter schema 0.6.0, the next version that can take a rule that reports without an opt-in key"
type: decision
---

# Decision 0005: the stamp rules are SPEC2004 and SPEC2005, in schema 0.6.0

**Date:** 2026-12-29
**Decided by:** the repository owner's instruction, "Cut the stamp rule into
0.12.0 in a nested session", said in answer to a proposal to settle the open
questions on their proposed defaults. `SPEC2005` and its version are
spec-author's, and the owner was not asked.

## The call

1. The form rule (B-001 to B-023, B-027) is `SPEC2004`, the next free id of the
   Structure group (OQ-1).
2. The section-owner rule (B-024 to B-026, B-028) is `SPEC2005`. It was
   `SPEC015`, a working name no published version carries (OQ-10).
3. Both enter schema `0.6.0` (OQ-2, OQ-10).
4. Two items, `0522` and `0523`, build them after `0520` cuts the version and
   `0521` collapses this repository's stamps.

## Outstanding

[ADR-0029](../../../../../../.spec/adr/0029-rule-ids-take-four-digits-in-schema-0-3-0-and-published-versions-keep-theirs.md)
gives `SPEC015` its four-digit id "on the owner's approval". The approval of
`SPEC2005` is not yet given. The owner gives it by merging the pull request that
carries this decision, or by saying so, and `0523` does not start before. On
spec-author's reading, `SPEC2004` rests on the owner's instruction, since OQ-1's
default proposed it.

## Why

- `SPEC2001` to `SPEC2003` are taken, and `0001-F3` A-5 already places the
  section-owner rule in Structure.
- Either rule can report on a tree that sets no new key, so it needs a `0.minor`
  (`0001-F7` C-11). `0.5.0` is published.
- The need is the owner's, 2026-12-29, on pull request #1103: "Isn't there a
  Specht error that should guard against `last written` being a dumping ground
  for history?!"

## Rejected

- `SPEC095`, OQ-1's first branch: item `0169` regrouped the ids first.
- Schema `0.4.0` for the section-owner rule, OQ-10's proposed default: `0.4.0`
  and `0.5.0` were published without it (`0001-F7` C-1).
- Schema `0.5.1`: it is a patch and takes opt-in additions alone.
- One id for both rules: decision 0004 keeps them apart.

## Affects

- B-016, B-024 to B-028; C-7, C-9, C-13; A-4; OQ-1, OQ-2, OQ-10; § 5 row 13.
- `0001-F3` B-035, A-5; `0001-F7` OQ-18, answered in part.
- Decisions 0003 and 0004, superseded in part.

## Reversal

None.

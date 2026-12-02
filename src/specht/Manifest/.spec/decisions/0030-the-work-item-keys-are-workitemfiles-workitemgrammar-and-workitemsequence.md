---
title: "Decision 0030: the work-item keys are workItemFiles, workItemGrammar and workItemSequence"
description: "The implementer's § 7 names for the three work-item values at schema 0.5.0 are ratified under A-3: workItemFiles, workItemGrammar and workItemSequence, each a top-level key"
type: decision
---

# Decision 0030: the work-item keys are workItemFiles, workItemGrammar and workItemSequence

**Date:** 2026-12-01
**Decided by:** spec-author, ratifying the implementer's § 7 proposal under A-3 (item `0470`); the repository owner was not asked

## The call

The three work-item values of B-107 are named:

- `workItemFiles`, an array of glob strings, the work-item file globs;
- `workItemGrammar`, a regular-expression string, the work-item id grammar;
- `workItemSequence`, a root-relative path string, the sequence file.

Each is a top-level manifest key, read from a pin at `0.5.0` or later.

## Why

The author's reading, not the owner's words. Top level is what `0101-F8`
OQ-5(a) and (c) and decision 0011 require: beside `taskFiles` and
`epicFiles`, and outside `identifiers`, so `0001-F4` B-004 is untouched.
`workItemFiles` follows the `<shape>Files` form of `taskFiles` and
`epicFiles`. The shared `workItem` prefix ties the three together in every
rejection B-108 and B-112 to B-115 name, and no existing key starts with it.

## Rejected

**A nested `workItems` object holding the three.** Weighed by spec-author. No top-level key is an
object grouping peers of this kind, and a rejection would name a path, not a
key.

## Affects

- § 7 `### The work-item values at schema 0.5.0`; B-106 to B-108, B-112 to
  B-116 and B-119 by the keys they name.

## Reversal

None.

---
title: "Decision 0026: a digits-only grammar is one of a fixed set of patterns"
description: "Only a known set of grammar spellings counts as a single run of digits beside a sequence path, and a sequence path that leaves the root is invalid as an absolute one is"
type: decision
---

# Decision 0026: a digits-only grammar is one of a fixed set of patterns

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering OQ-36 and the rest of OQ-35); recorded by spec-author

## The call

Only a known set of work-item id grammars counts as digits-only, such as
`\d+`, `[0-9]+`, `\d{4}` and `[0-9]{n}`, anchored or not. Any other
grammar beside a sequence path makes the manifest invalid.

A sequence path that leaves the repository root makes the manifest
invalid, exit `3`, as an absolute one does.

## Why

Stated by the owner, by selecting the options "Fixed digit patterns" and
"Invalid".

The exact set B-116 pins is the author's reading of the owner's examples:
`^` and `$` together or neither, and `n` a positive decimal integer.
Spellings the examples leave undecided are OQ-37.

## Rejected

**A declared grammar kind, `digits` or `pattern`.** Not selected by the
owner.

**Probing the grammar with sample ids.** Not selected by the owner.

**A sequence path that leaves the root is allowed.** Not selected by the
owner.

## Affects

- OQ-36 (resolved); OQ-35 (resolved); OQ-37 (raised).
- B-114 and B-115 (amended); B-116 (added).

## Reversal

None.

Note, 2026-12-01: the repository owner answered OQ-37 the same day, selecting "B-116 set only" (decision 0028), so the set B-116 pins, bare or with both anchors, is the owner's and no longer the author's reading. The sections above are unchanged.

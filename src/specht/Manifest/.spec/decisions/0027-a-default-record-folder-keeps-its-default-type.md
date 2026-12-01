---
title: "Decision 0027: a default record folder keeps its default type"
description: "A declared record folder list that names a default folder without a type keeps that folder's default record type; a stated type overrides it; only other folders must declare one"
type: decision
---

# Decision 0027: a default record folder keeps its default type

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, a follow-up to `0101-F7` OQ-10); recorded by spec-author

## The call

When a declared record folder list names a default folder, `decisions`,
`adr`, `lessons`, `.spec/adr` or `.spec/lessons`, without a type, it keeps
its default record type. A stated type overrides it. Only a non-default
folder must declare one.

## Why

Stated by the owner, by selecting the option "Default type implied".

## Rejected

**Every entry always states its type.** Not selected by the owner.

## Affects

- B-109 and B-110 (amended); B-117 and B-118 (added).
- `0101-F7` decision 0010.

## Reversal

None.

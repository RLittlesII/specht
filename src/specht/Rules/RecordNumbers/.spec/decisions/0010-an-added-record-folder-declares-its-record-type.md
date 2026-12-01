---
title: "Decision 0010: an added record folder declares its record type"
description: "Each record folder the manifest adds names its record type explicitly, and an entry without one makes the manifest invalid"
type: decision
---

# Decision 0010: an added record folder declares its record type

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F7` OQ-10); recorded by spec-author

## The call

Each record folder the manifest adds names its record type explicitly; an
entry without one makes the manifest invalid.

## Why

Stated by the owner, by selecting the option "Declared per folder".

## Rejected

**A default digits grammar.** Not selected by the owner.

## Affects

- `0101-F7` OQ-10 (resolved); B-021 and B-027 (Source).
- `0001-F5` B-103 (Source), B-109 and B-110 (added).

## Reversal

None.

Note, 2026-12-01: the repository owner then selected "Default type implied": a default folder named without a type keeps its default record type, a stated type overrides it, and only a non-default folder must declare one (`0001-F5` decision 0027). Not selected: every entry always states its type. The sections above are unchanged.

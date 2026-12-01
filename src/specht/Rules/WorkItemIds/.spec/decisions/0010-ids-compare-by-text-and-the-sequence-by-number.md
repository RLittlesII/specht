---
title: "Decision 0010: ids compare by text and the sequence by number"
description: "Two work-item ids are the same only when their text is, so 0003 and 003 are two ids; the sequence comparison stays by number and requires a single run of digits, epic ids included"
type: decision
---

# Decision 0010: ids compare by text and the sequence by number

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F8` OQ-6); recorded by spec-author

## The call

Two work-item ids are the same only when their text is the same: `0003`
and `003` are two ids. The sequence comparison stays by number, and
requires an id that is a single run of digits, an epic id as well.

## Why

Stated by the owner, by selecting the option "By text", whose wording kept
the sequence comparison by number and required a single run of digits,
epics too.

## Rejected

**By number.** Not selected by the owner.

## Affects

- `0101-F8` OQ-6 (resolved); C-5, A-5, § 5 row 18; B-009 (Source).

## Reversal

None.

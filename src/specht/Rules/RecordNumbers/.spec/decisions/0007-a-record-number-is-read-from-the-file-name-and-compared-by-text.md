---
title: "Decision 0007: a record number is read from the file name and compared by text"
description: "A record claims the number its file name opens with, and no title is read; two record numbers are the same only when their text is, so 0003 and 003 are two numbers"
type: decision
---

# Decision 0007: a record number is read from the file name and compared by text

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F7` OQ-4 and OQ-6); recorded by spec-author

## The call

A record's number is read from its file name alone; no record content is
read. Two record numbers are the same only when their text is the same, so
`0003` and `003` are two numbers.

## Why

Stated by the owner, by selecting the option "File name alone" and the
option "By text".

## Rejected

**The file name and the title.** Not selected by the owner.

**By number.** Not selected by the owner.

## Affects

- `0101-F7` OQ-4 and OQ-6 (resolved); C-2, C-7, § 5 rows 7 and 19; B-010
  and B-011 (Source).

## Reversal

None.

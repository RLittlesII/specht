---
title: "Decision 0028: only B-116's spellings count, and root record folders keep their default types"
description: "Exactly B-116's spellings count as a digits-only grammar beside a sequence path, every other spelling is invalid, and .spec/adr and .spec/lessons default to adr and lesson"
type: decision
---

# Decision 0028: only B-116's spellings count, and root record folders keep their default types

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering OQ-37 and confirming B-117's types for the repository-wide folders); recorded by spec-author

## The call

Exactly B-116's spellings count as digits-only: `\d+`, `[0-9]+`, `\d{n}` and
`[0-9]{n}`, bare or with both `^` and `$`. Every other spelling beside a
sequence path makes the manifest invalid.

`.spec/adr` defaults to the record type `adr`, and `.spec/lessons` to
`lesson`, as B-117 states.

## Why

Stated by the owner, by selecting the options "B-116 set only" and
"Confirm".

## Rejected

**Also range counts, `{m,n}` and `{n,}`, and the `\A` and `\z` anchors.**
Not selected by the owner.

**Repository-wide record folders must declare a type.** Not selected by the
owner.

## Affects

- OQ-37 (resolved); B-115 (amended); B-116 and B-117 (Source).
- Decision 0026.

## Reversal

None.

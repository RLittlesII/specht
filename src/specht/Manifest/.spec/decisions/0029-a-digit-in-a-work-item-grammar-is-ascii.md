---
title: "Decision 0029: a digit in a work-item grammar is ASCII"
description: "The check compiles a work-item id grammar so that \\d means [0-9]; an id under a \\d grammar holds only ASCII digits, and the sequence comparison stays a plain ASCII number"
type: decision
---

# Decision 0029: a digit in a work-item grammar is ASCII

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering OQ-37 part (i)); recorded by spec-author

## The call

The check compiles grammars so that `\d` means `[0-9]`. An id under a `\d`
grammar holds only ASCII digits, and the sequence comparison stays a plain
ASCII number.

## Why

Stated by the owner, by selecting the option "ASCII 0-9 only".

That B-119 states it for the work-item id grammar only is the author's
scope: the question was asked of the digits-only grammars beside a
sequence path. Whether the `ids` grammars of `0001-F19` compile the same
way was not asked.

## Rejected

**Any Unicode digit, keeping .NET's default `\d`.** Not selected by the
owner.

## Affects

- OQ-37 (resolved fully); B-119 (added).

## Reversal

None.

---
title: "Decision 0008: the record number grammar is the ids grammar for the folder's type"
description: "A record number is read through the manifest's ids record for the record type of its folder, so a minted id is judged as a number is and compared by text"
type: decision
---

# Decision 0008: the record number grammar is the ids grammar for the folder's type

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F7` OQ-9); recorded by spec-author

## The call

The record number grammar is the manifest `ids` record's grammar for the
record type of the folder: `decision`, `adr` or `lesson`. A minted id is a
record number, and minted ids compare as text.

## Why

Stated by the owner, by selecting the option "Use the ids grammar".

The rest is the author's reading, not the owner's words: this answers
OQ-8(c)'s question of which key carries the grammar, and the record number
grammar is no fourth record value of this Feature's own.

## Rejected

**Digits only.** Not selected by the owner.

## Affects

- `0101-F7` OQ-9 (resolved); OQ-8(c) (the grammar's key); B-026 and B-027
  (amended); C-6, C-13.

## Reversal

None.

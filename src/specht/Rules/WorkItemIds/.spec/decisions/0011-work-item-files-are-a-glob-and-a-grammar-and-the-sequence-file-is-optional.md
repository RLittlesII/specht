---
title: "Decision 0011: work-item files are a glob and a grammar, and the sequence file is optional"
description: "OQ-5's proposals (a), (c), (d) and (e) are accepted; the work-item glob and the id grammar are declared together, and the sequence file path is optional and enables only the sequence rule"
type: decision
---

# Decision 0011: work-item files are a glob and a grammar, and the sequence file is optional

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F8` OQ-5, and on a follow-up conflict the same day); recorded by spec-author

## The call

OQ-5's proposals are accepted:

- (a) Finding work-item files is a `0001-F6` delta, and a declared shape left
  out is not filled.
- (c) The work-item values sit outside every key a shipping manifest carries.
- (d) Narrowed: the work-item glob and the id grammar are required together;
  a manifest declaring one without the other is invalid.
- (e) As written.

The sequence file path is optional and enables only the sequence rule. Part
(b) falls away with the shared-id record (decision 0009).

## Why

Stated by the owner, by selecting the option "Accept", and on the follow-up
conflict between (d) and OQ-11(a), the option "Sequence path optional".

The rest is the author's reading, not the owner's words: (e) states a case
and proposes nothing, so accepting it decides no behaviour; it is OQ-15.

## Rejected

**All or nothing**: the glob, the grammar and the sequence path declared
together or not at all. Not selected by the owner.

## Affects

- `0101-F8` OQ-5 (resolved, (e) carried to OQ-15); A-2, § 5 row 16.
- `0001-F5` B-107 and B-108; `0001-F6` B-021 and B-022.

## Reversal

None.

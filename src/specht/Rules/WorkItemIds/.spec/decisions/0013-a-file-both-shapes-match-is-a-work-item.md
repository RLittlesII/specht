---
title: "Decision 0013: a file both shapes match is a work item"
description: "Where work-item files are declared, a file that both the child-item shape and a work-item glob match is read as a work item only, and the child-item reading skips it"
type: decision
---

# Decision 0013: a file both shapes match is a work item

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F8` OQ-15); recorded by spec-author

## The call

When a manifest declares work-item files, a file that both the child-item
shape and a work-item glob match is read as a work item only; the
child-item reading skips it.

## Why

Stated by the owner, by selecting the option "Work item wins".

## Rejected

**Child item wins.** Not selected by the owner.

**Both.** Not selected by the owner.

## Affects

- `0101-F8` OQ-15 (resolved); C-13 (Source).
- `0001-F6` B-021 (Source) and B-023 (added).

## Reversal

None.

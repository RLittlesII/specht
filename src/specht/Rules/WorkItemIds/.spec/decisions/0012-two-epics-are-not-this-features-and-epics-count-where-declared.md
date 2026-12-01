---
title: "Decision 0012: two epics are not this Feature's, and epics count where declared"
description: "OQ-10, OQ-11(a) and OQ-12 are accepted as proposed: two epics sharing an id is not this Feature's finding, the claimed-twice rule runs on the declared files, and epics count only where the epic grammar is declared"
type: decision
---

# Decision 0012: two epics are not this Feature's, and epics count where declared

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F8` OQ-10, OQ-11(a) and OQ-12); recorded by spec-author

## The call

- Two epic files sharing an id that no work item carries are not this
  Feature's finding.
- The claimed-twice rule runs on the declared work-item glob and grammar;
  the sequence rule runs only when a sequence file is named.
- Epics count wherever the manifest declares both the epic grammar and
  work-item files, the id read from the epic file's frontmatter; without an
  epic grammar no id is read from an epic file.

## Why

Stated by the owner, by selecting the option "Accept all".

## Rejected

**Epics always count.** Not selected by the owner.

## Affects

- `0101-F8` OQ-10, OQ-11 (a) and OQ-12 (resolved); A-6, C-15, § 5 row 13;
  the Sources of B-008, B-021, B-028 and B-033.

## Reversal

None.

---
title: "Decision 0017: this repository adopts the work-item id rules in a separate item"
description: "A-7 is amended to say adoption is a separate item, and item 0475 is cut to declare the work-item and sequence keys in this repository's manifest and name SPEC5005 and SPEC5006 in the delivery reference"
type: decision
---

# Decision 0017: this repository adopts the work-item id rules in a separate item

**Date:** 2026-12-03
**Decided by:** the repository owner (2026-12-03, answering review round 5's blocking finding on A-7); recorded by spec-author

## The call

The owner selected the option labelled "Cut an adoption item (Recommended)",
described as: "Amend A-7 to say adoption is a separate item, then cut that
item: declare the workItem and sequence keys in this repository's manifest so
SPEC5005/SPEC5006 check its own tree, and name the rules in
specht-conventions' delivery reference."

## Why

Stated by the owner, by selecting that option. The finding it answers: A-7
said this repository declares its own work-item files and sequence file in the
change that delivers these rules; items `0472` and `0473` delivered the rules,
`.specht/manifest.json` declares no work-item key, and item `0128` closed with
no item carrying the adoption (§ 12, round 5).

## Rejected

No other option is recorded as presented. Spec-author's reading, not the
owner's: leaving A-7 unamended would keep an assumption no record makes true.

## Affects

- `0101-F8` A-7 (amended in place) and § 10.
- `0101-F8` Tasks: item `0475` cut, under the repository-root `.issue/`.
- No claim, constraint or scenario: adoption by this repository is delivery,
  and C-12 with B-027 already leaves a repository that declares no keys
  unchecked.

## Reversal

None.

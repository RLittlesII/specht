---
title: "Decision 0005: the section roles and the withdrawn marker come from the manifest"
description: "One 0001-F5 delta adds the constraints and open-questions section roles once, default-filled, for every 0101 Feature that reads them, and a manifest marker role declares the withdrawn vocabulary"
type: decision
---

# Decision 0005: the section roles and the withdrawn marker come from the manifest

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F6` OQ-2 and OQ-6, and `0101-F2` OQ-1); recorded by spec-author

## The call

One `0001-F5` manifest delta adds a § 4 Constraints section role and a
§ 11 Open Questions section role, once and default-filled, for every
Feature of epic `0101` that reads those sections. This Feature declares
no role.

A row is marked withdrawn by a manifest `markers` role that declares the
withdrawn vocabulary, default-filled with `Withdrawn` and `Superseded`.

## Why

Stated by the owner, by selecting the option "0001-F5 delta" for the
section roles and the option "Manifest marker role" for the withdrawn
marker.

The rest is the author's reading, not the owner's words:

- `0001-F5` B-058 already declares `withdrawn` and `superseded` markers,
  default-filled with `Withdrawn` and `Superseded`; this Feature reads no
  marker (C-3), so the answer fixes only how B-005's scenario marks its
  row.

## Rejected

**This Feature owns the section roles.** Not selected by the owner.

**A Resolution or status word marks a row withdrawn.** Not selected by the
owner.

**A dated text prefix marks a row withdrawn.** Not selected by the owner.

## Affects

- `0101-F6` OQ-2 and OQ-6 (resolved); C-10, A-2, § 5 row 11 (amended);
  B-005 and its scenario (the marker role).
- `0101-F2` OQ-1 (answered in part).
- `0001-F5`: the two section roles (B-102).

## Reversal

None.

Note, 2026-12-01: the repository owner confirmed the reading above by selecting "Yes, reuse B-058": the role is `0001-F5` B-058's `withdrawn` and `superseded` markers, and no manifest key is added. Not selected: a new role. On a constraints or open-questions row the marker opens the text cell (`0101-F2` decision 0002). The sections above are unchanged.

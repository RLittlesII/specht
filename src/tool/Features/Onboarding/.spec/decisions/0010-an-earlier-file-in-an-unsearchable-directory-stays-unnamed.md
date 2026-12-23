---
title: "Decision 0010: an earlier file in an unsearchable directory stays, unnamed"
description: "When specht onboard exits 2 or 3 and the earlier file at --output is in a directory the caller may not search, no removal is tried, the file stays, and no line names it"
type: decision
---

# Decision 0010: an earlier file in an unsearchable directory stays, unnamed

**Date:** 2026-12-23
**Decided by:** the repository owner, selecting "Keep as built" for OQ-9 (2026-12-23); recorded by `spec-author`

## The call

Asked "Which reading do you choose for 0001-F15 OQ-9, an earlier file in an
unsearchable directory?", the owner selected "Keep as built", OQ-9's reading
(a): on a `specht onboard` request that exits `2` or `3` whose earlier file at
`--output` is in a directory the caller may not search, the command stays as
built, with a § 5 row stating the boundary. No removal is tried, the file
stays, and only the input failure is reported.

Spec-author's derivations, not owner calls:

1. **This decision and § 5 row 7 bound B-017.** B-017's text admits no
   exception, so it conflicts with this case; it is not reworded.
2. **B-020 and B-021 do not cover the case.** They state a removal the file
   system refuses, and here none is tried, as spec-reviewer round 5 ruled.

## Why

The owner gave no reason. OQ-9's recommendation, spec-author's: the same
caller cannot open the file at that path either, and a line naming the path
could name a file that does not exist, since the command cannot tell that one
is there.

## Rejected

The owner was shown two options. Not chosen:

- **"Name the path"**, OQ-9's reading (b): a second stderr line names the path
  as not removed whenever its directory cannot be searched.

## Affects

- `0001-F15` OQ-9, resolved; § 5 row 7, added. No claim, scenario, test or
  code changes.

## Reversal

None.

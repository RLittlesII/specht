---
title: "Decision 0004: from schema 0.5.0 the constraints and open questions are read by role"
description: "The owner's selection for OQ-8: under a pin at 0.5.0 or later the facts find the constraints and open-questions sections under the headings the constraints and openQuestions roles name, as they find the claims and sign-off sections; below 0.5.0 decision 0003's number rule holds"
type: decision
---

# Decision 0004: from schema 0.5.0 the constraints and open questions are read by role

**Date:** 2026-12-01
**Decided by:** the repository owner, 2026-12-01, asked in chat and
selecting "Read by role (Recommended)", relayed by the coordinating
session during item `0465`. The options' wording is the coordinating
session's; recorded by spec-author

## The call

1. Under a pin at schema `0.5.0` or later, the facts find the constraints
   section under the heading the `constraints` role names and the
   open-questions section under the heading the `openQuestions` role
   names, as they find `claims` and `signOff` (`0001-F5` B-102).

spec-author's reading, not the owner's words:

- Below `0.5.0` no role names either section (`0001-F5` B-072), so
  decision 0003's number rule holds there unchanged.
- The out-of-scope and lessons-and-deltas sections have no role at any
  pin, so decision 0003's number rule holds for them at every pin.
- The cases OQ-8 asked that this call does not reach - two entries with
  one number, and a role naming the numbered entry, for those sections -
  are OQ-9, on OQ-8's default.

## Why

spec-author's reading, not the owner's words:

- `0001-F5` B-102 defaults the two roles to `4. Constraints` and
  `11. Open Questions`. Decision 0003's reading, as built, passes over an
  entry a `roles` entry names, so under `0.5.0` it would give no
  constraints and no open questions, against B-006 and B-008.
- A section a role names is then read one way, whichever section it is.
- Decision 0003 § Reversal named this: a `0001-F5` delta that gives these
  sections `roles` entries supersedes its reading for them.

## Rejected

- **(a) `Listed` skips a title only when a role other than that
  section's own role names it.** Not selected. spec-author's reading of
  the cost: a renamed § 4 or § 11 would still have to carry its number,
  and the role a consumer sets would not be what the facts read.

## Affects

`0132-F2` B-016, C-7, OQ-8, OQ-9; § 5 row 11; the `@B-016` Outline "From
schema 0.5.0 the constraints and open questions are read under the
sections the manifest's roles name". § 6's `Listed` row and § 7's
paragraph on the names the manifest gives, which `implementer` brings
true in item `0465`; §§ 8 and 9's B-016 rows, which `test-writer` brings
true there. Decision 0003 holds below `0.5.0`, and for the out-of-scope
and lessons-and-deltas sections at every pin.

## Reversal

A schema version that drops the two roles returns those sections to
decision 0003's reading under it. The document's shape does not change
(C-3, C-5).

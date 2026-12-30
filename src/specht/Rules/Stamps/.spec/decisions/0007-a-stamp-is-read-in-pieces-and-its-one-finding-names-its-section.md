---
title: "Decision 0007: a stamp is read in pieces, and its one finding names its section"
description: "Outside its notes a stamp is divided at commas, semicolons and notes, a piece counts only when it is exactly a date or a role, and each finding is identified by its section title"
type: decision
---

# Decision 0007: a stamp is read in pieces, and its one finding names its section

**Date:** 2026-12-29
**Decided by:** the repository owner's instruction, "Cut the stamp rule into
0.12.0 in a nested session", for calls 1 to 4, which OQ-4, OQ-5, OQ-6 and OQ-8
proposed. Calls 5 and 6 are spec-author's: OQ-6(d) named no default, no question
asked how text is matched, and the owner was not asked.

## The call

1. A stamp is a comment that begins with the stamp text, over any number of
   lines, and its finding sits on the first. Its notes, nested or unclosed, are
   not read. What is left divides at each `,`, each `;` and each note, and a
   piece counts only when it is exactly a date or exactly a role (OQ-5).
2. A date is judged by its form and not by the calendar, so a placeholder is no
   date (OQ-4).
3. A stamp over on both counts gives one finding of the form rule. Occurrences
   are counted, not distinct values. `expected` is empty, and no stamp is
   proposed (OQ-6).
4. Stamps are judged in every Feature specification discovery finds, and in no
   other file (OQ-8).
5. A finding's identifier is the title of the `##` section the stamp sits in,
   for both rules (B-027, B-028).
6. The stamp text matches ordinally, letter case included, at the start of the
   comment's text after leading white space. A piece is trimmed of white space,
   and a role matches ordinally, as B-026 reads it for `SPEC2005`. `0101-F10`
   OQ-9(b) proposes the same for the stamp text.

## Why

- Text after a note that mentions a role is not a second entry. The owner
  declined it as a finding (decision 0001, Rejected).
- Two amendments on one day are still a history.
- Without an identifier, two stamp findings of one file differ by line alone,
  and an edit above them moves the line. The structure rules already identify a
  finding by its section title.

## Rejected

- Counting a role or a date wherever it occurs outside a note.
- One finding per count.
- Distinct values.
- Matching that ignores letter case: the two rules would read one stamp's role
  differently.
- No identifier, or the sub-heading's title: `owners` and the twelve sections
  are keyed by the `##` title.

## Affects

- B-001 to B-003, B-006, B-007, B-009, B-010, B-012, B-017, B-018, B-020, B-021,
  B-023, B-027, B-028; C-1 to C-6, C-11; OQ-4, OQ-5, OQ-6, OQ-8.

## Reversal

None.

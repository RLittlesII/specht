---
title: "Decision 0006: the stamp text, the roles and the date form are manifest values, and the roles are the consumer's"
description: "Schema 0.6.0 reads the stamp text, the list of roles and the date form from the manifest, each with a shipped default, and the role list is a consumer setting"
type: decision
---

# Decision 0006: the stamp text, the roles and the date form are manifest values, and the roles are the consumer's

**Date:** 2026-12-29
**Decided by:** the repository owner's instruction, "Cut the stamp rule into
0.12.0 in a nested session", for calls 1 to 3, which OQ-3 proposed. Calls 4 and
5 are spec-author's: no default was proposed, and the owner was not asked.

## The call

1. The stamp text is one manifest value, `last written by:` by default.
2. The roles are a manifest list, by default the ones the shipped template's
   stamps name: `spec-author`, `implementer`, `test-writer` and `spec-reviewer`.
   A name the list lacks is not counted.
3. The date form is one manifest value, by default the form frontmatter dates
   take.
4. The role list is a consumer setting with a shipped default, like `rules`. The
   comparison of this repository's manifest with the shipped copy leaves it out
   (`0001-F4` B-004).
5. A blank stamp text, an empty role list or a blank role, and a date form that
   does not compile are rejected.

## Why

- No rule carries a role, a marker or a date form as a literal (C-2).
- A repository has its own roles. This one has `benchmarker`, which the shipped
  template does not name.
- An empty value would silence a count with no level set to `off`.

## Rejected

- Any entry that is not a date counts as a role: it counts placeholders and
  stray text (OQ-3(b), OQ-4).
- A tool-owned role list: this repository's manifest could not name
  `benchmarker` and match the shipped copy.
- Reading the roles from `owners`: `owners` has no default and names no role for
  a section it leaves out, so the form rule would count none there.

## Affects

- C-1, C-2; OQ-3; § 5 rows 3, 4 and 12.
- `0001-F5` B-127 to B-133, C-13, A-10. Key names stay the `implementer`'s to
  propose there (`0001-F5` A-3).

## Reversal

None.

---
title: "Decision 0014: A record folder reached twice takes the repository-wide entry's type"
description: "A folder found both beside a specification under a record folder name and as a repository-wide record folder the manifest names, with different record types, is read once with the repository-wide entry's type; B-024 added"
type: decision
---

# Decision 0014: A record folder reached twice takes the repository-wide entry's type

**Date:** 2026-12-02
**Decided by:** the repository owner (2026-12-02), answering OQ-23 by selecting "Repository-wide entry" on a question card, relayed in session by the coordinating session; recorded by spec-author. The options' wording was the coordinating session's and the implementer's; only the selection is the owner's.

## The call

A folder that is both beside a discovered specification under a record
folder name and a repository-wide record folder the manifest names, whose
two entries declare different record types, is read once (B-018) with the
record type the repository-wide entry declares. B-024 states it.

Spec-author's readings, not stated by the owner:

1. The type is a claim of its own, B-024, and B-018 keeps its text: a claim
   carries one assertion, so "once" and "which type" are two claims with two
   tests.
2. Where the two entries declare the same type, B-024 says nothing new.

## Why

- B-018 said the folder is read once and not which type it carries, and the
  type picks the `ids` grammar item `0469` reads the folder's numbers through
  (`0101-F7` decision 0008). The implementer's design for item `0467` read
  it as the repository-wide entry's type and flagged the reading (§ 7,
  "The implementer's readings").
- The repository-wide entry names that exact path; the name beside a
  specification names every folder of that name.

## Rejected

The other options put to the owner, in the sessions' wording, each marked
Not selected:

- "Beside-specification name wins". Not selected.
- "Conflicting types make the manifest invalid (exit 3)". Not selected.

## Affects

- B-024, added, with its `@B-024` scenario and a `Missing` row in § 9.
- B-018: unchanged in text.
- OQ-23, raised and resolved in place.
- Item `0467`: B-024 joins its claims and criteria.
- § 7 "Design for item `0467`": its first reading now holds by B-024; the
  section is the implementer's to cite.

## Reversal

None.

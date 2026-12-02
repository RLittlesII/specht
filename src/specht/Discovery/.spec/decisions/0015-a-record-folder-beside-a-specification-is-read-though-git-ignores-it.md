---
title: "Decision 0015: A record folder beside a specification is read though git ignores it"
description: "In git mode discovery lists a record folder beside a discovered specification even when git ignores it, as the walk does; B-005 and C-1 amended to except it"
type: decision
---

# Decision 0015: A record folder beside a specification is read though git ignores it

**Date:** 2026-12-02
**Decided by:** the repository owner (2026-12-02), answering OQ-24 by selecting "Accept, amend B-005/C-1" on a question card, relayed in session by the coordinating session; recorded by spec-author. The options' wording was the coordinating session's and the implementer's; only the selection is the owner's.

## The call

Discovery reads a record folder by listing it, in both modes. In git mode a
record folder beside a discovered specification that git ignores is opened
and its files read. The design for item `0467` stands, and B-005 and C-1
are amended to except it.

- B-005: git mode never opens a directory git ignores but a record folder
  beside a discovered specification or a repository-wide record folder the
  manifest names (B-016, B-017).
- C-1: the git-ignore half gains the exception of a record folder beside a
  discovered specification. The exclusion half does not: an exclusion that
  names a record folder still holds (B-019).

Spec-author's readings, not stated by the owner:

1. B-005 excepts the repository-wide record folder too. C-1, amended
   2026-12-01 (`0101-F7` decision 0009), already excepts it from the
   git-ignore half, and the design reads it by the same listing; B-005 left
   unexcepted would contradict C-1.
2. B-006 and B-010 do not change. B-006 is the walk, where git ignores
   nothing, and B-010 is the manifest's exclusions, which a record folder
   beside a specification never escapes (B-019).

## Why

- The design for item `0467` (§ 7) lists a record folder in one known
  directory, as `Beside` lists a specification's items and companions in
  both modes, with no git call and no walk (C-2). Its third reading flagged
  that B-005 is then not met for such a folder.
- The read is the same in both modes, so C-3 holds for record folders on
  every tree.

## Rejected

The other options put to the owner, in the sessions' wording, each marked
Not selected:

- "List record folders by glob through the existing file listing (one more
  git call or walk per check; empty folders unseen)". Not selected.
- "Ask git which candidate folders are ignored (git check-ignore) in git
  mode (one extra git call)". Not selected.

## Affects

- B-005, amended, with a third `@B-005` scenario; its § 9 row reads
  `Partial` until that scenario is bound.
- C-1, amended.
- B-006, B-010 and C-3: unchanged.
- OQ-24, raised and resolved in place.
- Item `0467`: B-005 joins its claims and criteria.
- § 7 "Design for item `0467`": its third reading now holds by B-005 and
  C-1 as amended; the section is the implementer's to cite.

## Reversal

None.

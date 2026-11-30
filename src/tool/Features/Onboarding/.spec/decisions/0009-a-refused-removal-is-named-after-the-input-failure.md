---
title: "Decision 0009: a refused removal is named after the input failure"
description: "When specht onboard exits 2 or 3 and the file system refuses to remove an earlier file at --output, the input failure stands, a second stderr line names the path, and the file is left as it was"
type: decision
---

# Decision 0009: a refused removal is named after the input failure

**Date:** 2026-11-30
**Decided by:** the repository owner, selecting "(a) Input failure stands (Recommended)" for OQ-8 (2026-11-30); recorded by `spec-author`

## The call

The owner selected OQ-8's reading (a): on a `specht onboard` request that
exits `2` or `3` whose earlier file at `--output` the file system refuses to
remove, the input failure's reason and its exit `2` or `3` stand, a second
stderr line names the path that could not be removed, and the earlier file is
left as it was.

B-020 states the output and the exit code; B-021 states the file.

Spec-author's derivations, not owner calls:

1. **Two claims, not one.** The selection decides the output and what is left
   at the path, two things a test reads apart, so each is a claim of its own.
2. **Nothing on stdout.** B-008, B-011 and B-012 write nothing on stdout for
   the same input failures; a refused removal adds a stderr line and nothing
   else.
3. **The second line names the path and gives no cause.** B-010's line for a
   refused write names the path as not written and withholds the file
   system's message, which carries an absolute path (C-4, decision 0008).
   The line's exact text is the implementer's, in the form of B-010's.

## Why

The owner selected the recommended reading and gave no reason. OQ-8's
recommendation: the input failure is the first thing the caller must fix, as
B-013 reports the first failure; exit `4` is B-010's code for the report this
command writes, which an unrun request never writes; and the second line keeps
a stale file from being read as this run's report.

## Rejected

The owner was shown three options and selected the first. Not chosen:

- **"(b) Report as exit 4"**, shown as "Treat it like a refused write
  (B-010): a line naming the path on stderr, nothing on stdout, exit 4. The
  input failure's reason is not printed."
- **"(c) Input failure, silent"**, shown as "Its reason and exit 2/3 only;
  the earlier file is kept without mention."

## Affects

- `0001-F15` OQ-8, resolved; B-020 and B-021, added with their scenarios and
  § 9 rows; B-017, unchanged, holds whenever the removal succeeds.
- Item `0462`, cut to deliver B-020 and B-021; item `0384`, reopened, carries
  them.

## Reversal

None.

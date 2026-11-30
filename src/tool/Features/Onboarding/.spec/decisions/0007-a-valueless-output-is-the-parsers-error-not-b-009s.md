---
title: "Decision 0007: a valueless --output is the parser's error, not B-009's"
description: "specht onboard --output typed with no value is not B-009's absent --output; the command-line library's parse error stands, as for every other command"
type: decision
---

# Decision 0007: a valueless `--output` is the parser's error, not B-009's

**Date:** 2026-11-28
**Decided by:** the repository owner, answering "Do you accept reading (a) for OQ-7?" with "Accept (a)" (2026-11-28); recorded by `spec-author`

## The call

The owner accepted OQ-7's reading (a). The coordinator's summary, which the
owner answered, read: "this isn't B-009's case, and Spectre's parse error
stands, as it does for every other command. B-009's text names an absent
`--output`, not an empty one."

`specht onboard --output` typed with no value is not B-009's request without
`--output`. This Feature claims no output or exit code for it; § 5 row 6
records the boundary. B-009 is unchanged.

## Why

The owner accepted the reading and gave no reason. The reading's own: B-009's
text names an absent option, and a valueless option is the command-line
library's case for every command, not this Feature's.

## Rejected

Not chosen: OQ-7's reading (b), `--output` declared with an optional value so
the command prints B-009's usage line, which would show `--output [PATH]` in
help against decision 0002's `--output <path>`; and reading (c), every
command's parse failures mapped to exit `2` in the host, a `0001-F2` change.
The summary put to the owner named reading (a) only.

## Affects

- `0001-F15` OQ-7, resolved; § 5 row 6, added; item `0385`.

## Reversal

None.

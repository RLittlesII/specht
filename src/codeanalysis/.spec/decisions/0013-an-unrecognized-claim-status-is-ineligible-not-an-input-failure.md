---
title: "Decision 0013: An unrecognized claim status is ineligible, not an input failure"
description: "A claim or Feature lifecycle the analysis does not recognise makes its claims ineligible and leaves the snapshot available; codeAnalysis.records.claimStatuses maps a consumer's exact spellings"
type: decision
---

# Decision 0013: An unrecognized claim status is ineligible, not an input failure

**Date:** 2026-12-10
**Decided by:** Repository owner, four rulings on spike item 0455; claim and scenario texts, the `claimStatuses` rejections and their messages drafted by spec-author

## The call

The repository owner answered four questions on 2026-12-10, choosing these
options:

1. A bad row, "Per-claim, ineligible": the analysis snapshot stays available.
   A claim Status cell outside the recognised vocabulary is an explicit
   unrecognized state, ineligible under 0201-F1 B-020, so a binding to it
   reports SPCT0006 and no SPCT0001 is reported. An unknown Feature lifecycle
   is read the same way: its claims are ineligible (B-035, B-036).
2. The vocabulary, "codeAnalysis.records map": a new
   `codeAnalysis.records.claimStatuses` object, beside `claimStatusColumn`,
   maps a consumer's spelling to one of the lifecycle states `active`,
   `amended`, `withdrawn` and `superseded`. No schema-version change; the
   checker is unaffected (B-037).
3. Annotations, "Exact cell only": the whole trimmed cell must equal a known
   or mapped spelling, compared ordinally. An annotated cell such as
   `Active; see OQ-22` is an unrecognized state and follows ruling 1 (B-038).
4. The empty cell, "Omitted lifecycle": an empty Status cell is absent
   lifecycle, read under the pin's omission semantics (0201-F1 B-019), as for
   a table with no Status column (B-039).

The spec-author's design, not the owner's: a `claimStatuses` entry whose
spelling is empty or carries surrounding whitespace, repeats a built-in claim
status or a configured `withdrawn` or `superseded` marker, or whose state is
not one of the four, is a policy rejection reported as SPCT0001 naming the
field and its fault (B-040, under decision 0008 and C-4). A repeated spelling
would let two sources give one cell two meanings; a spelling with surrounding
whitespace could never equal a trimmed cell.

## Why

Outside report #651 point 5: one consumer Status cell outside the analyzer's
closed vocabulary made the whole snapshot unavailable, with the generic
SPCT0001 at the Feature file, and every other Feature's bindings lost
analysis. The checker puts no vocabulary on that cell, so a tree the checker
accepts failed the analyzer. 0201-F1 B-020 already reads an explicit unknown
state as resolved but ineligible; the record reader rejected the value first,
so B-020 was unreachable through consumer inputs.

The owner placed the map under `codeAnalysis` although
[ADR-0023](../../../../.spec/adr/0023-codeanalysis-is-the-only-csharp-specific-manifest-section.md)
reserves that section for settings with no meaning outside a C# compilation;
today only the analyzer reads a claim status vocabulary.

## Rejected

- "Per-claim plus row finding": ineligible, with an added finding on the row.
- "Keep snapshot failure": the current behaviour.
- "Extend top-level markers": more spellings under the top-level `markers`.
- "No mapping": only the built-in words and the configured markers.
- "First word": read the cell's first word.
- "Opt-in first word": read the first word only when a setting asks for it.
- "Unknown state", for the empty cell: an empty cell as an explicit
  unrecognized state, ineligible.

## Affects

0201-F6 B-035, B-036, B-037, B-038, B-039, B-040, § 5 row 8, § 7. 0201-F1
B-019 and B-020 are unchanged and now reachable through consumer inputs.

Not ruled, and unchanged: an unknown ADR lifecycle stays an input failure;
Feature lifecycle spellings take no mapping; native Gherkin claims carry no
Status cell, so `claimStatuses` does not apply to them.

## Reversal

None.

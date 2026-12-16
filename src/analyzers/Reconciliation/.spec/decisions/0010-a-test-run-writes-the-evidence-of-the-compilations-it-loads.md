---
title: "Decision 0010: A test run writes the evidence of the compilations it loads"
description: 'The owner selected "Test run writes it (Recommended)" and "Spec and cut items only (Recommended)"; in the recorder''s reading a compilation''s evidence is written by the test run that loads it, and item 0450 specifies and cuts items without implementing'
type: decision
---

# Decision 0010: A test run writes the evidence of the compilations it loads

**Date:** 2026-12-14
**Decided by:** Repository owner; recorded by spec-author

## The call

Two questions were put to the owner for item 0450 and relayed by the
coordinating session. The owner's record is the two question texts and the two
selected labels, quoted verbatim below. The option descriptions and their
costs were written by the coordinating delivery session when it asked; they
are not the owner's words, and the meaning given after each label is the
recorder's reading of that option.

1. Asked "Item 0450 (F5 reconciliation): today only test runners write
   evidence files, so a production project's `implements` evidence never
   reaches `specht evidence`. Which rule should hold?", the owner selected
   "Test run writes it (Recommended)". Recorder's reading: a compilation's
   evidence is written by the test run that loads it.
2. Asked "Should 0450 also implement?", the owner selected "Spec and cut items
   only (Recommended)". Recorder's reading: item 0450 delivers the
   reproductions, the agreed claims under 0201-F3 and this Feature, and the
   cut items, then closes; implementation lands in the cut items.

The rest of this record is the recorder's reading of those selections.

1. A supported test run writes, in its evidence folder, a compilation-only
   artifact for each other assembly in its output folder that carries a
   compilation export (0201-F3 B-040, B-041; 0201-F3 decision 0012).
2. `specht evidence` reads a current compilation-only artifact of a declared
   project and counts its eligible resolved `implements` bindings toward a
   required implementation link, never toward a test link, and adds no case or
   outcome from it (B-048 to B-052). An undeclared project's artifact supplies
   nothing (B-053), and none stands in for a required test artifact (B-054).
3. A production compilation that no supported test run has in its output
   folder has no artifact, so a required implementation link to it stays
   missing (B-037, unchanged; § 5 row 16).
4. Consumers supply the new artifacts as they supply the test artifact, as
   evidence paths; no option is added (§ 5 row 17).

## Why

Item 0450's reproduction (§ 10, 2026-12-14) found no path by which a
production project's `implements` evidence reaches `specht evidence`: the
runner integrations write only the test project's artifact. A test run already
has the referenced production assemblies in its output folder and already
writes evidence.

## Rejected

The costs below are the recorder's reading of the options as the coordinating
session described them, not the owner's words.

- The build writes every project's compilation-only artifact after Build, with
  no test run. Cost: a new MSBuild task assembly in the package reading
  metadata, loaded by both the .NET and .NET Framework MSBuild hosts, and a
  second artifact location for consumers to pass. The owner did not select it.
- Item 0450 implementing as well as specifying. Cost: one pull request
  carrying the agreement, two collectors, the exporter and the reconciler
  across 0201-F3 and this Feature, with no agreed claims to review it against
  first. The owner did not select it.

## Affects

0201-F5 B-048 to B-054, § 5 rows 15 to 17, § 10; 0201-F3 B-038 to B-045, § 5
rows 12 and 13, decision 0012, OQ-13; items 0450 and 0493 to 0497.

## Reversal

None.

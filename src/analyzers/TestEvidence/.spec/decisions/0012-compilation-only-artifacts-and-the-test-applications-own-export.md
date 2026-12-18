---
title: "Decision 0012: Compilation-only artifacts, and the test application's own export"
description: "A supported test run writes a compilation-only artifact for each other exported compilation in its output folder, in a discovery state of its own; the MTP collector writes only the test application's export and writes no test artifact when it has none"
type: decision
---

# Decision 0012: Compilation-only artifacts, and the test application's own export

**Date:** 2026-12-14
**Decided by:** The delivery of item 0450, on 0201-F5 decision 0010; recorded
by spec-author. Not an owner ruling.

## The call

1. A compilation-only artifact is the evidence envelope (§ 7) for a
   compilation other than the test application's. It carries that
   compilation's project, configuration, assembly with its repository-relative
   path, fingerprints, adapter, methods, bindings and inputs, with no cases,
   `results` absent, and a discovery state of its own that the readers accept
   and no test artifact records (B-041). The state's name, the format version
   it needs and the file name are the implementer's, in § 7, which now names
   them ("Compilation-only artifacts").
2. A supported test run, MTP or VSTest, writes one in the run's evidence
   folder, where the test application's artifact goes, for each assembly in
   its output folder whose compilation export is not the test application's
   (B-040).
3. The MTP collector reads only the test application's own export (B-042).
   When the test assembly carries none, it writes no artifact at the test
   project's artifact path, and that is the only artifact it skips: the
   compilation-only artifacts of point 2 are still written to the evidence
   folder (B-043). This placement is the delivery's call, made on the
   coordinating session's review finding of 2026-12-14, not the owner's.
4. The export carries the bindings of every symbol kind the binding analyzer
   reads: named types, methods, properties, fields and events (B-038, B-039).

## Why

Item 0450's reproduction (§ 10, 2026-12-14) found the production assembly's
export at the test project's artifact path, labelled with the production
assembly's identity, when the test assembly carried no export. The envelope's
project, configuration, fingerprint and input members come from the test
compilation's own export, so without one the collector cannot state a current
test artifact. Writing none is what B-037 already does when collection cannot
proceed, and it keeps B-004: `specht evidence` reports a declared test project
with no artifact as a missing compilation (0201-F5 B-022), not as complete
coverage. A compilation-only artifact takes its identities from its own
compilation's export, not the test application's, so it is still current
without a test export; skipping it would drop implementation evidence the run
holds.

A discovery state of its own keeps a compilation-only artifact from reading as
a test project that discovered nothing, which B-004 rules out.

## Rejected

- An artifact at the test project's path with discovery `unavailable` when the
  test assembly carries no export. Without the test compilation's export it
  can carry no current fingerprints, so it would always be stale.
- A compilation-only artifact with discovery `complete` and empty cases. It
  reads as a complete empty set.
- Writing no compilation-only artifact either when the test assembly carries
  no export. A required implementation link the run could have supplied would
  then report missing for a fault in the test project alone.

## Affects

0201-F3 B-038 to B-045, § 5 rows 12 and 13, § 7 (the implementer's); decision
0010 point 1 and ADR-0001, which format version 4 extends (ADR-0001 amendment
2026-12-17); 0201-F5 B-048 to B-054; items 0493, 0494 and 0495.

## Reversal

None.

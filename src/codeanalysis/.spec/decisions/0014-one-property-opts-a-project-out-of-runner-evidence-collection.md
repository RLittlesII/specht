---
title: "Decision 0014: One property opts a test project out of runner evidence collection"
description: "SpechtCollectTestEvidence, default true, set to false removes the package's MTP and VSTest runner integration; supplied evidence and analysis inputs are unaffected, and an opted-out project reads as one with no evidence collected"
type: decision
---

# Decision 0014: One property opts a test project out of runner evidence collection

**Date:** 2026-12-10
**Decided by:** The design pass for spike item 0456, except the four rulings below marked as the repository owner's; claim and scenario texts drafted by spec-author. The owner's recorded call on the item, 2026-11-25, is to adopt the outside-report reconciliation as local work, with implementation following its agreement.

## The call

- One MSBuild property, `SpechtCollectTestEvidence`, turns off the package's
  runner integration for both runners: for an MTP test application the
  builder hook and the runner references, and for a VSTest project the
  `specht` logger and the package's adapter path. The repository owner
  selected this, option "One property, both runners (Recommended)", in a
  structured question on 2026-12-10.
- The property defaults to `true`, so a project that does not set it keeps
  today's integration and the clean-checkout build, discovery and run
  sequence of `0201-F3` B-019 (B-060). A consumer sets `false` to opt out
  (B-061). The repository owner selected this, option
  "SpechtCollectTestEvidence, default true (Recommended)", in a structured
  question on 2026-12-10.
- An opted-out project gets no runner configuration (B-062) and so no
  artifact. Recognition stays provisional and `specht evidence` reports
  incomplete exactly as when no evidence was collected (`0201-F3` B-017,
  B-022); opting out never counts as coverage or as an exemption, and adds no
  diagnostic of its own (B-064, C-8). The repository owner selected this,
  option "No artifact, no new diagnostic (Recommended)", in a structured
  question on 2026-12-10.
- The two runner defects the spike reproduced are a bug of their own, cut
  beside the opt-out's delivery item into milestone `0.10.0`. The repository
  owner selected this, option "Cut a bug item into 0.10.0 (Recommended)", in a
  structured question on 2026-12-10.

The design pass decided the rest:

- Only `false` opts out, compared as MSBuild compares a property, without
  regard to letter case. Any other value, and no value, keeps collection on.
- The opt-out removes runner integration only. Supplied `SpechtTestEvidence`
  items, `SpechtAdditionalRecords` and every other analysis input still reach
  the analyzer (B-063, C-8): a consumer that opts out of collection may still
  supply evidence collected another way.
- Whether MTP registration should also require `SpechtRoot`, as VSTest
  registration does, is not decided here; OQ-6 asks it, proceeding on no
  change.

## Why

Outside report #651 point 8: the package registers its MTP builder hook and
runner references for every MTP test application, and its VSTest logger and
adapter path for every VSTest project under a root, with no switch. Only a
command-line `--logger`, `--settings` or `--test-adapter-path` bypasses the
VSTest integration, and only incidentally. A consumer whose run the collector
breaks therefore cannot keep the analyzer and drop the collector.

The spike's synthetic consumer, on the published 0.9.1-preview package, whose
targets are byte-identical to the source at `506d03fe`, showed what the
integration adds: for MTP, the hook, four runner assemblies referenced and
copied to the test output, and the runner configuration; for VSTest, the
logger and the adapter path, and the runner configuration after build. It
also reproduced two defects no consumer can avoid without an opt-out: a
net10.0 MTP run aborting because the collector cannot load the
`System.Text.Json` it needs, and a compile failure where the consumer's
resolved `Microsoft.Testing.Platform` is older than the collector's. With no
compiler export the MTP collector writes no artifact and the run succeeds, so
a project with no collector is already a state the evidence contract reads.

## Rejected

- A switch per runner: the owner selected one property for both.
- Opt-out by default, or a property named for disabling: collection stays on,
  preserving the clean-checkout sequence.
- A diagnostic, or a report entry, saying a project opted out: the owner
  selected none; the absence of evidence already reads as incomplete.
- Treating an opted-out project as covered or exempt: an exemption needs a
  reasoned `exemptions` entry (B-015).
- Removing supplied evidence or analysis inputs with the opt-out: those are
  analysis, not runner integration.
- Accepting `0`, `no` or `off` as opting out: one documented value is enough,
  and MSBuild's own comparison already ignores letter case.

## Affects

B-060, B-061, B-062, B-063, B-064, C-8, § 5 rows 12 to 15, § 7, OQ-6.

## Reversal

None.

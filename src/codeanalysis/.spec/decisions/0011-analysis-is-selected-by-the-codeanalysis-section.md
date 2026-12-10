---
title: "Decision 0011: Analysis is selected by the codeAnalysis section"
description: "An installed package without a codeAnalysis section reports SPCT0014 at information severity and no SPCT0001; without a manifest it stays inert behind the MSBuild warning"
type: decision
---

# Decision 0011: Analysis is selected by the codeAnalysis section

**Date:** 2026-12-10
**Status:** Accepted
**Decided by:** Repository owner, the three rulings below; claim drafts and the SPCT0014 contract drafted by spec-author. Spike item 0452, outside report #651 point 1.

## Context

The spike packed Specht.CodeAnalysis from `main` at `506d03fe` and installed it
with a private package reference into a project holding one class with an
ordinary `//` comment on its declaration surface:

| Consumer                                                   | What the build reported                                                                                                                                                                         |
| ---------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| No `.specht/manifest.json` above the project               | The targets' MSBuild warning that no manifest was found; `SPCT0001` with the generic text and no location; `SPCT0013` on the comment. Build failed.                                             |
| A manifest holding only `schemaVersion`, no `codeAnalysis` | `SPCT0001` at `.specht/manifest.json(1,1)` with the generic text, the reader's missing-mappings reason replaced as decision 0008 leaves it outside the policy reader; `SPCT0013`. Build failed. |
| A `codeAnalysis` section whose input is invalid            | `SPCT0001` at the manifest naming the fault; `SPCT0013`. Build failed.                                                                                                                          |

Item 0452's premise that no analyzer loads without a manifest is wrong. The
props condition the `Analyzer` item on `SpechtRoot`, but the package carries
its assemblies under `analyzers/dotnet/cs/`, which NuGet adds by convention,
so every analyzer loads and the input analyzer finds no configuration input.

In all three, analysis was unavailable, the binding analyzers and the
test-evidence exporter did nothing, and `SPCT0013` ran as 0201-F8 B-009 states.
Installation alone therefore failed every build: C-3 keeps installation and
policy apart, but nothing marked where selection begins.

## The call

The repository owner answered three structured questions on 2026-12-10.

- Asked how a supplied manifest with no `codeAnalysis` section behaves, the
  owner chose "Inert, Info notice (Recommended)".
- Asked how a project with no `.specht/manifest.json` above it behaves, the
  owner chose "Warning only, inert (Recommended)".
- Asked what marks a consumer as having selected analysis, so missing or
  invalid input becomes an `SPCT0001` error, the owner chose "codeAnalysis key
  present (Recommended)".

The option texts were drafted by the agent asking; only the chosen labels are
the owner's words. So:

1. **Selection is the `codeAnalysis` key in the supplied manifest.** Any value,
   empty or invalid included, selects analysis. Once selected, B-003 and B-017
   apply unchanged: a missing, invalid or incompatible input is `SPCT0001` and
   analysis is unavailable.
2. **A supplied manifest with no `codeAnalysis` key is not configured.** No
   `SPCT0001`, no binding diagnostic, no test-evidence export. One diagnostic,
   `SPCT0014`, reports it, once per compilation, at `.specht/manifest.json`.
   The snapshot holds a third state, not configured, distinct from available
   and unavailable, so absence is never read as clean coverage, and the
   separate `specht evidence` gate (0201-F5) still finds no current input.
3. **No manifest above the project is inert.** The targets' existing MSBuild
   warning is the one signal. No `SPCT0001`, no `SPCT0014`, no binding
   diagnostic, no test-evidence export.
4. **`SPCT0013` is unaffected in every case** (0201-F8 B-009, C-5).

The `SPCT0014` contract, drafted by spec-author:

| Field            | Value                                                                                       |
| ---------------- | ------------------------------------------------------------------------------------------- |
| Id               | `SPCT0014`                                                                                  |
| Title            | `Traceability analysis is not configured`                                                   |
| Category         | `Traceability`                                                                              |
| Default severity | Info, enabled by default                                                                    |
| Location         | `.specht/manifest.json`, once per compilation                                               |
| Message          | `Traceability analysis is not configured because the manifest has no codeAnalysis section.` |

The message holds no path beyond the location and no consumer value, in the
spirit of C-4.

### Draft claims

Drafts for the delivery item to adopt into § 3, with ids from the range
B-050 to B-059 reserved for it; not yet claims.

- Draft B-050: Given an installed package and a supplied manifest with no `codeAnalysis`
  section, this Feature reports SPCT0014 at information severity once at the
  manifest.
- Draft B-051: Given an installed package and a supplied manifest with no `codeAnalysis`
  section, this Feature reports no SPCT0001 and no binding diagnostic.
- Draft B-052: Given an installed package and a supplied manifest with no `codeAnalysis`
  section, this Feature writes no test-evidence export.
- Draft B-053: Given an installed package and no `.specht/manifest.json` above the project,
  this Feature reports no SPCT0001, no SPCT0014 and no binding diagnostic.
- Draft B-054: Given a supplied manifest whose `codeAnalysis` key is present, empty or
  invalid, this Feature treats analysis as selected and reports its input
  faults as SPCT0001.

Each draft with two outcomes is one assertion about the same state; the
delivery item splits any the test-writer cannot prove with one test.

## Constraints preserved

- **C-1.** `SPCT0014`'s diagnostic contract is agreed here, before delivery,
  and enters § 3, § 7 and the diagnostic registry in the delivery item before
  any code.
- **C-3.** Installation alone selects nothing; selection stays explicit, a key
  the consumer writes into its manifest. No enforcement scope is inferred.

## Consequences

- § 7's "Presence of the package in a selected project activates input
  validation" stays true; it needs the qualifier that a project is selected
  only through `codeAnalysis`.
- The delivery item, 0483, amends § 3 with new claims, § 5, § 7, the
  `.feature`, `src/codeanalysis/docs/SPCT0014.md` and the registry in
  `src/codeanalysis/docs/README.md`.
- Nothing in 0201-F8 changes.
- Decision 0008's boundary stands: other input failures keep the generic text.

## Rejected

The options the owner did not choose:

- Without `codeAnalysis`: "Keep SPCT0001 error", with a message naming the
  absent section, which still fails every build on installation; and "Inert
  and silent", with no diagnostic at all, which leaves an installed package's
  idleness invisible.
- Without a manifest: "Warning plus Info notice", adding the same
  not-configured diagnostic beside the MSBuild warning, which repeats one
  signal in two places; and "Keep SPCT0001 error", with a message saying no
  manifest was found, which makes installation alone a failure.
- For selection: "Nonempty projects list", selecting analysis only when
  `codeAnalysis.projects` names at least one project. An empty or projectless
  section would read as not configured, so a started but incomplete selection
  would report `SPCT0014` instead of `SPCT0001`, and it overlaps item 0457's
  project-selection question.

## Affects

B-003, B-017, C-1, C-3, § 5, § 7, item 0483.

## Reversal

None.

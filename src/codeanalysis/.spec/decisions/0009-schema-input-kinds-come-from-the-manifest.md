---
title: "Decision 0009: Schema input kinds come from the manifest, and explicit metadata wins"
description: "The package delivers schema files with an unqualified kind; the analyzer takes each one's kind from frontmatterSchemas, under an explicit schema:<kind> and over the file name"
type: decision
---

# Decision 0009: Schema input kinds come from the manifest, and explicit metadata wins

**Date:** 2026-12-09
**Decided by:** The design pass for item 0453, except the three rulings below marked as the repository owner's; claim and scenario texts drafted by spec-author. The owner's recorded call on the item, 2026-11-25, is to adopt the outside-report reconciliation as local work, with implementation following its agreement.

## The call

- The package stops deriving a schema's kind from its file name. It delivers
  each `.specht/schema/**/*.json` file with the unqualified input kind
  `schema` and its root-relative path.
- The analyzer gives an unqualified `schema` input at
  `.specht/schema/frontmatter/<name>` every kind whose `frontmatterSchemas`
  value in the supplied manifest is `<name>` (B-030).
- A `schema` input no `frontmatterSchemas` entry names takes the kind its file
  name gives: the name less `.schema.json`, or less `.json` (B-033).
- Precedence, highest first: an explicit `schema:<kind>` input kind (an
  `AdditionalFiles Update` in the project, or a `SpechtAdditionalRecords`
  item), then the manifest's `frontmatterSchemas`, then the file name. A
  lower source never supplies a kind a higher one already supplies (B-031,
  B-032). Two inputs that one source gives the same kind remain a duplicated
  input.
- A kind the manifest names is supplied only by the file it names or by an
  explicit `schema:<kind>`. When neither is delivered, the kind's schema is a
  missing input, reported as SPCT0001 with analysis unavailable; no
  default-named file stands in for it (B-034). The repository owner selected
  this, option "Fail with SPCT0001", in a structured question on 2026-12-09,
  resolving OQ-3.
- That failure applies only to a kind the analysis validates against: today
  `feature`, and `adr` or `configuration` when a manifest names one. A named
  `task` or `epic` file that is not delivered is no failure, because the
  analysis never reads those kinds. The repository owner selected this,
  option "Only kinds analysis reads", in a structured question on 2026-12-09.
- The schema is read in place from the consumer's file: no copy, no embedded
  substitute, no fetch (C-5).

The analyzer reads `frontmatterSchemas` at the manifest's top level, where the
checker reads it
([ADR-0023](../../../../.spec/adr/0023-codeanalysis-is-the-only-csharp-specific-manifest-section.md)),
not through `codeAnalysis.mappings`. The repository owner selected this,
option "Top-level key", in a structured question on 2026-12-09.

## Why

Outside report #651 point 3: a consumer whose manifest names a nondefault
Feature schema file got the kind `schema:` plus that file's name, the analyzer
found no Feature schema, and analysis was unavailable until the consumer set
the kind by hand. The checker already honours `frontmatterSchemas`; the
analyzer ignoring it is two readings of one key.

The explicit kind wins so that the documented workaround, and any consumer that
set a kind on purpose, keeps its verdict. The file name stays as the last
source because the analyzer has no shipped defaults (§ 7): with no
`frontmatterSchemas` key, a default-named file and the configuration and ADR
schemas still need a kind.

## Rejected

- Reading the manifest in MSBuild evaluation, in `Specht.CodeAnalysis.props`,
  and writing the mapped kind there: it adds a second JSON reader in a
  property function and moves an input rule out of the tested analyzer.
- The manifest overriding an explicit kind: it would change the verdict of a
  consumer using the workaround.
- Dropping the file-name fallback: without shipped defaults, a manifest with no
  `frontmatterSchemas` key would lose its Feature schema.
- Reading `frontmatterSchemas` through a `codeAnalysis.mappings` entry: the
  owner selected the top-level key.
- Falling back to a default-named file when the file the manifest names is not
  delivered: the owner selected the SPCT0001 failure.
- Failing for every kind the manifest names, `task` and `epic` included: the
  owner limited the failure to kinds the analysis reads.
- Filling `frontmatterSchemas` from the pinned version's defaults in the
  analyzer: § 7 substitutes no shipped defaults for supplied inputs.

## Affects

B-030, B-031, B-032, B-033, B-034, C-5, § 5 rows 6 and 7, § 7, OQ-3.

## Reversal

None.

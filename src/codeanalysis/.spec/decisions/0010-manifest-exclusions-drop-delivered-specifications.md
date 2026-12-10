---
title: "Decision 0010: Manifest exclusions drop delivered specifications, and SpechtInputExclude is kept"
description: "The analyzer reads the manifest's top-level exclusions and drops delivered feature inputs under an excluded directory, however delivered; the props keep an earlier SpechtInputExclude and apply it to schema files"
type: decision
---

# Decision 0010: Manifest exclusions drop delivered specifications, and SpechtInputExclude is kept

**Date:** 2026-12-10
**Decided by:** The design pass for item 0454, except the four rulings below marked as the repository owner's; claim and scenario texts drafted by spec-author. The owner's recorded call on the item, 2026-11-25, is to adopt the outside-report reconciliation as local work, with implementation following its agreement.

## The call

- The analyzer reads the supplied manifest's top-level `exclusions`, a key the
  checker owns
  ([ADR-0023](../../../../.spec/adr/0023-codeanalysis-is-the-only-csharp-specific-manifest-section.md)),
  and drops a delivered input under an excluded directory. An entry has
  discovery's two forms (`0001-F6` B-002, its decision 0003): no `/` names
  every directory of that name at any depth (B-041); a leading `/` names one
  root-relative directory (B-042). The repository owner selected this, option
  "Analyzer filters inputs (Recommended)", in a structured question on
  2026-12-10.
- Only `feature` inputs are dropped. ADR and scenario inputs stay as delivered
  (B-044, C-7), and `0201-F5` § 5 row 11, no manifest exclusion on the native
  claim catalogue, stands. The repository owner selected this, option
  "Specifications only (Recommended)", in a structured question on 2026-12-10.
- A `feature` input under an excluded directory is dropped however it is
  delivered: the default globs, a `SpechtAdditionalRecords` item or an
  `AdditionalFiles Update`. No new metadata overrides it (B-043). The
  repository owner selected this, option "Exclusion wins (Recommended)", in a
  structured question on 2026-12-10.
- A manifest with no `exclusions` key drops nothing beyond what
  `SpechtInputExclude` omits; the analyzer fills no shipped defaults (B-048).
  The checker fills its shipped defaults there, so a specification they skip,
  such as a root `.spec/README.md`, still gets an analyzer verdict; that gap is
  open, and item 0487 settles it. The repository owner selected this, option
  "Record gap, cut follow-up (Recommended)", in a structured question on
  2026-12-10.
- An `exclusions` value that is not an array of strings, or an entry with a
  `/` inside and no leading `/`, is SPCT0001 on `.specht/manifest.json` with
  analysis unavailable (B-047).
- A Feature whose specification is dropped is a missing input, SPCT0001
  (B-049): the existing missing selected Feature input when the `codeAnalysis`
  policy selects it, and a failure at the record path when a native Gherkin
  claim file set names it as its `record`. The claim file set outcome is the
  design pass's, read as following from "Exclusion wins (Recommended)".
- `Specht.CodeAnalysis.props` keeps a `SpechtInputExclude` value set before
  its import and appends the generated and tool folder defaults to it (B-045).
  The schema `AdditionalFiles` item carries `Exclude="$(SpechtInputExclude)"`
  (B-046).
- The checker's discovery contract is unchanged (C-7).

## Why

Outside report #651 point 4: a specification the consumer's manifest excludes
is never read by the checker, but the package still delivered it and the
analyzer analysed it, so one manifest gave two verdicts. The default
`SpechtInputExclude` omits generated and tool folders only; it carried no
consumer exclusion and none of the checker's shipped defaults, and a consumer
setting it before the import lost the value. This decision removes the two
verdicts for a manifest that declares `exclusions`; for a manifest without the
key the checker's shipped defaults still have no analyzer counterpart (item
0487).

Reading the key in the analyzer keeps one input rule in tested code and one
grammar, discovery's. Appending rather than replacing keeps the defaults, so a
consumer adding an exclusion never re-admits build output.

## Rejected

- Translating `exclusions` into MSBuild globs in the props: a second JSON
  reader in property functions, and an input rule outside the tested analyzer.
- Dropping scenario and ADR inputs too: the owner limited the exclusion to
  specifications.
- Letting an explicit delivery or new metadata override the exclusion: the
  owner selected the exclusion winning.
- Filling `exclusions` from the pinned version's defaults in the analyzer: § 7
  substitutes no shipped defaults for supplied inputs.
- Keeping an earlier `SpechtInputExclude` in place of the defaults: a consumer
  value would drop the build-output exclusions.
- Reading `.gitignore`: discovery asks git, but the analyzer has no process to
  run, and two exclusion sources are enough.

## Not decided here

The edge entries `0001-F6` OQ-19 lists, such as `/` alone or a trailing `/`,
are open in discovery; this decision gives them no reading of its own.

## Affects

B-041, B-042, B-043, B-044, B-045, B-046, B-047, B-048, B-049, C-7, § 5 rows
9 to 11, § 7, OQ-5, item 0487.

## Reversal

None.

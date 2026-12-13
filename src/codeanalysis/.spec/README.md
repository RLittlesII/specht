---
title: "Specification: Consumer analysis adoption"
description: "Apply binding enforcement consistently to an explicitly selected consumer scope."
type: feature
id: "F6"
epic: "0201"
spec_status: draft
status: ready-for-architecture
priority: med
value: 0
risk: 0
rank: 0
scored_by: null
scored_on: null
domain: "Code traceability"
author: "spec-author"
milestone: null
children: []
depends_on: ["F1", "F2", "F3", "F5"]
blocks: ["F7"]
spikes: []
created: "2026-10-17"
updated: "2026-12-10"
github_issue: null
synced_at: null
---

# Specification: Consumer analysis adoption

## 1. Business Goal

<!-- last written by: spec-author, 2026-10-17 -->

Apply binding enforcement consistently to an explicitly selected consumer scope. This draft decomposes the owner-selected model; unresolved public contracts block implementation, not the recorded adoption decision.

## 2. User Needs

<!-- last written by: spec-author, 2026-10-17 -->

| #   | Persona             | Need                                                                             | Pain Point Today                                                 |
| --- | ------------------- | -------------------------------------------------------------------------------- | ---------------------------------------------------------------- |
| 1   | Consumer maintainer | Apply binding enforcement consistently to an explicitly selected consumer scope. | References and test names can drift without an inspectable link. |

### Assumptions

| ID  | Assumption                                                                                                                                                                                                                             |
| --- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| A-1 | Originally, area folders were assumed not to select project boundaries. RESOLVED, 2026-10-17: owner review adopts the Analyzers, CodeFixes and deployment CodeAnalysis project homes (ADR-0016); implementation internals remain open. |

## 3. Acceptance Criteria

<!-- last written by: spec-author, 2026-12-10 (B-060 to B-064 added, item 0456, decision 0014); spec-author, 2026-12-10 (B-035 to B-040 added, item 0455, decision 0013); spec-author, 2026-12-10 (B-070 to B-075 added, item 0457, decision 0012); spec-author, 2026-12-09 (B-030 to B-034 added, item 0453, decision 0009); spec-author, 2026-11-11 (B-028 and B-029 added, item 0434, decision 0008); spec-author, 2026-11-01 (B-020 amended, `0055-F6` decision 0009) -->

| ID    | Claim                                                                                                                                                                                                                                                                                                                                       | Source                                       | Status  |
| ----- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------- | ------- |
| B-001 | Given a consumer selecting a subset of projects and declarations for enforcement, this Feature ensures only that selected scope is required to carry bindings and the scope is visible in evidence.                                                                                                                                         | Epic 0201; decision 0001 in 0201-F1          | Active  |
| B-002 | Given the same valid pinned configuration and specification inputs supplied in editor and build, this Feature ensures the same binding yields the same resolution verdict.                                                                                                                                                                  | Epic 0201; decision 0001 in 0201-F1          | Active  |
| B-003 | Given a selected analysis scope with missing or invalid manifest or specification inputs, this Feature ensures analysis reports the input failure rather than silently reporting clean coverage.                                                                                                                                            | Epic 0201; decision 0001 in 0201-F1          | Active  |
| B-004 | Given a consumer selecting xUnit and Playwright .NET analysis without the scenario bridge, this Feature ensures adoption requires no Reqnroll installation.                                                                                                                                                                                 | Epic 0201; decision 0001 in 0201-F1          | Active  |
| B-005 | Given a binding defect or missing required binding within the selected enforcement scope with no severity override, this Feature reports it as a warning under decision 0001.                                                                                                                                                               | Decision 0001                                | Active  |
| B-006 | Given duplicate valid relationships with no severity override, this Feature reports the duplicate diagnostic as information.                                                                                                                                                                                                                | Decision 0001                                | Active  |
| B-007 | Given a consumer severity override for one rule, this Feature applies the selected severity to that rule, including promotion to error.                                                                                                                                                                                                     | Decision 0001                                | Active  |
| B-008 | Given a consumer using standard Roslyn diagnostic controls, this Feature honors analyzer configuration, pragma and SuppressMessage suppression without a custom suppression protocol.                                                                                                                                                       | Decision 0002                                | Active  |
| B-009 | Given an invalid binding whose diagnostic is suppressed, this Feature keeps that binding invalid for evidence purposes.                                                                                                                                                                                                                     | Decision 0002                                | Active  |
| B-010 | Given a missing required evidence link whose diagnostic is suppressed, this Feature does not treat that link as satisfied.                                                                                                                                                                                                                  | Decision 0002                                | Active  |
| B-011 | Given a suppressed diagnostic, this Feature leaves the declared analysis scope unchanged.                                                                                                                                                                                                                                                   | Decision 0002                                | Active  |
| B-012 | Given an explicit binding in an analyzed project, this Feature validates it even when its declaration is outside the scope requiring authored bindings.                                                                                                                                                                                     | 0201-F6 decision 0003                        | Active  |
| B-013 | Given generated code, this Feature does not require authored bindings on that code.                                                                                                                                                                                                                                                         | 0201-F6 decision 0003                        | Active  |
| B-014 | Given shared infrastructure, this Feature requires authored method bindings only when its consumer explicitly selects that infrastructure for enforcement.                                                                                                                                                                                  | 0201-F6 decision 0003                        | Amended |
| B-015 | Given a requested coverage exemption without an explicit reason, this Feature rejects that exemption.                                                                                                                                                                                                                                       | 0201-F6 decision 0003                        | Active  |
| B-016 | Given enabled analysis, this Feature reads the consumer's actual selected manifest, specification, ADR and configured schema contents supplied through Roslyn AdditionalFiles by build integration.                                                                                                                                         | 0201-F6 decision 0004                        | Active  |
| B-017 | Given enabled analysis with missing, invalid or incompatible required inputs and no severity override, this Feature reports error diagnostics and marks analysis unavailable or incomplete.                                                                                                                                                 | 0201-F6 decision 0004                        | Active  |
| B-018 | Given changed source, specification or configuration inputs, this Feature invalidates the affected analysis verdicts.                                                                                                                                                                                                                       | 0201-F6 decision 0004                        | Active  |
| B-019 | Given a private PackageReference to Specht.CodeAnalysis, this Feature deploys analyzers, code fixes and build integration without an application runtime dependency.                                                                                                                                                                        | Decision 0005                                | Active  |
| B-020 | Given a repository release, this Feature packs and publishes Specht.CodeAnalysis alongside specht.tool at the repository release version. Amended 2026-11-01 (`0055-F6` decision 0009): was "and attaches both packages to the GitHub Release"; the Release carries no package.                                                             | Decision 0005; `0055-F6` decision 0009       | Amended |
| B-021 | Given installed package versions, this Feature determines interoperability through schema/evidence contract versions rather than exact package-version equality.                                                                                                                                                                            | Decision 0005                                | Active  |
| B-022 | Given supplied consumer analysis policy, this Feature reads selected scopes, required links, exemptions and record discovery using the consumer's existing schemas and ID grammars.                                                                                                                                                         | Decision 0005                                | Amended |
| B-023 | Given build integration, this Feature uses MSBuild repository-root selection and input delivery while standard Roslyn configuration owns severity and suppression.                                                                                                                                                                          | Decision 0005                                | Active  |
| B-024 | Given consumer-supplied schemas and their version, this Feature consumes those inputs without requiring Specht-owned schemas, a schema upgrade or changes to the consumer's pin.                                                                                                                                                            | Decision 0005                                | Amended |
| B-025 | Given a consumer declaring a test evidence file through the `SpechtTestEvidence` MSBuild item, this Feature makes that evidence available to the analyzer's test-method recognition.                                                                                                                                                        | Item 0257; lesson 0001                       | Active  |
| B-026 | Given a selected test project under `codeAnalysis`, this Feature reads its required-case scope as a Gherkin tag expression over case categories (Reqnroll scenario tags mapped to `Category` traits, or xUnit `Trait("Category", ...)` values), and uses all cases when none is declared.                                                   | Consumer request #256; 0201-F3 decision 0002 | Active  |
| B-027 | Given a consumer keeping Gherkin scenarios in a central `.spec/features` tree, this Feature delivers those `.feature` files as scenario inputs by default.                                                                                                                                                                                  | Owner decision 2026-10-23; decision 0007     | Active  |
| B-028 | Given a `codeAnalysis.enforcement` entry with no `exclude`, this Feature reads that entry as excluding no source.                                                                                                                                                                                                                           | Item 0434; decision 0008                     | Active  |
| B-029 | Given supplied analysis policy that projects through its mappings but holds a field value the analysis does not accept, this Feature reports SPCT0001 with a message naming that field and its fault in place of the generic input-failure text.                                                                                            | Item 0434; decision 0008                     | Active  |
| B-030 | Given a supplied manifest whose `frontmatterSchemas` names a nondefault file for a frontmatter kind, this Feature validates that kind's records against that delivered file with no input kind set by the consumer.                                                                                                                         | Item 0453; decision 0009                     | Active  |
| B-031 | Given a schema input whose metadata sets an explicit `schema:<kind>` input kind, this Feature uses that input as the schema for its kind over any input the manifest or a file name assigns the same kind.                                                                                                                                  | Item 0453; decision 0009                     | Active  |
| B-032 | Given a schema input whose file name gives a kind the manifest's `frontmatterSchemas` assigns to another file, this Feature does not use that input as the kind's schema.                                                                                                                                                                   | Item 0453; decision 0009                     | Active  |
| B-033 | Given a schema input that no `frontmatterSchemas` entry names and no metadata gives an explicit kind, this Feature reads it as the kind its file name gives, less `.schema.json` or `.json`, when no `frontmatterSchemas` entry names that kind.                                                                                            | Item 0453; decision 0009                     | Active  |
| B-034 | Given a manifest whose `frontmatterSchemas` names a file for a kind the analysis validates against, that file is not delivered and no explicit `schema:<kind>` input supplies that kind, this Feature reports SPCT0001 for that kind's missing schema.                                                                                      | Item 0453; decision 0009                     | Active  |
| B-035 | Given a supplied claims table whose Status cell for a claim is neither a built-in claim status, a configured `withdrawn` or `superseded` marker nor a `records.claimStatuses` spelling, this Feature reads that claim's lifecycle as an explicit unrecognized state, ineligible under 0201-F1 B-020, instead of reporting an input failure. | Item 0455; decision 0013                     | Active  |
| B-036 | Given a supplied Feature whose lifecycle value is neither a built-in Feature lifecycle nor a configured `approved` or `superseded` marker, this Feature reads that Feature's claims, from a claims table or from native Gherkin claim files, as ineligible under 0201-F1 B-020 instead of reporting an input failure.                       | Item 0455; decision 0013                     | Active  |
| B-037 | Given a `codeAnalysis.records.claimStatuses` entry mapping a consumer spelling to `active`, `amended`, `withdrawn` or `superseded`, this Feature reads a claim Status cell equal to that spelling as that lifecycle state.                                                                                                                  | Item 0455; decision 0013                     | Active  |
| B-038 | Given a claim Status cell holding a built-in, configured or mapped spelling together with other text, this Feature compares the whole trimmed cell ordinally and reads it as an unrecognized state under B-035.                                                                                                                             | Item 0455; decision 0013                     | Active  |
| B-039 | Given a claims table row whose Status cell is empty, this Feature reads that claim's lifecycle as omitted, under the pinned omission semantics of 0201-F1 B-019, as for a table with no Status column.                                                                                                                                      | Item 0455; decision 0013                     | Active  |
| B-040 | Given a `records.claimStatuses` entry whose spelling is empty or carries surrounding whitespace, repeats a built-in claim status or a configured `withdrawn` or `superseded` marker, or whose state is not one of the four lifecycle states, this Feature reports SPCT0001 with a message naming that field and its fault.                  | Item 0455; decision 0013                     | Active  |
| B-060 | Given a test project that does not set `SpechtCollectTestEvidence`, this Feature integrates evidence collection with the project's MTP or VSTest runner as `0201-F3` § 7 describes.                                                                                                                                                         | Item 0456; decision 0014                     | Active  |
| B-061 | Given a test project that sets `SpechtCollectTestEvidence` to `false`, this Feature registers no Specht evidence collector with the project's runner, MTP or VSTest.                                                                                                                                                                        | Item 0456; decision 0014                     | Active  |
| B-062 | Given a test project that sets `SpechtCollectTestEvidence` to `false`, this Feature writes no runner configuration for that project.                                                                                                                                                                                                        | Item 0456; decision 0014                     | Active  |
| B-063 | Given a test project that sets `SpechtCollectTestEvidence` to `false`, this Feature still delivers its supplied `SpechtTestEvidence` items and every other analysis input to the analyzer.                                                                                                                                                  | Item 0456; decision 0014                     | Active  |
| B-064 | Given a test project that sets `SpechtCollectTestEvidence` to `false` and supplies no evidence, this Feature gives the same recognition and reconciliation verdicts as for a project with no evidence collected (`0201-F3` B-017, B-022).                                                                                                   | Item 0456; decision 0014                     | Active  |
| B-070 | Given valid supplied analysis policy and a compilation whose project path and target framework match no declared `projects` entry, this Feature reports the unselected-compilation diagnostic once for that compilation, naming its project path and target framework.                                                                      | Item 0457; decision 0012                     | Active  |
| B-071 | Given the unselected-compilation diagnostic with no severity override, this Feature reports it at information severity.                                                                                                                                                                                                                     | Item 0457; decision 0012                     | Active  |
| B-072 | Given a declared project compiled for a target framework its `projects` entry does not list, this Feature treats that compilation as unselected.                                                                                                                                                                                            | Item 0457; decision 0012                     | Active  |
| B-073 | Given valid supplied analysis policy whose `projects` array is empty, this Feature reports the unselected-compilation diagnostic for each compilation in place of an input failure.                                                                                                                                                         | Item 0457; decision 0012                     | Active  |
| B-074 | Given an explicit binding in an unselected compilation, this Feature reports no binding diagnostic for it.                                                                                                                                                                                                                                  | Item 0457; decision 0012                     | Active  |
| B-075 | Given an unselected compilation, this Feature counts none of its bindings or tests as coverage.                                                                                                                                                                                                                                             | Item 0457; decision 0012                     | Active  |

## 4. Constraints

<!-- last written by: spec-author, 2026-12-10 (C-8, item 0456, decision 0014); spec-author, 2026-12-09 (C-5, item 0453, decision 0009); spec-author, 2026-11-11 (C-4, item 0434, decision 0008); spec-author, 2026-10-17 -->

| ID  | Constraint                                                                                                           | Rules Out                                                                                                                                         |
| --- | -------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| C-1 | No production delivery before the public diagnostic/version contract and input contract are agreed.                  | Shipping an unspecified public diagnostic contract.                                                                                               |
| C-2 | The repository-wide Markdown checker remains independently usable without compiling consumer code.                   | Requiring Roslyn compilation to check Markdown.                                                                                                   |
| C-3 | Keep installation and policy explicit; reuse consumer grammar configuration rather than add analyzer regex settings. | Implicit enforcement scope or duplicate regex configuration.                                                                                      |
| C-4 | An SPCT0001 message names analysis fields and faults only.                                                           | A path, a consumer value, a grammar pattern or a library's exception text in the message.                                                         |
| C-5 | A supplied schema is read in place from the consumer's delivered file, whatever kind it is resolved to.              | A copied schema, an embedded or shipped substitute for a renamed file, and a schema fetched over a network.                                       |
| C-8 | `SpechtCollectTestEvidence` governs only what the package registers with a runner and writes for it.                 | Removing supplied evidence or another analysis input with it, a diagnostic for opting out, and reading an opted-out project as covered or exempt. |

## 5. Out of Scope

<!-- last written by: spec-author, 2026-12-10 (rows 12 to 15, item 0456, decision 0014); spec-author, 2026-12-10 (row 8, item 0455, decision 0013); spec-author, 2026-12-09 (rows 6 and 7, item 0453, decision 0009); spec-author, 2026-11-11 (row 5, item 0434, decision 0008); spec-author, 2026-11-08 (row 4, decision 0004 amendment, item 0302 review round 1 finding 4) -->

| #   | Item                                                                                                                                                                                                                                                                                                                                                                                           | Exclusion Reason                                                                                                                                                                                                                                                                                     |
| --- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Replacing the existing specification checker or silently widening a pinned SPEC vocabulary.                                                                                                                                                                                                                                                                                                    | This agreement does not authorize it.                                                                                                                                                                                                                                                                |
| 2   | Generic convention analyzers or a mandatory test-framework migration.                                                                                                                                                                                                                                                                                                                          | This agreement does not authorize it.                                                                                                                                                                                                                                                                |
| 3   | Custom suppression XML elements or a parallel suppression system.                                                                                                                                                                                                                                                                                                                              | Decision 0002 selects standard Roslyn controls.                                                                                                                                                                                                                                                      |
| 4   | Requiring a current export from a declared project with no `requiredCaseScope` and named by no `verifies` enforcement entry, or counting its combinations toward completeness.                                                                                                                                                                                                                 | `0201-F5` owns the gate's scope and requires no export from it (`0201-F5` B-036; OQ-5, resolved); decision 0004, amended 2026-11-08.                                                                                                                                                                 |
| 5   | A specific message for an input failure outside the policy, such as a missing or duplicated input, a mapping that cannot be projected, or a record its supplied schema rejects.                                                                                                                                                                                                                | The owner limited specific messages to policy rejections (decision 0008); B-026's and 0201-F7's own messages stand.                                                                                                                                                                                  |
| 6   | Reading the manifest in MSBuild evaluation to set a schema's input kind in the package props.                                                                                                                                                                                                                                                                                                  | The analyzer resolves the kind from the supplied manifest (decision 0009).                                                                                                                                                                                                                           |
| 7   | Filling `frontmatterSchemas` from a pinned schema version's defaults in the analyzer.                                                                                                                                                                                                                                                                                                          | No shipped defaults are substituted for supplied inputs (§ 7); a file the manifest does not name takes its file-name kind (B-033).                                                                                                                                                                   |
| 8   | An unknown ADR lifecycle read as ineligible instead of an input failure; a mapping for Feature lifecycle spellings; reading a claim Status cell by its first word, by case folding or only when a setting opts in; `records.claimStatuses` for native Gherkin claims, which carry no Status cell; and a claim status vocabulary in the checker or a schema-version change for `claimStatuses`. | Decision 0013: the owner ruled only the exact trimmed cell (B-038) and the map under `codeAnalysis.records`; the ADR and Feature lifecycle readings were not ruled and stay unchanged, an unknown Feature lifecycle falling under B-036, and native claims take their lifecycle from tags (0201-F7). |
| 12  | A separate opt-out per runner, MTP or VSTest alone.                                                                                                                                                                                                                                                                                                                                            | The owner selected one property for both runners (decision 0014).                                                                                                                                                                                                                                    |
| 13  | A diagnostic or report entry saying a project opted out of collection.                                                                                                                                                                                                                                                                                                                         | The owner selected no new diagnostic; an opted-out project reads as one with no evidence collected (B-064, decision 0014).                                                                                                                                                                           |
| 14  | Counting an opted-out project's cases as covered or exempt.                                                                                                                                                                                                                                                                                                                                    | An exemption is a reasoned `exemptions` entry (B-015); C-8.                                                                                                                                                                                                                                          |
| 15  | The MTP collector's runtime-load and platform-version defects on a consumer's run.                                                                                                                                                                                                                                                                                                             | `0201-F3` owns the runner collectors; the opt-out only lets a consumer avoid them (decision 0014).                                                                                                                                                                                                   |

## 6. Concern Separation

<!-- last written by: implementer, 2026-10-23 -->

| Concern                                              | Classification | Responsibility                                                                                                                                                                                                                          |
| ---------------------------------------------------- | -------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Consumer schema identity, version and field meanings | Business       | Supplied schemas and explicit mappings remain authoritative; the analyzer does not prescribe a schema upgrade.                                                                                                                          |
| Selected projects, authoring scope and exemptions    | Business       | Policy separates explicit-reference validation from mandatory authoring and keeps reasoned exemptions visible.                                                                                                                          |
| Required-case scope and native claim source          | Both           | A project's scope is a tag expression parsed in the analyzer, whose evaluated result the evidence command reads from the artifact; native claims are configured under `records` and read by 0201-F7. Neither changes a consumer schema. |
| Configuration and record projection                  | Both           | Compiler-compatible readers use supplied JSON Schema, YAML and Markdown inputs without ambient discovery.                                                                                                                               |
| Current input identity and failures                  | Both           | Fresh snapshots carry content identity and unavailable analysis separately from diagnostic presentation.                                                                                                                                |
| AdditionalFiles transport and diagnostics            | Technical      | A Roslyn adapter reads explicit metadata; SPCT0001 reports input failure. Package discovery and build assets remain downstream.                                                                                                         |

## 7. Technical Design

<!-- last written by: spec-author, 2026-12-10 (item 0456: runner integration opt-out; decision 0014); spec-author, 2026-12-10 (item 0455: claim and Feature lifecycle reading, `records.claimStatuses`; decision 0013); spec-author, 2026-12-10 (item 0457: unselected compilations; decision 0012); spec-author, 2026-12-09 (item 0453: B-034's failure location, review finding 1); spec-author, 2026-12-09 (item 0453: schema input kinds from the manifest; decision 0009); spec-author, 2026-11-11 (item 0434: `exclude` optional, policy rejection messages; decision 0008); implementer, 2026-11-07 (item 0409: specht evidence reads native claim files through the engine reader); implementer, 2026-10-23, 2026-11-01 (item 0333, `0055-F6` decisions 0007 and 0009: both packages pushed to nuget.org, neither attached to the GitHub Release) -->

[ADR-0018](../../../.spec/adr/0018-lowercase-analyzer-project-home.md) adopts
`src/analyzers` (`Specht.Analysis`), `src/CodeFixes` (`Specht.Codefixes`) and
`src/codeanalysis` (`Specht.CodeAnalysis`, deployment). The deployment project
references both non-packable component projects; CodeFixes references Analyzers.
Analyzer loading must not depend on CodeFixes or its Workspaces dependencies.

The implementation follows decisions 0001 through 0005, including decision 0005's
2026-10-18 reversal on consumer schema ownership. The schema identity and version
are supplied by the consumer repository. A consumer version such as `0.1.0` does
not identify a Specht schema, and knowledge of Specht `0.2.0` does not authorize
an upgrade, substitution or rejection of a valid consumer-owned schema.

### Built policy and input interpretation

The implementation lives in [`src/analyzers/Policy`](../../analyzers/Policy).
`AnalysisInputReader` creates a fresh immutable `AnalysisSnapshot` from supplied
texts; it never selects a schema from the tool's version catalog. `AnalysisPolicy`
keeps projects, selected Features and required links visible, and `Select`
separates explicit validation from mandatory authoring. Test recognition and the
generated flag are current compiler/adapter facts, not name heuristics.

`AnalysisConfigurationReader` projects explicit JSON Pointer mappings, reusing
JsonPointer.Net from the existing JsonSchema.Net dependency for pointer validation
and literal evaluation; local code expands corresponding array wildcards.
`AnalysisPolicyReader` validates the normalized analysis meanings, including
reasoned exemptions and consumer identity grammars. It does not validate the
consumer's original field names against a Specht manifest dialect.

`AnalysisRecordReader` reuses the YAML representation and pipe-table readers
already shared by F1, and uses `BindingFeatureReader.ReadMapped` for configured
column/key roles. ADR selectors read the Markdig tree or YAML metadata; they do
not derive identity from filenames. JsonSchema.Net, already used by the engine,
evaluates supplied schemas with an isolated registry and network fetching disabled.
Configuration and ADR schemas are evaluated when supplied; Feature schema input
is required to read selected Feature records. No embedded schema is substituted.

`AnalysisInputAdapter` reads the existing `SpechtInputKind` and
`SpechtRelativePath` AdditionalFiles metadata. The package delivers the input
kinds `configuration`, `mappings`, `feature`, `scenario`, `adr`, `schema` and
`test-evidence`, the last for `SpechtTestEvidence` items; a consumer may also
set `schema:<kind>`, resolved below under Schema input kinds; mappings may
instead live in `codeAnalysis.mappings`. Consumer-declared items,
`SpechtTestEvidence` and `SpechtAdditionalRecords`, are added to AdditionalFiles
from `Specht.CodeAnalysis.targets`, which MSBuild evaluates after the project
body, so items the project declares are seen; the props are imported before the
body, where those item lists are still empty. A `SpechtAdditionalRecords` item
carries the `SpechtInputKind` the consumer sets. Current source texts also
contribute to content identity.
`AnalysisInputAnalyzer` reports `SPCT0001` with default error severity, a relative
input path and an explicit unavailable property. Normal Roslyn reporting controls
cannot change the snapshot's underlying availability. It registers one compilation
action because no per-declaration actions exist in this input-only slice.

Content identity hashes length-prefixed kind, relative path and current text in
ordinal order; no state survives a compilation. Cancellation propagates. Snapshot
policy, catalog and exposed collections cannot mutate the supplied configuration.
The original F1 three-argument reader keeps its fixed-column behavior.

The standalone checker recognizes `codeAnalysis` on its existing pins and leaves
its checker settings and SPEC vocabulary unchanged. The shipped catalog remains
`0.1.0`, `0.2.0`; consumer-owned schemas consumed by the analyzer are not limited
to that catalog. `src/codeanalysis` packs the private `Specht.CodeAnalysis`
package beside analyzer and code-fix assemblies, their parser dependency closure,
and `build/Specht.CodeAnalysis.props` and `.targets`. Roslyn compiler assemblies
are supplied by the compiler host and are excluded from the package. The package
has no application runtime assets or package dependencies. Its version is the
same computed repository release version as `specht.tool`.
The release workflow carries both packages from the gated build to the `publish`
job. It checks that both versioned files are present before pushing either to
nuget.org (`0055-F6` C-10, decision 0007), and the GitHub Release the `release`
job then creates attaches neither (B-020; `0055-F6` decision 0009). Amended
2026-11-01: was pushing both to GitHub Packages, then attaching both to the
GitHub Release.

The props file finds the nearest `.specht/manifest.json` above the project unless
`SpechtRoot` is supplied. It passes the manifest, co-located and legacy Features,
scenarios, ADRs, every `.specht/schema/**/*.json` file, and explicitly supplied
records/evidence as AdditionalFiles. Each file carries explicit kind and
root-relative path metadata; a schema file's kind is the unqualified `schema`,
never one derived from its file name.
Build properties can narrow the Feature, scenario and ADR input globs for a
selected project; generated artifacts, nested checkouts and build outputs are
excluded from the default globs. The default scenario glob covers the
co-located `**/.spec/*.feature`, the legacy `epics/**/*.feature` and a central
`.spec/features/**/*.feature` tree under the root (B-027, decision 0007). Empty item metadata on unrelated compiler
AdditionalFiles is ignored. The project path, target framework and repository
root are compiler-visible so declarations can be selected, and rooted compiler
source paths are converted to repository-relative provenance before matching.
Selected projects enable XML documentation parsing to make checked bindings
visible to Roslyn.
For this repository's own adoption, decision 0006 adds the engine and CLI to
the required package-fed build gate. Their entire compilations are selected;
every eligible type, constructor and method in both projects requires an
authored implementation binding. The local package is built
first without a package version property, then all selected projects restore
and compile with that exact version. This exercises the consumer package
without creating a source-project dependency cycle.

The same item construction applies to design-time and normal builds. The targets
file reports a missing root as an MSBuild warning. Standard compiler controls
remain responsible for diagnostic severity and suppression; presentation does
not change whether the analysis snapshot is available.

### Schema input kinds

`AnalysisInputReader` gives each schema input its kinds before any record is
validated, from three sources, highest first (decision 0009):

| Source                    | Input                                                                                           | Kind given                                                                         |
| ------------------------- | ----------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------- |
| Explicit metadata (B-031) | `schema:<kind>`, from an `AdditionalFiles Update` or a `SpechtAdditionalRecords` item           | `<kind>`                                                                           |
| The manifest (B-030)      | `schema` at `.specht/schema/frontmatter/<name>`                                                 | every key of the manifest's top-level `frontmatterSchemas` whose value is `<name>` |
| The file name (B-033)     | `schema` that no `frontmatterSchemas` value names, for a kind no `frontmatterSchemas` key names | `<name>` less `.schema.json`, or less `.json`                                      |

A lower source never supplies a kind a higher source already supplies, so a
default-named file beside a renamed one the manifest names is not the kind's
schema and is not a duplicate (B-032). A kind the manifest names is supplied
only by the file it names or by an explicit `schema:<kind>`. For a kind the
analysis validates against, today `feature`, and `adr` or `configuration` when
a manifest names one, neither being delivered makes the kind's schema a missing
input, reported as SPCT0001 with analysis unavailable, and no default-named
file stands in for it (B-034, OQ-3). That SPCT0001 is reported on the
manifest's path, `.specht/manifest.json`, with the generic input-failure
message. A named `task` or `epic` file that is not delivered is no failure: the
analysis never reads those kinds.
Two inputs one source gives the same kind remain the duplicated-input failure.
`frontmatterSchemas` is read at the manifest's top level, where the checker
reads it
([ADR-0023](../../../.spec/adr/0023-codeanalysis-is-the-only-csharp-specific-manifest-section.md)),
not through `codeAnalysis.mappings`, and no pinned version's defaults fill it
(§ 5 row 7). The schema text is the delivered file's, read in place, with the
isolated registry and no fetch (C-5).

### Supplied analysis policy

The fields below describe analysis policy, not an extension imposed on the
consumer's schema. Presence of the package in a selected project activates input
validation against the actual supplied consumer schemas and configuration.
Neither the manifest's version alone nor absence of a Specht-owned schema makes
those inputs incompatible. The consumer manifest gains a `codeAnalysis` section
for analyzer settings without advancing its existing schema version. Explicit
mappings read consumer-specific schema metadata and record roles from the existing
configuration. The consumer's schemas and field meanings remain authoritative.
The standalone checker remains independently usable without the package.

| Field            | Type and meaning                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| ---------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `projects`       | Required array of `{ path, targetFrameworks, requiredCaseScope? }`; root-relative project path, nonempty distinct TFM strings and an optional tag expression (below). This is the declared aggregation set.                                                                                                                                                                                                                                          |
| `features`       | Required array of `{ feature, epic? }`; explicit selection, including an explicitly empty selection for ADR-only analysis. No inference from referenced methods.                                                                                                                                                                                                                                                                                     |
| `requiredLinks`  | Optional `{ test: true, implementation: false, scenario: false }` defaults; test is always required for non-exempt selected current claims. Implementation/scenario may be enabled.                                                                                                                                                                                                                                                                  |
| `enforcement`    | Optional array of `{ project, include, exclude?, role, declarationKinds }`. Project must be declared; root-relative source globs select required authoring. `include` is required and nonempty; `exclude` is optional and an absent key excludes nothing (B-028). Roles are `verifies`, `implements`, `follows`; kinds follow F2's declaration matrix, and `verifies` takes only `testMethod`. Default is no mandatory-authoring scopes.             |
| `exemptions`     | Optional array of `{ target, links, reason }`. Target is a claim identity or `{ kind: "declaration", project, symbolId }`; links name the requirements exempted. Nonempty reason required. No wildcard or implicit exemptions.                                                                                                                                                                                                                       |
| `records`        | Optional record-reading settings below; Feature discovery continues to use existing `layouts`, `exclusions`, `roles`, `tables`, `markers` and identifier settings. `claimSource`, `claimFileSets` and the tag lists select native Gherkin claims, read with the existing `claim.tag` through a `/claim` mapping ([0201-F7 § 7](../../analyzers/Bindings/Gherkin/.spec/README.md)). `claimStatuses` maps a consumer's claim Status spellings (below). |
| `mappings`       | JSON Pointer mappings from normalized analysis fields to existing consumer configuration; array wildcards preserve corresponding entries.                                                                                                                                                                                                                                                                                                            |
| `scenarioScopes` | Optional `{ featureTag: "@spec.feature:{feature}", epicTag: "@spec.epic:{epic}" }`; literal forms with exactly their one placeholder. Existing `claim.tag` remains authoritative for local claim tags. These are encodings, not replacement ID grammars.                                                                                                                                                                                             |

Enforcement selection does not validate a declaration as a test merely because
its name looks like a test. Test-method identity comes from current runner or
collector metadata. Missing metadata is unavailable/unresolved evidence. Explicit
relationships are still parsed and validated; no assertion adequacy is inferred.
Generated declarations require no authored binding; explicit bindings remain
subject to validation. Shared infrastructure has no automatic every-method rule.

An exemption never creates a link. Report it and its reason as exempt; it cannot
increment covered counts. Other non-exempt links on the same claim remain visible
and evaluated. Suppression changes presentation, not any of these verdicts.

The following shape illustrates the new manifest section. It does not introduce
or require schema `0.3.0`; consumer-specific metadata is read through mappings.

```json
{
  "codeAnalysis": {
    "mappings": {
      "/schemaVersion": "/schemaVersion",
      "/identifiers": "/identifiers",
      "/markers": "/markers",
      "/claimsSection": "/roles/claims"
    },
    "projects": [
      {
        "path": "test/Example.Tests/Example.Tests.csproj",
        "targetFrameworks": ["net10.0"]
      }
    ],
    "features": [{ "epic": "0201", "feature": "F1" }],
    "requiredLinks": {
      "test": true,
      "implementation": false,
      "scenario": false
    },
    "enforcement": [
      {
        "project": "test/Example.Tests/Example.Tests.csproj",
        "include": ["test/Example.Tests/**/*.cs"],
        "exclude": [],
        "role": "verifies",
        "declarationKinds": ["testMethod"]
      }
    ],
    "exemptions": [],
    "records": {
      "adrProfiles": [
        {
          "glob": ".spec/adr/*.md",
          "owner": "repository",
          "identity": { "headingLevel": 1, "separator": ": " },
          "lifecycle": { "section": "Status", "firstWord": true }
        }
      ]
    }
  }
}
```

### Policy rejection messages

A policy field the analysis rejects, after the mappings have projected it,
is an input failure reported as SPCT0001, at the configuration input, with a message that
names the field and its fault, in place of the generic text (B-029).
`AnalysisPolicyReader` throws each fault as an `AnalysisPolicyException`, which
`AnalysisInputReader` reports with its own message, and keeps the generic text for every other failure (§ 5
row 5). A message holds no path and no consumer value (C-4). The texts for one
`enforcement` entry are:

| Fault                                                                            | Message                                                                        |
| -------------------------------------------------------------------------------- | ------------------------------------------------------------------------------ |
| `role` is not `verifies`, `implements` or `follows`                              | `Enforcement role must be verifies, implements or follows.`                    |
| `declarationKinds` is absent or empty                                            | `Enforcement declarationKinds must name at least one declaration kind.`        |
| `declarationKinds` names a kind outside F2's declaration list                    | `Enforcement declarationKinds names an unsupported declaration kind.`          |
| `role` is `verifies` and `declarationKinds` names a kind other than `testMethod` | `Enforcement declarationKinds may name only testMethod when role is verifies.` |
| `include` is absent or empty                                                     | `Enforcement include must select at least one source glob.`                    |

Every other rejection in `AnalysisPolicyReader` names its normalized field the
same way, the containing field first and the rejected field after it, then the
fault. The sentences are those of `AnalysisPolicyReader`, the compiler being the
authority: `Policy projects targetFrameworks must be nonempty and distinct.`,
`Policy requiredLinks test must not be false.`,
`Enforcement project must be a declared project.`,
`Exemptions links must name test, implementation or scenario.`,
`Records adrProfiles owner must be repository or containingFeature.` and the
like. The
`enforcement` selection in `AnalysisPolicy` reads an absent `exclude` as an
empty array, as the reader does. The decision is
[0008](decisions/0008-policy-rejections-name-their-field.md).

### Unselected compilations

Selection gates analysis. `AnalysisPolicy.Select` validates a declaration only
when its compilation's project path and target framework match a declared
`projects` entry; for any other compilation binding analysis returns before it
starts, and C-3 keeps it that way. Such a compilation, with valid supplied
policy, reports the unselected-compilation diagnostic once per compilation,
with no source location, naming the root-relative project path and the target
framework (B-070 to B-073). An empty `projects` array is valid policy and
leaves every compilation unselected. Invalid policy reports SPCT0001 instead,
never both. No binding in an unselected compilation is validated (B-074), and
`specht evidence` and the test-evidence exporter read only declared projects,
so none of its bindings or tests is coverage (B-075). Its rule id is the next
free `SPCT` id when item 0482 builds it. The decision is
[0012](decisions/0012-an-unselected-compilation-is-reported-not-analysed.md).

### Required-case scope

[ADR-0001](adr/0001-required-case-scope-expression.md) (proposed) gives the grammar
to [0201-F3 decision 0002](../../analyzers/TestEvidence/.spec/decisions/0002-required-case-scope-per-project.md).
Each `codeAnalysis.projects` entry may carry `requiredCaseScope`, a string. An
absent key owns every case of the project (B-026). The expression is read by
`CaseScope` in `src/analyzers/Policy/CaseScope.cs`; the `AnalysisPolicy`
constructor builds one per project entry and `AnalysisProject.Scope` exposes it.
A malformed expression throws `FormatException` from `CaseScope`, which
`AnalysisInputReader` turns into the SPCT0001 failure at the configuration path. The collector, which references
the analyzer, evaluates it for each case and records the result in the
test-evidence artifact; `specht evidence` reads the recorded result and never
parses the expression (0201-F3 § 7). An empty or malformed expression is an
input failure at the manifest, reported as SPCT0001 with the message
`Project required-case scope is not a valid tag expression.` The key belongs to the
project entry and applies to each of its target frameworks.

```text
expression = or ;
or         = and { "or" and } ;
and        = not { "and" not } ;
not        = "not" not | primary ;
primary    = tag | "(" or ")" ;
tag        = "@" tagchar { tagchar } ;
tagchar    = any character except whitespace, "(" and ")" ;
```

Tokens are separated by whitespace, and a parenthesis is a token of its own. `and`,
`or` and `not` are lowercase keywords; a tag begins with `@`, so `@not` is a tag.
`not` binds tighter than `and`, and `and` tighter than `or`. A tag matches a case
when the case's category set holds the tag's text after `@`, compared ordinally and
case-sensitively. A category is a Reqnroll scenario tag or an xUnit
`Trait("Category", ...)` value, without `@`. `CaseScope.Owns(categories)` returns
the result; a case with no categories is a case with an empty set.

| Expression              | Categories | Owns  | Reason                                   |
| ----------------------- | ---------- | ----- | ---------------------------------------- |
| absent                  | any        | true  | no scope declared                        |
| `@visual`               | `visual`   | true  |                                          |
| `@visual`               | none       | false |                                          |
| `not @visual`           | none       | true  |                                          |
| `not @visual`           | `visual`   | false |                                          |
| `not not @a`            | `a`        | true  | `not` nests                              |
| `@a or @b and @c`       | `b`        | false | `and` binds tighter: `@a or (@b and @c)` |
| `@a or @b and @c`       | `b`, `c`   | true  |                                          |
| `(@a or @b) and @c`     | `a`        | false | needs `c`                                |
| `(@a or @b) and @c`     | `a`, `c`   | true  |                                          |
| `@a and not (@b or @c)` | `a`, `c`   | false |                                          |
| `@a and not (@b or @c)` | `a`        | true  |                                          |

An expression is invalid when it is empty or only whitespace, ends in an operator
(`@a and`), lacks an operand (`not`), has unbalanced parentheses (`(@a`, `@a)`),
holds two operands in a row (`@a @b`), holds a bare word (`visual`, `AND`) or
holds `@` alone. There is no escape.

The partition fixture of 0201-F3 B-025 and 0201-F5 B-021: projects A and B compile
the same claim files, holding one visual and one nonvisual case. A declares
`not @visual`; B declares `@visual`. A project owns only keys of its own project
(a case key is project, target framework, assembly, adapter and case ID), so the
scope is tested only against the four keys below, each against its own project's
scope.

| Case key    | Project | Categories | Its project's scope | Owned |
| ----------- | ------- | ---------- | ------------------- | ----- |
| A.nonvisual | A       | none       | `not @visual`       | yes   |
| A.visual    | A       | `visual`   | `not @visual`       | no    |
| B.nonvisual | B       | none       | `@visual`           | no    |
| B.visual    | B       | `visual`   | `@visual`           | yes   |

A owns A.nonvisual and B owns B.visual. The unowned keys are neither required nor
failed (0201-F5 B-020), and no key is merged with another project's. Which keys a
run selected is a separate fact (0201-F3 B-020) and never enters `Owns`.

### Configuration mappings

The new `codeAnalysis.mappings` object maps normalized analysis field paths to
JSON Pointers in the supplied consumer configuration. Build integration can also
supply the same mappings as an explicit input. Field names in the normalization are analyzer implementation data,
not required consumer keys. Wildcards map corresponding array entries; do not
infer mappings from a schema version or a matching field name. Supplied schemas validate the records before projection. A supplied configuration
schema is also honored; no configuration schema is invented when none is supplied. Schema versions
are opaque consumer values. No shipped Specht schema or manifest defaults are
substituted for supplied inputs.

### Actual consumer record data

Treat the supplied schema version as part of that consumer's contract, not as an
index into Specht's shipped schema catalog. Evaluate the supplied schemas and
mappings; support consumer-owned schemas without substituting embedded ones.
Keep the consumer pin, schemas and record contents unchanged. The new analysis
section is configuration, not a request to version or replace those schemas.

Build discovery enumerates actual files using the configured layouts and ADR
profiles. It does not invent records from schemas. The analyzer receives and
parses each supplied record's text and resolves its declared values.

- Feature identity comes from existing frontmatter roles (`id`, optional `epic`);
  Feature lifecycle uses `spec_status`. Claims come from the manifest's `claims`
  section role and its ID column, preserving the original declaration line, unless
  `records.claimSource` is `gherkin`, when 0201-F7 § 7 builds them from the
  configured claim files and no claims table is read.
- `records.featureIdentityKey`, `featureEpicKey` and `claimIdColumn` select consumer
  metadata/column names; their conventional defaults are `id`, `epic` and `ID`.
  `records.claimStatusColumn` defaults to `Status`. Active/Amended and historical
  state meanings are F1 decision 0004. `records.featureLifecycleKey` may replace
  the default frontmatter key, not the lifecycle semantics.
- A claim Status cell is read whole, trimmed and compared ordinally against the
  built-in `Active`, `Amended`, `Withdrawn` and `Superseded`, the configured
  `withdrawn` and `superseded` markers, and the spellings of
  `records.claimStatuses`, an optional object beside `claimStatusColumn` whose
  keys are consumer spellings and whose values are `active`, `amended`,
  `withdrawn` or `superseded` (B-037). No first word is taken and no case is
  folded (B-038). An empty cell is an omitted lifecycle, as is a table with no
  Status column (B-039). Any other value is an explicit unrecognized state:
  the claim resolves and is ineligible under 0201-F1 B-020, reported as SPCT0006
  on a binding to it, and the snapshot stays available (B-035). A Feature
  lifecycle outside `draft`, `in-review`, `approved`, `superseded` and the
  configured `approved` and `superseded` markers is read the same way: the
  Feature's claims, from a claims table or native Gherkin claim files, are
  ineligible (B-036). The decision is
  [0013](decisions/0013-an-unrecognized-claim-status-is-ineligible-not-an-input-failure.md).
- A `records.claimStatuses` entry the analysis rejects is a policy rejection,
  reported as SPCT0001 at the configuration input with its own message (B-040):
  `Records claimStatuses spellings must be nonempty with no surrounding whitespace.`,
  `Records claimStatuses spellings must not repeat a built-in claim status or a configured marker.`
  and `Records claimStatuses values must be active, amended, withdrawn or superseded.`
- `records.adrProfiles` entries have `glob`, `owner`, `identity`, `lifecycle`.
  Owner is `repository` or `containingFeature`. The latter selects the unique
  discovered containing Feature; absence or ambiguity is an input failure.
- Identity selects exactly one of `{ frontmatterKey }` or
  `{ headingLevel, separator }`; the heading form takes the text before the
  configured separator. This reads this repository's `# ADR-0016: ...` without
  guessing identity from the filename. The result is validated by `identifiers.adr`.
- Lifecycle selects exactly one of `{ frontmatterKey }` or
  `{ section, firstWord: true }`. The latter reads the first word of the first
  paragraph in that Markdown section, matching this repository's ADR Status
  section. Case is normalized for lifecycle vocabulary, not for record IDs.
- Use the ADR identity grammar when the supplied consumer configuration defines
  one; do not add it to or version the consumer's schema. F1 retains its explicit
  local-identity behavior when no ADR grammar is supplied. An unknown ADR
  lifecycle value, conflicting records or invalid selected metadata are input
  findings; an unknown claim or Feature lifecycle is not (B-035, B-036).

Frontmatter and Markdown parsing reuse the existing YamlDotNet representation
model and Markdig pipe-table behavior. No regex Markdown parser or second schema
checker is introduced. A mixed-target solution is expected: the compiler-loaded
components target netstandard2.0 while the engine and tool keep their existing
targets. Do not add a project reference from the analyzer to the modern-only
engine assembly. Choose the smallest compatible reuse of existing text-reading
semantics during F1 implementation; no engine retargeting is required. The Gherkin
claim reader lives in the engine and the analyzer compiles it through a `Text/`
link (0201-F7 decision 0004); the required-case scope expression lives in the
analyzer. `specht evidence` reads native claims from the claim files through
the engine's reader and takes each case's evaluated scope from the
test-evidence artifact (0201-F5 § 7). The analyzer's claim-tag reading repeats the engine's
`FeatureTagParser` token rule, and a characterization test runs one case list
against both (0201-F7 § 7, C-1).

### Build delivery

| Surface                                 | Contract                                                                                                                                                                                                                                                               |
| --------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `SpechtRoot` MSBuild property           | Explicit override; otherwise build integration finds the nearest ancestor manifest from the project directory. Never use process working directory. Normalize internally; emit only root-relative paths.                                                               |
| `SpechtAdditionalRecords` MSBuild items | Explicit extra consumer files, subject to the same identity/owner validation. No ambient reads inside analyzer callbacks.                                                                                                                                              |
| `SpechtTestEvidence` MSBuild items      | Explicit collector JSON files for the current compilation/run. Missing data remains missing; never fetch or run tests to fill it.                                                                                                                                      |
| `AdditionalFiles`                       | Actual manifest, selected Feature/ADR/schema/scenario text and current metadata inputs. Build creates the same logical input set in normal and design-time builds. A schema file carries the kind `schema`; an `AdditionalFiles Update` may set `schema:<kind>` on it. |
| Compiler-visible metadata               | `SpechtInputKind` and `SpechtRelativePath` identify input role and root-relative source. Expose these through `CompilerVisibleItemMetadata`; root selection is compiler-visible build metadata.                                                                        |
| Normal build artifacts                  | Collector inputs/outputs use caller/build-selected intermediate paths. DiagnosticAnalyzer itself writes no files; `specht trace` writes only an explicit `--report` destination.                                                                                       |

A compilation-start input catalog is immutable and content-keyed. Rebuild affected
state when source, manifest, selected record, schema or collector metadata changes.
Never retain a mutable cross-compilation dictionary. Cancellation propagates;
malformed or missing required input yields SPCT0001 and unavailable analysis.
A genuinely nonexistent referenced record in a complete catalog is SPCT0004,
not an input-delivery error. Normal Roslyn suppression cannot make unavailable
analysis or invalid evidence valid.

### Runner integration opt-out

`SpechtCollectTestEvidence` is an MSBuild property a test project sets; it
defaults to `true`
([decision 0014](decisions/0014-one-property-opts-a-project-out-of-runner-evidence-collection.md)).
Only `false` opts out, compared as MSBuild compares, without regard to letter
case; any other value keeps collection on. Unset, the package targets register
the runners as `0201-F3` § 7 "First-party build and runner collection" and
"VSTest collection" describe (B-060). Set to `false`, the targets add none of
these:

| Runner | Not added                                                                                                                                                                                          |
| ------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| MTP    | The `TestingPlatformBuilderHook` `D8CB5E70-324E-42A5-9A61-75B6D2AC1084` and the `Reference` items for `build/runner/<tfm>/*.dll`, so nothing of the collector is copied to the test output (B-061) |
| VSTest | `specht` in `VSTestLogger`, and the package's `build/vstest/<tfm>` folder in `VSTestTestAdapterPath` (B-061)                                                                                       |
| Both   | The `SpechtTestEvidenceWriteRunnerConfig` run, so no `specht.test-evidence.config.json` (B-062)                                                                                                    |

The `SpechtTestEvidence` and `SpechtAdditionalRecords` items and the default
inputs still become AdditionalFiles (B-063, C-8). With no artifact supplied,
the analyzer's recognition stays provisional and `specht evidence` reports
reconciliation incomplete, as `0201-F3` B-017 and B-022 state for a project
with no evidence collected (B-064); no diagnostic names the opt-out (§ 5
row 13). Whether MTP registration should also require `SpechtRoot` is OQ-6.

### Implementation boundary

Keep analysis in the compiler-loaded component and package only its compatible
dependencies. Reuse the current YamlDotNet representation model, Markdig table
semantics and manifest grammar behavior. Characterize any reused or adapted
text-reading logic against the existing engine's verdicts. Do not retarget the
engine, move its pipeline, create a shared-core assembly or prescribe a
source-sharing mechanism before a concrete implementation needs it.

The portability experiment attempted to compile the whole engine for
netstandard2.0. It did not exercise analyzer loading and establishes no loading
failure. Compiler-host and package tests must instead exercise the actual
analyzer dependency closure.

The read-only analyzer reports diagnostics; it does not write evidence artifacts.
A build-time collection step can run the same analysis over explicit compilation
inputs and export bindings, independently of diagnostic suppression. Normal test
collectors add case/result metadata. `specht trace` consumes those exports; it
does not instantiate a DiagnosticAnalyzer, load a Roslyn Workspace or depend on
IDE analyzer execution. Core binding diagnostics and code fixes do not wait for
that downstream command or runner collection.

This is new capability wiring under ADR-0016/0017, not adoption of ADR-0010's
model-reader/mediator architecture. Dependency versions are central; package
contents include the complete compatible parser dependency closure.

## 8. Testing Strategy

<!-- last written by: test-writer, 2026-12-09 (B-030 to B-034, item 0453); test-writer, 2026-11-11 (B-028 and B-029, item 0434); test-writer, 2026-11-01 (item `0321`: the B-024 pin test takes its rows from the shipped catalog); test-writer, 2026-11-01 (B-020 amended, `0055-F6` decision 0009) -->

`AdoptionSteps` executes the input/policy scenarios through real in-memory
AdditionalFiles and the production adapter. `AnalysisInputAnalyzerUnitTests` uses
the agreed Rocket Surgery context with direct AwesomeAssertions for diagnostic
count, ID, severity and location, and independently checks compiler errors.
There are no Verify calls or snapshot files.

| Claim | Mechanism and unit coverage                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| ----- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| B-001 | Project/TFM, source glob and declaration selection: `DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| B-003 | Explicit unavailable state for missing/invalid inputs: `RequiredInputDefects_WhenRead_ShouldMakeAnalysisUnavailable`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| B-012 | Explicit-reference validation remains enabled outside mandatory authoring: `DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| B-013 | Generated authoring exemption preserves explicit validation: the generated case in `DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| B-014 | Shared infrastructure follows explicit selection: the excluded/outside cases in `DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`, `SelectedRoleAndDeclarationKind_WhenApplied_ShouldRequireOnlyTheConfiguredRelationships`, and the repository package gate.                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| B-015 | Reasonless exemptions fail; reasoned exemptions remain visible: `InvalidPolicy_WhenRead_ShouldReportUnavailableAnalysis` and `ReasonedExemption_WhenSelected_ShouldRemainVisibleWithoutCreatingRequiredLinks`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| B-016 | Actual consumer record/schema contents and mapped columns: `SuppliedRecords_WhenRead_ShouldUseActualIdentityAndPreserveSelectedScope`, `ConfiguredColumns_WhenRead_ShouldUseTheirNamesInsteadOfColumnPositions`, `ActualAdditionalFiles_WhenAnalyzed_ShouldReadConfiguredConsumerRecordsWithoutInputErrors`, `SuppliedSchemaReference_WhenValidated_ShouldUseTheSuppliedDependencyWithoutFetching` and `ConsumerSchemaConstraint_WhenNotSatisfied_ShouldMakeAnalysisUnavailable`.                                                                                                                                                                                                                                                                         |
| B-017 | Error diagnostics with unavailable analysis: `MissingInputs_WhenAnalyzed_ShouldReportAnErrorWithoutCompilerErrors`, `MissingSuppliedSchema_WhenRead_ShouldFailInsteadOfUsingAnEmbeddedSchema`, and a `frontmatterSchemas` value that is not a file name failing at the configuration: `SchemaInputKindsUnitTests.AFrontmatterSchemasValueThatIsNotAFileName_WhenRead_ShouldFailAtTheConfiguration` over `UnusableNamedSchemas`.                                                                                                                                                                                                                                                                                                                           |
| B-018 | Content identity and current catalog replacement: `ChangedInput_WhenReadAgain_ShouldInvalidateContentIdentityAndRetainOriginalSnapshot`, `ChangedClaim_WhenReadAgain_ShouldUseNewContentsAndRetainTheOriginalCatalog`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| B-020 | Every release package published at the release version and attached to no Release: `PushReleasePackages` derives one file per project from its `PackageId` and the tag and pushes each to nuget.org, pinned by `CodeAnalysisReleaseIntegrationTests.PushReleasePackages_WhenRunOnATagPush_ShouldPushAllThreePackagesToNuGetOrgWithTheIssuedKey`; `CreateGitHubRelease` names no package, pinned by `CodeAnalysisReleaseIntegrationTests.CreateGitHubRelease_ShouldCreateTheReleaseWithoutAttachingPackages`. `CodeAnalysisPackageSteps.ThenBothPackagesArePublishedToNuGetOrg` reads the generated `publish` job: the `NuGet/login@v1` step and `./build.cmd --target PushReleasePackages`.                                                               |
| B-022 | Explicit consumer mappings and section policy: `ExplicitMappings_WhenProjectingDifferentConsumerKeys_ShouldMapArraysAndLeaveTheOriginalUntouched`, `ManifestSectionMappings_WhenSupplied_ShouldReadExistingMetadataWithoutChangingItsSchemaVersion`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| B-024 | Consumer-owned versions and unchanged checker pins: `ConsumerSchemaVersion_WhenSupplied_ShouldPreserveItWithoutRequiringASpechtPin`, `AnalysisSection_WhenAddedToAnExistingPin_ShouldPreserveThePinAndCheckerSettings` over `ShippedSchemaPins`, every version the catalog ships.                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| B-025 | The package's `SpechtTestEvidence` delivery kind matches the kind test-method recognition reads: the design-time inventory in `DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`; recognition from a supplied artifact: `RunnerSelectedMethods_WhenAnalyzed_ShouldSeparateExplicitValidationFromRequiredAuthoring`. The kind mapping is MSBuild evaluation in `Specht.CodeAnalysis.props`, so its finest tier is that package integration test.                                                                                                                                                                                                                                                                             |
| B-026 | The project's `requiredCaseScope` parsed as a tag expression into `AnalysisProject.Scope`, an absent key owning every case, a malformed one failing the configuration with SPCT0001: `CaseScopeUnitTests` (the § 7 truth table, the absent key, the invalid expressions) and `AnalysisInputAnalyzerUnitTests.AMalformedRequiredCaseScope_WhenAnalyzed_ShouldReportSpct0001WithTheTagExpressionMessage`.                                                                                                                                                                                                                                                                                                                                                   |
| B-028 | An `enforcement` entry's `exclude` read as absent-means-empty by both the reader's validation and `AnalysisPolicy.Select`: `AnalysisInputReaderUnitTests.AnEnforcementEntryWithoutExclude_WhenRead_ShouldExcludeNoSource`; `include` stays required, held by the include rows of `InvalidEnforcementEntries`.                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| B-029 | `AnalysisPolicyReader` throws each enforcement fault with its own § 7 message and `AnalysisInputReader` keeps an ArgumentException's message only for a policy fault: `AnalysisInputReaderUnitTests.ARejectedEnforcementField_WhenRead_ShouldFailWithItsFieldAndFault` (over `InvalidEnforcementEntries`, one row per § 7 fault), `AnalysisInputAnalyzerUnitTests.AnUnsupportedEnforcementRole_WhenAnalyzed_ShouldReportSpct0001WithTheRoleMessage` for the diagnostic text, and `AnalysisInputReaderUnitTests.AMissingSelectedFeatureInput_WhenRead_ShouldKeepTheGenericMessage` for the generic text kept. The other `AnalysisPolicyReader` rejections have no unit test of their message yet: their sentences are chosen at implementation (§ 7).      |
| B-030 | `AnalysisInputReader` gives an unqualified `schema` input at `.specht/schema/frontmatter/<name>` every kind whose top-level `frontmatterSchemas` value is `<name>`, read in place: `SchemaInputKindsUnitTests.AManifestNamedSchemaWithNoInputKind_WhenRead_ShouldBeTheSchemaFeatureRecordsAreValidatedAgainst` and `SchemaInputKindsUnitTests.AFileTheManifestNamesForTwoKinds_WhenRead_ShouldBeTheSchemaForEachKind`; the package's unqualified `schema` delivery kind in `Specht.CodeAnalysis.props`: `CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`.                                                                                                                             |
| B-031 | The precedence that an explicit `schema:<kind>` supplies its kind over the manifest and the file name, and that one source giving a kind twice is the duplicated input: `SchemaInputKindsUnitTests.AnExplicitInputKind_WhenTheManifestNamesAnotherFileForTheKind_ShouldWinOverTheManifest`, `SchemaInputKindsUnitTests.TheManifestNamedFileExplicitlyGivenItsKind_WhenRead_ShouldBeTheKindsSchemaAndNotADuplicate`, `SchemaInputKindsUnitTests.TwoInputsExplicitlyGivenOneKind_WhenRead_ShouldFailAsADuplicatedInput`.                                                                                                                                                                                                                                    |
| B-032 | A file-name kind is not given for a kind `frontmatterSchemas` names: `SchemaInputKindsUnitTests.ADefaultNamedSchemaBesideTheFileTheManifestNames_WhenRead_ShouldNeitherBeTheKindsSchemaNorADuplicate`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| B-033 | The file-name derivation, less `.schema.json` or `.json`: `SchemaInputKindsUnitTests.ASchemaNoManifestEntryNames_WhenRead_ShouldTakeTheKindItsFileNameGives` over `FileNamedSchemas`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| B-034 | A kind the manifest names, for `feature`, `adr` and `configuration`, with neither its file nor an explicit kind supplied, is a missing input; `task` and `epic` are not: `SchemaInputKindsUnitTests.AManifestNamedSchemaOfAnAnalysedKindThatIsNotDelivered_WhenRead_ShouldFailWithoutUsingTheDefaultNamedFile` over `AnalysedSchemaKinds`, `SchemaInputKindsUnitTests.AManifestNamedSchemaOfAKindTheAnalysisNeverReadsThatIsNotDelivered_WhenRead_ShouldNotFail` over `UnreadSchemaKinds`, `SchemaInputKindsUnitTests.AManifestNamedSchemaThatIsNotDelivered_WhenAnExplicitInputSuppliesItsKind_ShouldNotFail`; the failure reported as SPCT0001 by `AnalysisInputAnalyzerUnitTests.MissingInputs_WhenAnalyzed_ShouldReportAnErrorWithoutCompilerErrors`. |

`CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`
packs both packages, inspects the analyzer dependency closure and package
metadata, restores a private package reference in a synthetic consumer, checks
its normal and design-time input inventory, and confirms compiler suppression
does not stop input delivery. `CodeAnalysisPackageSteps` binds the package,
version, compatibility and reporting-configuration scenarios to the artifacts
produced by the solution pack. It binds the schema input-kind scenarios
(B-030 to B-034) to a synthetic consumer that installs that package and
builds: a step that says Feature records are validated against a file
rebuilds with that file rejecting every record and expects SPCT0001 at the
record, and the explicit kind is an `AdditionalFiles Update` or a
`SpechtAdditionalRecords` item in the project body. Contract compatibility also remains covered by
`AnalysisInputReaderUnitTests.ConsumerSchemaVersion_WhenSupplied_ShouldPreserveItWithoutRequiringASpechtPin`
and `CodeAnalysisSectionUnitTests.AnalysisSection_WhenAddedToAnExistingPin_ShouldPreserveThePinAndCheckerSettings`.
Compiler dependency loading and parser compatibility remain exercised by the
existing `CompilerClosureIntegrationTests` and `EngineTextCompatibilityIntegrationTests`.
The standard build's `CodeAnalysis` target packs the current analyzer and
builds the analyzer, engine and CLI through private package references before
the test tiers. Generated CI runs the same gate. A manual invalid binding in
the engine produced `SPCT0004` and `SPCT0007` on both target frameworks and
failed the gate; restoring it returned the build to clean. The package
integration and analyzer tests cover input delivery, package assets and
diagnostic behavior without a separate repository dogfood script.

### Performance

<!-- last written by: benchmarker, 2026-10-19 -->

Measured at revision `bd384ed6` on Apple M1 Max, macOS Tahoe 26.4, .NET 10.0.12 Arm64, Release, with BenchmarkDotNet 0.15.8's default isolated job and memory diagnoser. The synthetic inputs hold one source, scenario and ADR fixed while varying distinct Feature records. Input creation and availability checks occur outside the timed operation.

| Concern                                  | Source                                           | Benchmark                                   | Finding                                                                                                                                                                                |
| ---------------------------------------- | ------------------------------------------------ | ------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Fresh content-keyed input reconstruction | § 7 Build delivery and compilation-start catalog | `InputReconstructionBenchmarks.Reconstruct` | At 1/40/160 Feature records, reconstruction took 0.110/1.701/6.833 ms and allocated 179 KB/3.52 MB/13.81 MB per operation. From 40 to 160 records, time grew 4.0× and allocation 3.9×. |

## 9. Traceability Matrix

<!-- last written by: spec-author, 2026-12-10 (B-060 to B-064 rows, Missing, item 0456); spec-author, 2026-12-10 (B-035 to B-040 rows, Missing, item 0455); spec-author, 2026-12-10 (B-070 to B-075 rows, Missing, item 0457); implementer, 2026-12-09 (B-030 to B-034 rows: tests green, Covered, item 0453); test-writer, 2026-12-09 (B-030 to B-034 rows: tests written, red, Partial, item 0453); spec-author, 2026-12-09 (B-030 to B-034 rows, Missing, item 0453); test-writer, 2026-11-11 (B-028 and B-029 rows: tests written, red, Partial); spec-author, 2026-11-11 (B-028 and B-029 rows, Missing, item 0434); test-writer, 2026-11-08 (item 0302: the packaged consumer's tests named; B-002's Partial reason in its row) -->

| Claim ID | Scenario                                                    | Test                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Status  |
| -------- | ----------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------- |
| B-001    | Selected scope                                              | `AdoptionSteps.ThenScopeIsExplicit`; `AnalysisInputReaderUnitTests.DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`; `AnalysisPolicyUnitTests.SelectedRoleAndDeclarationKind_WhenApplied_ShouldRequireOnlyTheConfiguredRelationships`; `DocumentationTestMethodsUnitTests.ADiscoveredTestMethodWithNoVerifies_WhenAnalyzedInMandatoryScope_ShouldReportSPCT0007AsAWarning`; `DocumentationTestMethodsUnitTests.AnExportedMethodNamedByNoDiscoveredCase_WhenAnalyzedInMandatoryScope_ShouldNotRequireVerifies`                                                                                                                                                                                                                                                                                                                                                                                                                                                  | Covered |
| B-002    | Editor build parity                                         | `GherkinVsTestConsumerIntegrationTests.SameConfiguration_WhenBuiltLocallyAndWithContinuousIntegrationProperties_ShouldGiveTheSameVerdict`; nothing compares the editor's design-time verdict with the build's                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Partial |
| B-003    | Invalid inputs                                              | `AdoptionSteps.ThenUnavailable`; `AnalysisInputReaderUnitTests.RequiredInputDefects_WhenRead_ShouldMakeAnalysisUnavailable`; `AnalysisInputReaderUnitTests.InvalidPolicy_WhenRead_ShouldReportUnavailableAnalysis`; `AnalysisConfigurationReaderUnitTests.InvalidExplicitMapping_WhenProjected_ShouldRejectIt`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Covered |
| B-004    | Optional Reqnroll                                           | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-005    | Default warning findings                                    | `DocumentationDiagnosticsUnitTests.AgreedRegistry_WhenLoaded_ShouldKeepEveryAssignedDiagnosticAndItsSeverity`; `DocumentationBindingAnalyzerUnitTests.InvalidReservedXml_WhenAnalyzed_ShouldReportOnePreciseFinding`; `DocumentationBindingAnalyzerUnitTests.ConflictingTypeDefaults_WhenAnalyzed_ShouldReportEachDefaultWithoutMemberDuplicates`; `DocumentationTestMethodsUnitTests.ADiscoveredTestMethodWithNoVerifies_WhenAnalyzedInMandatoryScope_ShouldReportSPCT0007AsAWarning`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | Partial |
| B-006    | Informational duplicate findings                            | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-007    | Per-rule severity override                                  | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-008    | Standard Roslyn suppression                                 | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-009    | Suppressed invalid binding                                  | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-010    | Suppressed missing evidence                                 | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-011    | Suppression preserves scope                                 | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-012    | Explicit binding validation                                 | `AdoptionSteps.ThenExplicitValidation`; `AnalysisInputReaderUnitTests.DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-013    | Generated authoring boundary                                | `AdoptionSteps.ThenNoMandatoryAuthoring`; `AnalysisInputReaderUnitTests.DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Covered |
| B-014    | Shared infrastructure boundary                              | `AdoptionSteps.ThenNoMandatoryAuthoring`; `AdoptionSteps.ThenSharedMethodsRequireBindings`; `AnalysisInputReaderUnitTests.DeclarationFacts_WhenSelected_ShouldSeparateValidationFromRequiredAuthoring`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | Covered |
| B-015    | Reasoned exemptions                                         | `AdoptionSteps.ThenUnavailable`; `AnalysisInputReaderUnitTests.InvalidPolicy_WhenRead_ShouldReportUnavailableAnalysis`; `AnalysisInputReaderUnitTests.ReasonedExemption_WhenSelected_ShouldRemainVisibleWithoutCreatingRequiredLinks`; `AnalysisPolicyUnitTests.ReasonedDeclarationExemption_WhenApplied_ShouldPreserveValidationAndExposeItsReason`; `AnalysisPolicyUnitTests.AdditionalRequiredLinks_WhenATestLinkIsExempt_ShouldRetainTheOtherRequirements`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Covered |
| B-016    | Consumer record inputs                                      | `AdoptionSteps.ThenReadsRecords`; `AnalysisInputReaderUnitTests.SuppliedRecords_WhenRead_ShouldUseActualIdentityAndPreserveSelectedScope`; `AnalysisInputAnalyzerUnitTests.ActualAdditionalFiles_WhenAnalyzed_ShouldReadConfiguredConsumerRecordsWithoutInputErrors`; `AnalysisInputReaderUnitTests.ConfiguredColumns_WhenRead_ShouldUseTheirNamesInsteadOfColumnPositions`; `ConsumerSchemasUnitTests.SuppliedSchemaReference_WhenValidated_ShouldUseTheSuppliedDependencyWithoutFetching`; `ConsumerSchemasUnitTests.ConsumerSchemaConstraint_WhenNotSatisfied_ShouldMakeAnalysisUnavailable`; `ConsumerRecordMappingsUnitTests.ConsumerFrontmatterKeys_WhenExplicitlyMapped_ShouldUseTheSuppliedIdentityAndLifecycle`; `ConsumerRecordMappingsUnitTests.FrontmatterAdrProfile_WhenRead_ShouldUseItsDeclaredIdentityLifecycleAndOwner`; `GherkinVsTestConsumerIntegrationTests.ClaimFilesInACentralSpecFeaturesTree_WhenEachProjectIsEvaluated_ShouldReachItAsInputsWithNoBuildProperty` | Covered |
| B-017    | Required input failure                                      | `AdoptionSteps.ThenInputError`; `AdoptionSteps.ThenUnavailable`; `AnalysisInputAnalyzerUnitTests.MissingInputs_WhenAnalyzed_ShouldReportAnErrorWithoutCompilerErrors`; `AnalysisInputReaderUnitTests.MissingSuppliedSchema_WhenRead_ShouldFailInsteadOfUsingAnEmbeddedSchema`; `SchemaInputKindsUnitTests.AFrontmatterSchemasValueThatIsNotAFileName_WhenRead_ShouldFailAtTheConfiguration`; `GherkinVsTestConsumerIntegrationTests.RequiredInputRemoved_WhenBuilt_ShouldFailWithTheInputFailureDiagnostic`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                | Covered |
| B-018    | Input change invalidation                                   | `AdoptionSteps.ThenInvalidated`; `AnalysisInputReaderUnitTests.ChangedInput_WhenReadAgain_ShouldInvalidateContentIdentityAndRetainOriginalSnapshot`; `AnalysisInputReaderUnitTests.ChangedClaim_WhenReadAgain_ShouldUseNewContentsAndRetainTheOriginalCatalog`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Covered |
| B-019    | Private package installation                                | `CodeAnalysisPackageSteps.ThenPackageAssetsAreAvailable`; `CodeAnalysisPackageSteps.ThenNoApplicationRuntimeDependency`; `CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Covered |
| B-020    | Aligned package release version                             | `CodeAnalysisPackageSteps.ThenPackageVersionsMatch`; `CodeAnalysisPackageSteps.ThenBothPackagesArePublishedToNuGetOrg`; `CodeAnalysisReleaseIntegrationTests.PushReleasePackages_WhenRunOnATagPush_ShouldPushAllThreePackagesToNuGetOrgWithTheIssuedKey`; `CodeAnalysisReleaseIntegrationTests.CreateGitHubRelease_ShouldCreateTheReleaseWithoutAttachingPackages`; `CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | Covered |
| B-021    | Contract-based compatibility                                | `CodeAnalysisPackageSteps.ThenPackageVersionEqualityIsNotRequired`; `AnalysisInputReaderUnitTests.ConsumerSchemaVersion_WhenSupplied_ShouldPreserveItWithoutRequiringASpechtPin`; `CodeAnalysisSectionUnitTests.AnalysisSection_WhenAddedToAnExistingPin_ShouldPreserveThePinAndCheckerSettings`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           | Covered |
| B-022    | Supplied analysis policy                                    | `AdoptionSteps.ThenMappedPolicy`; `AnalysisConfigurationReaderUnitTests.ExplicitMappings_WhenProjectingDifferentConsumerKeys_ShouldMapArraysAndLeaveTheOriginalUntouched`; `AnalysisInputReaderUnitTests.ManifestSectionMappings_WhenSupplied_ShouldReadExistingMetadataWithoutChangingItsSchemaVersion`; `AnalysisConfigurationReaderUnitTests.LiteralArrayIndexAndEmptySelection_WhenMapped_ShouldHonorJsonPointersAndPreserveExplicitEmptyArrays`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Covered |
| B-023    | Configuration responsibility                                | `CodeAnalysisPackageSteps.ThenMsBuildSuppliesInputs`; `CodeAnalysisPackageSteps.ThenSeverityAndSuppressionAreStandard`; `CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`; `AnalysisInputAnalyzerUnitTests.MissingInputs_WhenAnalyzed_ShouldReportAnErrorWithoutCompilerErrors`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-024    | Consumer schema ownership                                   | `AdoptionSteps.ThenConsumerSchema`; `AdoptionSteps.ThenNoUpgrade`; `AnalysisInputReaderUnitTests.ConsumerSchemaVersion_WhenSupplied_ShouldPreserveItWithoutRequiringASpechtPin`; `CodeAnalysisSectionUnitTests.AnalysisSection_WhenAddedToAnExistingPin_ShouldPreserveThePinAndCheckerSettings`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            | Covered |
| B-025    | Package-delivered test evidence                             | `CodeAnalysisPackageSteps.ThenEvidenceMethodsAreRecognisedAsTests`; `CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`; `DocumentationBindingAnalyzerUnitTests.RunnerSelectedMethods_WhenAnalyzed_ShouldSeparateExplicitValidationFromRequiredAuthoring`; `GherkinVsTestConsumerIntegrationTests.ArtifactSuppliedThroughSpechtTestEvidence_WhenTheTestProjectRebuilds_ShouldBuildWithNoSpctDiagnostic`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | Covered |
| B-026    | Required-case scope per project                             | Required-case scope per project; `AdoptionSteps.ThenScopeMatchesCategories`; `AdoptionSteps.ThenScopeIsAllCases`; `CaseScopeUnitTests.ARequiredCaseScope_WhenItsProjectIsRead_ShouldOwnACaseExactlyWhenTheTagExpressionHolds`; `CaseScopeUnitTests.AProjectWithoutARequiredCaseScope_WhenRead_ShouldOwnEveryCase`; `CaseScopeUnitTests.AnEmptyOrMalformedRequiredCaseScope_WhenRead_ShouldFailAtTheConfigurationWithTheTagExpressionMessage`; `AnalysisInputAnalyzerUnitTests.AMalformedRequiredCaseScope_WhenAnalyzed_ShouldReportSpct0001WithTheTagExpressionMessage`; `GherkinVsTestConsumerIntegrationTests.RequiredCaseScopeAsACategoryTraitExpression_WhenTheRunIsRecorded_ShouldOwnExactlyTheCasesItsExpressionHolds`; `GherkinVsTestConsumerIntegrationTests.TestProjectWithNoRequiredCaseScope_WhenRebuiltAndRun_ShouldOwnEveryCase`                                                                                                                                              | Covered |
| B-027    | Central scenario tree                                       | `CodeAnalysisPackageSteps.ThenCentralScenariosAreDelivered`; `CodeAnalysisPackageIntegrationTests.ConsumerRoot_WhenItSetsNoScenarioInputProperty_ShouldDeliverTheCentralFeatureTreeAsScenarioInputs`; `CodeAnalysisPackageIntegrationTests.ConsumerRoot_WhenItNarrowsTheScenarioInputProperty_ShouldReplaceTheDefaultAndOmitTheCentralFeatureTree`; `GherkinVsTestConsumerIntegrationTests.ClaimFilesInACentralSpecFeaturesTree_WhenEachProjectIsEvaluated_ShouldReachItAsInputsWithNoBuildProperty`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Covered |
| B-028    | Enforcement entry without exclude                           | Enforcement entry without exclusions; `AdoptionSteps.ThenTheEntryIsAccepted`; `AdoptionSteps.ThenItExcludesNoSource`; `AnalysisInputReaderUnitTests.AnEnforcementEntryWithoutExclude_WhenRead_ShouldExcludeNoSource`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Covered |
| B-029    | Policy rejection names its field                            | A rejected policy field is named; Other input failures keep the generic message; `AdoptionSteps.ThenTheFailureHasTheMessage`; `AnalysisInputReaderUnitTests.ARejectedEnforcementField_WhenRead_ShouldFailWithItsFieldAndFault`; `AnalysisInputAnalyzerUnitTests.AnUnsupportedEnforcementRole_WhenAnalyzed_ShouldReportSpct0001WithTheRoleMessage`; `AnalysisInputReaderUnitTests.AMissingSelectedFeatureInput_WhenRead_ShouldKeepTheGenericMessage`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Covered |
| B-030    | A renamed schema named by the manifest                      | `CodeAnalysisPackageSteps.ThenValidatedAgainstTheNamedFile`; `CodeAnalysisPackageSteps.ThenReadInPlace`; `SchemaInputKindsUnitTests.AManifestNamedSchemaWithNoInputKind_WhenRead_ShouldBeTheSchemaFeatureRecordsAreValidatedAgainst`; `SchemaInputKindsUnitTests.AFileTheManifestNamesForTwoKinds_WhenRead_ShouldBeTheSchemaForEachKind`; `CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryCompilerAssetsAndNoRuntimeDependencies`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Covered |
| B-031    | An explicit input kind wins over the manifest               | `CodeAnalysisPackageSteps.ThenValidatedAgainstTheExplicitFile`; `CodeAnalysisPackageSteps.ThenNoInputFailure`; `CodeAnalysisPackageSteps.ThenAnInputFailure`; `SchemaInputKindsUnitTests.AnExplicitInputKind_WhenTheManifestNamesAnotherFileForTheKind_ShouldWinOverTheManifest`; `SchemaInputKindsUnitTests.TheManifestNamedFileExplicitlyGivenItsKind_WhenRead_ShouldBeTheKindsSchemaAndNotADuplicate`; `SchemaInputKindsUnitTests.TwoInputsExplicitlyGivenOneKind_WhenRead_ShouldFailAsADuplicatedInput`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                | Covered |
| B-032    | A leftover default schema beside a renamed one              | `CodeAnalysisPackageSteps.ThenValidatedAgainstTheNamedFile`; `CodeAnalysisPackageSteps.ThenNoInputFailure`; `SchemaInputKindsUnitTests.ADefaultNamedSchemaBesideTheFileTheManifestNames_WhenRead_ShouldNeitherBeTheKindsSchemaNorADuplicate`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               | Covered |
| B-033    | A schema file the manifest does not name                    | `CodeAnalysisPackageSteps.ThenReadAsTheKind`; `SchemaInputKindsUnitTests.ASchemaNoManifestEntryNames_WhenRead_ShouldTakeTheKindItsFileNameGives`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           | Covered |
| B-034    | A manifest-named schema that is not delivered               | `CodeAnalysisPackageSteps.ThenAnInputFailureOnTheManifest`; `CodeAnalysisPackageSteps.ThenTheDefaultNamedFileIsNotUsed`; `CodeAnalysisPackageSteps.ThenUnavailable`; `CodeAnalysisPackageSteps.ThenNoInputFailure`; `SchemaInputKindsUnitTests.AManifestNamedSchemaOfAnAnalysedKindThatIsNotDelivered_WhenRead_ShouldFailWithoutUsingTheDefaultNamedFile`; `SchemaInputKindsUnitTests.AManifestNamedSchemaOfAKindTheAnalysisNeverReadsThatIsNotDelivered_WhenRead_ShouldNotFail`; `SchemaInputKindsUnitTests.AManifestNamedSchemaThatIsNotDelivered_WhenAnExplicitInputSuppliesItsKind_ShouldNotFail`; `AnalysisInputAnalyzerUnitTests.MissingInputs_WhenAnalyzed_ShouldReportAnErrorWithoutCompilerErrors`                                                                                                                                                                                                                                                                                | Covered |
| B-035    | An unrecognized claim status leaves analysis available      | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-036    | An unrecognized Feature lifecycle leaves analysis available | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-037    | A mapped claim status                                       | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-038    | An annotated status is not read by its first word           | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-039    | An empty claim status                                       | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-040    | A rejected claim status mapping is named                    | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-060    | Collection stays on by default                              | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-061    | Opting a project out of runner collection                   | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-062    | No runner configuration when opted out                      | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-063    | Supplied inputs survive the opt-out                         | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-064    | An opted-out project reads as one with no evidence          | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-070    | Unselected compilation is reported                          | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-071    | Unselected compilation is information by default            | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-072    | Undeclared target framework is unselected                   | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-073    | Empty project list                                          | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-074    | Explicit binding in an unselected compilation               | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |
| B-075    | Unselected compilation is not coverage                      | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Missing |

## 10. Lessons / Spec Deltas

<!-- last written by: spec-author, 2026-12-10 (item 0456, decision 0014); spec-author, 2026-12-10 (item 0455, decision 0013); spec-author, 2026-12-10 (item 0457, decision 0012); spec-author, 2026-12-09 (item 0453, decision 0009); spec-author, 2026-12-04 (item 0449, analyzer setup documented); spec-author, 2026-11-11 (item 0434, decision 0008) -->

2026-12-10: spike item 0455, outside report #651 point 5. A claim Status cell
outside the analyzer's closed vocabulary, an annotated or misspelt status
included, made the whole snapshot unavailable with the generic SPCT0001 at the
Feature file, although the checker accepts the cell and 0201-F1 B-020 already
reads an unknown explicit state as ineligible. B-035 to B-040 make an unknown
claim or Feature lifecycle ineligible with the snapshot available, add
`records.claimStatuses` for exact consumer spellings, read an empty cell as
omitted lifecycle, and reject an invalid `claimStatuses` entry with SPCT0001
naming the field. The repository owner chose the four behaviours
([decision 0013](decisions/0013-an-unrecognized-claim-status-is-ineligible-not-an-input-failure.md));
the `claimStatuses` rejections are the spec-author's. § 5 row 8 names the boundaries left unruled. § 7's sentence that
unknown lifecycle values are input findings now covers ADR lifecycle only;
B-003, B-017 and B-029 still hold, and 0201-F1 B-019 and B-020 are unchanged.
Owed to the `test-writer`: § 8 and § 9's rows for B-035 to B-040. Owed to the
`implementer`: the record and Gherkin catalog readers, the policy reader, and
`docs/configuration.md`, which does not yet say that a configured `withdrawn`
or `superseded` marker is also a claim status spelling.

2026-12-10: item 0457, outside report #651 point 9. With `codeAnalysis.projects`
empty, or a project or target framework left out of it, analysis reported
nothing, SPCT0001 included, so an unselected compilation read as a clean one.
B-070 to B-075 keep selection opt-in, C-3 preserved, and add the
unselected-compilation diagnostic: once per compilation, information by
default, for an undeclared project, an undeclared target framework and an
empty list alike; its explicit bindings stay unvalidated and nothing in it is
coverage. The repository owner ruled the same day by selecting "Keep opt-in
selection", "New Info diagnostic", "Stay unvalidated" and "Same as undeclared"
([decision 0012](decisions/0012-an-unselected-compilation-is-reported-not-analysed.md)).
B-001, B-012 and B-022 still hold: B-012's analyzed project is a selected
compilation. Owed to the `test-writer`: § 8 and § 9's rows for B-070 to B-075.
Owed to the `implementer`: the diagnostic, its page and the package guide note,
in item 0482.

2026-12-10: spike item 0456, outside report #651 point 8. The package
registered its MTP and VSTest runner integration for every test project with
no switch, so a consumer whose run the collector broke could not keep the
analyzer without it. B-060 to B-064 and C-8 add `SpechtCollectTestEvidence`,
default `true`: `false` removes both runners' integration and the runner
configuration, keeps supplied evidence and analysis inputs, and leaves the
project reading as one with no evidence collected
([decision 0014](decisions/0014-one-property-opts-a-project-out-of-runner-evidence-collection.md)).
The repository owner ruled the same day, by selecting options to four
questions: one property for both runners; that property and its default; no
artifact and no new diagnostic; and the two reproduced runner defects cut as a
bug of their own, owned by `0201-F3` (§ 5 row 15). B-015, B-016, B-025 and
`0201-F3` B-017 and B-022 still hold. OQ-6 asks whether MTP registration should
also require `SpechtRoot`. Owed to the `test-writer`: § 8 and § 9's rows for
B-060 to B-064. Owed to the `implementer`: the conditions in
`Specht.CodeAnalysis.targets` and the package guide in
`src/codeanalysis/README.md`.

2026-12-09: item 0453, outside report #651 point 3. The package delivered a
schema file with the kind `schema:` plus its file name and ignored the
manifest's `frontmatterSchemas`, so a renamed Feature schema left analysis
unavailable until an `AdditionalFiles Update` set the kind. B-030 to B-034 and
C-5 move the kind to the analyzer: explicit metadata, then the manifest, then
the file name, the schema read in place, and a kind the manifest names but
whose file is not delivered is a missing input when the analysis validates
against that kind (B-034)
([decision 0009](decisions/0009-schema-input-kinds-come-from-the-manifest.md)).
The workaround keeps its verdict under B-031. B-016, B-017 and B-024 still
hold. The repository owner ruled the same day, by selecting options to three
questions: the analyzer reads the top-level `frontmatterSchemas`; a named file
that is not delivered fails with SPCT0001 (OQ-3, resolved); and that failure
applies only to a kind the analysis validates against. Owed to the
`test-writer`: § 8 and § 9's rows for B-030 to B-034. Owed to the
`implementer`: the props kind, the resolution in `AnalysisInputReader`, and the
package guide's "Current workarounds" section in `src/codeanalysis/README.md`.
Review finding 1, the same day: § 7 now states that B-034's SPCT0001 is
reported on `.specht/manifest.json` with the generic input-failure message.

2026-12-04: item 0449. The package guide, the SPCT0001 page and
`docs/configuration.md` now document current setup: XML binding comments are
read only with `GenerateDocumentationFile`, whose CS1591 a consumer may
suppress through `NoWarn`; a diagnostic on an AdditionalFile takes a global
analyzer configuration file or `NoWarn`, not an `.editorconfig` section; an
`AdditionalFiles Update` setting `SpechtInputKind` and an added
`SpechtInputExclude` pattern are workarounds; and a mapping moves only where
the analyzer reads, never the checker's obligations
([ADR-0023](../../../.spec/adr/0023-codeanalysis-is-the-only-csharp-specific-manifest-section.md)).
A synthetic consumer of `0.8.5-preview-g3c1070dc0f`, packed from base
`0e1b0c97`, confirmed each: without the property, SPCT0013 and no SPCT0004,
and `DocumentationMode=Parse` alone changed nothing; with it, SPCT0004 and
CS1591, then SPCT0004 alone under `NoWarn`; `.editorconfig` left SPCT0001 an
error, a global configuration lowered it and `NoWarn` cleared it, while a
source diagnostic followed `.editorconfig`; a renamed schema and an extra
`.spec/README.md` reported SPCT0001 until each workaround; and the checker
failed an `identifiers.epic` with no epic schema hash, and ignored one under
`codeAnalysis`. No claim or scenario changed: behaviour is unchanged, and
parse options, analyzer defaults, schema semantics and enforcement scope are
out of the item's scope. Native schema-kind and exclusion support stay owed
to items 0453 and 0454.

2026-11-11: item 0434. B-028 reads an `enforcement` entry with no `exclude`
as excluding no source, and B-029 makes a rejected policy field report SPCT0001
with a message naming the field and its fault; C-4 keeps paths and consumer
values out of it, and § 5 row 5 keeps the generic text for every other input
failure. The owner chose both in answer to two questions
([decision 0008](decisions/0008-policy-rejections-name-their-field.md)). B-003,
B-017 and B-022 still hold. Owed to the `test-writer`: § 9's rows for B-028 and
B-029. Owed to the `implementer`: the reader, the selection and the catch in
`AnalysisInputReader`, and the `docs/configuration.md` and SPCT0001 pages.
[Lesson 0003](lessons/0003-policy-rejections-reached-the-consumer-as-the-generic-message.md)
records the finding.

2026-11-08: item 0302 review, round 1, finding 4. [Decision 0004](decisions/0004-consumer-inputs-completeness.md)
carries a dated amendment. The owner resolved `0201-F5` OQ-5:
"Accept OQ-5 default". In the recorder's reading, completeness now counts only
each declared test project's combinations, one with a `requiredCaseScope` or
named by a `verifies` enforcement entry (`0201-F5` B-011, B-036, C-3). § 5 row 4
excludes an export from another declared project. No claim or scenario
changed: B-016 to B-018 cite decision 0004, and none states per-combination
completeness.

2026-11-06: B-001 and B-005 were inert for a discovered test method with no
`verifies`: authoritative recognition required an eligible binding, so the
mandatory role never reached the method it exists for. 0201-F3 § 7 now states
that recognition includes every method a discovery case names. The claims and
the scenarios are unchanged: B-005's outline already lists a missing required
binding, and B-005 stays Partial while its steps are unbound. [Lesson 0002](lessons/0002-recognition-reads-the-runners-discovered-cases.md)
records the finding.

2026-11-01: B-020 and its scenario no longer attach the packages to the GitHub
Release: the repository owner removed the attachment and the release job's
package download ([`0055-F6` decision 0009](../../../.build/Releasing/.spec/decisions/0009-the-github-release-carries-no-package.md));
nuget.org holds both packages. The scenario's last step now says both are
published. Owed to the `implementer`: § 7's sentence that the release workflow
"attaches both to the GitHub Release", which also still names GitHub Packages
as the feed. Owed to the `test-writer`: § 9's B-020 row, which names
`ThenBothPackagesAreAttached`, and the binding for the amended step. Both
delivered 2026-11-01 in item 0333.

2026-10-23: B-027 widens the default scenario input glob to a central
`.spec/features` tree, so a consumer keeping claims there sets no build property.
Decision 0007 records it.

2026-10-23: B-026 adds each selected test project's required-case scope, a
Gherkin tag expression over case categories, under 0201-F3 decision 0002.

2026-10-23: B-025 and its scenario require evidence declared through the
`SpechtTestEvidence` item to reach the analyzer's test-method recognition. The
package and the analyzer named the evidence input differently, and no claim
covered the route between them. [Lesson 0001](lessons/0001-package-evidence-reaches-the-analyzer.md)
records the finding.

2026-10-20: B-020 and its scenario now require the release pipeline to publish
and attach both packages, closing the gap between the pack test and a release.

2026-10-18: amended B-022 and B-024 and their scenarios following the owner's
correction: consume the consumer repository's supplied schemas and schema version,
including bring-your-own schemas. Analyzer adoption neither introduces a Specht
schema version nor requires a consumer upgrade. Decision 0005 records the reversal.
OQ-1 records explicit mappings over existing consumer configuration as the policy input.

## 11. Open Questions

<!-- last written by: spec-author, 2026-12-10 (OQ-6 added, item 0456); spec-author, 2026-12-09 (OQ-3 added and resolved, item 0453); spec-author, 2026-10-18 -->

| ID   | Question                                                                                                                                                                   | Blocks                    | Resolution                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| ---- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| OQ-1 | Which deployment identity, packages, input transport and configuration surface ship first?                                                                                 | None for policy transport | RESOLVED, 2026-10-17: decision 0005 selects private Specht.CodeAnalysis installation, aligned releases and manifest-owned policy. REOPENED IN PART, 2026-10-18: the owner requires consumer-supplied schemas and their versions, including bring-your-own schemas, with no imposed schema adoption, upgrade or pin change. Installation, aligned releases, MSBuild input delivery and Roslyn reporting remain settled. RESOLVED, 2026-10-18: the owner selected existing consumer configuration through explicit mappings. The owner subsequently confirmed a new codeAnalysis manifest section, without a schema 0.3.0 bump. Build integration supplies configuration and explicit mappings; consumer schema metadata retains its existing meanings. |
| OQ-2 | What severities, exclusions and suppressions allow gradual adoption?                                                                                                       | None for policy           | RESOLVED, 2026-10-17: decisions 0001 through 0003 settle reporting and coverage. Decision 0005 retains MSBuild root/input delivery and standard Roslyn severity/suppression. Its 2026-10-18 reversal retains the new analysis section while removing a schema bump or consumer pin change; OQ-1 records the owner-selected explicit mappings over existing consumer configuration.                                                                                                                                                                                                                                                                                                                                                                    |
| OQ-3 | When the manifest's `frontmatterSchemas` names a file for a kind that is not delivered, does a file whose name gives that kind supply it, or is the kind's schema missing? | B-034                     | Opened 2026-12-09, proceeding on the file-name source supplying the kind. RESOLVED, 2026-12-09: the repository owner selected "Fail with SPCT0001": the kind's schema is a missing input, reported as SPCT0001 with analysis unavailable, and no default-named file stands in for it (B-034, decision 0009). Narrowed, 2026-12-09: the owner selected "Only kinds analysis reads"; a named `task` or `epic` file that is not delivered is no failure.                                                                                                                                                                                                                                                                                                 |
| OQ-6 | Should the package register the MTP collector only when `SpechtRoot` is set, as it registers the VSTest logger?                                                            | None for B-060 to B-064   | Opened 2026-12-10, proceeding on no change: MTP registration keeps today's condition, and the opt-out applies whatever `SpechtRoot` holds.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |

## 12. Sign-off

<!-- last written by: spec-reviewer, 2026-12-09 (item 0453 review, round 2); spec-reviewer, 2026-12-09 (item 0453 review); spec-reviewer, 2026-12-04 (item 0449 review); spec-reviewer, 2026-11-08 (item 0302 merged with the decision 0004 amendment) -->

| Section                                  | Status | Reviewer      | Note                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| ---------------------------------------- | ------ | ------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1-12                                     | 🟡     | Pending       | Owner selected the model; this decomposed Feature has not received detailed agreement or implementation sign-off.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| 3, 7-10 (B-020, `0055-F6` decision 0009) | 🟢     | spec-reviewer | Independent round 1, 2026-11-01, of the uncommitted decision 0009 delta of item 0333 over `46b3dec4`; this row covers that delta only, and the Feature-wide row above stands. B-020 is amended in place, dated, with what it was, and Status `Amended`; its scenario's last step reads "both are published to nuget.org", and `CodeAnalysisPackageSteps.ThenBothPackagesArePublishedToNuGetOrg` binds that exact text and reads the generated `publish` job's `NuGet/login@v1` step and its `./build.cmd --target PushReleasePackages` run. The code agrees: `PushReleasePackages` derives both files from each project's `PackageId` and requires both before either push to nuget.org, and `CreateGitHubRelease` passes no file (`.build/SpechtBuild.Release.cs` lines 73-145). § 7 now names nuget.org and the `publish` job and says the Release attaches neither, removing the stale GitHub Packages wording. § 8 and § 9 cite tests that exist: `PushReleasePackages_WhenRunOnATagPush_ShouldPushAllThreePackagesToNuGetOrgWithTheIssuedKey` and `CreateGitHubRelease_ShouldCreateTheReleaseWithoutAttachingPackages` in `test/build.tests`, `ThenPackageVersionsMatch` and `ThenBothPackagesArePublishedToNuGetOrg` in `test/acceptance`; the retired `ThenBothPackagesAreAttached` and `ReleaseWorkflow_WhenPackagesArePresent_ShouldPushAndAttachBothAndFailClosedIfOneIsMissing` appear in no test. No id is added or renumbered. Non-blocking: P3 (spec-author) the § 10 entry (lines 578-585) still lists the § 7 sentence and the § 9 row and binding as owed, which this diff delivers; append that they were delivered 2026-11-01 in item 0333. |
| 9 (item 0302)                            | 🟢     | spec-reviewer | Item 0302, 2026-11-08, approved at `316a38b4`. B-002 stays Partial, with the editor half named in its row. The decision 0004 follow-up is closed by its amendment (`3c2719dc`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| 5, 10 (decision 0004 amendment, round 2) | 🟢     | spec-reviewer | Decision 0004 amendment, round 2, 2026-11-08, the uncommitted diff over `d170d6bb` - approved; this row covers that delta only (§ 5 row 4, § 10, the frontmatter `updated` and decision 0004), and the rows above stand. The round 1 finding is resolved: `## Affects` is byte-for-byte as at `d170d6bb`, the note that the amendment also affects `0201-F5` B-036, B-037 and C-3 sits in the amendment, and its closing sentence, that the text above is unedited except the dated line under Reversal, is true of the diff. The amendment still states the resolved `0201-F5` OQ-5 default in its own terms, agreeing with `0201-F5` B-011, B-036, B-037 and C-3; the owner's words are the quote "Accept OQ-5 default" alone, and the narrowing is the recorder's reading. No claim, scenario, § 7 to § 9 text or code changed. Item 0302 review round 1 finding 4 is closed. Supersedes the round 1 row, now under Review history. The self-check was not run in review.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| 10 (item 0449)                           | 🟢     | spec-reviewer | Item 0449, 2026-12-04, commits `3c1070dc` and `70446f6f` over `0e1b0c97`; this row covers that delta only, and the rows above stand. All five acceptance criteria are met by the package guide, `docs/SPCT0001.md`, `docs/configuration.md` and the § 10 entry, which retains the synthetic-consumer evidence. Statements agree with `build/Specht.CodeAnalysis.props` (schema kind from the file name, `SpechtInputExclude`, no parse-option change), `DeclarationCommentAnalyzer`, `AnalysisPolicyReader` and ADR-0023; nothing in the item's out of scope changed. No claim, scenario or id is added or renumbered; both commit bodies open `Delivers 0449`; links and anchors resolve. Non-blocking: the guide and `docs/configuration.md` say the checker never reads `codeAnalysis.mappings`, but `specht evidence` does (`src/tool/Features/Evidence/EvidencePolicy.cs`); say that no check rule reads it. Before the pull request opens, item 0449 still needs `status: done` and `closed:`. The self-check was not run in review.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| 3-10 (item 0453, round 2)                | 🟢     | spec-reviewer | Item 0453 round 2, 2026-12-09, commit `f1f4fc30` over `048be939`; supersedes the round 1 row, now under Review history, and the rows above stand. Finding 1 is resolved: § 7 states that B-034's SPCT0001 is reported on the manifest's path with the generic message, and § 10 records the delta; `AManifestNamedSchemaOfAnAnalysedKindThatIsNotDelivered_WhenRead_ShouldFailWithoutUsingTheDefaultNamedFile` asserts the failure on the fixture manifest `config/consumer.json`, so its `feature` row now fails without the check, where it would otherwise fail at the Feature record; the B-034 step "an input failure for the missing Feature schema" binds the new `ThenAnInputFailureOnTheManifest`, which requires `.specht/manifest.json(` before `error SPCT0001`, and § 9 names it. Finding 3 is resolved: the package guide gives the `.json` case and the explicit stand-in, and `docs/SPCT0001.md` lists the case and its location, agreeing with `AnalysisInputReader`. No claim, scenario text, id or production code changed; the commit body opens `Delivers 0453` and cites B-034. The 16 unit cases pass at `f1f4fc30`; the coordinator reports a lone full `./build.sh` there green with no SPCT0001 line. Finding 2 stays non-blocking (`test-writer` or `spec-author`): a null or non-string `frontmatterSchemas` value fails the analysis, a branch no claim states and no test pins. Before the pull request opens, item 0453 still needs `status: done` and `closed:`.                                                                                                                                                               |

### Review history

| Section                                  | Status | Reviewer      | Note                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| ---------------------------------------- | ------ | ------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 3-10 (item 0453, round 1)                | 🟡     | spec-reviewer | Item 0453, 2026-12-09, commits `ecd2e196` to `048be939` over `c7d20077`; this row covers that delta only, and the rows above stand. `AnalysisInputReader` gives kinds explicit, then manifest, then file name, as § 7 and decision 0009 state, reads the top-level `frontmatterSchemas` (ADR-0023) and fails only for `feature`, `adr` and `configuration` (B-030 to B-034, OQ-3); the props deliver the unqualified `schema` kind (§ 5 row 6); no defaults fill the key (§ 5 row 7); the schema is read in place with the isolated registry (C-3, C-5). Every § 9 row names tests that exist; the 16 unit cases pass, and a full `./build.sh` in the worktree at `048be939` ran Specht, Format, CodeAnalysis and all three tiers green. Commit bodies cite the item and claims. Draft on finding 1: B-034's failure is attached to the manifest's path with the generic message, which § 7 does not state and no test pins; the step for "an input failure for the missing Feature schema" accepts any SPCT0001, and the theory's `feature` row passes without the check. `spec-author`: state the location in § 7; `test-writer`: assert `.specht/manifest.json` in `AManifestNamedSchemaOfAnAnalysedKindThatIsNotDelivered_WhenRead_ShouldFailWithoutUsingTheDefaultNamedFile` and in `ThenAnInputFailure`. Non-blocking: a non-string or null `frontmatterSchemas` value fails the analysis, a branch no claim states and no test pins (`test-writer`, or `spec-author` to state it); the package guide omits the `.json` derivation and the explicit-kind exemption from its must-be-present sentence, and `docs/SPCT0001.md` does not list the case (`implementer`). Before the pull request opens, item 0453 still needs `status: done` and `closed:`. |
| 5, 10 (decision 0004 amendment, round 1) | 🔴     | spec-reviewer | Decision 0004 amendment, 2026-11-08, the uncommitted diff over `d170d6bb`; this row covers that delta only (§ 5 row 4, § 10, the frontmatter `updated` and decision 0004), and the rows above stand. Blocked on one finding, `spec-author`: the amendment says "the body above is unedited", but the diff adds a dated line to the record's `## Affects` section, so the accepted body is edited and the record states otherwise; move that line into the amendment, as the other amended decisions keep their sections as written, and leave `## Affects` as it is at `d170d6bb`. Otherwise the amendment's three bullets state the resolved `0201-F5` OQ-5 default in its own terms and agree with `0201-F5` B-011, B-036, B-037 and C-3 and its § 10 entries of 2026-11-08; the owner's words are the quote "Accept OQ-5 default" alone, and the narrowing is labelled the recorder's reading in the record and in § 10. § 5 row 4 excludes only what `0201-F5` B-036 already requires no export for. No claim, scenario, § 7 to § 9 text or code changed, and B-016 to B-018 state no per-combination completeness. Round 1 finding 4 of the item 0302 review closes when this finding does.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |

## Tasks

- [0242: Implement analysis configuration and consumer input policy](../.issue/0242-analysis-policy-inputs.yml)
- [0243: Package CodeAnalysis and deliver editor and build inputs](../.issue/0243-codeanalysis-package-delivery.yml)
- [0250: Publish Specht.CodeAnalysis with the repository release](../.issue/0250-publish-codeanalysis-package.yml)
- [0251: Adopt Specht.CodeAnalysis in the engine and CLI](../.issue/0251-analyze-engine-cli.yml)
- [0263: Deliver a central .spec/features tree as scenario inputs by default](../.issue/0263-central-feature-tree-default-scenario-input.yml)
- [0302: Prove native Gherkin claims with xUnit v2 VSTest evidence in one packaged consumer](../.issue/0302-packaged-gherkin-vstest-consumer-fixture.yml)
- [0410: Recognise a discovered test method that carries no verifies](../.issue/0410-recognise-a-test-method-missing-verifies.yml)
- [0480: Opt a test project out of runner evidence collection](../.issue/0480-opt-out-of-runner-evidence-collection.yml)
- [0482: Report a compilation the analysis policy does not select](../.issue/0482-report-an-unselected-compilation.yml)

## Scoring

| Field | Value | Basis           |
| ----- | ----- | --------------- |
| value | 0     | Not yet scored. |
| risk  | 0     | Not yet scored. |

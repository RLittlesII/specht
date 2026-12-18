---
title: "Specification: Test evidence adapters"
description: "Map explicit test-method bindings to runner evidence across .NET test frameworks without requiring Gherkin."
type: feature
id: "F3"
epic: "0201"
spec_status: approved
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
depends_on: ["F1", "F2"]
blocks: ["F4", "F5", "F6", "F7"]
spikes: []
created: "2026-10-17"
updated: "2026-12-18"
github_issue: null
synced_at: null
---

# Specification: Test evidence adapters

## 1. Business Goal

<!-- last written by: spec-author, 2026-10-18 -->

Map explicit test-method bindings to discovered and executed test cases across .NET runners. Maintainers can inspect which cases a method represents, which runner outcomes were observed, and whether those artifacts still describe the current build inputs.

## 2. User Needs

<!-- last written by: spec-author, 2026-10-18 -->

| #   | Persona             | Need                                                                                               | Pain Point Today                                                 |
| --- | ------------------- | -------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------- |
| 1   | Consumer maintainer | Inspect current test-case and execution evidence for explicitly bound methods across .NET runners. | References and test names can drift without an inspectable link. |

### Assumptions

| ID  | Assumption                                                                                                                                                            |
| --- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| A-1 | The owner-selected project homes are Analyzers, CodeFixes and deployment CodeAnalysis (ADR-0016); implementation internals are defined by the owning Feature designs. |

## 3. Acceptance Criteria

<!-- last written by: spec-author, 2026-12-17 (B-046, 0201-F3 OQ-13 answered) -->

| ID    | Claim                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Source                                                      | Status  |
| ----- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------- | ------- |
| B-001 | Given a bound xUnit fact in a selected test project without Reqnroll, this Feature ensures its discovered test case is linked to that method and claim.                                                                                                                                                                                                                                                                                                                     | Epic 0201; decision 0001 in 0201-F1                         | Active  |
| B-002 | Given a bound xUnit theory discovering two data rows without Reqnroll, this Feature ensures both test cases link to the same bound method without treating them as two methods.                                                                                                                                                                                                                                                                                             | Epic 0201; decision 0001 in 0201-F1                         | Active  |
| B-003 | Given a bound Playwright .NET test with conforming runner evidence and no Reqnroll, this Feature links the discovered case through its CSharp method to the declared claim.                                                                                                                                                                                                                                                                                                 | Epic 0201; decision 0001 in 0201-F1; decision 0001          | Amended |
| B-004 | Given a selected test project with missing collection integration or insufficient case/method metadata, this Feature reports unavailable or unresolved evidence rather than empty complete coverage.                                                                                                                                                                                                                                                                        | Epic 0201; decision 0001 in 0201-F1; decision 0001          | Amended |
| B-005 | Given two discovered cases with duplicate display names but distinct runner identities, this Feature ensures they remain distinct and correlate through runner identity and method metadata.                                                                                                                                                                                                                                                                                | Epic 0201; decision 0001 in 0201-F1                         | Active  |
| B-006 | Given supplied discovery or results, this Feature checks their source, assembly and configuration identities against the current analysis inputs.                                                                                                                                                                                                                                                                                                                           | 0201-F6 decision 0004                                       | Active  |
| B-007 | Given conforming runner evidence from a .NET test framework, this Feature maps case and method identities through the common evidence contract without a framework-name allowlist.                                                                                                                                                                                                                                                                                          | Decision 0001                                               | Active  |
| B-008 | Given runtime-only parameterized test cases, this Feature leaves case enumeration incomplete until the runner supplies the cases and never invents cases or counts.                                                                                                                                                                                                                                                                                                         | Decision 0001                                               | Active  |
| B-009 | Given collected test evidence, this Feature reads versioned JSON carrying runner case IDs, method metadata, project/framework identity, source/assembly/configuration fingerprints, adapter version and run identity.                                                                                                                                                                                                                                                       | Decision 0001                                               | Active  |
| B-010 | Given a bound xUnit v2 theory discovered under VSTest, this Feature records each theory case with its own stable runner case identity linked to the bound method.                                                                                                                                                                                                                                                                                                           | Consumer request #256; decision 0001; OQ-3                  | Active  |
| B-011 | Given a VSTest run of a bound xUnit v2 theory, this Feature records each case's execution outcome against that case's own runner identity.                                                                                                                                                                                                                                                                                                                                  | Consumer request #256; decision 0001; OQ-3                  | Active  |
| B-012 | Given a bound test method compiled from a source file outside its test project's directory, this Feature resolves its method identity and repository-relative source location.                                                                                                                                                                                                                                                                                              | Consumer request #256                                       | Active  |
| B-013 | Given a VSTest case that failed, was skipped or was not executed, this Feature records that outcome and never records the case as passed.                                                                                                                                                                                                                                                                                                                                   | Consumer request #256; 0201-F5 decision 0002                | Active  |
| B-014 | Given a bound method for which VSTest discovered no case, this Feature reports its discovery as unavailable or incomplete rather than as a passing or complete empty set.                                                                                                                                                                                                                                                                                                   | Consumer request #256; decision 0001                        | Active  |
| B-015 | Given a bound theory with one passing case and another failed, skipped or missing case, this Feature keeps the outcomes per case and never reduces them to one method-level outcome.                                                                                                                                                                                                                                                                                        | Consumer request #256; 0201-F5 decision 0002                | Active  |
| B-016 | Given Reqnroll-generated tests executed under VSTest, this Feature records their discovered cases and outcomes in the common evidence contract without bindings on generated code.                                                                                                                                                                                                                                                                                          | Consumer request #256; 0201-F4 B-008                        | Active  |
| B-017 | Given a clean checkout with a selected xUnit v2/VSTest project holding an authored `verifies` relationship, mandatory `testMethod`/`verifies` enforcement and warnings-as-errors, this Feature lets the initial build succeed without evidence or a diagnostic suppression, enforcing every shape, grammar and resolution check but not the mandatory `testMethod`/`verifies` role while recognition is provisional (no evidence, stale evidence or another configuration). | Consumer request #256                                       | Amended |
| B-018 | Given an evidence artifact whose recorded inputs no longer match the current analysis inputs, this Feature reports it as stale with a diagnosis naming the rebuild, discovery and run steps that regenerate it, and the analyzer treats it as provisional recognition, not authoritative.                                                                                                                                                                                   | Consumer request #256; 0201-F6 decision 0004                | Active  |
| B-019 | Given a clean checkout with a selected xUnit v2/VSTest project holding an authored `verifies` relationship, mandatory `testMethod`/`verifies` enforcement and warnings-as-errors, this Feature supplies current passing evidence for that relationship after the documented build, discovery, run and analysis sequence, without hand-written evidence or a pre-existing cache.                                                                                             | Consumer request #256                                       | Amended |
| B-020 | Given an evidence artifact from one run, this Feature records for each discovered case its categories (Reqnroll scenario tags mapped to `Category` traits, or xUnit `Trait("Category", ...)` values) and, separately, whether that run selected it, each with its project, assembly and source provenance.                                                                                                                                                                  | Consumer request #256; decision 0002                        | Amended |
| B-021 | Given evidence artifacts from several projects' runs over the same claim files, this Feature combines them while keeping every project's case keys distinct and never merging identities across projects.                                                                                                                                                                                                                                                                   | Consumer request #256; decision 0002                        | Amended |
| B-022 | Given a clean checkout with a selected xUnit v2/VSTest project holding an authored `verifies` relationship, mandatory `testMethod`/`verifies` enforcement and warnings-as-errors and no evidence collected yet, this Feature reports reconciliation incomplete with a diagnosis naming the build, discovery and run steps that produce the evidence.                                                                                                                        | Consumer request #256                                       | Active  |
| B-023 | Given a global package reference and a Release configuration that excludes the test sources and test packages, this Feature lets the Release build succeed without evidence or a diagnostic suppression.                                                                                                                                                                                                                                                                    | Consumer request #256                                       | Active  |
| B-024 | Given a Release build beside an evidence artifact left by a Debug build, this Feature never uses that artifact as Release evidence for the analyzer; `specht evidence` selection by configuration is not part of this claim.                                                                                                                                                                                                                                                | Consumer request #256; B-006                                | Active  |
| B-025 | Given a project's declared required-case scope, this Feature marks the discovered case keys whose categories match its tag expression as owned by that project, independently of which cases its run selected.                                                                                                                                                                                                                                                              | Consumer request #256; decision 0002                        | Active  |
| B-026 | Given a run whose recorded selection does not cover every case key its project owns, this Feature reports an incomplete-run diagnosis for that run.                                                                                                                                                                                                                                                                                                                         | Consumer request #256; decision 0002                        | Active  |
| B-031 | Given a Microsoft.Testing.Platform test application targeting net10.0 or net11.0 on Microsoft.Testing.Platform 2.0.0 or a later 2.x, this Feature's collector writes an evidence artifact recording the outcomes of the tests that application ran.                                                                                                                                                                                                                         | Report #651; item 0481; decision 0011                       | Active  |
| B-032 | Given a Microsoft.Testing.Platform test application whose resolved Microsoft.Testing.Platform is a 2.x at or above 2.0.0 and below the version the package is built with, this Feature's package adds no compiler error and no assembly version conflict to its build.                                                                                                                                                                                                      | Report #651; item 0481; decision 0011                       | Active  |
| B-033 | Given a Microsoft.Testing.Platform test application on a supported target framework, this Feature's package adds only the collector's registration assembly to its compile references.                                                                                                                                                                                                                                                                                      | Report #651; item 0481; decision 0011                       | Active  |
| B-034 | Given a Microsoft.Testing.Platform test application, this Feature's package leaves the System.Text.Json and Microsoft.Testing.Platform versions the application resolves the same as without the package.                                                                                                                                                                                                                                                                   | Report #651; item 0481; decision 0011                       | Active  |
| B-035 | Given a Microsoft.Testing.Platform test application targeting a framework other than net10.0 or net11.0, this Feature registers no collector, and the application builds and runs its tests as it does without the package.                                                                                                                                                                                                                                                 | Item 0481; decision 0011                                    | Active  |
| B-036 | Given a collector that fails in a supported test session, including when its assemblies cannot be loaded, this Feature leaves the tests that session runs and its outcome unchanged.                                                                                                                                                                                                                                                                                        | Report #651; item 0481; decision 0011                       | Active  |
| B-037 | Given a collector that fails in a supported test session, this Feature writes no evidence artifact for that session.                                                                                                                                                                                                                                                                                                                                                        | Item 0481; decision 0011                                    | Active  |
| B-038 | Given a named type whose documentation comment carries an explicit relationship, this Feature's compilation export carries that binding with the type's symbol identity and repository-relative source location.                                                                                                                                                                                                                                                            | 0201-F5 decision 0010; issue #640; item 0450                | Active  |
| B-039 | Given a property, field or event whose documentation comment carries an explicit relationship, this Feature's compilation export carries that binding with the member's symbol identity and repository-relative source location.                                                                                                                                                                                                                                            | 0201-F5 decision 0010; issue #640; item 0450                | Active  |
| B-040 | Given a supported test run whose output folder holds an assembly carrying the compilation export of a compilation other than the test application's, this Feature writes a compilation-only artifact for that compilation in the run's evidence folder, whether or not the run writes the test application's artifact.                                                                                                                                                      | 0201-F5 decision 0010; decision 0012; issue #640; item 0450 | Active  |
| B-041 | Given a compilation-only artifact, this Feature's evidence readers accept it as one compilation's identities, methods, bindings and inputs with no cases and no results, in a discovery state no test artifact records.                                                                                                                                                                                                                                                     | 0201-F5 decision 0010; decision 0012; issue #640; item 0450 | Active  |
| B-042 | Given a Microsoft.Testing.Platform test application whose assembly carries a compilation export, this Feature's collector writes that export, and never another loaded assembly's, into the test project's artifact.                                                                                                                                                                                                                                                        | Issue #640; item 0450                                       | Active  |
| B-043 | Given a Microsoft.Testing.Platform test application whose assembly carries no compilation export, this Feature's collector writes no artifact at the test project's artifact path, and that artifact is the only one it skips (B-040).                                                                                                                                                                                                                                      | Decision 0012; issue #640; item 0450                        | Active  |
| B-044 | Given a Microsoft.Testing.Platform test session that writes an artifact, this Feature records the test assembly's repository-relative path in that artifact.                                                                                                                                                                                                                                                                                                                | Issue #640; item 0450                                       | Active  |
| B-045 | Given a Microsoft.Testing.Platform test application run by `dotnet test --list-tests` and then `dotnet test`, in which the runner supplied every case it discovered, this Feature records that artifact's discovery complete, not deferred.                                                                                                                                                                                                                                 | Issue #640; item 0450; OQ-13                                | Active  |
| B-046 | Given a current compilation-only artifact (B-041) supplied to `specht evidence`, this Feature reports no `deferredCases` finding for it.                                                                                                                                                                                                                                                                                                                                    | Item 0495; decision 0012; 0201-F5 B-048                     | Active  |

## 4. Constraints

<!-- last written by: spec-author, 2026-12-13 (item 0481) -->

| ID  | Constraint                                                                                                          | Rules Out                                                                                                                                                       |
| --- | ------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| C-1 | The binding model is framework-independent; adapter-specific recognition does not alter reference semantics.        | Framework-specific reference grammar.                                                                                                                           |
| C-2 | Reqnroll and Gherkin are optional; source bindings, discovered cases and execution results remain distinct records. | Treating a method declaration as an executed test case.                                                                                                         |
| C-3 | Analysis consumes supplied runner artifacts and never launches tests, browsers or external providers.               | Collecting evidence during analysis or contacting providers.                                                                                                    |
| C-4 | Evidence identity is derived from supplied logical inputs and opaque caller-provided run identities.                | Ambient paths, timestamps or analyzer clocks in evidence identity.                                                                                              |
| C-5 | Runner display names are presentation only; cases correlate by stable runner case and method identities.            | Merging cases by display name or guessing method identity.                                                                                                      |
| C-6 | The package never changes the version of a dependency the consumer's test application resolves.                     | Package references, version unification or compile references that move a consumer's System.Text.Json, Microsoft.Testing.Platform or other resolved dependency. |

## 5. Out of Scope

<!-- last written by: spec-author, 2026-12-17 (B-046, 0201-F3 OQ-13 answered) -->

| #   | Item                                                                                              | Exclusion Reason                                                                                                  |
| --- | ------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| 1   | JavaScript and TypeScript Playwright bindings; compiler bindings cover CSharp declarations.       | This agreement does not authorize those language integrations.                                                    |
| 2   | Claim inference from display names, assertion text or scenario titles.                            | This agreement requires explicit source bindings.                                                                 |
| 3   | Guessing case or method identity when runner metadata is insufficient.                            | Missing metadata remains unavailable or unresolved.                                                               |
| 4   | Scenario-to-case mapping and scenario scope policy.                                               | 0201-F4 owns the optional scenario bridge.                                                                        |
| 5   | Required-link policy, coverage exemptions and reconciliation presentation.                        | 0201-F6 owns policy; 0201-F5 owns reconciliation and reporting.                                                   |
| 6   | Starting or scheduling a build, test run or browser session to collect evidence.                  | Collection consumes normal, explicitly invoked build and runner workflows.                                        |
| 7   | A `specht evidence --configuration` filter (B-024 is analyzer-side only).                         | Deferred to item 0262 or a later decision; decision 0007.                                                         |
| 8   | Per-configuration artifact paths; the path stays `obj/specht-test-evidence/<project>-<tfm>.json`. | Path and collectors are 0260's; configuration mismatch makes recognition provisional (decision 0008).             |
| 9   | Automatic inclusion of the project's own artifact as `SpechtTestEvidence`.                        | The consumer supplies it after the documented sequence (decision 0006).                                           |
| 10  | Microsoft.Testing.Platform 1.x, and any major other than 2.                                       | The registration assembly compiles against the 2.x API (decision 0011).                                           |
| 11  | Runtime and platform-version compatibility of the VSTest logger.                                  | It runs on the SDK's runtime and was not shown to fail; item 0481 leaves it out.                                  |
| 12  | Writing a compilation-only artifact from the build, after Build, with no test run.                | A test run writes it; the build-time artifact is the option 0201-F5 decision 0010 rejected.                       |
| 13  | A compilation-only artifact for an assembly absent from the supported test run's output folder.   | No test run has that compilation; a required implementation link to it stays missing (0201-F5 B-037, § 5 row 16). |
| 14  | Links or `missingCompilation` satisfied by a compilation-only artifact in `specht evidence`.      | 0201-F5 B-048, B-049 and B-054; item 0496. B-046 clears only `deferredCases`.                                     |

## 6. Concern Separation

<!-- last written by: implementer, 2026-12-17 (spec/testevidence-compilation-evidence; B-045 on OQ-13, B-046) -->

| Concern                                              | Classification | Owner and boundary                                                                                                                                                                                                     |
| ---------------------------------------------------- | -------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Declared method-to-claim/ADR binding                 | Business       | 0201-F2 owns syntax, target validation, resolution and lifecycle eligibility.                                                                                                                                          |
| Discovered method and case identity                  | Both           | F3 exports compiler method identity and runner case identity without inferring either from display text.                                                                                                               |
| Runner outcomes and run separation                   | Business       | F3 retains each supplied run and outcome; F5 decides how selected evidence contributes to reconciliation.                                                                                                              |
| Source, assembly, configuration and policy freshness | Both           | F3 records identities; 0201-F6 owns current-input scope and 0201-F5 excludes stale artifacts from current evidence.                                                                                                    |
| Scenario-to-case metadata                            | Both           | F3 carries the common case identity; 0201-F4 defines scenario scope and producer metadata mapping.                                                                                                                     |
| Evidence serialization and versioning                | Technical      | F3 owns the closed version-one, version-three and version-four JSON envelopes and their deterministic identity encoding.                                                                                               |
| Case categories, selection and ownership             | Both           | F3 records runner categories and selection and evaluates 0201-F6's `CaseScope`; 0201-F5 reports and gates on them.                                                                                                     |
| Runner collection and producer compatibility         | Technical      | First-party adapters normalize runner metadata; custom producers may submit the same contract without framework gating.                                                                                                |
| Diagnostic and filesystem boundary                   | Technical      | DiagnosticAnalyzer remains read-only; explicit build/runner collection writes artifacts to the selected output folder.                                                                                                 |
| Collector isolation from the consumer's dependencies | Technical      | The MTP registration loads the collector in its own load context; the consumer's resolved versions never move (C-6).                                                                                                   |
| Exported symbol kinds                                | Business       | F3 exports the bindings of every symbol kind 0201-F2's binding analyzer reads; 0201-F2 owns which role a kind may carry.                                                                                               |
| The test application's own export                    | Technical      | A runner takes the test assembly's export from that file's metadata, never from what the process has loaded.                                                                                                           |
| Discovery across listing and run sessions            | Technical      | A runner keeps a current earlier discovery at `outputPath`; complete only when it was complete and lists every run case, never from a run alone.                                                                       |
| Compilation-only evidence                            | Both           | F3 writes one artifact per other exported compilation in the run's output folder and reads it back; 0201-F5 decides what it counts toward (item 0496); until then `specht evidence` skips its discovery state (B-046). |

## 7. Technical Design

<!-- last written by: implementer, 2026-12-18 (spec/testevidence-spec-default-export; B-038, B-039: a type's valid spec default is not exported) -->

The version-one artifact implements decision 0001 and 0201-F6 decision 0004.
Adapters produce it during normal build, discovery or execution workflows. The
analyzer and trace command consume supplied artifacts and never launch a runner.
Framework names are metadata and never determine whether a conforming artifact is
accepted.

### Envelope

Use UTF-8 JSON with `format: "specht.test-evidence"` and integer
`formatVersion` 1, 3 or 4. Every top-level property is required except
`scenarios`. Version 2 is retired
([decision 0010](decisions/0010-format-version-two-is-retired.md)): the readers
report it as `unsupportedContract`, no writer emits it, and the number is never
reused. `catalog` is an unknown member at every version, so an artifact carrying
it is invalid. Version 3 differs from version 1 only by three required members
on every case record (below;
[ADR-0001](adr/0001-vstest-logger-and-artifact-version-three.md), accepted).
Objects are closed: unknown properties and enum values are invalid. An unknown
format version is `unsupportedContract`. This contract version is independent of
the package and manifest schema versions. Version 4 is the compilation-only
artifact (below; decision 0012).
Object property names are camelCase and property order is insignificant. Enum
values use the lowercase spellings shown here; they are not serialized as
language-specific enum names or numeric values. `formatVersion` versions the
artifact, while `adapter.contractVersion` versions the producer integration.

| Property            | Contract                                                                                                                                                                             |
| ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `format`            | Exact string `specht.test-evidence`.                                                                                                                                                 |
| `formatVersion`     | Integer `4` for a compilation-only artifact; `3` when case records carry categories, ownership and selection; otherwise `1`.                                                         |
| `project`           | Repository-relative project file path and exact declared target framework.                                                                                                           |
| `configuration`     | Build configuration name and digest of compiler options and resolved reference identities.                                                                                           |
| `assembly`          | Assembly name and SHA-256 content hash; optional assembly path is repository-relative.                                                                                               |
| `sourceFingerprint` | SHA-256 over sorted repository-relative source paths and exact compiler-input content hashes, including generated compilation inputs.                                                |
| `policyFingerprint` | SHA-256 over the manifest, selected schemas, records and policy input index with their exact content hashes.                                                                         |
| `adapter`           | Stable producer ID, producer version and contract version. The producer ID names an integration, not a permitted framework.                                                          |
| `discovery`         | Discovery state, opaque session ID, method records and case records. States are `complete`, `deferred`, `unavailable` or `unsupportedContract`; `compilationOnly` at version 4 only. |
| `bindings`          | Explicit method relationships, raw target components, F2 resolution and eligibility findings, and source locations.                                                                  |
| `results`           | Either `absent` or an opaque run ID and outcomes keyed by stable case ID. Absence is not a passing result.                                                                           |
| `inputs`            | Sorted `{ path, sha256, kind }` entries for the source, manifest, schema and record inputs represented by the artifact.                                                              |
| `scenarios`         | Optional F4 scenario records. When present, they follow the F4 contract and do not alter F3 case identity.                                                                           |

The nested shapes are fixed: `project` is `{ path, targetFramework }`;
`configuration` is `{ name, fingerprint }`; `assembly` is
`{ name, sha256, path? }`; and `adapter` is `{ id, version, contractVersion }`.
Every digest is 64 lowercase hexadecimal characters. A method is
`{ symbolId, declaringType, name, genericArity, parameterTypes, location }`;
a case is `{ caseId, methodSymbolId, rowId, displayName }`. `rowId` and
`displayName` may be null, while IDs are nonempty strings. A source location is
`{ path, line, column }` or null. Lines and columns are one-based.

`discovery` is `{ state, sessionId, methods, cases }`. `sessionId` is a
nonempty opaque string for `complete` or `deferred`, and null for `unavailable`,
`unsupportedContract` or `compilationOnly`; both arrays are always present. `results` is either
`{ state: "absent" }` or
`{ state: "available", runId, cases: [{ caseId, outcome, detail }] }`;
`runId` is a nonempty opaque string and `detail` is a nullable string. `bindings`
is an array of `{ symbolId, role, attributes, shapeValid, status, isEligible,
target, matches, location }`. `attributes` preserves the raw explicit XML
attributes, `shapeValid` is boolean, `role` uses the F2 role vocabulary, and
`status` is null when `shapeValid` is false and otherwise is `incomplete`,
`invalid`, `unresolved`, `ambiguous` or `resolved`, matching F2's
`BindingResolution`. `isEligible` is true or false only for resolved targets
and otherwise null. `target` is null unless resolved; `matches` is an array of F2
target records shaped as `{ kind, epic, feature, id, state, featureState,
relativePath, line }`. `inputs` is an array of `{ path, sha256, kind }`; `kind`
is `source`, `generated-source`, `manifest`, `schema` or `record`. `scenarios`,
when present, is an array in the F4-defined shape.

Hash input contents as SHA-256 over the exact bytes supplied to compilation or
collection. Build each fingerprint by sorting entries by ordinal path then kind
and appending each UTF-8 value (`path`, `kind`, lowercase hexadecimal content
hash) preceded by its unsigned 32-bit big-endian byte length, then SHA-256 the
concatenation. Paths use repository-relative `/` separators. No machine path,
timestamp or analyzer clock participates; identical logical inputs produce the
same fingerprints.

### Version three

At version 3 a case is `{ caseId, methodSymbolId, rowId, displayName,
categories, owned, selected }`; at version 1 the three new members are
invalid, as any unknown member is. Every other object is as at version 1.
Version 2 is retired (decision 0010): the readers report it as
`unsupportedContract`, and a `catalog` member at version 1 or 3 is rejected as an
unknown member of the closed root object.

| Member       | Contract                                                                                                                                        |
| ------------ | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| `categories` | Array of nonempty strings, distinct and in ordinal order; empty when the case has none. A category is written as the runner reports it, no `@`. |
| `owned`      | Boolean. Whether the producing project's required-case scope owns this case (B-025); `true` when the project declares no scope.                 |
| `selected`   | Boolean. Whether this artifact's run selected the case (B-020). `false` for every case when `results` is `absent`.                              |

A case with an entry in `results.cases` has `selected: true`; an entry for an
unselected case invalidates the artifact. A selected case may have no entry,
which is never a passing result. Ownership and selection are facts about the
case and the run; neither changes the case key, and the artifact records no
diagnosis derived from them. The reader returns all three; at version 1
they are unknown, not empty, false or owned. `TestEvidenceCase` carries them as
nullable members, and the writer emits version 3 only for a producer that
states them.

### Compilation-only artifacts

Decision 0012 point 1 leaves the state's name, the format version and the file
name to this section (B-041). A compilation-only artifact is `formatVersion` 4.
Its root members and nested shapes are version 3's, with these values:

| Member                                                         | Contract at version 4                                                                                  |
| -------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------ |
| `discovery.state`                                              | `compilationOnly`, the only state version 4 allows.                                                    |
| `discovery.sessionId`                                          | Null.                                                                                                  |
| `discovery.methods`                                            | The compilation export's methods.                                                                      |
| `discovery.cases`                                              | Empty.                                                                                                 |
| `results`                                                      | `{ state: "absent" }`.                                                                                 |
| `project`, `configuration`, fingerprints, `bindings`, `inputs` | The compilation export's, as a test artifact takes its own.                                            |
| `assembly`                                                     | The scanned file's metadata name, the SHA-256 of its bytes and its repository-relative `path` (below). |
| `adapter`                                                      | The writing runner's, as on its test artifact.                                                         |
| `scenarios`                                                    | Absent.                                                                                                |

A version-4 artifact in another state, or with a session ID, a case or
results, is invalid; `compilationOnly` at version 1 or 3 is an unknown enum
value, so invalid. A reader that predates version 4 reports it
`unsupportedContract`, never invalid input. A state no test artifact records
keeps a compilation-only artifact from reading as a test project that
discovered nothing (B-004).

`CompilationOnly` joins both enums,
`src/analyzers/TestEvidence/TestEvidenceDiscoveryState.cs` and
`src/tool/Features/Evidence/Contract/TestEvidenceDiscoveryState.cs`. Both
`TestEvidenceArtifactReader`s accept version 4 under the rules above, and
`TestEvidenceArtifactWriter` writes 4 for a `CompilationOnly` discovery and the
version-3-or-1 rule otherwise. The serialized state names are the contract
spellings above: `complete`, `deferred`, `unavailable`, `unsupportedContract`
and `compilationOnly`. The current readers and writer lowercase the enum name,
so they spell `unsupportedContract` as `unsupportedcontract`, a defect outside
this change. The file is
`<assembly name>-<targetFramework>.compilation.json` in the run's evidence
folder, the target framework the export's; the suffix keeps it apart from the
test artifact's `<project>-<tfm>.json`.

### First-party build and runner collection

The `Specht.CodeAnalysis` package exports compiler methods, explicit F2 bindings,
repository-relative input hashes and fingerprints through a Roslyn incremental
generator. Its MSBuild targets place the MTP collector beside the test output,
register the collector for MTP test applications, and write the requested
artifact path to a runner configuration file. The xUnit v3 MTP collector maps
runner method metadata to the compiler documentation-comment IDs and writes
case IDs, outcomes, session identity and the compiler payload at session end.
The fixture under `test/testevidence.mtp.tests/` exercises xUnit facts, theory
rows and a real Playwright .NET xUnit test class; its Playwright test is skipped
so evidence collection verifies discovery and skip reporting without launching
a browser. The collector preserves deferred discovery when MTP does not provide
a complete-enumeration signal. It writes version 1 and records no categories,
ownership or selection; the VSTest logger below is the version-3 producer.

The MTP side is two assemblies per target framework, net10.0 and net11.0
(decision 0011):

| Assembly                            | Project                          | Holds                                                                                                        | In the consumer                                                    |
| ----------------------------------- | -------------------------------- | ------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------ |
| `Specht.TestEvidence.Mtp`           | `src/testevidence.mtp`           | `TestEvidenceBuilderHook`, `CollectorLoadContext`, `GuardedCollector`; Microsoft.Testing.Platform 2.0.0 only | The one compile reference, from `build/runner/<tfm>/`              |
| `Specht.TestEvidence.Mtp.Collector` | `src/testevidence.mtp.collector` | `TestEvidenceMtpCollector`, `TestEvidenceMtpSessionHandler`, with `Specht.Analysis` and its closure          | Copied from `build/runner/<tfm>/collector/` to `specht-collector/` |

- `Directory.Packages.props` sets `SpechtTestingPlatformVersion` to 2.0.0 for
  these two projects only. The registration's only platform reference is
  2.0.0, which every later 2.x satisfies (B-032).
- The collector sets `CopyLocalLockFileAssemblies`; the registration project's
  `CopyTestEvidenceCollector` target copies the collector's output, less
  `Microsoft.Testing.Platform` and Roslyn, into its own `collector/` folder, so
  its output is the package's runner folder.
- `Specht.CodeAnalysis.targets` runs `SpechtTestEvidenceRegisterCollector`
  before reference resolution, for a testing-platform application whose
  `SpechtTestEvidenceRunnerDirectory`, `runner/$(TargetFramework)/` by default,
  holds the registration. It adds the registration `Reference`, the
  `TestingPlatformBuilderHook` and the collector folder as copied content
  (B-033). Another target framework has no runner folder and gets none of them
  (B-035). `test/testevidence.mtp.tests` points the property at the
  registration project's output.
- `TestEvidenceBuilderHook` loads `specht-collector/Specht.TestEvidence.Mtp.Collector.dll`
  from the application's base directory into a `CollectorLoadContext` and
  creates the consumer and the session handler there. The context resolves a
  name from the folder when the folder carries it and it is not
  `Microsoft.Testing.Platform`; every other name, the platform and the shared
  framework, falls to the application's context, so the platform's interface
  types are shared and the consumer's own System.Text.Json is untouched
  (B-031, B-034, C-6).
- `TestEvidenceBuilderHook.Load` takes the loader as a delegate. A load or
  construction that throws registers nothing. `GuardedCollector` wraps both
  extensions: the first exception from session start, consumption or session
  end is swallowed and stops every later call, so the session handler never
  writes after a failure (B-036, B-037). No warning is emitted while OQ-12 is
  open.
- The registration calls `AddTestSessionLifetimeHandle`, the 2.0.0 name of
  the session handler registration.

### VSTest collection

[ADR-0001](adr/0001-vstest-logger-and-artifact-version-three.md) (accepted)
records the choices; OQ-3 fixes the mechanism and decision 0003 the name
fallback. The fixture probe (`.artifacts/testevidence-vstest/<run>/probe.txt`,
xunit.runner.visualstudio with xUnit 2.9.3 and the repository's SDK) observed
the three runtime behaviours this design first read from the assemblies: a
logger named through `VSTestLogger` receives `DiscoveredTests` under
`--list-tests`, and its artifact records discovery `complete`; `ManagedType` is
the declaring type and `ManagedMethod` the bare method name, with no arity and
no parameter list (`BoundTheory`, not `BoundTheory(System.Int32)`); and every
`TestCase.Id` a run reports was listed by discovery (A: 9 listed, 7 run, 0
absent; B: 5 listed, 2 run, 0 absent). No correction to discovery was needed.

**Project.** `src/testevidence.vstest/testevidence.vstest.csproj`, beside
`src/testevidence.mtp`: assembly `Specht.TestEvidence.VsTest.TestLogger`,
namespace `Specht.TestEvidence.VsTest`, `net10.0;net11.0` (ADR-0017),
`IsPackable=false`, `CopyLocalLockFileAssemblies=true`, in `specht.slnx`
(`src/testevidence.vstest/testevidence.vstest.csproj`). It references
`analyzers.csproj` as the MTP collector does, and `Microsoft.TestPlatform.ObjectModel` with
`ExcludeAssets="runtime"` and `PrivateAssets="all"`: `vstest.console` supplies
that assembly. One class, `TestEvidenceVsTestLogger`, implements
`ITestLoggerWithParameters` with `[FriendlyName("specht")]` and
`[ExtensionUri("logger://specht/test-evidence")]`. Adapter ID `vstest`,
adapter version `1.0.0`, contract version `1`.

**Registration.** For a project with `IsTestProject` true,
`IsTestingPlatformApplication` not true and `SpechtRoot` set, the package
targets append the package's `build/vstest/<tfm>` folder to
`VSTestTestAdapterPath`, where `<tfm>` is
`net$(BundledNETCoreAppTargetFrameworkVersion)` when the package ships it and
`net10.0` otherwise: the logger runs in `vstest.console`, on the SDK's runtime,
not the test project's. VSTest loads a logger whose file name ends in
`TestLogger.dll` from a test adapter path and resolves its dependencies from
the same folder, so nothing is copied into the test output and no consumer
assembly is ever overwritten. The targets append
`specht` to `VSTestLogger`, which `dotnet test` in VSTest mode passes for both
`--list-tests` and a run. `SpechtTestEvidenceWriteRunnerConfig` runs for these
projects too, and the runner config gains `assemblyPath`, `$(TargetPath)`
relative to `SpechtRoot` with `/` separators, which both collectors may record.
A command-line `--logger` sets `VSTestLogger` as a global property and replaces
the appended name; such a run writes no evidence unless it also names
`--logger specht`. A `--settings` file likewise replaces it. A command-line
`--test-adapter-path` replaces `VSTestTestAdapterPath` and with it the package
folder.

**Packaging.** `codeanalysis.csproj` references the project with
`ReferenceOutputAssembly="false"` and `PrivateAssets="all"`, builds both target
frameworks as it does the MTP collector, and packs four files from
`bin/<configuration>/<tfm>/` to `build/vstest/<tfm>/`: the logger,
`Specht.Analysis.dll`, `TestableIO.System.IO.Abstractions.Wrappers.dll` and
`Testably.Abstractions.FileSystem.Interface.dll`. Not `*.dll`: that output
also holds the analyzer's Roslyn, JsonSchema.Net, Markdig and YamlDotNet
assemblies, which the logger never loads. No TestPlatform assembly is
packed, and `analyzers/dotnet/cs/` is unchanged, so the
compiler-loaded closure is unchanged (ADR-0017). The package integration test
asserts both.

Packaging delta, 2026-10-23 (review of item 0260): the first build copied the
four files into the consumer's test output, which overwrote a consumer's own
`TestableIO.System.IO.Abstractions.Wrappers.dll` and
`Testably.Abstractions.FileSystem.Interface.dll` and fails with
`FileLoadException` for a consumer on another major version. The files now stay
in the package folder, reached through `VSTestTestAdapterPath`; the logger keeps
its `IFileSystem` constructor for tests.

**Per source.** Events are grouped by `TestCase.Source`, so one invocation over
several test assemblies writes one artifact for each. For a source the logger
reads `specht.test-evidence.config.json` beside it, and reads the constant
`Specht.Generated.TestEvidenceCompilationExport.Json` from the assembly's
metadata with `System.Reflection.Metadata`, without loading the assembly. The
assembly name comes from the same metadata and `sha256` from the file's bytes.
With no config or no export it writes no test artifact, as the MTP collector
does; the B-040 scan still runs where "Compilation evidence from a test run"
below says it does.

**Identity.** `caseId` is `TestCase.Id` in lowercase `D` form; the xUnit adapter
derives it from xUnit's test-case unique ID, which covers the assembly, class,
method and serialized row arguments, so each pre-enumerated theory row has its
own (B-010) and discovery and execution agree on it. `rowId` is null and
`displayName` is `TestCase.DisplayName`. Method metadata comes from the
VSTest managed-name properties `TestCase.ManagedType` and
`TestCase.ManagedMethod` when the adapter sets them. `ManagedType` is the
declaring type and `ManagedMethod` the bare method name, so a case resolves to
the compiler-exported method with that `declaringType` and `name` only when
exactly one exported method has that pair, the same rule as the fallback below;
parameter types and arity are not consulted. A nested type (`+`) or a generic
type never equals an exported `declaringType`, so such a case stays unresolved
(B-004). One unresolved case makes `TestEvidenceRunnerCollector` record the
source's discovery `unavailable` with no cases and `results` `absent`: the
artifact never carries a case without its method.

When a case carries neither managed-name property, as under
`xunit.runner.visualstudio` 2.x, the logger falls back to `FullyQualifiedName`
([decision 0003](decisions/0003-fully-qualified-name-fallback.md)). It splits
the name at its last `.` into declaring type and method name and resolves the
case to the compiler-exported method with that `declaringType` and `name` only
when exactly one exported method has that pair; xUnit1024 forbids overloaded
test methods, so a unique pair names one method. No exported method, or more
than one, leaves the case unresolved (B-004); parameter types and arity are not
consulted, and no partial or case-insensitive match is tried. A case with only
one of the two managed-name properties is unresolved and does not fall back.
`DisplayName`, `CodeFilePath` and `LineNumber` are never identity inputs, and
`FullyQualifiedName` is one only in this fallback; `CodeFilePath` is an absolute
machine path and is never written. A method's location is the
compiler's: the syntax tree path relative to `SpechtRoot`, which for a file
linked from outside the project directory is that file's own path (B-012).
Reqnroll-generated tests are compiled methods like any other; their generated
source has no location and needs no binding (B-016).

**Discovery.** A discovery request (`dotnet test --list-tests`) supplies
`DiscoveredTests` and `DiscoveryComplete`. The state is `complete` when
discovery was not aborted and the source is in none of the partially, skipped
or not-discovered source lists, `unavailable` when it was aborted, and
`deferred` otherwise. The artifact it writes has `results` `absent` and every
case `selected: false`. A bound method with no case gets none (B-014): no case
is synthesized.

**Run.** A run request supplies `TestRunStart`, `TestResult` and
`TestRunComplete`, and no discovered cases. A case is selected when the run
reported a result for it, or when `TestRunCriteria.HasSpecificTests` named it;
a named case with no result is `notRun`. Outcomes map `Passed` to `passed`,
`Failed` to `failed`, `Skipped` to `skipped`, and `None` and `NotFound` to
`notRun` (B-013); `detail` is `ErrorMessage`. Each case keeps its own outcome
(B-011, B-015). Several results for one `TestCase.Id` are runtime-only rows under
one case (B-008): that case gets no outcome and discovery is `deferred`. The
logger never evaluates `TestRunCriteria.TestCaseFilter`.

**Discovery then run.** At run end the logger reads the artifact already at the
output path. When it reads as valid and `TestEvidenceCaseCorrelation` finds the
same project, target framework, assembly hash, adapter and fingerprints, the
logger keeps that discovery, session ID and case set and adds the run's
selection and outcomes; a run case missing from it makes discovery `deferred`.
Otherwise the run's own cases form the discovery, `deferred`. So one project and
target framework keeps one artifact. The run artifact's `discovery.state`
stays `complete` only when the earlier discovery was complete and holds every
run case. VSTest gives a logger no session identity:
each request's session or run ID is a new GUID, opaque and never a time (C-4).

**Categories and ownership.** A case's categories are the values of its
`TestCase.Traits` named exactly `Category`: xUnit `Trait("Category", ...)`, and
the `Category` traits Reqnroll.xUnit generates from scenario tags. The compiler
export payload gains `requiredCaseScope`, the expression text of the
`codeAnalysis.projects` entry whose path is the compiling project, or null. The
logger builds the same `CaseScope` from it and records
`owned = Owns(categories)`, `true` when null (B-025). A malformed expression
never reaches the logger: the build reports SPCT0001 and generates no export.

**Fixture.** `test/testevidence.vstest.fixture/` is a consumer-shaped tree that
no solution builds: two xUnit v2 VSTest projects compiling one shared Reqnroll
claim file and one shared test file linked from outside both project
directories, with passing, failing, skipped and categorized cases. A
`build.tests` integration test copies it to a temporary root with the
repository's `Directory.Packages.props`, a `global.json` carrying the
repository's SDK and `"test": { "runner": "VSTest" }`, and its own
`nuget.config`, whose package source mapping takes Specht.CodeAnalysis from the
pack output and every other package from nuget.org. It packs
Specht.CodeAnalysis, restores each project into an isolated `--packages`
folder under that root, and runs
`dotnet test --list-tests` and then filtered `dotnet test` per project. The
logger's event handling is also driven in process from
`test/testevidence.vstest.tests/` with synthetic `TestLoggerEvents`.

### Methods and cases

A method record carries `symbolId` (Roslyn documentation-comment ID), declaring
type metadata name, method metadata name, generic arity, parameter type identities
and source location. A source location is `{ path, line, column }`, one-based and
repository-relative. Generated or unsourceable locations are explicitly absent.
First-party CSharp collection uses the Roslyn documentation-comment ID for
`symbolId`; the build binding exporter and runner adapter must emit the same ID.
Other producers supply their stable method ID as that correlation value.

A case record carries a nonempty stable `caseId`, `methodSymbolId`, optional
opaque row identity and display name. The case key is
`(project, targetFramework, assembly hash, adapter ID, caseId)`; it never uses
the display name. An unstable per-run result ID cannot substitute for a stable
case ID; a producer must correlate it before export. The ID must remain stable
between discovery and execution for the same project, TFM, assembly and adapter.

A method can have zero, one or many known cases. Complete discovery means the
producer enumerated cases available through its supported discovery surface; it
does not claim runtime-only data was enumerated. Runtime-only rows remain
`deferred` until runner events supply them. Do not create synthetic cases or
counts. Metadata that cannot uniquely map a method is unresolved evidence.

A result carries `caseId`, `runId`, `outcome` and optional runner detail.
Outcomes are `passed`, `failed`, `skipped`, `notRun` or `aborted`.
Conflicting results for one case/run invalidate the artifact; identical repeats
do not add executions. Different run IDs remain separate; no ambient-time
selection occurs.

### Bindings and collection

A binding record preserves the method symbol, role, raw explicit target
components, source location and separate syntax validity, resolution and
eligibility. F2 remains the authority for target parsing, identity, resolution and
lifecycle. Invalid or unresolved relationships remain visible but do not become
case evidence. Suppressing a diagnostic does not change the binding result.

Collection combines current compiler symbol records with runner discovery and
result events. Compiler-produced XML member IDs are the first-party CSharp method
identity; display names and assertion text are never identity inputs. Export is an
explicit build/collector step to its selected intermediate/output destination.
`TestEvidenceRunnerCollector` normalizes producer-supplied case and outcome
records before they enter the version-one artifact. Runner records carry opaque
case IDs and either a compiler symbol ID or method metadata that uniquely matches
the compiler-exported methods. Missing or unmatched identity produces unavailable
discovery; conflicting outcomes invalidate collection. The collector retains the
producer ID and version as metadata and does not select adapters by framework name.
Its implementation and input/result records are declared in
`src/analyzers/TestEvidence/`.
The `SpechtTestEvidence` MSBuild item from 0243 supplies those explicit artifact
files to Roslyn as AdditionalFiles. DiagnosticAnalyzer writes no files. Compiler-loaded components retain
`netstandard2.0`; collection and test hosts retain `net10.0;net11.0` under
ADR-0017. Runner-specific packages stay outside the compiler-loaded dependency
closure.

### Required-case scope

A project's `requiredCaseScope` is a tag expression over case categories,
specified in [0201-F6 § 7](../../../codeanalysis/.spec/README.md): key, grammar and
the A/B partition table. `CaseScope.Owns(categories)` in the analyzer
(`src/analyzers/Policy/`) is the one evaluation: the collector, which
references the analyzer, evaluates it for each case and records the result in the artifact, and `specht evidence` reads
that recorded result and never parses the expression. A case's categories are its Reqnroll scenario
tags or `Category` trait values without `@`. Ownership and selection are the
version-3 case members `owned` and `selected`; the expression reaches the
collector through the compiler export (VSTest collection above). Neither they
nor the incomplete-run finding are SPCT diagnostics.

The incomplete-run diagnosis (B-026) is derived, not stored: `specht evidence`
reports one finding of kind `incompleteRun` for each current version-3 artifact
with `results` `available` and at least one case with `owned: true` and
`selected: false`. Its path is the evidence label, its identity the project and
target framework, and its message the number of owned case keys the run did not
select. In this item it is reported and does not change the exit code; gating on
owned keys is item 0262 (0201-F5 decision 0003). A version-1
artifact records no ownership, so it gets no such finding.

### Several projects' evidence

Each artifact is one project and target framework, and its case key is
`(project, targetFramework, assembly hash, adapter ID, caseId)`. `specht
evidence` combines artifacts in `EvidenceReconciler`, which already keys case
rows by evidence label, project and target framework. Two changes keep every
project's keys distinct when several projects compile the same claim files
(B-021):

- A claim's case references are keyed by project, target framework and case
  ID, so equal runner IDs from two projects never collapse into one entry.
  `claims[].cases` stays an array of bare case-ID strings, a multiplicity
  projection: one per key, ordered by project, target framework and case ID, so
  a case ID shared by two projects appears twice as the same string. Identity is
  on the matching `cases` rows, which carry project and target framework; the
  string carries none because the report's existing readers take the entry as
  the bare case ID. `formatVersion` stays 1 (0201-F5 decision 0005).
- Without `--run`, a run is chosen per declared project and target framework:
  each pair with one available run uses it, and `ambiguousRun` is reported only
  for a pair with several. Today one run is chosen across all artifacts, so two
  projects' runs are always ambiguous. `--run <id>` keeps its meaning.
- A version-3 case with `selected: false` is not one of the claim's case
  references and is not gated: the run that left it unselected is reported by
  `incompleteRun` instead. A bound method that no discovered case names gets
  its own `missingResult`, `Required test method <symbol ID> has no discovered
case.`, even when other bound methods of the claim have cases (B-014, OQ-4).
  A bound method whose discovered cases are all unselected in every chosen run
  gets `missingResult`, `Required test method <symbol ID> has no selected
case.`, so a filter can never pass a claim by excluding its tests; under
  partitioned runs another project's run selecting the case satisfies it.

`EvidenceReconciler` (`src/tool/Features/Evidence/EvidenceReconciler.cs`)
holds the run choice, the case keys and the `incompleteRun` finding.

The tool-owned reader in `src/tool/Features/Evidence/Contract/` reads version 3
with the producer reader's rules; the parity tests cover the new members.
Item 0260 builds both (OQ-5); 0201-F5 § 7 states the run choice and the
`incompleteRun` gap kind.

### Scenarios, freshness and compatibility

When present, `scenarios` records carry the scenario path, stable generator
scenario ID, effective target scope, local claim IDs, optional outline row ID and
associated runner case key as defined by 0201-F4. Consumer bridges produce them
without requiring Reqnroll. Version one has no arbitrary extension bag; a new
checked meaning requires a new contract version.

Discovery and results are current only when project, target framework, source
fingerprint, assembly hash, configuration identity and policy fingerprint match
the declared analysis inputs. Discovery and a later execution may have different
session/run IDs but must agree on the stable case key and current input identities.
A changed policy requires revalidating bindings against the current record
catalog. Stale artifacts remain visible and are excluded from current evidence.
Missing a declared project/TFM combination makes scope incomplete; unavailable or
deferred cases and absent results never become passing evidence.

First-party adapters translate supported runner discovery and result metadata
to the common records. An explicit exporter accepts those records from other
producers. The compatibility matrix records tested runner, adapter and platform
versions and the metadata each can supply; it documents evidence and never acts
as a framework allowlist. Conformance covers xUnit facts and multi-row theories,
NUnit, MSTest, Playwright .NET, a custom producer, duplicate display names,
overloads, runtime-only data, missing metadata and stale artifacts. A framework
name alone is not evidence of compatibility.

### Clean-checkout bootstrap

Design for item 0261 (B-017, B-018, B-019, B-022, B-023, B-024). It changes
how the analyzer recognises a test method and what reconciliation says; it
adds no collector, artifact member, diagnostic id or rule.

**The circle.** `DocumentationTestMethods.Read` recognises an ordinary test
method only from a `test-evidence` AdditionalFile; with none,
`DocumentationBindingReader` and `AnalysisPolicy.Select` treat every method as
unrecognised and `<verifies>` is SPCT0002. Evidence needs a build and the build
needs evidence. Recognition by xUnit attribute is rejected: the compatibility
matrix is not a framework allowlist and Bindings C-1 keeps recognition out of
reference semantics.

**Recognition has two modes.** `DocumentationTestMethods.Read` returns the
recognised symbol ids and whether they are authoritative (one result type, read
by `DocumentationBindingAnalyzer` and `DocumentationRepairs` in `src/codefixes`).

- Authoritative: a valid artifact whose `project`, `targetFramework`,
  `configuration.name` equal `SpechtProjectPath`, `TargetFramework` and
  `Configuration` of the compilation, whose discovery is `complete`, and whose
  `sourceFingerprint` and `policyFingerprint` equal the compilation's.
  Recognition is the methods the runner discovered, each named by a discovery
  case's `methodSymbolId`, together with the eligible resolved bound methods
  the artifact's discovery `methods` lists. Discovery `methods` is the compiled
  method inventory, helpers included, not the discovered set. So a discovered
  method with no `verifies` is recognised, and the mandatory
  `testMethod`/`verifies` role reports SPCT0007 on it (0201-F6 B-001, B-005;
  item 0410).
- Provisional: anything else - no artifact, invalid, another configuration,
  incomplete discovery, or stale. `DocumentationBindingReader.Read` accepts
  `<verifies>` on any ordinary method (the shape test only), and no declaration
  is `RecognizedTest`, so the mandatory `testMethod`/`verifies` role (SPCT0007)
  is not required.

Relaxed, and only in provisional mode: SPCT0002's "recognised test method"
clause and the required `verifies` on a test method. Still enforced in both:
placement on an ordinary method, empty non-nested element, allowed attributes,
`feature`/`claim`/`epic` completeness, grammar, claim resolution (SPCT0003 to
SPCT0006, SPCT0008, SPCT0009) and every `spec`/`implements`/`follows` check. A
`<verifies>` on a method the runner never discovers is then caught by
reconciliation (`missingResult`, B-014), not by the build. Provisional mode is
never stricter than authoritative mode, so a stale artifact or a stale IDE
evaluation cannot brick a build. The analyzer sees the generator's own
`Specht.TestEvidence.CompilationExport.g.cs` tree, which the generator did not;
the currency comparison omits that tree. No suppression is involved.

**As built.** `TestMethodRecognition` (`src/analyzers/Documentation/TestMethodRecognition.cs`)
is the result type; `DocumentationBindingReader.Read` takes `provisional`.
`TestEvidenceCompilationInputs` (`src/analyzers/TestEvidence/TestEvidenceCompilationInputs.cs`)
is the one reader of compilation inputs, shared by the exporter and
`DocumentationTestMethods`, so both compute the same fingerprints; it skips the
exporter's own tree by `ExportFileName`. Its text hash includes the encoding
preamble, so a generated source with a byte-order mark hashes as the raw file
bytes `EvidenceReconciler` reads; without that, such inputs were reported
`staleEvidence`. The reconciler messages are two constants in
`src/tool/Features/Evidence/EvidenceReconciler.cs`.

**Sequence (B-019).** `dotnet build` (compiler export and the runner config in
the test output; provisional recognition, succeeds) -> `dotnet test --no-build
--list-tests` (logger writes the version-3 artifact, discovery `complete`,
results absent, to `obj/specht-test-evidence/<project>-<tfm>.json`) -> `dotnet
test --no-build` (same file gains results and selection) -> analysis:
`specht evidence obj/specht-test-evidence`, and a rebuild with the
artifact supplied as `SpechtTestEvidence`, which is now authoritative. The
path, collectors and artifact are 0260's and do not change. The artifact is
not a build input of the export (`TestEvidenceCompilationInputs.Read` maps neither kind), so supplying
it changes no fingerprint and starts no new cycle. An artifact written before the
BOM hash change compares unequal in the analyzer and is therefore provisional.

**Reconciliation messages (B-022, B-018).** `EvidenceReconciler` already ends
`incomplete` with exit 2 when nothing is supplied (`missingCompilation`, "No
evidence was supplied for the declared scope.") and marks a changed input
`stale` (`staleEvidence`, "The input hash differs from the export."). Only the
`message` text changes, so `formatVersion` 1 and the exit codes stand: the
`missingCompilation` and `missingEvidence` messages name the producing step
(build, then `dotnet test --list-tests`, then `dotnet test`), and the
`staleEvidence` messages name the regenerating step (rebuild, then discovery
and run again). `incompleteRun` is not reused: it means owned unselected keys
(B-026). Owned-key gating and policy stay with item 0262.

**Release (B-023, B-024).** The artifact records `configuration.name`; the
output path does not carry the configuration, so a Release test run would
overwrite a Debug artifact. A Release build that removes the test sources and
packages exports no methods, authors no `verifies`, and any Debug artifact on
disk is a configuration mismatch, hence provisional: it is never read as
Release evidence and nothing needs suppressing. The package targets and
`GlobalPackageReference` need no Release condition.

**Same everywhere.** Recognition reads only the build's `Configuration`,
`TargetFramework`, `SpechtProjectPath` and the supplied AdditionalFiles, so the
command line, an IDE and CI agree. An IDE evaluates items at project load and
holds a provisional view until reloaded; that direction is lenient only.

**Fixture proof.** Extend `TestEvidenceVsTestIntegrationTests.VsTestRun` and
`test/testevidence.vstest.fixture` rather than add a fixture: author
`<verifies>` in the shared cases, add an `enforcement` entry for
`testMethod`/`verifies`, `TreatWarningsAsErrors` in the consumer
`Directory.Build.props`, then a clean build, an empty reconciliation, the
documented sequence, a reconciliation, a source edit and reconciliation, and a
`-c Release` build with the test sources and packages removed beside the Debug
artifact. Reconciliation runs in process through `EvidenceReconciler`.

### Compilation evidence from a test run

Design for items 0493, 0494, 0495 and 0497 (B-038 to B-046, decision 0012, OQ-13).

**Exported symbol kinds (B-038, B-039).** `TestEvidenceCompilationExporter.Export`
(`src/analyzers/TestEvidence/TestEvidenceCompilationExporter.cs`) reads, for
each type `GetNamespaceTypes` yields, the type itself and its properties,
fields and events beside its ordinary methods, under the binding analyzer's
filter: not implicitly declared, with a declaring syntax reference. Each goes
to `DocumentationBindingReader.Read`, which takes any `ISymbol`;
`recognizedTest` stays true for methods only. `TestEvidenceBindingExporter` is
unchanged: a binding's `symbolId` is already the documentation-comment ID
(`T:`, `P:`, `F:`, `E:`), and its location takes the repository-relative path
of the symbol's first declaring syntax tree, as a method's does; a symbol with
no such path exports no binding. `discovery.methods` stays ordinary methods
only, so no case names a type or member, and `verifies` off an ordinary method
stays shape-invalid (0201-F2).

**A type's `spec` default (B-038, B-039).** Reading a type puts its own `spec`
elements in `DocumentationAnalysis.Elements`. A `spec` element is an authoring
default, not a relationship (0201-F2 decision 0002, 0201-F2 B-008 and C-1), so
`DocumentationBindingReader` resolves every role but `spec`, and
`TestEvidenceBindingExporter.Export` throws for a shape-valid element with no
resolution. Before 0493 only methods reached it, and `spec` is never
shape-valid on a method. Repository owner selected "Drop valid only
(Recommended)". `TestEvidenceCompilationExporter.Export` filters the analysis
between `DocumentationBindingReader.Read` and `TestEvidenceBindingExporter.Export`:
it drops each element whose role is `spec` and that is shape-valid, for every
symbol it reads, and passes every other element through. A malformed `spec`
element on a type therefore exports with `shapeValid` false and a null
`status`, as one on a method does today, and stays visible
(§ "Bindings and collection"). A type whose only element is a valid `spec`
default exports no binding; its members' bindings export as their own.
`DocumentationBindingReader` and `TestEvidenceBindingExporter` do not change,
and neither does the 0493 row below. Recorder's reading: a valid default
binds no claim and carries no resolution to export, while a malformed one is
reported like any other malformed element; the filter keeps the exporter's
guard for every role that resolves.

**Reading an export.** `TestEvidenceCompilationExportReader`
(`src/analyzers/TestEvidence/TestEvidenceCompilationExportReader.cs`) is the
VSTest logger's private `Export(byte[])`, moved. `Read(Stream)` over a seekable
stream returns a `TestEvidenceExportedAssembly`
(`src/analyzers/TestEvidence/TestEvidenceExportedAssembly.cs`): the metadata
assembly name and the `Specht.Generated.TestEvidenceCompilationExport.Json`
constant. It returns null for a file that is not a PE image, has no metadata or
carries no export, so a native library in an output folder is skipped. It reads
through System.Reflection.Metadata, never loads the assembly and does no file
I/O. Specht.Analysis already compiles against System.Reflection.Metadata
10.0.1 through Microsoft.CodeAnalysis.Common's dependency, so no package
reference is added; both runners run on net10.0 or net11.0, whose shared
framework supplies it, and no runner folder gains a file.
`TestEvidenceVsTestLogger` calls the reader in place of `Export(byte[])`.

**The MTP collector's own export (B-042 to B-044).** `TestEvidenceMtpCollector`
(`src/testevidence.mtp.collector/TestEvidenceMtpCollector.cs`) gains a
constructor taking an `IFileSystem` and the application's base directory; the
parameterless one, which the registration's `Activator.CreateInstance` calls,
passes `new FileSystem()` and `AppContext.BaseDirectory`. The collector project
references `TestableIO.System.IO.Abstractions.Wrappers`; its assemblies land in
`specht-collector/`, which `CollectorLoadContext` resolves first, so a
consumer's own TestableIO version does not move (C-6). `Export` becomes a
public instance method. It reads `specht.test-evidence.config.json` in the base
directory, takes `outputPath` and `assemblyPath`, and reads the file named by
`assemblyPath`'s file name in the base directory with the reader; it never
consults the loaded assemblies (B-042). No config, `outputPath`,
`assemblyPath` or file writes nothing; a file with no export writes nothing at
`outputPath` (B-043). `Write` takes the assembly name, the bytes the export
was read from and `assemblyPath` in place of an `Assembly`, hashes those bytes,
records `assemblyPath` as `assembly.path` (B-044) and writes through the file
system. `FinishSessionAsync` calls `Export` on a collector from the
parameterless constructor. The case and result state stays static: the
registration creates the session handler apart from the consumer, and B-042 to
B-044 need no consumed message. A unit test constructs the collector over a
`MockFileSystem` and calls `Export`.

**Compilation-only artifacts from a run (B-040).**
`TestEvidenceCompilationOnlyArtifactBuilder`
(`src/analyzers/TestEvidence/TestEvidenceCompilationOnlyArtifactBuilder.cs`)
maps an exported assembly, its SHA-256, its repository-relative path and the
runner's adapter to the version-4 `TestEvidenceArtifact`, and names its file.
Each runner scans at each point it would write its test artifact, whether or
not it writes it:

1. The evidence folder is the directory of the config's `outputPath`; with no
   config or no `outputPath` nothing is scanned.
2. List `*.dll` at the top level of the test assembly's directory (VSTest: the
   source's; MTP: the base directory), in ordinal file-name order, skipping the
   test assembly's own file name. `specht-collector/` is not top level.
3. Read each with `TestEvidenceCompilationExportReader`; skip one with no
   export.
4. Hash its bytes. Its `assembly.path` is the directory of the config's
   `assemblyPath` joined to the file name with `/`, absent when the config has
   no `assemblyPath`.
5. Write `TestEvidenceArtifactWriter`'s output to the evidence folder under the
   builder's file name, replacing a file there.

The loop sits in each runner (`TestEvidenceVsTestLogger.cs`,
`TestEvidenceMtpCollector.cs`), both through `IFileSystem`. It is not shared:
the only project both reference is Specht.Analysis, which takes no file-system
package into the compiler-loaded closure. VSTest scans at discovery complete
and run complete for each source, MTP at session finishing. A test project
built for two target frameworks writes the same compilation's file from both
runs; the identities match and `assembly.path` follows the later run.
**Compilation-only artifacts in `specht evidence` (B-046).**
`EvidenceReconciler.Reconcile` (`src/tool/Features/Evidence/EvidenceReconciler.cs`)
adds `deferredCases` and sets `inputsIncomplete` when `entry.Current &&
!discoveryCurrent`, where `discoveryCurrent` requires discovery state
`Complete`. Item 0495 adds `compilationOnly` to that check's exclusions: a
current artifact in that state adds no `deferredCases` finding and leaves
`inputsIncomplete` and `inputsUnavailable` unchanged. Nothing else reads it
differently: it satisfies no link and leaves `missingCompilation` as it is
(§ 5 row 14). Item 0496 (0201-F5 B-048, B-049, B-054) builds on the same
check and does not reintroduce `deferredCases` for the state.

**MTP discovery after listing (B-045).** OQ-13 option (A), VSTest parity.
Item 0497 follows 0494 and changes `TestEvidenceMtpCollector`
(`src/testevidence.mtp.collector/TestEvidenceMtpCollector.cs`) over 0494's
`IFileSystem` seam.

1. The listing session writes its artifact, discovery `complete`: a
   `dotnet test --list-tests` session emits `DiscoveredTestNodeStateProperty`,
   which sets `_enumerationComplete`. Today that session writes no artifact.
   Item 0497 finds why first and states it in the item and its pull request
   before the collector changes; 0497's close-out specification change writes
   it into this section, with its lesson. Where to look: whether
   `TestEvidenceMtpSessionHandler.OnTestSessionFinishingAsync` and
   `TestEvidenceMtpCollector.ConsumeAsync` are invoked in an MTP listing
   session under `dotnet test`; whether discovered nodes carry
   `TestMethodIdentifierProperty`, without which `ConsumeAsync` records no
   case; and whether `GuardedCollector.Run`
   (`src/testevidence.mtp/GuardedCollector.cs`) swallows an exception from
   `FinishSessionAsync`, after which the collector writes nothing.
2. The run session's `Write` builds the artifact identity first, then reads
   the artifact already at `outputPath` through a private instance
   `Previous(outputPath, identity)`, the VSTest logger's `Previous` over the
   collector's `IFileSystem`: a readable artifact in state `complete` or
   `deferred`, current by `TestEvidenceCaseCorrelation`, gives its discovery;
   anything else gives null.
3. With a previous discovery, the run's discovery is `complete` only when the
   previous is `complete` and lists every case the run reported; its session
   ID is the previous one; listed cases the run did not report are carried
   forward. The run's own session ID stays the results' run ID. With none,
   `_enumerationComplete` decides, as today.

Runtime-only cases the listing did not supply leave the run `deferred` (B-008);
no run counts as complete enumeration on its own.

**Which item builds what.**

| Item | Claims              | Files                                                                                                                                                                                                                                                                                                                                                                                                  |
| ---- | ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 0493 | B-038, B-039        | `src/analyzers/TestEvidence/TestEvidenceCompilationExporter.cs` only.                                                                                                                                                                                                                                                                                                                                  |
| 0494 | B-042 to B-044      | `TestEvidenceCompilationExportReader.cs` and `TestEvidenceExportedAssembly.cs` (new, `src/analyzers/TestEvidence/`); `src/testevidence.mtp.collector/TestEvidenceMtpCollector.cs` and its project file; `src/testevidence.vstest/TestEvidenceVsTestLogger.cs`, its `Export(byte[])` only.                                                                                                              |
| 0495 | B-040, B-041, B-046 | `TestEvidenceCompilationOnlyArtifactBuilder.cs` (new), `TestEvidenceDiscoveryState.cs`, `TestEvidenceArtifactReader.cs` and `TestEvidenceArtifactWriter.cs` under `src/analyzers/TestEvidence/`; the same enum and reader under `src/tool/Features/Evidence/Contract/`; the scan in both runners; the `deferredCases` check in `src/tool/Features/Evidence/EvidenceReconciler.cs` (B-046). After 0494. |
| 0497 | B-045               | `TestEvidenceMtpCollector.cs`: the listing session's write, `Write` and a new private `Previous`; the listing cause found first. After 0494, which rewrites `Write`.                                                                                                                                                                                                                                   |

0493 shares no file with the other three.

## 8. Testing Strategy

<!-- last written by: test-writer, 2026-12-18 (spec/testevidence-spec-default-export; B-038, B-039: a type's spec default) -->

The B-001 to B-009 scenarios exercise the artifact reader and the common runner
normalizer with synthetic xUnit fact/theory, Playwright .NET and custom producer
records. Mechanism tests cover closed-contract validation, freshness comparison,
case and outcome normalization, overload matching, stable identity, deferred
discovery, deterministic fingerprints and round-trip serialization. Two runner
adapters have end-to-end evidence: the xUnit v3 MTP collector through
`test/testevidence.mtp.tests/`, and the VSTest logger through the probe below.
No NUnit or MSTest runner is exercised end to end.

### VSTest collection

Three tiers pin the logger. `TestEvidenceVsTestLoggerUnitTests` in
`test/testevidence.vstest.tests/` drives `TestEvidenceVsTestLogger` through
its `IFileSystem` constructor and a `TestLoggerEvents` subclass over a
`MockFileSystem` holding a Roslyn-compiled assembly with the export constant.
`VsTestEvidenceSteps` drives the logger through the parameterless constructor
VSTest calls, over a consumer root `VsTestEvidenceTree` writes to a temporary
directory, and reconciles the artifacts with `EvidenceReconciler`.
`TestEvidenceCompilationExporterUnitTests` in `test/analysis.tests/` runs the
compiler export generator in memory for the two facts the logger copies from
it: a method's repository-relative location and the compiling project's
required-case scope.

`TestEvidenceVsTestIntegrationTests` in `test/build.tests` is the end-to-end
probe. It copies `test/testevidence.vstest.fixture/` (two xUnit 2.9.3 projects
on `xunit.runner.visualstudio` 3.1.5 and Microsoft.NET.Test.Sdk 18.0.1, a test
file and a Reqnroll.xUnit claim file linked into both from outside their
directories) to a temporary root, writes the manifest with each project's
required-case scope and the claim record there, packs Specht.CodeAnalysis, and
runs `--list-tests` and then a filtered run per project under
`"test": { "runner": "VSTest" }`. It asserts the version-3 artifact after each
step and writes what VSTest delivered, read from the `--diag` logs, to
`.artifacts/testevidence-vstest/<run>/probe.txt`.
`CodeAnalysisPackageIntegrationTests.DeploymentProject_WhenPacked_ShouldCarryTheVsTestLoggerFilesPerTargetFrameworkAndNoTestPlatformAssembly`
pins the packed `build/vstest/<tfm>/` inventory § 7 Packaging lists, for both
target frameworks, and that no TestPlatform assembly is packed.

| Claim | Mechanism                                                                                                                         | Unit test, or why none                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| ----- | --------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| B-010 | Case-to-method resolution from `ManagedType`/`ManagedMethod`, falling back to `FullyQualifiedName` (decision 0003)                | `TestEvidenceVsTestLoggerUnitTests.TwoTheoryRows_WhenDiscovered_ShouldRecordEachRowWithItsOwnCaseIdAgainstOneMethod`, `TestEvidenceVsTestLoggerUnitTests.AUniqueTypeAndMethodName_WhenDiscovered_ShouldResolveTheCaseToThatExportedMethod`, `TestEvidenceVsTestLoggerUnitTests.AnAmbiguousUnmatchedOrPartialMethodIdentity_WhenDiscovered_ShouldLeaveTheCaseUnresolved`                                                                                   |
| B-011 | Result-to-case mapping by `TestCase.Id`                                                                                           | `TestEvidenceVsTestLoggerUnitTests.ARunnerOutcomeBesideAPassingRow_WhenRun_ShouldBeRecordedAgainstThatRowAlone`                                                                                                                                                                                                                                                                                                                                           |
| B-012 | Method location: the syntax tree path relative to `SpechtRoot` in `TestEvidenceCompilationExporter`, copied by the logger         | `TestEvidenceCompilationExporterUnitTests.AMethodLinkedFromOutsideItsProjectDirectory_WhenExported_ShouldCarryThatFilesRepositoryRelativePath`, `TestEvidenceVsTestLoggerUnitTests.AUniqueTypeAndMethodName_WhenDiscovered_ShouldResolveTheCaseToThatExportedMethod`                                                                                                                                                                                      |
| B-013 | `TestOutcome` to common outcome mapping; a named case with no result is `notRun`                                                  | `TestEvidenceVsTestLoggerUnitTests.ARunnerOutcomeBesideAPassingRow_WhenRun_ShouldBeRecordedAgainstThatRowAlone`, `TestEvidenceVsTestLoggerUnitTests.ANamedCaseWithNoResult_WhenRun_ShouldBeSelectedAndNotRun`                                                                                                                                                                                                                                             |
| B-014 | No synthetic case for an undiscovered bound method; reconciliation's `missingResult`                                              | `TestEvidenceVsTestLoggerUnitTests.ABoundMethodWithNoDiscoveredCase_WhenDiscovered_ShouldGetNoSyntheticCase`; the reconciler side is Integration only (below)                                                                                                                                                                                                                                                                                             |
| B-015 | Per-case results, no per-method fold                                                                                              | `TestEvidenceVsTestLoggerUnitTests.ARunnerOutcomeBesideAPassingRow_WhenRun_ShouldBeRecordedAgainstThatRowAlone`                                                                                                                                                                                                                                                                                                                                           |
| B-016 | Resolution of unbound generated methods                                                                                           | `TestEvidenceVsTestLoggerUnitTests.ReqnrollGeneratedCases_WhenRunWithoutBindings_ShouldRecordBothCasesAndTheirOutcomes`                                                                                                                                                                                                                                                                                                                                   |
| B-020 | `Category` trait projection, run selection and per-source provenance in the logger; version-3 case facts in the reader and writer | `TestEvidenceVsTestLoggerUnitTests.CategoryAndOtherTraits_WhenDiscovered_ShouldRecordOnlyCategoryValuesDistinctAndInOrdinalOrder`, `TestEvidenceVsTestLoggerUnitTests.ARunReportingPartOfTheDiscoveredCases_WhenRunAfterDiscovery_ShouldSelectOnlyTheCasesItReported`, `TestEvidenceVsTestLoggerUnitTests.ACaseFromOneSource_WhenDiscovered_ShouldCarryThatSourcesProjectAssemblyAndMethodLocation`, the version-3 reader, writer and parity tests in § 9 |
| B-021 | Run choice per project and target framework in `EvidenceReconciler`                                                               | None: the reconciler reads with `File`/`Directory` statics and has no seam, so `EvidenceReconcilerIntegrationTests` pins it; reported to `implementer`                                                                                                                                                                                                                                                                                                    |
| B-025 | The compiling project's `requiredCaseScope` in the export; `CaseScope` evaluation over categories, carried into `owned`           | `TestEvidenceCompilationExporterUnitTests.ProjectsDeclaringDifferentRequiredCaseScopes_WhenExported_ShouldCarryTheCompilingProjectsExpression`, `CaseScopeUnitTests` (truth table, absent scope, invalid expressions), `TestEvidenceVsTestLoggerUnitTests.ARequiredCaseScope_WhenDiscovered_ShouldRecordOwnershipFromTheCaseScope`                                                                                                                        |
| B-026 | `incompleteRun` from owned and unselected keys in `EvidenceReconciler`                                                            | Selection: `TestEvidenceVsTestLoggerUnitTests.ARunReportingPartOfTheDiscoveredCases_WhenRunAfterDiscovery_ShouldSelectOnlyTheCasesItReported`; the finding is Integration only, for the reason given at B-021                                                                                                                                                                                                                                             |

The probe's runs fix the fixture facts the unit rows are built on:
`xunit.runner.visualstudio` 3.1.5 sets `TestCase.ManagedType` and the bare
`TestCase.ManagedMethod` on every case, Reqnroll-generated ones included;
`TestCase.Id` is equal across `--list-tests` and the run, distinct per theory
and outline row, and distinct per project for one shared method; traits arrive
in declaration order beside Reqnroll's `FeatureTitle` and `Description`, so the
ordinal sort and the exact-`Category` filter are the logger's; and Reqnroll
names the generated type from the root namespace and the link folder
(`A.Shared.SharedClaimsFeature`). The bare-name and `FullyQualifiedName`
resolution rows (`ResolvedMethodIdentityRows`, `UnresolvedMethodIdentityRows`)
consult the declaring type and name only, as § 7 Identity states.

Testability findings for `implementer`:

- `EvidenceReconciler` reads with `File` and `Directory` statics and has no
  file-system seam, so the run choice (B-021), the per-method `missingResult`
  (B-014), the `incompleteRun` finding (B-026) and the per-case report rows
  beneath B-013 and B-015 are pinned at the Integration tier and in acceptance
  only.
- Version 2 is retired (decision 0010). `InvalidTestEvidenceDocuments` holds
  a version-2 artifact, with and without `catalog`, as `unsupportedContract`,
  and a version-1 or version-3 artifact carrying `catalog` as
  `invalidContract`. `TestEvidenceArtifactReaderUnitTests` runs those rows
  against the analyzer's reader and `EvidenceWireParityUnitTests` against the
  tool's `Contract/` reader. On the writer side,
  `TestEvidenceCompilationExporterUnitTests` pins that the compiler export the
  MTP collector and VSTest logger copy carries no `catalog` under either claim
  source, and `TestEvidenceArtifactWriterUnitTests` that a written artifact is
  version 1 or 3 with no `catalog`. The writer theory is green before the
  change: an artifact reaches the writer with a catalogue only through the
  `Catalog` member that item 0411 removes, and the JSON that sets it is the
  JSON the readers now refuse. A version-1 artifact carrying `catalog` was
  already invalid.
- Item 0261 is built and the build is green. `TestMethodRecognition` and the
  provisional path in `DocumentationTestMethods` exist, so a clean checkout builds
  without evidence (B-017) and an artifact that no longer matches the compilation
  is provisional (B-018, B-024). The unit tests observe recognition at the analyzer
  boundary: `ProvisionalArtifactCases` pins a changed source, a Release build, an
  edited policy input, incomplete discovery, a mismatched project and a mismatched
  target framework, each beside a matching-artifact test that reports SPCT0007, so
  the Release row (B-024) fails if a Debug artifact were read as authoritative.
- The acceptance steps set `SpechtRoot` and build the artifact with
  `AcceptanceTestEvidence.Current`, so B-018, B-024 and the mandatory-enforcement
  Given each assert SPCT0007 under a matching artifact and its absence under a
  stale or Debug one; `ThenNothingHandWritten` asserts the artifact came from the
  `vstest` adapter with a run id.
- The byte-order-mark hash parity between `TestEvidenceCompilationExporter` and
  the logger side is pinned by
  `TestEvidenceCompilationInputsUnitTests.ASourceWhoseEncodingEmitsAByteOrderMarkOrNot_WhenRead_ShouldHashTheFileBytes`;
  generated sources no longer reconcile `staleEvidence`.
- `build.tests` references `tool.csproj` to run `EvidenceReconciler` in process.
  `EvidenceReconciler` still has no file-system seam (above), so B-022 and the
  reconciler side of B-018 are pinned at the Integration tier.

### MTP collector on consumer test applications

B-031 to B-037 are claims about what the package does to a consumer's build
and test session, so their proof is a packed consumer: the analyzer package
packed once into a temporary feed, and synthetic xUnit v3 MTP test
applications (`xunit.v3.mtp-v2`, one passing fact, their own `nuget.config`,
`global.json` and versions) restored, built and run with `dotnet test`, each
beside a twin built without the package where the claim compares the two. The
shapes are net10.0 and net11.0 on Microsoft.Testing.Platform 2.5.3
(`xunit.v3.mtp-v2` 4.0.4), 2.5.2 (4.0.3) and 2.0.1 (3.2.0), the lowest 2.x an
xUnit v3 MTP package resolves; net9.0, rolled forward to run, as the
unsupported framework; and a net11.0 application whose package-supplied
collector assemblies are overwritten after the build so they cannot load.
`TestEvidenceMtpConsumerIntegrationTests` in `test/build.tests` does this,
once per run in the .NET 11 test gate, and records each consumer's restore,
reference resolution, build and test output, with its paths replaced, under
`.artifacts/testevidence-mtp/<run>/`. Its 21 cases pass on net11.0.

Beneath them, `test/testevidence.mtp.tests` pins the registration's own
mechanisms without a consumer: `CollectorLoadContextUnitTests`, eight rows
over `CollectorLoadContext.ResolvesFromFolder`, the names the collector folder
supplies and the ones it defers; and `TestEvidenceBuilderHookUnitTests`, six
facts over `TestEvidenceBuilderHook.Load` with a loader delegate that throws,
and over the `GuardedCollector` it returns around a fake collector that throws
at its identity, session start, consumption or write, or succeeds. The packed
consumer's broken application fails at load, so the packed consumer proves
B-037 only for a collector that cannot load:
`CollectorThatCannotBeLoaded_WhenTestsRun_ShouldWriteNoEvidenceArtifact`
runs the same broken application as B-036's test and asserts no artifact.
Nothing fails during that session; the session-failure case of B-037, a
collector that throws at session start or while consuming, is carried by the
unit facts in `TestEvidenceBuilderHookUnitTests` alone.

The seven scenarios have no step class and no Reqnroll binding matches their
steps: `test/acceptance` sets `missingOrPendingStepsOutcome` to `Ignore`, so
they are discovered and report nothing, and a second packed consumer there
would repeat the one above. Their § 9 rows say so and name the integration
and unit tests that prove each claim.

| Claim | Mechanism                                                                                                                                        | Unit test, or why none                                                                                                                                                                                                                                                                                                                      |
| ----- | ------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| B-031 | The registration loading the collector's closure in an isolated load context that resolves from its folder and defers the platform and framework | `CollectorLoadContextUnitTests.AssemblyTheFolderCarries_WhenResolved_ShouldLoadFromTheCollectorFolder` and `PlatformOrAssemblyTheFolderLacks_WhenResolved_ShouldDeferToTheApplicationsContext`; `TestEvidenceBuilderHookUnitTests.CollectorThatSucceeds_WhenTheSessionRuns_ShouldForwardEveryCallAndItsIdentity` for the guard's forwarding |
| B-032 | The registration assembly compiled against Microsoft.Testing.Platform 2.0.0 and the shared framework only                                        | A build property; `TestEvidenceMtpConsumerIntegrationTests.RegistrationAssembly_WhenCopiedToASupportedConsumersOutput_ShouldReferenceThePlatformAtTwoZeroZeroAndNoCollectorAssembly` reads the registration assembly's references from a consumer's output                                                                                  |
| B-033 | The `Reference` item `Specht.CodeAnalysis.targets` adds for a testing-platform application                                                       | MSBuild evaluation of the package targets; its finest tier is the packed consumer build                                                                                                                                                                                                                                                     |
| B-034 | No package dependency and no compile reference that moves a consumer's resolved version (C-6)                                                    | MSBuild and NuGet resolution in the consumer; its finest tier is the packed consumer build                                                                                                                                                                                                                                                  |
| B-035 | The target-framework condition on the `TestingPlatformBuilderHook` and the reference                                                             | MSBuild evaluation of the package targets; its finest tier is the packed consumer build                                                                                                                                                                                                                                                     |
| B-036 | The registration's guarded load and the collector's guarded consumption and write                                                                | `TestEvidenceBuilderHookUnitTests.LoaderThatThrows_WhenTheHookLoadsTheCollector_ShouldRegisterNothingAndNotThrow`, `CollectorWhoseIdentityThrows_WhenTheHookLoadsIt_ShouldRegisterNothingAndNotThrow` and `CollectorThatThrowsWhileWriting_WhenTheSessionFinishes_ShouldNotThrow`                                                           |
| B-037 | The guarded write: a failed collector writes nothing                                                                                             | `TestEvidenceBuilderHookUnitTests.CollectorThatThrowsOnConsume_WhenTheSessionFinishes_ShouldCompleteEveryCallAndNeverAskTheCollectorToWrite` and `CollectorThatThrowsOnSessionStart_WhenTheSessionRuns_ShouldNeitherConsumeNorWrite`                                                                                                        |

Testability findings, item 0481:

- No `xunit.v3.mtp-v2` version resolves Microsoft.Testing.Platform 2.0.0; the
  lowest is 2.0.1 (3.2.0), which the B-031 Examples name. 2.0.0 itself is
  pinned only through the registration assembly's reference (B-032).

### Compilation exports and compilation-only artifacts

B-038 to B-046 are agreed and not built (decision 0012). Items 0493, 0494,
0495 and 0497 write the tests named below with their code and change no
specification; each § 9 row stays `Missing` until a close-out specification
change, after the last of the four merges, names the tests that exist. The
nine scenarios have no step class and none of their steps matches a binding
in `test/acceptance`, so under `missingOrPendingStepsOutcome` `Ignore` they are
discovered and report nothing; the packed consumers prove the claims about a
consumer's run, as for B-031 to B-037.

Where the tests go:

- `test/analysis.tests/TestEvidence/`, Unit: the exporter, the export reader,
  the compilation-only builder, both artifact readers and the writer. A
  synthetic assembly is a `CSharpCompilation` emitted in memory, as
  `VsTestSource` builds one.
- `test/testevidence.vstest.tests`, Unit, over `VsTestSource`'s
  `MockFileSystem`.
- `test/testevidence.mtp.tests`, Unit, in a new
  `TestEvidenceMtpCollector.Unit.Tests.cs` over a `MockFileSystem`. The project
  references only `src/testevidence.mtp`, which references the collector
  without its output; item 0494 adds a project reference to
  `src/testevidence.mtp.collector` and package references to
  `TestableIO.System.IO.Abstractions.TestingHelpers` and
  `Microsoft.CodeAnalysis.CSharp`.
- `test/build.tests`, Integration: `TestEvidenceMtpConsumerIntegrationTests`
  gains a consumer whose test project references a production project carrying
  a compilation export, and one whose test project carries none;
  `TestEvidenceVsTestIntegrationTests` gains the first.

| Claim | Mechanism today                                                                                                                                                                                                                                                                                                                                                                                                   | Planned tests                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| ----- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| B-038 | `TestEvidenceCompilationExporter`'s walk over `GetNamespaceTypes`, which hands `DocumentationBindingReader` only ordinary, explicitly declared `IMethodSymbol`s, so a named type's own comment is never read                                                                                                                                                                                                      | Item 0493, `@B-038`. Unit: `TestEvidenceCompilationExporterUnitTests.AClassWhoseCommentImplementsAClaim_WhenExported_ShouldCarryTheBindingWithTheTypesSymbolIdAndRepositoryRelativeLocation`, `AClassWithAValidSpecDefault_WhenExported_ShouldCarryNoSpecBindingAndKeepItsMembersBindings`, a class carrying only a valid `spec` default and a member carrying `implements`, which exports without throwing, carries no `spec` binding for the type's `T:` id and keeps the member's binding, and `AClassWithAMalformedSpecDefault_WhenExported_ShouldCarryItAsShapeInvalid`, one binding with the type's `T:` id, role `spec`, `shapeValid` false, a null `status` and a repository-relative location. The `DocumentationCodeFixUnitTests` and `DocumentationOrderUnitTests` whose `RepairWorkspace` evidence `CurrentArtifact.For` exports from a class with a valid `spec` default guard the first                                                                                                                                                                                   |
| B-039 | The same walk, which skips properties, fields and events                                                                                                                                                                                                                                                                                                                                                          | Item 0493, `@B-039`. Unit: `TestEvidenceCompilationExporterUnitTests.AMemberWhoseCommentImplementsAClaim_WhenExported_ShouldCarryTheBindingWithTheMembersSymbolIdAndRepositoryRelativeLocation`, a `[ClassData]` theory over the Examples' property, field and event; `AClassWithAValidSpecDefault_WhenExported_ShouldCarryNoSpecBindingAndKeepItsMembersBindings`'s member binding pins the filter passing a member's `implements` through                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| B-040 | Not built: the output-folder scan for other compilations' exports, run whether or not the test application's artifact is written. Today the MTP collector's `Export` returns before writing anything when it finds no export. The VSTest logger reads exports through `Export(byte[])` behind its `IFileSystem` constructor; the MTP collector's `Export` is private, static and reads `AppContext.BaseDirectory` | Item 0495, `@B-040`. Unit: `TestEvidenceCompilationOnlyArtifactBuilderUnitTests.ExportedAssembly_WhenBuilt_ShouldBeAVersionFourCompilationOnlyArtifactWithItsExportsIdentitiesAndPath` and `ExportedAssembly_WhenNamed_ShouldTakeItsAssemblyNameTargetFrameworkAndTheCompilationSuffix`; `TestEvidenceVsTestLoggerUnitTests.ProductionAssemblyWithAnExportBesideTheSource_WhenDiscoveryCompletes_ShouldWriteOnlyItsCompilationOnlyArtifactWithOrWithoutTheSourcesExport` and `TestEvidenceMtpCollectorUnitTests.ProductionAssemblyWithAnExportInTheBaseDirectory_WhenExported_ShouldWriteOnlyItsCompilationOnlyArtifactWithOrWithoutTheTestApplicationsExport`, each a `[ClassData]` theory over whether the test assembly carries an export. Integration: `TestEvidenceMtpConsumerIntegrationTests.TestApplicationReferencingAnExportingProductionProject_WhenTestsRun_ShouldWriteTheProductionCompilationOnlyArtifact` and `TestEvidenceVsTestIntegrationTests.TestProjectReferencingAnExportingProductionProject_WhenRunUnderVsTest_ShouldWriteTheProductionCompilationOnlyArtifact` |
| B-041 | Not built: the compilation-only discovery state beside `TestEvidenceDiscoveryState`'s four, read by the analyzer's `TestEvidenceArtifactReader` and the tool's `Contract/` reader, written by `TestEvidenceArtifactWriter`                                                                                                                                                                                        | Item 0495, `@B-041`. Unit: `TestEvidenceArtifactReaderUnitTests.CompilationOnlyArtifact_WhenRead_ShouldExposeItsMethodsBindingsAndInputsWithNoCasesOrResults`, `EvidenceWireParityUnitTests.ProducerCompilationOnlyArtifact_WhenReadByCli_ShouldRetainTheSameFields` and `TestEvidenceArtifactWriterUnitTests.CompilationOnlyArtifact_WhenWrittenAndReadAgain_ShouldBeVersionFourInTheCompilationOnlyState`; and `InvalidTestEvidenceDocuments` rows, read by the existing `UnsupportedOrMalformedArtifact_WhenRead_ShouldReturnContractFailure` and `InvalidProducerDocument_WhenReadByCli_ShouldGiveTheSameContractFailure`, for a version-4 artifact in another state or with a session ID, a case or results, and `compilationOnly` at versions 1 and 3                                                                                                                                                                                                                                                                                                                             |
| B-042 | `TestEvidenceMtpCollector.Export`'s `AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(...)`, the first loaded assembly carrying the export type, which need not be the test application's                                                                                                                                                                                                                   | Item 0494, `@B-042`. Unit: `TestEvidenceMtpCollectorUnitTests.TestAndProductionAssembliesWithExports_WhenExported_ShouldWriteOnlyTheTestApplicationsExport`; `TestEvidenceCompilationExportReaderUnitTests.AssemblyCarryingAnExport_WhenRead_ShouldReturnItsMetadataNameAndExport` and `FileWithoutAnExport_WhenRead_ShouldReturnNull`, a `[ClassData]` theory over bytes that are not a PE image and an assembly without the export type. Integration: `TestEvidenceMtpConsumerIntegrationTests.TestApplicationAndProductionProjectWithExports_WhenTestsRun_ShouldWriteOnlyTheTestApplicationsCompilation`. The VSTest logger's existing unit tests read their exports through the moved reader                                                                                                                                                                                                                                                                                                                                                                                        |
| B-043 | The same selection, which falls through to a production assembly's export when the test assembly has none, and the B-040 scan, which still writes that production compilation's compilation-only artifact                                                                                                                                                                                                         | Item 0494, `@B-043`. Unit: `TestEvidenceMtpCollectorUnitTests.TestAssemblyWithoutAnExport_WhenExported_ShouldWriteNoArtifactAtTheOutputPath`; the compilation-only half is B-040's MTP theory row. Integration, with item 0495, whose scan its second assertion needs: `TestEvidenceMtpConsumerIntegrationTests.TestApplicationWithoutAnExportBesideAnExportingProductionProject_WhenTestsRun_ShouldWriteNoTestArtifactAndTheProductionCompilationOnlyArtifact`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| B-044 | `TestEvidenceMtpCollector.Write`, which hashes `exportAssembly.Location` but records the export's `assemblyPath`, which the compiler export leaves null, and not the configuration file's                                                                                                                                                                                                                         | Item 0494, `@B-044`. Unit: `TestEvidenceMtpCollectorUnitTests.SessionThatWritesAnArtifact_WhenExported_ShouldRecordTheConfiguredAssemblyPath`. Integration: `TestEvidenceMtpConsumerIntegrationTests.SupportedTestApplication_WhenTestsRun_ShouldRecordTheTestAssemblysRepositoryRelativePath`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| B-045 | `TestEvidenceMtpCollector.Write`, which takes discovery `complete` only from `_enumerationComplete`, set by a `DiscoveredTestNodeStateProperty` in the same session and reset by `StartSession`, and replaces the file at `outputPath` without reading the artifact already there                                                                                                                                 | Item 0497, `@B-045`. Unit: `TestEvidenceMtpCollectorUnitTests.CurrentCompleteListedArtifactAtTheOutputPath_WhenARunOfListedCasesWrites_ShouldCarryTheListedDiscoveryForwardAsComplete`, `CurrentListedArtifactMissingACaseTheRunReported_WhenTheRunWrites_ShouldRecordDiscoveryDeferred` and `NoArtifactAtTheOutputPath_WhenTheRunWrites_ShouldTakeDiscoveryFromTheSessionsOwnEnumeration`; item 0497 names the listing session's write test once it states that session's cause. Integration: `TestEvidenceMtpConsumerIntegrationTests.SupportedTestApplication_WhenListedThenRun_ShouldRecordDiscoveryComplete`                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| B-046 | `EvidenceReconciler.Reconcile`'s `entry.Current && !discoveryCurrent` branch, where `discoveryCurrent` requires discovery `Complete`, so a current artifact in any other state adds `deferredCases` and sets `inputsIncomplete`                                                                                                                                                                                   | Item 0495, `@B-046`. Integration: `EvidenceReconcilerIntegrationTests.ACurrentCompilationOnlyArtifact_WhenReconciled_ShouldReportNoDeferredCases`, in `test/tests/Evidence/`; `Reconcile` takes a root on disk, so the branch has no unit tier until it does                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |

Testability findings for `implementer`, 2026-12-17:

- The MTP collector's case and result state stays static, and `StartSession`
  is internal. The B-042 to B-044 unit tests assert no case-derived member, so
  they hold whatever cases the process holds. The B-045 unit tests seed that
  state through `ConsumeAsync` and `StartSession`, which needs
  `InternalsVisibleTo` to `specht.test-evidence.mtp.tests` and keeps the class
  out of parallel runs with any test that consumes; session state held by the
  instance would need neither.
- The `deferredCases` decision for B-046 sits inside `Reconcile`, which reads
  a root on disk, so its finest tier is Integration.
- The direct collector reference puts the collector's closure at the top level
  of `test/testevidence.mtp.tests`' output, beside `specht-collector/`, where
  that project's own run scans (B-040). None carries an export; item 0494
  confirms the project's own artifact is unchanged.
- The reader's branch for a PE image with no metadata has no synthetic row:
  building one needs a `PEBuilder` subclass or a committed binary. The non-PE
  row and the assembly without the export pin the skip B-040 needs.

## 9. Traceability Matrix

<!-- last written by: test-writer, 2026-12-17 (spec/testevidence-compilation-evidence; B-046) -->

| Claim ID | Scenario                                                       | Test                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 | Status  |
| -------- | -------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------- |
| B-001    | xUnit fact                                                     | Xunit fact; `TestEvidenceSteps.ThenCaseIsLinkedToMethodAndClaim`; `TestEvidenceRunnerCollectorUnitTests.XunitFact_WhenRunnerSuppliesStableCaseAndMethodIds_ShouldLinkOneCaseToOneMethod`; `TestEvidenceRunnerCollectorUnitTests.RunnerMethodMetadata_WhenItUniquelyMatchesAnOverload_ShouldResolveToCompilerSymbolId`; `RunnerCases.FactCase`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Covered |
| B-002    | xUnit theory                                                   | xUnit theory; `TestEvidenceSteps.ThenTheoryRowsShareOneMethod`; `TestEvidenceRunnerCollectorUnitTests.XunitTheory_WhenRunnerSuppliesTwoRows_ShouldKeepOneMethodAndTwoDistinctCases`; `RunnerCases.TheoryCase`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Covered |
| B-003    | Playwright dotnet                                              | Playwright dotnet; `TestEvidenceSteps.ThenPlaywrightCaseLinksToClaim`; `TestEvidenceRunnerCollectorUnitTests.PlaywrightDotNet_WhenRunnerSuppliesCSharpMethodIdentity_ShouldRetainTheMethodLink`; `PlaywrightRunnerCase.PlaywrightDotNetCase`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-004    | Unavailable evidence                                           | Unavailable evidence; `TestEvidenceSteps.ThenEvidenceIsNotComplete`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  | Covered |
| B-005    | Stable correlation                                             | Stable correlation; `TestEvidenceSteps.ThenDuplicateNamesRemainDistinct`; `TestEvidenceArtifactReaderUnitTests.DuplicateDisplayNames_WhenRead_ShouldPreserveDistinctRunnerCaseIdentities`; `TestEvidenceRunnerCollectorUnitTests.DuplicateDisplayNames_WhenRunnerSuppliesDistinctCaseIds_ShouldRemainDistinct`; `TestEvidenceCaseCorrelationUnitTests.DiscoveryAndResultsWithDifferentSessionIds_WhenCorrelated_ShouldMatchStableCaseIds`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            | Covered |
| B-006    | Evidence identity matching                                     | Evidence identity matching; `TestEvidenceSteps.ThenIdentityMismatchIsStale`; `TestEvidenceArtifactReaderUnitTests.ArtifactIdentity_WhenComparedWithCurrentInputs_ShouldReportFreshness`; `TestEvidenceCaseCorrelationUnitTests.ResultsWithChangedAssemblyIdentity_WhenCorrelated_ShouldBeExcludedAsStale`; `TestEvidenceFingerprintUnitTests.ChangedLogicalInput_WhenHashed_ShouldProduceDifferentFingerprint`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Covered |
| B-007    | Framework-independent runner evidence                          | Framework-independent runner evidence; `TestEvidenceSteps.ThenFrameworkUsesCommonContract`; `TestEvidenceRunnerCollectorUnitTests.CustomProducer_WhenItSuppliesCommonRecords_ShouldBeAcceptedWithoutFrameworkAllowlist`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Covered |
| B-008    | Runtime-only case enumeration                                  | Runtime-only case enumeration; `TestEvidenceSteps.ThenEnumerationIsDeferred`; `TestEvidenceSteps.ThenNoCasesInvented`; `TestEvidenceRunnerCollectorUnitTests.RuntimeOnlyRows_WhenRunnerHasNotEnumeratedThem_ShouldRemainDeferredWithoutInventedCases`; `TestEvidenceCaseCorrelationUnitTests.DeferredCasesSuppliedByRunnerExecution_WhenCorrelated_ShouldUseRunnerCases`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Covered |
| B-009    | Versioned runner evidence                                      | Versioned runner evidence; `TestEvidenceSteps.ThenRunnerIdsAvailable`; `TestEvidenceSteps.ThenAllIdentityMetadataIsAvailable`; `TestEvidenceRunnerCollectorUnitTests.RepeatedIdenticalOutcomes_WhenCollected_ShouldRemainOneExecution`; `TestEvidenceArtifactWriterUnitTests.ReadArtifact_WhenWrittenAndReadAgain_ShouldPreserveEvidenceIdentities`; `TestEvidenceArtifactReaderUnitTests.UnsupportedOrMalformedArtifact_WhenRead_ShouldReturnContractFailure`; `EvidenceWireParityUnitTests.InvalidProducerDocument_WhenReadByCli_ShouldGiveTheSameContractFailure`; `TestEvidenceArtifactWriterUnitTests.ReadArtifact_WhenWritten_ShouldBeVersionOneOrThreeAndCarryNoCatalogMember`; `TestEvidenceCompilationExporterUnitTests.ClaimInputFromEitherSource_WhenExported_ShouldCarryNoCatalogMember`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 | Covered |
| B-010    | VSTest theory discovery                                        | VSTest theory discovery; `VsTestEvidenceSteps.ThenEachTheoryCaseHasItsIdentity`; `VsTestEvidenceSteps.ThenBothCasesLinkToTheMethod`; `TestEvidenceVsTestLoggerUnitTests.TwoTheoryRows_WhenDiscovered_ShouldRecordEachRowWithItsOwnCaseIdAgainstOneMethod`; `TestEvidenceVsTestLoggerUnitTests.AUniqueTypeAndMethodName_WhenDiscovered_ShouldResolveTheCaseToThatExportedMethod`; `TestEvidenceVsTestLoggerUnitTests.AnAmbiguousUnmatchedOrPartialMethodIdentity_WhenDiscovered_ShouldLeaveTheCaseUnresolved`; `TestEvidenceVsTestIntegrationTests.BoundTheory_WhenDiscoveredThenRunUnderVsTest_ShouldKeepOneStableCasePerRowOnTheBoundMethod`; `GherkinVsTestConsumerIntegrationTests.FactOrTheoryRow_WhenListedThenRunUnderVsTest_ShouldKeepItsOwnCaseAndOutcome`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | Covered |
| B-011    | VSTest theory execution                                        | VSTest theory execution; `VsTestEvidenceSteps.ThenOutcomesBelongToTheirCases`; `TestEvidenceVsTestLoggerUnitTests.ARunnerOutcomeBesideAPassingRow_WhenRun_ShouldBeRecordedAgainstThatRowAlone`; `TestEvidenceVsTestIntegrationTests.BoundTheoryWithAFailingRow_WhenRunUnderVsTest_ShouldRecordEachRowsOwnOutcome`; `GherkinVsTestConsumerIntegrationTests.FactOrTheoryRow_WhenListedThenRunUnderVsTest_ShouldKeepItsOwnCaseAndOutcome`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               | Covered |
| B-012    | Method compiled from outside the project                       | Method compiled from outside the project; `VsTestEvidenceSteps.ThenTheMethodResolves`; `VsTestEvidenceSteps.ThenTheLocationIsTheLinkedFile`; `TestEvidenceCompilationExporterUnitTests.AMethodLinkedFromOutsideItsProjectDirectory_WhenExported_ShouldCarryThatFilesRepositoryRelativePath`; `TestEvidenceVsTestLoggerUnitTests.AUniqueTypeAndMethodName_WhenDiscovered_ShouldResolveTheCaseToThatExportedMethod`; `TestEvidenceVsTestIntegrationTests.MethodLinkedFromOutsideTheProject_WhenDiscoveredUnderVsTest_ShouldResolveToItsRepositoryRelativeSource`; `GherkinVsTestConsumerIntegrationTests.TestMethodCompiledFromOutsideTheTestProject_WhenDiscoveredUnderVsTest_ShouldResolveToItsRepositoryRelativeSource`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Covered |
| B-013    | Nonpassing VSTest outcomes                                     | Nonpassing VSTest outcomes; `VsTestEvidenceSteps.ThenOutcomesBelongToTheirCases`; `VsTestEvidenceSteps.ThenNeverPassed`; `TestEvidenceVsTestLoggerUnitTests.ARunnerOutcomeBesideAPassingRow_WhenRun_ShouldBeRecordedAgainstThatRowAlone`; `TestEvidenceVsTestLoggerUnitTests.ANamedCaseWithNoResult_WhenRun_ShouldBeSelectedAndNotRun`; `TestEvidenceVsTestIntegrationTests.SkippedFact_WhenRunUnderVsTest_ShouldRecordSkippedAndNeverPassed`; `TestEvidenceVsTestIntegrationTests.BoundTheoryWithAFailingRow_WhenRunUnderVsTest_ShouldRecordEachRowsOwnOutcome`; `GherkinVsTestConsumerIntegrationTests.FactOrTheoryRow_WhenListedThenRunUnderVsTest_ShouldKeepItsOwnCaseAndOutcome`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                | Covered |
| B-014    | Undiscovered VSTest cases                                      | Undiscovered VSTest cases; `VsTestEvidenceSteps.ThenDiscoveryIsIncomplete`; `VsTestEvidenceSteps.ThenNeitherPassingNorEmpty`; `TestEvidenceVsTestLoggerUnitTests.ABoundMethodWithNoDiscoveredCase_WhenDiscovered_ShouldGetNoSyntheticCase`; `EvidenceReconcilerIntegrationTests.ABoundMethodWithNoDiscoveredCase_WhenReconciled_ShouldFailWithAMissingResultNamingTheMethod`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-015    | One case never masks another                                   | One case never masks another; `VsTestEvidenceSteps.ThenOutcomesBelongToTheirCases`; `VsTestEvidenceSteps.ThenNoMethodLevelOutcome`; `TestEvidenceVsTestLoggerUnitTests.ARunnerOutcomeBesideAPassingRow_WhenRun_ShouldBeRecordedAgainstThatRowAlone`; `TestEvidenceVsTestLoggerUnitTests.ANamedCaseWithNoResult_WhenRun_ShouldBeSelectedAndNotRun`; `TestEvidenceVsTestIntegrationTests.BoundTheoryWithAFailingRow_WhenRunUnderVsTest_ShouldRecordEachRowsOwnOutcome`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 | Covered |
| B-016    | Reqnroll-generated VSTest cases                                | Reqnroll-generated VSTest cases; `VsTestEvidenceSteps.ThenGeneratedCasesAreRecorded`; `VsTestEvidenceSteps.ThenNoBindingIsRequired`; `TestEvidenceVsTestLoggerUnitTests.ReqnrollGeneratedCases_WhenRunWithoutBindings_ShouldRecordBothCasesAndTheirOutcomes`; `TestEvidenceVsTestIntegrationTests.ReqnrollScenarioOutline_WhenRunUnderVsTest_ShouldRecordBothGeneratedCasesAndTheirOutcomes`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-017    | Clean checkout builds before evidence                          | Clean checkout builds before evidence; `CleanCheckoutSteps.ThenBuildSucceeds`; `CleanCheckoutSteps.ThenMalformedOrUnresolvedStillReported`; `DocumentationTestMethodsUnitTests.NoEvidenceArtifact_WhenAnalyzed_ShouldAcceptVerifiesOnAnOrdinaryMethodAndNotRequireItElsewhere`; `DocumentationTestMethodsUnitTests.NoEvidenceArtifact_WhenVerifiesIsMisplacedMalformedOrUnresolved_ShouldStillReportIt`; `TestEvidenceVsTestIntegrationTests.CleanCheckoutWithMandatoryEnforcementAndWarningsAsErrors_WhenBuiltBeforeAnyEvidence_ShouldSucceedWithoutASuppression`; `DocumentationTestMethodsUnitTests.ADiscoveredTestMethodWithNoVerifies_WhenAnalyzedInMandatoryScope_ShouldReportSPCT0007AsAWarning`; `DocumentationTestMethodsUnitTests.AnEligibleBoundMethodNamedByNoDiscoveredCase_WhenAnalyzedInMandatoryScope_ShouldRecognizeItAndReportNothingOnIt`; `GherkinVsTestConsumerIntegrationTests.CleanCheckoutWithMandatoryEnforcementAndWarningsAsErrors_WhenBothProjectsBuildBeforeAnyEvidence_ShouldSucceedWithNoSpctDiagnostic`; `GherkinVsTestConsumerIntegrationTests.TestMethodMissingVerifiesWithOnlyStaleEvidence_WhenBuilt_ShouldSucceedWhileRecognitionIsProvisional`                                                                                                                                                                                                                                                                                                                                                                                                                 | Covered |
| B-018    | Stale evidence                                                 | Stale evidence; `CleanCheckoutSteps.ThenStaleDiagnosis`; `CleanCheckoutSteps.ThenProvisionalBuildSucceeds`; `DocumentationTestMethodsUnitTests.AnArtifactThatNoLongerMatchesTheCompilation_WhenARecognizedMethodLacksVerifies_ShouldNotRequireIt`; `EvidenceReconcilerIntegrationTests.AnEvidenceInputEditedAfterTheRun_WhenReconciled_ShouldReportItStaleAndNameTheRebuildDiscoveryAndRunSteps`; `TestEvidenceVsTestIntegrationTests.SourceEditedAfterTheRun_WhenReconciledAndRebuilt_ShouldReportStaleEvidenceAndStillBuild`; `GherkinVsTestConsumerIntegrationTests.SourceEditedAfterTheRun_WhenReconciledAndRebuilt_ShouldReportStaleEvidenceExcludedFromTheGateAndStillBuild`; `GherkinVsTestConsumerIntegrationTests.TestMethodMissingVerifiesWithOnlyStaleEvidence_WhenBuilt_ShouldSucceedWhileRecognitionIsProvisional`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | Covered |
| B-019    | Clean-checkout bootstrap                                       | Clean-checkout bootstrap; `CleanCheckoutSteps.ThenCurrentPassingEvidence`; `CleanCheckoutSteps.ThenRebuildSucceeds`; `CleanCheckoutSteps.ThenNothingHandWritten`; `TestEvidenceCompilationInputsUnitTests.ASourceWhoseEncodingEmitsAByteOrderMarkOrNot_WhenRead_ShouldHashTheFileBytes`; `TestEvidenceVsTestIntegrationTests.DocumentedSequence_WhenFollowedOnACleanCheckout_ShouldHoldCurrentPassingEvidenceForTheAuthoredVerifies`; `TestEvidenceVsTestIntegrationTests.ArtifactProducedByTheRun_WhenSuppliedToTheRebuild_ShouldBuildWithoutASuppression`; `GherkinVsTestConsumerIntegrationTests.DocumentedSequence_WhenFollowedOnACleanCheckout_ShouldPassTheDefaultGateWithCurrentEvidence`; `GherkinVsTestConsumerIntegrationTests.ArtifactSuppliedThroughSpechtTestEvidence_WhenTheTestProjectRebuilds_ShouldBuildWithNoSpctDiagnostic`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Covered |
| B-020    | Partitioned runs over shared claim files                       | Partitioned runs over shared claim files; `VsTestEvidenceSteps.ThenCategoriesAndSelection`; `VsTestEvidenceSteps.ThenProvenance`; `TestEvidenceVsTestLoggerUnitTests.CategoryAndOtherTraits_WhenDiscovered_ShouldRecordOnlyCategoryValuesDistinctAndInOrdinalOrder`; `TestEvidenceVsTestLoggerUnitTests.ARunReportingPartOfTheDiscoveredCases_WhenRunAfterDiscovery_ShouldSelectOnlyTheCasesItReported`; `TestEvidenceVsTestLoggerUnitTests.ANamedCaseWithNoResult_WhenRun_ShouldBeSelectedAndNotRun`; `TestEvidenceVsTestLoggerUnitTests.ACaseFromOneSource_WhenDiscovered_ShouldCarryThatSourcesProjectAssemblyAndMethodLocation`; `TestEvidenceArtifactReaderUnitTests.VersionThreeArtifact_WhenRead_ShouldExposeEachCaseCategoriesOwnershipAndSelection`; `TestEvidenceArtifactReaderUnitTests.VersionOneArtifact_WhenRead_ShouldReportCategoriesOwnershipAndSelectionAsUnknown`; `TestEvidenceArtifactReaderUnitTests.UnsupportedOrMalformedArtifact_WhenRead_ShouldReturnContractFailure`; `TestEvidenceArtifactWriterUnitTests.VersionThreeArtifact_WhenWrittenAndReadAgain_ShouldPreserveCategoriesOwnershipAndSelection`; `TestEvidenceArtifactWriterUnitTests.CasesStatingNoOwnershipOrSelection_WhenWritten_ShouldStayVersionOne`; `EvidenceWireParityUnitTests.ProducerVersionThreeArtifact_WhenReadByCli_ShouldRetainTheSameCaseFacts`; `EvidenceWireParityUnitTests.InvalidProducerDocument_WhenReadByCli_ShouldGiveTheSameContractFailure`; `TestEvidenceVsTestIntegrationTests.CategorizedCase_WhenEachProjectRunsItsOwnCategoryFilter_ShouldRecordItsCategoriesAndItsRunsSelection` | Covered |
| B-021    | Partitioned runs over shared claim files                       | Partitioned runs over shared claim files; `VsTestEvidenceSteps.ThenFourCaseKeys`; `VsTestEvidenceSteps.ThenNoMergedKeys`; `EvidenceReconcilerIntegrationTests.TwoProjectsRunsOverTheSameClaim_WhenReconciledWithoutARun_ShouldUseEachProjectsOwnRunAndKeepTheirCaseKeysApart`; `EvidenceReconcilerIntegrationTests.SeveralRunsForOneProject_WhenReconciledWithoutARun_ShouldReportAnAmbiguousRunForThatProjectOnly`; `EvidenceReconcilerIntegrationTests.TwoProjectsArtifactsHoldingTheSameCaseIdForOneClaim_WhenReconciled_ShouldListTheBareCaseIdTwiceAndKeepIdentityOnTheCaseRows`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                | Covered |
| B-022    | Reconciliation before any evidence                             | Reconciliation before any evidence; `CleanCheckoutSteps.ThenIncomplete`; `CleanCheckoutSteps.ThenDiagnosisNamesSteps`; `EvidenceReconcilerIntegrationTests.NoEvidenceSupplied_WhenReconciled_ShouldBeIncompleteAndNameTheBuildDiscoveryAndRunSteps`; `TestEvidenceVsTestIntegrationTests.CleanCheckout_WhenReconciledBeforeAnyEvidence_ShouldBeIncomplete`; `GherkinVsTestConsumerIntegrationTests.CleanCheckout_WhenReconciledBeforeAnyEvidence_ShouldBeIncompleteNamingTheTestProjectAndTheProducingSteps`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-023    | Release excludes the test sources                              | Release excludes the test sources; `CleanCheckoutSteps.ThenBuildSucceeds`; `TestEvidenceVsTestIntegrationTests.ReleaseConfigurationWithoutTestSourcesOrPackages_WhenBuiltUnderAGlobalPackageReference_ShouldSucceedWithoutASuppression`; `DocumentationTestMethodsUnitTests.AnArtifactThatNoLongerMatchesTheCompilation_WhenARecognizedMethodLacksVerifies_ShouldNotRequireIt` (Release row)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-024    | Debug evidence is not Release evidence                         | Debug evidence is not Release evidence; `CleanCheckoutSteps.ThenDebugEvidenceNotUsed`; `DocumentationTestMethodsUnitTests.AnArtifactThatNoLongerMatchesTheCompilation_WhenARecognizedMethodLacksVerifies_ShouldNotRequireIt` (Release row); `TestEvidenceVsTestIntegrationTests.DebugArtifactBesideAReleaseBuild_WhenReleaseIsBuilt_ShouldSucceedWithoutUsingItAsReleaseEvidence`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Covered |
| B-025    | Partitioned runs over shared claim files                       | Partitioned runs over shared claim files; `VsTestEvidenceSteps.ThenOwnership`; `TestEvidenceCompilationExporterUnitTests.ProjectsDeclaringDifferentRequiredCaseScopes_WhenExported_ShouldCarryTheCompilingProjectsExpression`; `CaseScopeUnitTests.ARequiredCaseScope_WhenItsProjectIsRead_ShouldOwnACaseExactlyWhenTheTagExpressionHolds`; `CaseScopeUnitTests.AProjectWithoutARequiredCaseScope_WhenRead_ShouldOwnEveryCase`; `CaseScopeUnitTests.AnEmptyOrMalformedRequiredCaseScope_WhenRead_ShouldFailAtTheConfigurationWithTheTagExpressionMessage`; `AnalysisInputAnalyzerUnitTests.AMalformedRequiredCaseScope_WhenAnalyzed_ShouldReportSpct0001WithTheTagExpressionMessage`; `TestEvidenceVsTestLoggerUnitTests.ARequiredCaseScope_WhenDiscovered_ShouldRecordOwnershipFromTheCaseScope`; `TestEvidenceVsTestIntegrationTests.RequiredCaseScope_WhenProjectsDeclareComplementaryScopes_ShouldMarkOnlyMatchingCasesOwned`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Covered |
| B-026    | Selection narrower than the required scope                     | Selection narrower than the required scope; `VsTestEvidenceSteps.ThenIncompleteRun`; `TestEvidenceVsTestLoggerUnitTests.ARunReportingPartOfTheDiscoveredCases_WhenRunAfterDiscovery_ShouldSelectOnlyTheCasesItReported`; `EvidenceReconcilerIntegrationTests.AVersionThreeRunLeavingAnOwnedCaseUnselected_WhenReconciled_ShouldReportAnIncompleteRunWithoutChangingTheExitCode`; `EvidenceReconcilerIntegrationTests.AVersionThreeRunLeavingOnlyUnownedCasesUnselected_WhenReconciled_ShouldReportNoIncompleteRun`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | Covered |
| B-031    | Collector on a supported test application                      | `TestEvidenceMtpConsumerIntegrationTests.SupportedFrameworkAndPlatform_WhenTestsRunWithThePackage_ShouldRunThemAndWriteAnArtifactRecordingTheirOutcomes`; `CollectorLoadContextUnitTests.AssemblyTheFolderCarries_WhenResolved_ShouldLoadFromTheCollectorFolder`; `CollectorLoadContextUnitTests.PlatformOrAssemblyTheFolderLacks_WhenResolved_ShouldDeferToTheApplicationsContext`; `TestEvidenceBuilderHookUnitTests.CollectorThatSucceeds_WhenTheSessionRuns_ShouldForwardEveryCallAndItsIdentity`; no step class: the scenario is unbound                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Covered |
| B-032    | Older supported platform version                               | `TestEvidenceMtpConsumerIntegrationTests.OlderSupportedPlatform_WhenBuiltWithThePackage_ShouldReportNoCompilerErrorAndNoAssemblyVersionConflict`; `TestEvidenceMtpConsumerIntegrationTests.RegistrationAssembly_WhenCopiedToASupportedConsumersOutput_ShouldReferenceThePlatformAtTwoZeroZeroAndNoCollectorAssembly`; no step class: the scenario is unbound                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | Covered |
| B-033    | Only the registration assembly is referenced                   | `TestEvidenceMtpConsumerIntegrationTests.SupportedTestApplication_WhenBuiltWithThePackage_ShouldGainOnlyTheRegistrationAssemblyAsACompileReference`; `TestEvidenceMtpConsumerIntegrationTests.RegistrationAssembly_WhenCopiedToASupportedConsumersOutput_ShouldReferenceThePlatformAtTwoZeroZeroAndNoCollectorAssembly`; no step class: the scenario is unbound                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | Covered |
| B-034    | Resolved dependency versions unchanged                         | `TestEvidenceMtpConsumerIntegrationTests.SupportedTestApplication_WhenBuiltWithThePackage_ShouldResolveTheSameSystemTextJsonAndPlatformVersionsAsWithout`; no step class: the scenario is unbound                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Covered |
| B-035    | Unsupported target framework                                   | `TestEvidenceMtpConsumerIntegrationTests.UnsupportedTargetFramework_WhenBuiltAndRunWithThePackage_ShouldRegisterNoCollectorAndRunItsTestsAsWithout`; no step class: the scenario is unbound                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          | Covered |
| B-036    | A failing collector never fails the session                    | `TestEvidenceMtpConsumerIntegrationTests.CollectorThatCannotBeLoaded_WhenTestsRun_ShouldLeaveTheTestsAndTheSessionOutcomeUnchanged`; `TestEvidenceBuilderHookUnitTests.LoaderThatThrows_WhenTheHookLoadsTheCollector_ShouldRegisterNothingAndNotThrow`; `TestEvidenceBuilderHookUnitTests.CollectorWhoseIdentityThrows_WhenTheHookLoadsIt_ShouldRegisterNothingAndNotThrow`; `TestEvidenceBuilderHookUnitTests.CollectorThatThrowsWhileWriting_WhenTheSessionFinishes_ShouldNotThrow`; no step class: the scenario is unbound                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Covered |
| B-037    | A failing collector writes no artifact                         | `TestEvidenceMtpConsumerIntegrationTests.CollectorThatCannotBeLoaded_WhenTestsRun_ShouldWriteNoEvidenceArtifact` for a collector that cannot load; `TestEvidenceBuilderHookUnitTests.CollectorThatThrowsOnConsume_WhenTheSessionFinishes_ShouldCompleteEveryCallAndNeverAskTheCollectorToWrite` and `TestEvidenceBuilderHookUnitTests.CollectorThatThrowsOnSessionStart_WhenTheSessionRuns_ShouldNeitherConsumeNorWrite` for a collector that fails during the session; no step class: the scenario is unbound                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Covered |
| B-038    | Type-level binding exported                                    | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-039    | Member binding exported                                        | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-040    | Compilation-only artifact for a referenced production assembly | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-041    | Compilation-only artifact read                                 | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-042    | The test application's own export                              | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-043    | Test application without an export of its own                  | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-044    | Test assembly path recorded                                    | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-045    | Discovery complete after listing then running                  | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |
| B-046    | Compilation-only artifact raises no deferred cases             | Missing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Missing |

## 10. Lessons / Spec Deltas

<!-- last written by: spec-author, 2026-12-18 (spec/testevidence-spec-default-export; B-038, B-039: a type's spec default) -->

2026-10-18: completed the version-one envelope, deterministic identity encoding,
producer boundary and stale-evidence behavior under decision 0001. No claim IDs
or scenario tags changed.

2026-10-23: consumer request #256 adds B-010 to B-019 for genuine xUnit v2 and
VSTest evidence, nonpassing and masked cases, and the clean-checkout sequence.
OQ-3 records the open collector mechanism. No existing claim changed.

2026-10-23: the owner resolved OQ-3 with a VSTest test logger registered by
the package build integration; TRX ingestion is rejected. No claim wording
changed.

2026-10-23: owner decision for consumer request #256 records run selection
beside discovery. B-020 and B-021 keep each run's selected cases and their
provenance and combine every run's evidence; 0201-F5 B-017 is amended and
B-020 and B-021 there gate on the selecting run.

2026-10-23: review of consumer request #256 made the clean-checkout claims
non-vacuous. B-017 and B-019 are amended to a selected VSTest project with an
authored relationship, mandatory enforcement and warnings-as-errors; B-022 adds
incomplete reconciliation before collection, and B-023 and B-024 the Release
configuration that excludes the test sources.

2026-10-23: decision 0002 separates a project's owned case keys, set by its
declared required-case scope, from discovery and run selection. B-020 and B-021
are amended to record case categories and keep project identities apart; B-025
adds ownership and B-026 the incomplete-run diagnosis.

2026-10-23: the 0260 design adds test-evidence format version 3 (case
categories, `owned`, `selected`) and the VSTest logger (ADR-0001, accepted).
OQ-4 and OQ-5 are resolved; decision 0003 adds the FullyQualifiedName fallback.
No claim changed.

2026-11-06: item 0411 withdraws the `catalog` member (0201-F7 B-030,
decision 0004). Decision 0010 retires format version 2: writers emit 1 or 3,
readers report 2 as `unsupportedContract`, and `catalog` is an unknown member
at every version. No claim changed; B-009 covers the reader.

2026-12-13: report #651, reproduced by spike 0456, shows the MTP collector
aborting a net10.0 test session and failing the build of a test application on
Microsoft.Testing.Platform 2.5.2; § 7 stated no supported runtime or platform
version. Decision 0011 sets the supported shape: net10.0 and net11.0 on
Microsoft.Testing.Platform 2.x from 2.0.0, with the collector isolated from the
consumer's dependencies. B-031 to B-037 state it, C-6 keeps the consumer's
resolved dependency versions, § 5 rows 10 and 11 exclude other platform majors
and the VSTest logger's runtime, and OQ-12 asks whether a collector failure is
reported. Lesson 0001 records the gap. No existing claim changed. The B-031
Examples use 2.0.1, 2.5.2 and 2.5.3, the versions an xUnit consumer resolves;
none resolves 2.0.0, which bounds the claim as the version the registration
assembly is built against.

2026-12-14: item 0450, adopting issue #640, reproduced on a synthetic consumer
of Specht.CodeAnalysis 0.9.25-preview-gb436a944bd, packed locally from source
at commit `b436a944` with `dotnet pack src/codeanalysis/codeanalysis.csproj`
and not a published package: a production library whose type carries
`implements` for one claim and whose method carries it for another, and an
xUnit v3 Microsoft.Testing.Platform test application verifying both. The
production assembly's export held the method's binding only: the exporter
reads ordinary methods, while the binding analyzer reads named types, methods,
properties, fields and events. The MTP collector took the first loaded
assembly carrying an export. That was the test assembly's whenever it had one,
with the production assembly loaded early too; when it had none, the collector
wrote the production assembly's export at the test project's artifact path,
with that assembly's identity and no cases or results. The MTP artifact
recorded no assembly path, though the runner configuration held one, so
`specht evidence` could not establish its bytes and marked it stale. Discovery
stayed `deferred` after `dotnet test --list-tests` then `dotnet test`; the
cause was not investigated. No run wrote the production assembly's export as
evidence of its own. 0201-F5 decision 0010 records the owner's selection that
the test run writes it, and decision 0012 the shape this Feature gives it.
Delta: B-038 to B-045, § 5 rows 12 and 13, OQ-13. No existing claim changed.
On review, B-040 and B-043 settle that compilation-only artifacts go to the
run's evidence folder even when the test assembly carries no export; only the
test project's own artifact is skipped (decision 0012, the delivery's call).
`spec_status` moves from `approved` to `in-review` until the reviewer re-signs
§ 12. § 8 and § 9 for B-038 to B-045, whose rows are Missing, are for the
test-writer; the compilation-only artifact's fields in § 7 are for the
implementer. Cut: items 0493, 0494, 0495 and 0497.

2026-12-17: lesson 0002 records the gap item 0450's reproduction exposed in
the MTP collector: no claim said which export it reads or which assembly path
it records. B-042 to B-044 state both. It lands with the specification, not
with item 0494, so the delivery items change no file under `.spec/`; the
lesson for B-045 lands with the answer to OQ-13. No claim changed.

2026-12-17: OQ-13 resolved: repository owner selected "Match VSTest
(Recommended)". For the window before item 0496, repository owner selected
"0495 skips the state (Recommended)"; recorder's reading: item 0495 keeps a
current compilation-only artifact from raising `deferredCases`. Delta: B-046,
the slice of 0201-F5 B-048 that item 0495 delivers early, and § 5 row 14.
`spec_status` moves to `in-review` until the reviewer re-signs § 12. The
lesson for B-045 lands with item 0497's close-out specification change, once
the listing session's cause is known. No existing claim changed.

2026-12-18: delivering item 0493 found § 7 silent on a type's valid `spec`
authoring default. `DocumentationBindingReader` resolves every role but
`spec`, and `TestEvidenceBindingExporter.Export` throws for a shape-valid
element with no resolution. Built as § 7 was written, 21 existing tests in
`test/analysis.tests/Documentation` failed: `DocumentationCodeFixUnitTests`
and `DocumentationOrderUnitTests`, whose evidence `CurrentArtifact.For`
exports from a class with a valid `spec` default. Repository owner selected
"Drop valid only (Recommended)". Delta: § 7 drops shape-valid `spec` elements
before export and exports malformed ones, shape-invalid with a null `status`,
in `TestEvidenceCompilationExporter.cs` only, so § 7's file table and the 0493
row are unchanged; § 8 names the two planned tests. No claim changed: a `spec`
element is an authoring default, not a relationship (0201-F2 decision 0002,
0201-F2 B-008). § 9 stays `Missing`. `spec_status` moves to `in-review` until
the reviewer re-signs § 12.

## 11. Open Questions

<!-- last written by: spec-author, 2026-12-17 (0201-F3 OQ-13 answered) -->

| ID    | Question                                                                                                                                                                                                                                                                     | Blocks                                                                    | Resolution                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| ----- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| OQ-1  | Which runner integrations and versions produce supported evidence?                                                                                                                                                                                                           | Concrete adapter compatibility                                            | RESOLVED, 2026-10-18: decision 0001 rejects a closed framework/version allowlist. Version one accepts producers that emit this Feature's contract; the compatibility matrix names only runner, adapter and platform versions actually tested and the metadata they supply. Runtime-only cases remain deferred until supplied by the runner.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| OQ-2  | Which identities determine whether discovery and result artifacts are current?                                                                                                                                                                                               | Evidence envelope and freshness                                           | RESOLVED, 2026-10-18: artifacts match project, TFM, source fingerprint, assembly hash, configuration identity and policy fingerprint. Discovery and execution retain separate opaque session/run IDs; cases correlate by the stable case key in § 7.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| OQ-3  | Which collection mechanism produces xUnit v2 and VSTest evidence: a VSTest data collector, a VSTest test logger, TRX ingestion, or another?                                                                                                                                  | B-010, B-011, B-013, B-014, B-016                                         | Open. Proposed default: a VSTest test logger registered by the package build integration, which receives discovery and result events with managed method metadata and writes the version-one artifact as another producer under decision 0001, with no framework allowlist; TRX ingestion is not the default because a TRX file carries no discovery-only cases and no compiler method identity. RESOLVED, 2026-10-23: owner decision takes the proposed default: a VSTest test logger registered by the package build integration writes the version-one artifact; TRX ingestion is rejected. Note, 2026-10-23: the logger now writes format version 3, not version one; see ADR-0001.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| OQ-4  | When discovery is complete and a bound method required for a claim has no discovered case, is that reported as incomplete input (exit `2`) or as today's `missingResult` failure (exit `1`)?                                                                                 | B-014                                                                     | Open. Proposed default: keep `missingResult` (exit `1`) and name the method in its message; the artifact never synthesizes a case and the claim never passes, which meets "neither passing nor a complete empty set". If B-014's "unavailable or incomplete" means the input state, the finding moves to `deferredCases` and exit `2` instead, a 0201-F5 change. RESOLVED, 2026-10-23: owner decision "missingResult, exit 1": keep today's `missingResult` failure (exit `1`) and name the method in its message; the artifact never synthesizes a case.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| OQ-5  | Does choosing a run per project and target framework, which combining several projects' runs needs, belong to item 0260 (B-021) or to item 0262 (0201-F5 B-021)?                                                                                                             | B-021                                                                     | Open. Proposed default: item 0260, because without it two projects' runs are reported `ambiguousRun` and B-021 here cannot be shown; item 0262 then gates on the chosen runs. RESOLVED, 2026-10-23: owner decision "0260": choosing a run per project and target framework is built in item 0260; item 0262 then gates on the chosen runs.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| OQ-6  | Is `testMethod`/`verifies` (SPCT0007) enforced while recognition is provisional?                                                                                                                                                                                             | B-017                                                                     | RESOLVED, 2026-10-24: no; decision 0004.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| OQ-7  | Is a stale artifact of the same configuration authoritative?                                                                                                                                                                                                                 | B-018                                                                     | RESOLVED, 2026-10-24: no, provisional; decision 0005.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| OQ-8  | Is the project's own artifact included automatically?                                                                                                                                                                                                                        | B-019                                                                     | RESOLVED, 2026-10-24: no, the consumer supplies it as `SpechtTestEvidence`; decision 0006.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| OQ-9  | Does B-024 cover `specht evidence --configuration`?                                                                                                                                                                                                                          | B-024                                                                     | RESOLVED, 2026-10-24: no, analyzer-side only; deferred; decision 0007.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| OQ-10 | Does the artifact path carry the configuration?                                                                                                                                                                                                                              | B-024                                                                     | RESOLVED, 2026-10-24: no; decision 0008.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| OQ-11 | Which step does the diagnosis name?                                                                                                                                                                                                                                          | B-018, B-022                                                              | RESOLVED, 2026-10-24: the build, `dotnet test --list-tests`, `dotnet test` sequence; wording is the implementer's; decision 0009.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| OQ-12 | Does a collector failure in a supported test session tell the consumer, and how?                                                                                                                                                                                             | A claim on reporting a collector failure; B-036 and B-037 hold either way | Open. Proposed default: one warning in the session output naming the failure, with the session's outcome unchanged.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| OQ-13 | What does the MTP collector read as the runner having supplied the cases (B-045)? § 7 keeps discovery deferred when MTP gives no complete-enumeration signal, and in item 0450's reproduction discovery stayed deferred after `dotnet test --list-tests` then `dotnet test`. | B-045; item 0497                                                          | RESOLVED, 2026-12-17: repository owner selected "Match VSTest (Recommended)"; recorder's reading: option (A), the listing session writes discovery `complete` and the run carries a current earlier artifact forward, as the VSTest logger's `Previous` does; item 0497 finds why the listing session writes nothing. B-045 stands. Before the answer: item 0497 finds why discovery stays deferred and brings the signal it would read back here before building; B-045 stands as the observable outcome, and B-008 keeps runtime-only cases deferred until the runner supplies them. Evidence, 2026-12-17, a probe on item 0450's synthetic consumer (Specht.CodeAnalysis `0.9.25-preview-gb436a944bd`, xunit.v3.mtp-v2 4.0.4, net10.0, `dotnet test --project ... --no-build`): `--list-tests` alone listed 2 tests and wrote no artifact; `dotnet test` then wrote one with discovery `deferred`, 2 cases and results `available`. Each `dotnet test` is its own session, `StartSession` resets `_enumerationComplete`, the run session carried no `DiscoveredTestNodeStateProperty`, and `Write` replaces the file; unlike the VSTest logger the collector never reads the artifact already at `outputPath`. Options: (A) VSTest parity: the listing session writes discovery `complete` (its missing write is a defect to find) and the run session keeps a current, complete earlier discovery that lists every run case, as the VSTest logger's `Previous` does; (B) a run with no test filter counts as complete enumeration; (C) B-045 stays unbuilt and spec-author amends it. Proposed default: (A). |

## 12. Sign-off

<!-- last written by: spec-reviewer, 2026-12-18 (amendment: a type's spec default, B-038, B-039: approved) -->

| Section                     | Status | Reviewer      | Note                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| --------------------------- | ------ | ------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1-6                         | 🟢     | spec-reviewer | Item 0260 review at `647d9ef4`, 2026-10-24: § 3 to § 5 unchanged; § 6 matches what was built; nothing in § 5 delivered.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| 7                           | 🟢     | spec-reviewer | Item 0261 re-review, 2026-10-24: the clean-checkout design matches the built analyzer, reader and reconciler messages (decisions 0004 to 0009 hold); the `ReadInputs` reference is corrected to `TestEvidenceCompilationInputs.Read` and the byte-order-mark sentence is accurate. Item 0260 review at `647d9ef4`, 2026-10-24: the design matches the logger, targets, readers and `EvidenceReconciler`; the Envelope states `formatVersion` 1 or 3 as built, and the packaged `build/vstest/` inventory it states is now asserted by `DeploymentProject_WhenPacked_ShouldCarryTheVsTestLoggerFilesPerTargetFrameworkAndNoTestPlatformAssembly`. Item 0265 M4, the `claims[].cases` report shape, is a 0201-F5 question this section already records, and does not block.                                                                                                                                                                                                                                                                    |
| 8-9                         | 🟢     | spec-reviewer | Item 0261 re-review, 2026-10-24: § 8 now reads as built; every § 9 row for B-017 to B-019 and B-022 to B-024 names tests and steps that exist, B-019 and B-023 are `Covered` (the byte-order-mark hash is pinned by `TestEvidenceCompilationInputsUnitTests`, the Release build by the Integration test and the provisional unit row), and the acceptance steps set `SpechtRoot` with matching and stale artifacts. Item 0260 review at `647d9ef4`, 2026-10-24: § 8 reads as built, and every § 9 row for 0260's claims cites its scenario steps, the unit tests beneath it and the probe; every cited test exists. The reconciler side of B-013, B-014, B-015, B-021 and B-026 rests on `EvidenceReconcilerIntegrationTests`, which is `Covered`, not `Partial`: the no-unit-tier verdict names the code read (`File` and `Directory` statics in `EvidenceReconciler`, which predates this item), and the mechanism is pinned at the Integration tier rather than by a scenario alone. Adding a seam is an engine change outside this item. |
| 10-12                       | 🟢     | spec-reviewer | Item 0260 review at `647d9ef4`, 2026-10-24: ADR-0001 carries a dated amendment for registration, the versions read and the decision 0003 fallback; OQ-4 and OQ-5 are resolved in place; Tasks lists 0260, 0261 and 0265. The § 9 `Missing` rows (B-017 to B-019, B-022 to B-024) belong to item 0261 and do not block agreement.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| 7                           | 🟢     | spec-reviewer | Item 0265 review (M4), 2026-10-24: § 7 cites `0201-F5 decision 0005`, corrected from `0201-F3 decision 0005` after review (F3 decision 0005 is the stale-artifact record).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| 6-10                        | 🟢     | spec-reviewer | Item 0411 review, 2026-11-07, `origin/main...d70e90cb`: decision 0010 records the owner's choice and marks the option's wording as the recorder's; § 6, § 7 "Envelope" and "Version three", the ADR-0001 amendment and § 10 match the built readers and writer (`formatVersion` 1 or 3 written, version 2 `unsupportedContract`, `catalog` invalid at 1 and 3); B-009's § 9 row names the retired-version and catalog-member rows, run against both the analyzer's reader and the tool's `Contract/` reader. No claim changed. Frontmatter `updated:` still reads 2026-10-24.                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| 9 (item 0302)               | 🟢     | spec-reviewer | Item 0302, 2026-11-08, approved at `316a38b4`. Each added § 9 cell names a `GherkinVsTestConsumerIntegrationTests` test that exists.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| 3-12 (item 0481)            | 🟢     | spec-reviewer | Item 0481 review, 2026-12-13, `origin/main...0c2b6b53`: B-031 to B-037, C-6, § 5 rows 10 and 11 and decision 0011 match the registration assembly, `CollectorLoadContext`, `GuardedCollector`, the `SpechtTestEvidenceRegisterCollector` target and the tracked collector copy as built; § 8 and § 9 name integration and unit tests that exist, the packed consumer proving B-037 only for a collector that cannot load and the unit facts carrying the session failure; lesson 0001 and the § 10 entry meet the bug-lesson rule; OQ-12 is open with a default and blocks no claim; Tasks lists 0481.                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| 3, 5, 8-11 (item 0450)      | 🟢     | spec-reviewer | Item 0450, round 2, 2026-12-14 - approved, reviewing staged changes on `b436a944`; read only. Round 1's two findings are resolved: B-040 and B-043 put compilation-only artifacts in the run's evidence folder whether or not the test artifact is written, which decision 0012 records as the delivery's call with the rejected option's cost; item 0497 is `ready-for-architecture`, and OQ-13 is open with a proposed default that settles B-045's signal before it is built. B-038 to B-045 are one behaviour each in Given form with sources, existing rows change only in width, § 8 names the code read for each, § 9 holds one `Missing` row per claim, which blocks items 0493 to 0495 and 0497 and not this agreement, the eight scenarios bind no step, and § 5 rows 12 and 13 bound the delivery. The § 10 entry names the package packed locally at `b436a944`. The checker reports 0 errors with `spec_status: approved`. No finding.                                                                                          |
| 6-8, 10-11 (B-038 to B-045) | 🟢     | spec-reviewer | Specification change for B-038 to B-045 (design, planned tests); 0497 awaits OQ-13. 2026-12-17 - approved, reviewing the uncommitted diff on `spec/testevidence-compilation-evidence`, round 2. § 7 names `compilationOnly`, `formatVersion` 4 and `<assembly name>-<targetFramework>.compilation.json` as decision 0012 point 1 delegated, and matches B-038 to B-045, C-1 to C-6 and the cited code; ADR-0001 carries the 2026-12-17 amendment and decision 0012 lists decision 0010 point 1 and ADR-0001. § 8 names a planned test and tier per claim, each `@B-0nn` scenario exists, and § 9 stays `Missing`. Items 0493, 0494 and 0495 change no file under `.spec/`; lesson 0002 lands here. OQ-13 stays open and no owner decision is recorded. Note: between 0495 and 0496 merging, a current compilation-only artifact ends `specht evidence` `incomplete` (§ 7); release sequencing is the owner's.                                                                                                                                |
| 3, 5-11 (OQ-13, B-046)      | 🟢     | spec-reviewer | Amendment: OQ-13 answered (B-045 design), B-046. 2026-12-17 - approved, reviewing the uncommitted diff on top of `d118ec89`, round 2. OQ-13 is resolved in place and B-045's § 7 design follows option (A) with B-008 held; B-046, § 5 row 14 and the `deferredCases` exclusion agree with 0201-F5 B-048, B-049, B-053 and B-054. § 8 names planned tests with tiers, the `@B-046` scenario exists and its § 9 row is `Missing`. Items 0495 and 0497 change no file under `.spec/`; 0497 states the listing cause in its item and pull request, and its close-out writes § 7 and the lesson. Owner attribution is limited to the quoted labels "Match VSTest (Recommended)" and "0495 skips the state (Recommended)". Supersedes the row above on "0497 awaits OQ-13" and on `specht evidence` ending `incomplete` between 0495 and 0496.                                                                                                                                                                                                    |
| 7-8, 10 (spec default)      | 🟢     | spec-reviewer | Amendment: a type's `spec` default (B-038, B-039). 2026-12-18 - approved, reviewing the uncommitted diff on `spec/testevidence-spec-default-export`. § 7 matches the cited code: `DocumentationBindingReader` resolves no `spec` element, `TestEvidenceBindingExporter.Export` throws for a shape-valid element without a resolution, and `spec` is shape-valid only on a type; the filter sits in `TestEvidenceCompilationExporter.cs`, so § 7's file table and the 0493 row stay true. Owner attribution is limited to the selected label, and the rationale is marked as the recorder's reading. No claim changed: B-038 and B-039 name relationships, and a `spec` default is none (0201-F2 decision 0002, B-008, C-1). § 8 names a unit test for each conjunct of the filter; § 9 stays `Missing`. No finding.                                                                                                                                                                                                                          |

## Tasks

- [0244: Collect framework-independent test evidence](../.issue/0244-test-evidence-collection.yml)
- [0260: Collect VSTest evidence with case categories, selection and ownership](../.issue/0260-vstest-evidence-categories-and-ownership.yml)
- [0261: Bootstrap evidence on a clean checkout](../.issue/0261-clean-checkout-evidence-bootstrap.yml)
- [0265: Carry the 0260 review's medium and low findings through tests, docs and records](../.issue/0265-vstest-evidence-review-follow-through.yml)
- [0481: Fix the MTP collector's runtime load and platform version conflicts](../.issue/0481-mtp-collector-runtime-and-platform-version-defects.yml)
- [0493: Export the bindings of types and their non-method members](../.issue/0493-export-type-and-member-bindings.yml)
- [0494: Write only the test application's own export, with its assembly path, from the MTP collector](../.issue/0494-mtp-collector-own-export-and-assembly-path.yml)
- [0495: Write compilation-only artifacts from a test run](../.issue/0495-compilation-only-artifacts-from-test-runs.yml)
- [0497: Record MTP discovery complete after listing then running](../.issue/0497-mtp-discovery-stays-deferred.yml)

## Scoring

| Field | Value | Basis           |
| ----- | ----- | --------------- |
| value | 0     | Not yet scored. |
| risk  | 0     | Not yet scored. |

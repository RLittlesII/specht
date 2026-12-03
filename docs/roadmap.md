---
title: Specht roadmap
description: Selected release outcomes, the agreement work they still need, and the holds and themes kept outside release promises.
type: reference
---

# Roadmap

[`.issue/.goal`](../.issue/.goal) owns release membership and order. Local
`.issue/` records own delivery state; specifications own behavior. GitHub issues
and milestones mirror `main`. Run the
[queue](../.agents/skills/specht-conventions/references/delivery.md#choosing-the-next-item)
for current priorities, dependency holds and shared write sets. Parent Features
and epics summarize their children; they are not additional implementation work.

## 0.8.0 — Review groundwork

The intended outcome is trustworthy specification references and duplicate-id
diagnostics. Qualified-key resolution is specified, as the draft agreement
`0228-F4`; its open questions stand and no delivery item is cut. The
duplicate-id work is delivered: the self-check over a pull request's merge with
`main`, and the rules for ids declared twice in a specification, for record
numbers and for work-item ids, in schema `0.5.0`.
Completing an agreement is not shipping its resolver.

| Work                                                  | Agreement and delivery path                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| ----------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Qualified specification keys, epic `0228` candidate C | [0307](../.issue/0307-specify-qualified-key-resolution.yml) agrees the supported keys, ambiguous and missing outcomes, and lookup versus validation boundaries. Delivery items follow that agreement.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| Merge-tree self-check, `0055-F2`                      | [0464](../.build/ContinuousIntegration/.issue/0464-check-the-merge-tree-on-a-pull-request.yml) runs the self-check a second time over a pull request merged with `main`, so an id both sides took is reported before the merge by whatever rule finds it there. `specht` still checks one tree and takes no base input.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| Schema `0.5.0`, `0001-F5` and `0001-F6`               | [0465](../src/specht/Manifest/.issue/0465-cut-schema-0-5-0-with-the-section-roles.yml) cuts schema `0.5.0` with the constraints and open-questions section roles; [0466](../src/specht/Manifest/.issue/0466-read-the-record-folder-values.yml) reads the record folder values; [0467](../src/specht/Discovery/.issue/0467-discover-record-folders.yml) finds the record folders; [0470](../src/specht/Manifest/.issue/0470-read-the-work-item-values.yml) reads the work-item values; [0471](../src/specht/Discovery/.issue/0471-discover-work-item-files.yml) finds the work-item files.                                                                                                                                                                                                                                                                                                                                |
| Duplicate-id rules, epic `0101`                       | [0468](../src/specht/Rules/DuplicateIds/.issue/0468-report-a-constraint-or-open-question-id-declared-twice.yml) reports [an id declared twice in a specification](../src/specht/Rules/DuplicateIds/.spec/README.md), `SPEC3003` and `SPEC3004`; [0469](../src/specht/Rules/RecordNumbers/.issue/0469-report-a-record-number-claimed-twice.yml) reports [a record number claimed twice](../src/specht/Rules/RecordNumbers/.spec/README.md), `SPEC3005`. [0472](../src/specht/Rules/WorkItemIds/.issue/0472-report-a-work-item-id-claimed-twice.yml) reports [a work-item id claimed twice](../src/specht/Rules/WorkItemIds/.spec/README.md), `SPEC5005`, and [0473](../src/specht/Rules/WorkItemIds/.issue/0473-report-a-sequence-file-that-is-missing-or-behind.yml) a sequence file that is missing, not one id, or behind, `SPEC5006`. They replace [0128](../.issue/0128-detect-an-id-claimed-twice.yml), now closed. |

[0460](../.issue/0460-decompose-id-uniqueness-release-agreements.yml) reconciled
these agreements and cut the merge-tree slice; it delivers no rule. The
merge-tree run reports whatever those rules find in the merged tree. This
repository does not yet declare its own work-item files, so `SPEC5005` and
`SPEC5006` do not check its items until
[0475](../.issue/0475-adopt-the-work-item-id-rules-in-this-repository.yml),
which is in no milestone. The release is complete only when the selected claims
are proven and delivered. Presentation, all linting and formatting are not
implied by these entries; their wider epics still need decomposition.

## 0.9.0 — Onboarding report and documentation

A newcomer can understand the findings from one check and read generated command
and API documentation at a stable site. This release selects the onboarding
report `0001-F15`, not the wider resumable journey proposed by epic `0196`.

| Feature or slice                                                                | Delivery path                                                                                                  | Agreement boundary                                                                                                                        |
| ------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| [Onboarding report `0001-F15`](../src/tool/Features/Onboarding/.spec/README.md) | Terminal command `0385`, then Markdown report `0386`                                                           | Resolve OQ-2, the command's exit-code contract, before implementation. The report explains one check and changes no check verdict.        |
| [Documentation build `0002-F1`](.spec/README.md)                                | Public documentation enforcement `0404` and DocFX API generation `0405`, then default-build integration `0406` | Design the existing claims; agreement edits to the shared specification are sequenced.                                                    |
| [Documentation site `0002-F2`](site/.spec/README.md)                            | API generation `0405`, then site build `0407`, then Pages publication `0408`                                   | Keep site generation and publication separate; the site uses DocFX.                                                                       |
| Checker's stated limit                                                          | [0313](../.issue/0313-state-the-checkers-limit-in-user-docs.yml)                                               | Explain structural validation without promising behavioral correctness.                                                                   |
| Analyzer adoption guidance                                                      | [0449](../src/codeanalysis/.issue/0449-document-consumer-analysis-setup.yml)                                   | Use the documentation remedy allowed by outside report #639; cover the related setup guidance in #651 without changing analysis defaults. |

The finish line is the selected items and their claim coverage, not closure of
an epic or the count of its children. Maintenance does not enter this release
implicitly when a new child is filed.

## 0.10.0 — Analyzer adoption for consumers

A consumer can adopt the analyzer with agreed policy, inputs, evidence and
boundaries. The release answers outside reports #640, #651 and #667; `0449` in
0.9.0 answers #639.

| Work                                    | Items                                                                                                                                                                                                                                                                                                                                      |
| --------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Implementation evidence, #640           | [0450](../src/analyzers/Reconciliation/.issue/0450-reconcile-implementation-evidence-exports.yml)                                                                                                                                                                                                                                          |
| Analysis policy, #651                   | [0452](../.issue/0452-specify-unconfigured-analyzer-policy.yml) absent policy, [0455](../.issue/0455-specify-analyzer-claim-lifecycle-inputs.yml) lifecycle vocabulary, [0456](../.issue/0456-specify-test-evidence-runner-opt-out.yml) runner opt-out, [0457](../.issue/0457-specify-undeclared-project-analysis.yml) undeclared projects |
| Consumer manifest inputs, #651          | [0453](../src/codeanalysis/.issue/0453-map-supplied-schema-input-kinds.yml) schema kinds, [0454](../src/codeanalysis/.issue/0454-honor-consumer-analysis-input-exclusions.yml) exclusions                                                                                                                                                  |
| Folder boundaries in one assembly, #667 | [0458](../.issue/0458-specify-analyzer-folder-boundaries.yml)                                                                                                                                                                                                                                                                              |

Parent [0451](../src/codeanalysis/.issue/0451-reconcile-analyzer-consumer-adoption-report.yml)
summarizes #651 and is not on the finish line. Explicit enforcement policy
stays; a changed boundary is recorded in its agreement first.

## 0.11.0 — CLI, CI and manifest correctness

Annotations, the mirror, the manifest and the command line behave as their
agreements state.

| Work                                    | Items                                                                                                                                                                             |
| --------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| CI and mirror reliability               | [0447](../.build/ContinuousIntegration/.issue/0447-annotate-four-digit-specht-rule-ids.yml), [0340](../.github/mirror/.issue/0340-close-a-removed-items-issue-as-not-planned.yml) |
| Onboarding refusal at `--output`        | [0462](../src/tool/Features/Onboarding/.issue/0462-onboarding-refused-removal.yml)                                                                                                |
| Manifest agreement completion `0001-F5` | [0349](../src/specht/Manifest/.issue/0349-case-insensitive-rule-level.yml), [0350](../src/specht/Manifest/.issue/0350-by-record-matrix-value.yml)                                 |
| Specification and review hygiene        | [0446](../.issue/0446-spike-0236-orphan-companions.yml), [0314](../.issue/0314-ask-questions-first-and-feed-the-reviewer-the-report.yml)                                          |
| Uppercase Snowflake base32, #923        | [0459](../.issue/0459-specify-uppercase-snowflake-base32.yml)                                                                                                                     |
| Host parse errors                       | [0461](../.issue/0461-parse-errors-exit-255.yml), blocked on `0001-F2` OQ-13                                                                                                      |

`0447` and `0340` share the generated-workflow lane; `0349` and `0350` share
the `0001-F5` specification.

## 0.12.0 — Structural-check research and test and engine structure

Candidate structural checks have recorded findings, and the test and engine
structure is simpler with no measured regression.

| Work                              | Items                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| --------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| New structural checks             | [0308](../.issue/0308-specify-sibling-spec-link-check.yml) sibling links, [0309](../.issue/0309-specify-test-reference-placement-check.yml) test-reference placement, [0311](../.issue/0311-analyze-amendment-comment-beside-stamp.yml) amendment comments, [0315](../.issue/0315-analyze-then-step-wording-lint.yml) outcomes that cannot fail, [0316](../.issue/0316-analyze-constraint-tracing.yml) constraint tracing, [0317](../.issue/0317-analyze-term-variant-check.yml) terminology, [0318](../.issue/0318-analyze-warning-baseline-or-suppression.yml) warning baselines, [0358](../.issue/0358-stable-code-citations.yml) stable code citations |
| Mermaid type references           | [0424](../.issue/0424-validate-mermaid-type-references.yml), an investigation still to perform                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| Runtime and configuration choices | [0141](../.issue/0141-rule-settings-from-editorconfig.yml) editorconfig settings, [0170](../.issue/0170-native-aot-and-startup-spike.yml) ahead-of-time publishing                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| Shared test support               | [0168](../.issue/0168-test-support-project.yml), then [0144](../.issue/0144-compose-the-host-through-one-factory.yml); [0207](../.issue/0207-simplify-engine-test-composition.yml) and [0218](../.issue/0218-replace-cross-project-test-references.yml) share test and build files                                                                                                                                                                                                                                                                                                                                                                         |
| Engine structure                  | [0342](../.issue/0342-make-the-rules-folder-cohesive-by-rule-group.yml)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |

No spike authorizes adoption. The refactors keep ADR-0027's no-regression guard.

## Outside reports with local owners

The original reports remain provenance and discussion. Their local records own
next steps, holds and delivery; the mirror does not adopt or close an unmarked
outside issue. A report is not declared fixed from a source inspection alone.

| Report                                                                                     | Local owner                                                                                                | Reconciliation                                                                                                                                                                                                                                                                      |
| ------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [#639 — XML binding parsing setup](https://github.com/RLittlesII/specht/issues/639)        | [0449](../src/codeanalysis/.issue/0449-document-consumer-analysis-setup.yml), 0.9.0                        | The request permits documentation instead of automatic parse-option changes. Explain documentation parsing and the CS1591 consequence; validate the guidance with a synthetic consumer.                                                                                             |
| [#640 — required implementation evidence](https://github.com/RLittlesII/specht/issues/640) | [0450](../src/analyzers/Reconciliation/.issue/0450-reconcile-implementation-evidence-exports.yml), 0.10.0  | The current exporter preserves roles on ordinary methods but omits type-level documentation bindings. Agree and deliver a current production-compilation export path; missing links must not count as coverage.                                                                     |
| [#651 — analyzer adoption](https://github.com/RLittlesII/specht/issues/651)                | [0451](../src/codeanalysis/.issue/0451-reconcile-analyzer-consumer-adoption-report.yml)'s children, 0.10.0 | `0434` already delivered policy-reader reasons under `0201-F6` B-029. Generic reasons elsewhere remain decision 0008's boundary. `0449` owns documentation; the children own configuration and policy questions. The parent records all nine points and the reporter's corrections. |
| [#667 — boundaries within one assembly](https://github.com/RLittlesII/specht/issues/667)   | [0458](../.issue/0458-specify-analyzer-folder-boundaries.yml), 0.10.0                                      | Agree import restrictions and confinements under epic `0201`, including their decomposition and configuration ownership. The consumer's provisional table is not a shipped contract.                                                                                                |
| [#923 — uppercase Snowflake base32](https://github.com/RLittlesII/specht/issues/923)       | [0459](../.issue/0459-specify-uppercase-snowflake-base32.yml), 0.11.0                                      | Agree the opt-in `0001-F19` extension and schema compatibility; preserve numeric value, width, timestamp and existing defaults in both hosts.                                                                                                                                       |

## Outside release finish lines

These items stay unscheduled until their hold clears.

| Item                                                                                   | Hold                                                                                                                                                                                      |
| -------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [0151](../.issue/0151-railway-error-handling.yml)                                      | Awaits the owner's ruling on proposed [ADR-0009](../.spec/adr/0009-input-failures-stay-exceptions-until-a-native-union-can-carry-them.md). No exception-to-value migration is authorized. |
| [0206](../.performance/benchmarks/Startup/.issue/0206-tool-process-memory-results.yml) | `0109-F4` C-7's negative-feasibility hold, until an observer satisfies it; benchmark-process allocations are not tool-process peak memory.                                                |
| [0439](../.issue/0439-guard-the-engine-s-namespace-order.yml)                          | Awaits the namespace-layout ruling.                                                                                                                                                       |

Open Feature rollups `0063`, `0293`, `0203`, `0010` and `0384` remain summaries.
Finishing their last currently open child does not prove every claim in the
agreement. The report contract `0033` needs its remaining coverage reconciled;
dependency-update Feature `0072` retains its deferral.

The wider review surfaces `0228`, presentation `0194`, linting `0101`, guided
onboarding `0196`, persistent index `0132-F1`, JSON format `0193` and service
`0324` require their own agreed slices. The Action epic `0142` and code-analysis
epic `0201` keep their authored deferrals. Their agreements, rather than a
theme's name, determine what can be scheduled.

## Keeping the plan current

Update the goal file and this page together when selecting delivery work. Do
not put a container into a release to capture future children automatically.
Remove a completed release section in the same change that advances the
development version, as [Releasing](releasing.md) describes. Let the mirror
close its milestone from `main`; do not close or move mirrored records by hand.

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

## 0.10.0 — Analyzer adoption for consumers

A consumer can adopt the analyzer with agreed policy, inputs and evidence. The
release answers outside reports #640 and #651; `0449` in 0.9.0 answers #639.
Spikes run first, and each spike's agreement pull request adds the delivery
items it cuts to this release.

| Work                           | Items                                                                                                                                                                                                                                                                                                                                                                                                                           |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Implementation evidence, #640  | [0450](../src/analyzers/Reconciliation/.issue/0450-reconcile-implementation-evidence-exports.yml), whose reproduction includes the MTP collector's first-export selection                                                                                                                                                                                                                                                       |
| Analysis policy, #651          | [0452](../.issue/0452-specify-unconfigured-analyzer-policy.yml) absent policy, [0455](../.issue/0455-specify-analyzer-claim-lifecycle-inputs.yml) lifecycle vocabulary, [0456](../.issue/0456-specify-test-evidence-runner-opt-out.yml) runner opt-out, [0457](../.issue/0457-specify-undeclared-project-analysis.yml) undeclared projects, cut to [0482](../src/codeanalysis/.issue/0482-report-an-unselected-compilation.yml) |
| Consumer manifest inputs, #651 | [0453](../src/codeanalysis/.issue/0453-map-supplied-schema-input-kinds.yml) schema kinds, [0454](../src/codeanalysis/.issue/0454-honor-consumer-analysis-input-exclusions.yml) exclusions                                                                                                                                                                                                                                       |
| Runner evidence, #651          | [0480](../src/codeanalysis/.issue/0480-opt-out-of-runner-evidence-collection.yml) runner opt-out, cut by 0456; [0481](../src/analyzers/TestEvidence/.issue/0481-mtp-collector-runtime-and-platform-version-defects.yml) MTP collector defects                                                                                                                                                                                   |

Parent [0451](../src/codeanalysis/.issue/0451-reconcile-analyzer-consumer-adoption-report.yml)
summarizes #651 and is not on the finish line. Explicit enforcement policy
stays; a changed boundary is recorded in its agreement first.

## 0.11.0 — CLI, CI and manifest correctness

Annotations, the mirror, the manifest and the command line behave as their
agreements state.

| Work                                    | Items                                                                                                                                                                                                                                                                                                                                              |
| --------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| CI and mirror reliability               | [0447](../.build/ContinuousIntegration/.issue/0447-annotate-four-digit-specht-rule-ids.yml), [0340](../.github/mirror/.issue/0340-close-a-removed-items-issue-as-not-planned.yml)                                                                                                                                                                  |
| Onboarding refusal at `--output`        | [0462](../src/tool/Features/Onboarding/.issue/0462-onboarding-refused-removal.yml)                                                                                                                                                                                                                                                                 |
| Manifest agreement completion `0001-F5` | [0349](../src/specht/Manifest/.issue/0349-case-insensitive-rule-level.yml), [0350](../src/specht/Manifest/.issue/0350-by-record-matrix-value.yml)                                                                                                                                                                                                  |
| Specification and review hygiene        | [0446](../.issue/0446-spike-0236-orphan-companions.yml), [0314](../.issue/0314-ask-questions-first-and-feed-the-reviewer-the-report.yml)                                                                                                                                                                                                           |
| Uppercase Snowflake base32, #923        | [0459](../.issue/0459-specify-uppercase-snowflake-base32.yml)                                                                                                                                                                                                                                                                                      |
| Mint Feature and Epic ids, #988         | [0479](../.issue/0479-specify-minting-feature-and-epic-ids.yml)                                                                                                                                                                                                                                                                                    |
| Work-item id rules on this repository   | [0475](../.issue/0475-adopt-the-work-item-id-rules-in-this-repository.yml) adopts `SPEC5005` and `SPEC5006` in the self-check                                                                                                                                                                                                                      |
| Host parse errors                       | [0461](../.issue/0461-parse-errors-exit-255.yml), blocked on `0001-F2` OQ-13                                                                                                                                                                                                                                                                       |
| Sequential ids across worktrees         | [0498](../src/specht/Identifiers/.issue/0498-schema-0-5-1-sequence-strategy.yml) to [0501](../src/specht/Identifiers/.issue/0501-item-type-shares-the-epic-sequence.yml) mint `sequence` ids no other worktree of the clone takes (`0001-F19` decision 0007); [0502](../.issue/0502-retire-the-issue-sequence-file.yml) retires `.issue/.sequence` |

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
| [#667 — boundaries within one assembly](https://github.com/RLittlesII/specht/issues/667)   | [0458](../.issue/0458-specify-analyzer-folder-boundaries.yml), held outside release finish lines           | Held with epic `0201`'s deferrals until the epic's boundary and ADR-0023 are ruled. Then agree import restrictions and confinements, their decomposition and configuration ownership. The consumer's provisional table is not a shipped contract.                                   |
| [#923 — uppercase Snowflake base32](https://github.com/RLittlesII/specht/issues/923)       | [0459](../.issue/0459-specify-uppercase-snowflake-base32.yml), 0.11.0                                      | Agree the opt-in `0001-F19` extension and schema compatibility; preserve numeric value, width, timestamp and existing defaults in both hosts.                                                                                                                                       |
| [#988 — mint Feature and Epic ids](https://github.com/RLittlesII/specht/issues/988)        | [0479](../.issue/0479-specify-minting-feature-and-epic-ids.yml), 0.11.0                                    | Revisits `0001-F19` § 5 row 10 for `feature` and `epic`; agree their `ids` strategies, collision check and grammar interplay under `0001-F7` schema compatibility. Task ids stay sequenced under their epic.                                                                        |

## Outside release finish lines

These items stay unscheduled until their hold clears.

| Item                                                                                   | Hold                                                                                                                                                                                      |
| -------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [0151](../.issue/0151-railway-error-handling.yml)                                      | Awaits the owner's ruling on proposed [ADR-0009](../.spec/adr/0009-input-failures-stay-exceptions-until-a-native-union-can-carry-them.md). No exception-to-value migration is authorized. |
| [0206](../.performance/benchmarks/Startup/.issue/0206-tool-process-memory-results.yml) | `0109-F4` C-7's negative-feasibility hold, until an observer satisfies it; benchmark-process allocations are not tool-process peak memory.                                                |
| [0439](../.issue/0439-guard-the-engine-s-namespace-order.yml)                          | Awaits the namespace-layout ruling.                                                                                                                                                       |
| [0458](../.issue/0458-specify-analyzer-folder-boundaries.yml)                          | Held with epic `0201`'s deferrals until the owner rules on its boundary, which puts generic convention analyzers and architectural conformance out of the epic, and on proposed ADR-0023. |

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

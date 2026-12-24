---
name: specht-conventions
description: This repository's conventions — paths and layout, the delivery flow through local .issue/ work items, the test tiers, the ID schemes, section ownership, and how the tool checks its own specification tree. Use for any change in this repository, alongside the method skill the work belongs to.
---

# `specht` conventions

The companion skill: **the only skill that names this repository.** Each method
skill states a portable rule; this one says where that rule lands here. Read the
method skill your work belongs to _and_ this one.

| Area         | Extends                                                      | Detail                                                   |
| ------------ | ------------------------------------------------------------ | -------------------------------------------------------- |
| Coding       | [`coding-conventions`](../coding-conventions/SKILL.md)       | [references/coding.md](references/coding.md)             |
| Delivery     | [`deliver-change`](../deliver-change/SKILL.md)               | [references/delivery.md](references/delivery.md)         |
| Next item    | [`next`](../next/SKILL.md)                                   | [references/delivery.md](references/delivery.md)         |
| Testing      | [`test-from-scenarios`](../test-from-scenarios/SKILL.md)     | [references/testing.md](references/testing.md)           |
| Questions    | [`clarify-requirements`](../clarify-requirements/SKILL.md)   | [references/questions.md](references/questions.md)       |
| Specs        | [`spec-and-traceability`](../spec-and-traceability/SKILL.md) | [references/specs.md](references/specs.md)               |
| Benchmarking | [`benchmarkdotnet`](../benchmarkdotnet/SKILL.md)             | [references/benchmarking.md](references/benchmarking.md) |

## Read before starting

- `.spec/brief.md` — the seed brief and the project-level design authority,
  cited as `brief § N`: what the
  tool is (§ 1), the requirements as decided (§ 2), the repository-owned
  baseline and why it is never regenerated (§ 3, § 9), the rule vocabulary
  (§ 4), the drafted design (§ 5), the open questions and their defaults (§ 6),
  and the order of work (§ 8).
- `AGENTS.md` — the artifact chain and the four non-discretionary rules.
- The Feature's specification, its `.feature` file, and its `lessons/`.
- The repo-wide lessons in `.spec/lessons/`, once any exist.

## Layout

The target layout. brief § 8 step 1 creates the scaffold; until it lands, a
path below that does not exist yet is a plan, not a fact. The engine project
is `src/specht` (brief § 3).

```
specht.slnx                    the solution - a project not listed here is not built
Directory.Build.props          repo-wide MSBuild: nullable, warnings as errors, IsPackable=false
Directory.Packages.props       central package versions - the only place a version is written
global.json                    the pinned SDK and the Microsoft.Testing.Platform runner
version.json                   the package version line, read by nbgv - the only source of a version
.config/dotnet-tools.json      local tools: husky, nbgv, nuke, and specht itself once published
build.sh / build.cmd           entry to the NUKE build

src/
  specht/                      specht - the rule engine: discovery, readers, schema loader,
                               rules, check, report. Baseline at `e7dba24` (brief § 3).
    .spec/                     this Feature's specification, .feature and records (epic 0001)
    Model/ Discovery/ Manifest/ Evaluation/ Check/ Report/ Versioning/ Composition/ Rules/ Tree/
                               one folder per Feature, and named folders for what several read
  tool/                        specht.tool - the CLI host; PackAsTool, command `specht`
    Features/<Command>/        one folder per Spectre command - dotnet-tool owns the inside
    manifest/v0.1.0/           embedded shipping copy of the manifest
    schema/v0.1.0/frontmatter/ embedded shipping copy of the frontmatter schemas
    templates/v0.1.0/          embedded shipping copy of the templates
  analyzers/                   Specht.Analysis source analyzer (epic 0201)
  codefixes/                   Specht.Codefixes source code fixes (epic 0201)
  codeanalysis/                Specht.CodeAnalysis package deployment (epic 0201)
  mcp/                         specht.mcp - the MCP server, command `specht-mcp` (0132-F3)

test/
  tests/                       specht.tests - unit and integration tests
    Shared/ Engine/ <Slice>/   fixtures several Features use, the check's tests, and one
                               folder per engine folder and per command
  acceptance/                  specht.acceptance - Reqnroll over src/**/.spec/*.feature

.performance/
  benchmarks/                  specht.benchmarks - the BenchmarkDotNet project; not a test project,
                               not packable (references/benchmarking.md)

.build/                        the NUKE build project - targets and CI generation; tooling, not product
.nuke/                         NUKE parameters and the generated build schema
.husky/                        git hooks - pre-commit verifies staged .cs and .md through Format; specht from 0062
.github/                       workflows (ci, main, mirror, release, renovate), renovate.json, settings
                               checklist; mirror/ - the script that mirrors items and epics as
                               read-only issues, and its tests (0055-F9); issue templates for
                               outside reports only - github_mode stays false and a maintainer turns
                               a report into a .issue/ item. PR labels group release notes;
                               Renovate keeps `dependencies` beside its emoji category (epic 0055)
.issue/                        item.yml (the work-item schema), .sequence, and items
                               belonging to no Feature; a Feature's items sit in
                               <home>/.issue/ beside its .spec/
epics/                         one folder per epic - ids share the items' number space

.spec/                         repo-wide adr/, lessons/, templates/item.yml, and
                               brief.md - the seed brief and design authority (brief § N)
.specht/                       manifest.json, schema/frontmatter/ and templates/ - the tool's
                               configuration (ADR-0011),
                               the live copy specht checks itself with - the same bytes as
                               the embedded v0.1.0 for the tool-owned files; the manifest on
                               its tool-owned keys
.agents/roles/                 the five role contracts - tracked shared sources
.agents/skills/                these skills - tracked shared sources
.agents/install.py             installs the Skillfile and registers native roles
Skillfile / Skillfile.lock      tracked local dependencies and both project-local targets
.claude/ / .codex/              generated installations - gitignored
docs/                          reference pages the front page links: what it checks, configuration,
                               exit codes, building
  rules/v0.1.0/                    rule pages, one <rule id>.md per rule id of the version - embedded in
                               the engine as rules/v0.1.0/<file>
AGENTS.md                      the entry point for agents
README.md                      the public front page - what, why, install, usage, layout
```

**Everything below `src/tool/Features/` is
[`dotnet-tool` § Vertical Slice](../dotnet-tool/references/vertical-slice.md)** —
how a command folder is laid out, how it joins `Program.cs`, and what belongs in
the engine instead. The inside of `src/specht` is owned there too: its folders,
and where a new engine file goes. The inside of `test/tests` is owned by
[`references/testing.md`](references/testing.md). Neither is restated here.

## Code-analysis project homes

Epic `0201` uses the sibling project homes above, as adopted in
[ADR-0018](../../../.spec/adr/0018-lowercase-analyzer-project-home.md).
Place co-located agreements within those project homes. A Feature can span
projects; name their responsibilities in its one agreement rather than creating
a second specification or treating each Feature as a new project boundary.
Project scaffolding and package delivery remain downstream of the agreements.

## Section ownership

The one place this is written. Each section of a Feature's specification has
exactly one owning role; a role that needs another's section changed escalates and
does not write there.

| Section                                 | Owner                                   |
| --------------------------------------- | --------------------------------------- |
| 1. Business Goal                        | `spec-author`                           |
| 2. User Needs (+ Assumptions)           | `spec-author`                           |
| 3. Acceptance Criteria                  | `spec-author`                           |
| 4. Constraints                          | `spec-author`                           |
| 5. Out of Scope                         | `spec-author`                           |
| 6. Concern Separation                   | `implementer`                           |
| 7. Technical Design                     | `implementer`                           |
| 8. Testing Strategy                     | `test-writer`, except `### Performance` |
| 8. Testing Strategy — `### Performance` | `benchmarker`                           |
| 9. Traceability Matrix                  | `test-writer`                           |
| 10. Lessons / Spec Deltas               | `spec-author`                           |
| 11. Open Questions                      | whoever is blocked                      |
| 12. Sign-off                            | `spec-reviewer`                         |
| Tasks                                   | `spec-author`, after agreement          |
| Scoring                                 | derived — recompute, never hand-edit    |

The `.feature` file belongs to `spec-author`; its step definitions belong to
`test-writer`. Role contracts are in [`.agents/roles/`](../../roles/README.md).

Each role writes its sections in the specification change that lands before a
Feature's items are cut: § 8 names each claim's planned test in its per-claim
line, and every § 9 row is written with `Missing`. A delivery item writes no
section, § 8 and § 9 included; a gap it finds lands as a specification change
first. One close-out specification change after the Feature's last item merges
fills § 9 and sets `status: done`. § 12 holds the specification's own review;
an implementation review is recorded in the item's `reviews:`. The rule and why
§ 9 waits are
[references/delivery.md](references/delivery.md) § "Specification first, once".

## ID schemes

| Scheme        | Form              | Scope                                      | Cited from outside as |
| ------------- | ----------------- | ------------------------------------------ | --------------------- |
| Epic          | `0001`            | repository                                 | `0001`                |
| Feature       | `F1`, `F5b`       | its epic                                   | `0001-F1`             |
| Claim         | `B-001`, `B-006b` | its Feature                                | `0001-F1 B-001`       |
| Constraint    | `C-12`            | its Feature                                | `0001-F1 C-12`        |
| Open question | `OQ-3`            | its Feature                                | `0001-F1 OQ-3`        |
| Work item     | `0004`            | repository, shared with epics              | `0004`                |
| ADR           | `ADR-0002`        | repo or Feature, by blast radius           | `ADR-0002`            |
| `specht` rule | `SPEC4004`        | the rule engine, versioned with the schema | `SPEC4004`            |

Always carry the prefix in prose — several sequences have a twelfth member.

**Ids are never reused and never renumbered.** Renumbering breaks every citation
in every past commit, review, issue and sibling specification. A dropped claim
leaves its number retired. The rule ids are the one exception: renumbered once,
in the unpublished schema `0.3.0`, on the owner's ruling ([ADR-0029](../../../.spec/adr/0029-rule-ids-take-four-digits-in-schema-0-3-0-and-published-versions-keep-theirs.md)).

That holds from the moment an id is on `main`. Until then a number is a claim
other branches cannot see; how one is checked, reserved, and renumbered when two
branches took it is in [references/delivery.md](references/delivery.md)
§ "Reserve an id before a branch claims it".

The rule vocabulary is fixed per published schema version (brief § 4). From
schema `0.3.0` a rule id is `SPEC` and four digits, the thousands digit naming
its group, and `0.1.0` to `0.2.1` keep their three-digit ids ([ADR-0029](../../../.spec/adr/0029-rule-ids-take-four-digits-in-schema-0-3-0-and-published-versions-keep-theirs.md)). A text that
names a four-digit id reads, under a lower pin, as the three-digit id brief § 4
maps it from. A new rule id is four digits in its group, on the owner's
approval, and enters an open version, as below, or a new schema version, after
brief § 8 step 6 — never a quiet addition.

A schema version is published only when a `specht.tool` package that embeds it
is on a feed consumers install from. Until then it is open: a change to it, a
new rule id included, is made in that version in place, relocked if it is
locked (`0001-F7` C-1, C-17). Version folders, a cut, a lock entry, a pin, a
git tag and a GitHub pre-release do not show that a version was published.
When it is unclear, ask the owner
([lesson 0016](../../../.spec/lessons/0016-a-schema-version-is-published-only-when-a-package-carries-it.md)).

Known gap in the model the tool checks: § 4's ID column is an explicit `C-nn` in
only some consumers' specs; the rest carry a bare ordinal, so those citations
resolve by counting rows. The template uses an explicit column; a spec written
here always does. Never insert a § 4 row above an existing one in a spec that
still uses ordinals.

## The spec / item split

**Delivery state is tracked in `.issue/` work items; content is tracked in the
specification.** GitHub issues and milestones are a read-only mirror of the
items and `.issue/.goal` (`0055-F9`). PR labels categorize
release notes, never delivery state. The item cites claim ids and never their text; the specification never carries an item's
status. Which fields are authored where, and which are derived and must never be
hand-edited, is in [references/delivery.md](references/delivery.md) § "What is
authored, and what is derived". The item schema is
[`.spec/templates/item.yml`](../../../.spec/templates/item.yml).

## The flow

```
specification and scenarios  →  grooming  →  .issue/ items  →  tests  →  implementation  →  PR
```

The specification exists first and stands alone; items are cut from its § 3
claims after agreement, and a delivery item changes no specification. A bug, spike or chore starts at the item instead and may
produce a spec delta afterwards. A refactor starts at the item too, and produces
none.

## Build and test

```sh
./build.sh                  # Default = Compile + CodeAnalysis + Test
./build.sh Format           # dotnet format --verify-no-changes
./build.sh CodeAnalysis     # check the packaged analyzer in analyzer, engine and CLI
./build.sh UnitTest         # --filter-trait "Tier=Unit"
./build.sh IntegrationTest  # --filter-trait "Tier=Integration"
./build.sh AcceptanceTest   # test/acceptance, Reqnroll, no filter
./build.sh Pack             # specht.tool, Specht.CodeAnalysis and specht.mcp packages into .artifacts/nupkg
./build.sh Specht           # the tool checking this repository's own .spec/ tree
./build.sh ApiReference     # DocFX API reference into .artifacts/api; in Release, or alone
./build.sh DocumentationSite # DocFX site from docs/*.md and the reference into .artifacts/site; in Release, or alone
./build.sh DocumentationSiteArchive # the site as .artifacts/pages/artifact.tar for Pages; in Release, or alone
./build.sh MirrorTest       # legacy Python mirror tests, manual only; new action coverage runs in the C# integration tier
./build.sh VerifyTag        # on a tag build, fails unless the tag is v<version> on a commit of main; skipped otherwise
```

Specht builds and packs the working checkout, installs its exact package in
an isolated local manifest under .artifacts/self-check/, and invokes that
installed command (0001-F2 decision 0014). Preparation replaces the installation
and its caches, so source edits at an unchanged version cannot reuse old bytes.
The hook supplies its staged snapshot to the same target. The committed
published-consumer pin remains for installation and restore coverage.

`dotnet tool restore && dotnet husky install` once per clone, or `core.hooksPath`
is unset and no git hook fires.

`dotnet nbgv get-version` prints the version a commit computes: public on `main`
and `v*` tags, a `-g<commit>` prerelease everywhere else, and a failure in a
shallow clone (`0055-F5` C-2). A release tag is never typed: `dotnet nbgv tag` on
a commit of `main` creates `v<version>` (`0055-F5` A-1, B-007).

## Never add

- An authoritative rule in a tool-local installation. Edit `.agents/` and
  reinstall; installed copies are gitignored and cannot be reviewed.
- A renumbered claim, constraint, question, task or rule id.
- A new schema version for a change that fits a version no published package
  carries.
- A GitHub issue, label or milestone as a tracker.
- A mirrored issue, label or milestone edited by hand, or read back into an item.
- A hand edit to any derived field.
- A hand edit to `.github/workflows/ci.yml` or `.github/workflows/release.yml`.
  Both are NUKE-generated.
- A package version in a `.csproj`.
- A specification in two places at once.
- A second copy of a schema file that can drift. `.specht/schema/frontmatter/` and the embedded
  `schema/v0.1.0/frontmatter/` are the same bytes for the tool-owned files, and the manifest
  matches on its tool-owned keys; a test says so (`0001-F4` B-004).
- An absolute path in any output, report, log line or test fixture.
- A write into a consumer's tree from anything but `init`, `upgrade`, the
  pin command, which writes only `schemaVersion` in the manifest (`0001-F7`
  decision 0005), the set command, which writes only one rule's level in the
  manifest's `rules` (`0001-F11` decision 0001), the caller-named `--report`
  file, the caller-named `onboard --output` file (`0001-F15` decision 0002)
  and, from epic `0101`,
  `format`, which only moves whole table rows and frontmatter keys
  (brief § 9); or an overwrite of an existing file from `init`.
- A second index of anything this skill already indexes.

---
title: Coding in specht
description: The analyzer severities that are errors, the central package policy, the projects that pack, and the generated files that are never hand-edited
type: reference
---

# Coding

Extends [`coding-conventions`](../../coding-conventions/SKILL.md).

## Each rule has one home

Which file owns which class of rule is written once, in
[`AGENTS.md` § "Code conventions"](../../../../AGENTS.md). Read the owner, not a
copy of it.

## Strictness is on, repo-wide

`Directory.Build.props` (scaffold, brief § 8 step 1): `net10.0;net11.0` for
every project (`0001-F2` B-045) except `.build`, which NUKE holds to
`net10.0`,
`LangVersion latest`, `Nullable enable`, `ImplicitUsings enable`,
`TreatWarningsAsErrors true`, `EnforceCodeStyleInBuild true`,
`IsPackable false`. `Rocket.Surgery.Airframe.CodeAnalysis` is wired
solution-wide from day one.

`IsPackable=false` is the **default**, not the rule: `src/tool` overrides
it to `true` with `PackAsTool`, because the tool is the product and the package
is how it ships. `src/mcp` is also packable, as `specht.mcp` ([ADR-0031](../../../../.spec/adr/0031-the-mcp-is-its-own-program-that-runs-the-repositorys-pinned-specht.md)). No other project packs; the engine library `src/specht` is
consumed through the tool, never as a package of its own (brief § 2 Must-4).
For epic `0201`, [ADR-0016](../../../../.spec/adr/0016-analyzer-codefix-deployment-projects.md)
adopts CodeAnalysis as the future deployment project and keeps Analyzers and
CodeFixes non-packable. The current specification-only homes introduce no new
packing project.

`EnforceCodeStyleInBuild` is what makes the `.editorconfig` `:warning` severities
real build warnings — and with `TreatWarningsAsErrors`, real failures — instead of
suggestions a developer can ignore while the build stays green.

`.build/.build.csproj` is the one exemption: it deliberately does **not** import
the root `Directory.Build.props`, so a Nuke or SDK bump cannot block the build
orchestrator itself from compiling. Product code gets no such exemption.

## The engine is copied, not written

`src/specht` was imported at commit `e7dba24` with the namespace rename
and permitted project-file edits (brief § 3, § 8 step 2). Its files have since moved into folders, each
taking the folder's namespace (item 0137), with no type or member changed; the
baseline rule is unchanged. The tests that come with it are the behaviour
baseline: the baseline report must stay identical through every later step
(brief § 2 Should-7). A file in `src/specht` that looks like it should be
rewritten is a later step with a test, never a fresh draft — and the first
rewrite is the manifest-roles work in brief § 8 step 5, one rule at a time.

## Analyzer rules

Which diagnostics fire and at what severity is in `.editorconfig`, with each
severity pinned explicitly and the reasoning beside it. Do not look for that
list here — one of the two copies would go stale, and it would be this one.

What the skill owns is the consequence: **every analyzer warning is a build
failure**, so the member-layout rules (constructors first, private members last,
no regions, the line-length ceiling) are not advisory. Expect to order members
for the analyzer rather than for taste.

No `Async` suffix on a method name: the return type says whether it is
asynchronous. PascalCase for types and non-field members, `I`-prefixed
interfaces, `_camelCase` private fields, file-scoped namespaces.
`.editorconfig` is the authority on all of it.

## Packages are central

`Directory.Packages.props` with `ManagePackageVersionsCentrally` and
`CentralPackageTransitivePinningEnabled`, grouped by `Label`. **No `Version=`
attribute in any `.csproj`.** A new dependency lands as a `PackageVersion` in that
file and a versionless `PackageReference` in the project, in the same change.

The engine's dependencies are named by `0001-F1` C-7, each versioned in the
`Engine` item group. Three — Markdig, YamlDotNet, JsonSchema.Net — are pinned to
the baseline versions in `Directory.Packages.props` (brief § 3), because Should-7 is a
byte-identical report. A pin with a reason carries the reason **in
`Directory.Packages.props`**, beside the pin, not in a skill. Read it before
bumping anything.

The other dependencies were added after the import and follow their own version policy.
`TestableIO.System.IO.Abstractions.Wrappers` is the file-system seam, added by
owner direction (2026-10-08, `0001-F5` § 7).
`Microsoft.Extensions.DependencyInjection.Abstractions` carries
`AddSpechtEngine()` (ADR-0001); its version moves with the container
implementation package's, and transitive pinning applies it graph-wide
(ADR-0003). It landed with ADR-0001's stage D (item `0107`). No additional engine dependency joins
without an ADR.

## Architecture execution

[ADR-0014](../../../../.spec/adr/0014-architecture-rollout-requires-benchmark-evidence.md)
holds that an accepted target is not permission to skip a stage's
prerequisites. Read it before applying ADR-0010's target or moving a staged
architecture item into a feature.
[ADR-0027](../../../../.spec/adr/0027-structural-stages-proceed-on-a-no-regression-guard.md)
lifts its benchmark gate for ADR-0010's structural stages and owns the
per-stage guard: the whole-check benchmark on the base `main` commit and the
branch head, judged by `0109-F5`'s review screens, the owner ruling on a flag.
The mediator evaluation ADR-0014 required ended in no adoption
([ADR-0026](../../../../.spec/adr/0026-the-source-generated-mediator-measured-no-benefit-and-direct-calls-stay.md)):
hosts call the engine directly, with no dispatcher and no handwritten
substitute.

## File access goes through `IFileSystem`

Engine code that reads the file system takes an injected `IFileSystem`; it does
not add a new static `File` or `Directory` call. Production resolves the
`FileSystem` `AddSpechtEngine()` registers, a test passes a `MockFileSystem`. The copied engine's existing
static calls migrate as later items touch them, not in a sweep. The one
recorded exception is ADR-0001's staged migration (items `0104`-`0107`), which
the owner's acceptance authorizes.

**Only a store touches the file system**
([ADR-0010](../../../../.spec/adr/0010-layered-engine-boundaries-with-io-at-the-edge-and-a-mediator.md),
accepted 2026-10-11). The engine reads, builds an in-memory model, works on
it, and writes. `IFileSystem` belongs to five stores - the manifest's, the
discovery walk, the tree's, the report's and `SequenceStateStore`, for the
sequence strategy's reservation state
([ADR-0038](../../../../.spec/adr/0038-the-sequence-reservation-state-has-a-store-of-its-own.md)) -
and one type reads the assembly's embedded resources, once, at composition. One reader sequences the
stores and hands their text to the builder. A parser, a builder, a rule and
the evaluator take text or the model, never a store, a loader or an
`IFileSystem`. The existing code that breaks this migrates in ADR-0010's
stages; new code does not add to it.

## No static holds logic, I/O or loaded state

Owner decision, 2026-10-11 (ADR-0010). A type that computes, reads or loads is
an instance, registered in `AddSpechtEngine()` and taken by constructor. What
stays static: a private `static readonly` constant, a private helper of an
instance class, and an extension-method class. ADR-0010's cqrsz operation
class went with the mediator (ADR-0026). A data type does not load or parse
itself - no `Load`, `Parse` or `From` factory on the type it returns. The statics the
engine has today go in ADR-0010's stages, not in a sweep.

## Paths are repository-relative

Every path the tool writes — a diagnostic, the `--json` document, the `--report`
file, a log line — is relative to the root it was given. The same rule holds
for every test fixture and every expected report committed here. An absolute
path anywhere is a defect (brief § 9), and the review looks for it.

## Generated and never hand-edited

- `.github/workflows/ci.yml` — generated by `[GitHubActionsSteps]` in
  `.build/SpechtBuild.GitHubActions.cs`. Regenerate with `./build.sh Compile` (or
  `nuke --generate-configuration GitHubActions_ci --host GitHubActions`) and commit
  the regeneration. **Diff the step order** after any target change: the generator
  orders CI steps by dependency-graph depth, not by declaration order.
- **A generated workflow invokes a NUKE target** through `InvokedTargets`;
  `Enhancements` middleware only adds what the attribute cannot express
  (inputs, concurrency, permissions, step environment) and never replaces the
  job's steps. The exceptions are `renovate`, which runs a third-party action,
  and `mirror`, which invokes the reusable mirror action
  ([mirror decision 0013](../../../../.github/mirror/.spec/decisions/0013-the-mirror-ships-as-a-reusable-composite-action.md)).
  [Lesson 0013](../../../../.spec/lessons/0013-a-generated-workflow-invokes-a-target.md)
  records why target invocation remains the default.
- **A workflow with one image has no matrix.** The generator emits `matrix` only
  for more than one image, so `${{ matrix.os }}` is the empty string in a
  single-image workflow and a condition on it is false without failing anything.
  A step condition reads `runner.os` and a target reads `RUNNER_OS`, which the
  runner sets either way; neither reads `matrix.*`. Before changing a workflow's
  images, search `.build/` for `matrix.` and `MATRIX_`
  ([`0055-F2` lesson 0001](../../../../.build/ContinuousIntegration/.spec/lessons/0001-a-workflow-with-one-image-has-no-matrix.md)).
- `format.json` — `dotnet format`'s report. Gitignored, and must stay so: every
  entry carries the absolute `FilePath` of the machine that produced it.
- `.artifacts/spec-check/*.json` — the tool's own `--report` output. Gitignored
  under `.artifacts/`; a committed copy would be stale by the next commit.

## Formatting

`.husky/pre-commit` **verifies** staged `.cs` and `.md` files, never fixing them:
it runs `./build.sh Format --files …` on an export of the index, so the staged
content is what is checked. CI **verifies** the whole tree with the same target
(`--verify-no-changes`). So formatting is not something to argue about in review —
but a build-file change made without running `Format` can still fail CI first.

## Never add

- A package version in a `.csproj`.
- A source link or a project reference no record permits, or wider than the
  scope its record states: read that record first and stay within it
  ([lesson 0017](../../../../.spec/lessons/0017-a-source-link-stays-within-the-record-that-permits-it.md)).
- `IsPackable=true` or `PackAsTool` anywhere but `src/tool`, `src/codeanalysis` and `src/mcp`.
- A hand edit to `ci.yml` or a commit of `format.json`.
- A condition on `matrix.*` in a generated workflow or a build target.
- A suppression without its reason on the adjacent line.
- A `#region`, or a `#if` spanning a member declaration.
- An `Async` suffix.
- A new static `File` or `Directory` call in engine code.
- An `IFileSystem`, a store or a loader taken by a rule, a parser, a builder
  or the evaluator.
- A new static class or non-private static member that computes, reads or
  loads, or a static field holding loaded state.
- A `using` that points an engine namespace at one above it (ADR-0010).
- An absolute path in anything the tool, a test or a fixture writes.
- A rule stated only in prose when `.editorconfig` or an analyzer could fail it.

---
title: Testing in specht
description: The three test tiers, where tests live and why not beside the code, the tier trait guard, the Reqnroll wiring, and what a spec-tree fixture is
type: reference
---

# Testing

Extends [`test-from-scenarios`](../../test-from-scenarios/SKILL.md).

## Framework selection for agent verification

For agent-run .NET verification, use only the highest .NET target framework
declared by the project being verified. Compare framework versions numerically:
`net9.0;net10.0` selects `net10.0`, and `net9.0;net10.0;net11.0` selects
`net11.0`. Read the project's evaluated `TargetFramework` or `TargetFrameworks`,
including inherited properties; the installed SDK does not select the target.

Apply this selection to red/green tests, focused builds, and review reruns. Pass
the selected target explicitly with `--framework` when invoking `dotnet build`
or `dotnet test`; do not repeat verification for the older targets. A project
with one target uses that target. Record the selected framework with the result.

Required repository build gates and CI retain their configured target matrices;
this agent policy does not change their configuration or require additional
per-framework runs beside those gates.

## Three tiers

| Tier        | Where                                                 | Selected by                     |
| ----------- | ----------------------------------------------------- | ------------------------------- |
| Unit        | `test/tests/**/<Thing>.Unit.Tests.cs`                 | `[Trait("Tier","Unit")]`        |
| Integration | `test/tests/**/<Thing>.Integration.Tests.cs`          | `[Trait("Tier","Integration")]` |
| Acceptance  | `test/acceptance`, Reqnroll over the `.feature` files | the project, no filter          |

`./build.sh UnitTest` and `IntegrationTest` run `--filter-trait "Tier=<X>"`,
xunit.v3's trait filter on Microsoft.Testing.Platform, over every project the
solution reports as a test project (`Solution.GetTestProjects()`), which today
is `test/tests` alone. `AcceptanceTest` runs `test/acceptance` with no filter.

The line between the first two tiers is the file system: a unit test exercises
one decision, derivation or mapping in memory; an integration test touches the
disk or a process. In the engine, a unit test runs one rule or one reader over
documents built in memory, and an integration test runs `SpechtCheck` over
a `SpechtTree` written to a temporary directory and asserts the report. The 56
baseline tests already draw it this way (brief § 3); follow them.

The tiers are defined by what is under test, not by where it lives. Code
outside `src/` - the build in `.build/` is the first - has the same unit tier,
in its own `*.Tests` project that references it. Until that project exists, its
mechanisms are `Partial` in § 9, never "no unit tier".

**A test through Spectre's command tester is Integration.** `CommandAppTester`
runs the parser, the type registrar, the settings binding and the command
together; however small the report it is handed, that is a composition of
components, not one unit. It goes in `<Command>.Integration.Tests.cs`. A unit
test of a command's decision needs the decision outside the command, which is
the implementer's design call, not a reason to label a pipeline test `Unit`.
There is no third, "UI", tier; one is the owner's to add.

**A test that runs a command gets its registrar and configuration from the
factory**, wrapped by the one test-tree wrap
([ADR-0007](../../../../.spec/adr/0007-each-part-registers-itself-and-one-factory-composes-the-host.md),
accepted 2026-10-10). The factory is the one the host calls, so a test builds
the graph that ships. The file system and the console are the only things a
test hands it. The wrap is the only `new CommandAppTester` in the tree, and it
sets the default command. A check test supplies a synthetic tree - a
`SpechtTree` - and the real engine runs over it; it never hands the command a
canned report. The rule binds from item `0144`, which builds the factory and
moves the existing tests onto it. Today's command tests predate it and still
build their own tester; do not copy them.

**Reqnroll covers the acceptance tier only.** A green scenario does not relieve
the mechanism beneath it of unit coverage: a rule's decision, an id grammar, a
path relativization, a table-header match, an ordering, a file-set filter and an
argument a target builds each earn a unit test at the level they live at.

**Acceptance-only is the failure mode, not a tier choice.** Epic `0055` shipped
its build and CI with scenarios alone and a § 8 verdict that the build had "no
logic of its own", while `Build.cs` partitioned files by extension, skipped an
empty formatter and quoted arguments - [lesson 0003](../../../../.spec/lessons/0003-the-unit-tier-had-no-home.md).

## Test language

New automation coverage belongs in the existing C# test project, or an F#
script when that is the chosen test harness. Existing Python mirror tests are
legacy coverage, not a template for new suites. A runtime workflow invokes its
process; it does not acquire a Python test gate merely because that process is
implemented in Python (mirror decision 0013, review 5776968566).

## The stack

- **xunit.v3**, self-hosting on Microsoft.Testing Platform. There is no
  `Microsoft.NET.Test.Sdk` and no `xunit.runner.visualstudio`; `global.json` sets
  `"test": { "runner": "Microsoft.Testing.Platform" }`. `test/Directory.Build.props`
  sets `OutputType=Exe` explicitly because the package that used to set it is gone.
  `xunit.v3` is the product line; its package version is pinned in
  `Directory.Packages.props`.
- **AwesomeAssertions** for assertions — `.Should().Be(…)`. Not FluentAssertions,
  not Shouldly.
- **No mocking library.** A seam is a delegate or an injected interface. Reach
  for a delegate before reaching for a package.
- **`MockFileSystem`** from `TestableIO.System.IO.Abstractions.TestingHelpers`
  is the file-system fake for code that takes an injected
  `System.IO.Abstractions.IFileSystem` (the owner's direction, 2026-10-08; the
  manifest loader is the first, `0001-F5` § 8). It is a fake of an injected
  interface, not a mocking library. A test over it touches no disk, so it is
  `Unit`; give it repository-relative paths, as any fixture.
- **Rocket Surgery AutoFixtures** for test data —
  `Rocket.Surgery.Extensions.Testing.AutoFixtures`, a source generator. A value a
  test hands the code under test, such as a `SpechtViolation` or a
  `SpecCheckReport`, comes from an `[AutoFixture(typeof(T))]` partial named
  `<T>Fixture`, not a hand-rolled `Report(...)` or `Violation(...)` helper. The
  generator handles a positional record. The fixture's constructor sets only the
  defaults that make the value valid, and a test overrides with `With*` only what
  it asserts on. Version 10.0.6 emits its `AutoFixtureBase` without a `#nullable`
  directive, so `tests.csproj` carries `NoWarn` `CS8669`, the one
  diagnostic only generated code raises.
- **The subject comes from a fixture too**, with its whole object graph, once
  more than one test builds it: `Minter minter = new MinterFixture().WithClock(clock);`,
  not the constructor and its collaborators repeated in each test. So does a
  text the tests vary, such as a manifest. Write the fixture on
  `AutoFixtureBase<TFixture>` where the generated form cannot serve: a parameter
  is an interface, for which the generator emits a mocking library's default,
  nested parts share one file system, or the result is text
  ([lesson 0020](../../../../.spec/lessons/0020-the-subject-under-test-comes-from-a-fixture.md)).
- `Microsoft.Testing.Extensions.CodeCoverage`; each test project writes one
  report per target framework,
  `.artifacts/coverage/<project>.<tfm>.coverage.cobertura.xml`, named by
  `TestingPlatformCommandLineArguments` in `test/Directory.Build.props`, and CI
  uploads the folder to Codecov. Keep `coverage` in the name: the uploader finds
  reports by its default name patterns, and a glob in its `files` input breaks
  on Windows (`0055-F3` § 7).

An MTP test project that discovers
**zero** tests exits `8` and fails its tier. A new test project needs at least
one test per tier it runs in, or the build goes red for a reason the log does
not explain.

## Test naming

`Given_When_Should` as **one identifier**, with `// Given` / `// When` / `// Then`
comment blocks in the body:

```csharp
public void ClaimCitedTwiceInMatrix_WhenChecked_ShouldReportSpec031Once()
```

A § 9 row cites the test by name, so renaming it to suit an implementation breaks
the citation. Rename the claim's wording instead, or accept the name.

**Cases of one shape are one `[Theory]`.** Two facts that differ only in their
data — a warning with and without `--strict`, each exit code — are one theory
over a `[ClassData]` type, a typed xunit.v3 `TheoryData<…>`, not an inline
`[MemberData]` property, with the name stating the behaviour every row shares. A helper one test class calls from
another is shared data or a fixture in the wrong place: a class owns its own
harness, and data two classes need is a `[ClassData]` type.

## Tests live in `test/`, not beside the code

Tests are **not** co-located with production code here. `src/specht` is one
assembly with one caller; a separate `test/tests` project references it
directly and needs no `Compile Remove` / `Compile Include` dance to pull test
files back out of the product.

That dance is why co-location is not introduced casually: a re-include glob
scoped to one folder means a `*.Tests.cs` dropped anywhere else is
removed from production by the unconditional exclude and never linked into the
test project — it _silently compiles nowhere and no test runs_, while the solution
built green and `dotnet test` reported success. A separate project cannot fail
that way. If co-location is ever proposed, that incident is the cost to weigh.

### `test/tests` mirrors the slices

```
test/tests/              no .cs at the root
  Model/ Discovery/ Manifest/ Evaluation/ Report/ Versioning/ Rules/ Tree/
                         one per engine folder in src/specht
  Engine/                SpechtCheck's own tests, and the I/O guard
  Composition/           AddSpechtEngine()'s registrations
  Engine/Baseline/       the baseline tree and the committed golden report
  Check/ Init/           one per command under src/tool/Features/
  Shared/                helpers and fixtures more than one Feature's tests use
```

A test goes in the folder of the code it tests, and its namespace follows the
folder (`Specht.Tests.Discovery`). `Shared/` is the one home for a helper or
fixture more than one Feature's tests use; a fixture only one Feature uses
stays in that Feature's folder.

The golden report is committed in `Engine/Baseline/` and copied to `Baseline/`
beside the test assembly.

`test/acceptance` is one folder per Feature. It compiles seven files from
`test/tests` by link - from `Shared/`, `Engine/Baseline/` and `Rules/` - and
`test/tests` links one back, so moving one of them means updating the
`.csproj` that links it.

**Do not add a ninth link.** The decided direction
([ADR-0010](../../../../.spec/adr/0010-layered-engine-boundaries-with-io-at-the-edge-and-a-mediator.md),
track T, accepted 2026-10-11) is one test-support project that both test
projects reference, holding those eight files; the links, the `System*`
`<Using>` patch in `acceptance.csproj` and the conditions keyed on a project's
name go with it. Until it lands, a helper both projects need waits for it or
is raised to the owner; it is not linked. The test-support project holds no
test, so it carries no tier trait and no tier target may select it - confirm
that when it is added.

## The tier trait is enforced

`test/Shared/TestTierGovernanceTests.cs` (scaffold) is linked by
`test/Directory.Build.props` into every project under `test/` whose project
name ends in `tests`, compared without case - today `test/tests` alone - and
reflects over the assembly, asserting every class carrying a `[Fact]` or
`[Theory]` declares exactly one `[Trait("Tier","Unit"|"Integration")]`.

Without it, a class that forgets the trait drops out of **both** filtered tiers
while an unfiltered run still reports it passing. It is not linked into
`test/acceptance` — Reqnroll-generated scenario classes do not use the
convention.

The guard follows the project's name and the tier targets run the projects
`Solution.GetTestProjects()` returns (`.build/SpechtBuild.cs`), so the two can
disagree. A new test project is named so its project name ends in `tests`,
and is then checked both ways: the guard's test appears in it, and
`./build.sh UnitTest` runs it. ADR-0010's track T removes the name-keyed
condition.

## Reqnroll wiring, and why it is literal

`.feature` files live in `src/**/.spec/` beside the specification they belong
to, and are linked into `test/acceptance` by a **literal
`ReqnrollFeatureFile` glob** with a `Link=` path, plus
`ReqnrollUseIntermediateOutputPathForCodeBehind=true`.

Generalized globs can fail silently: Reqnroll's
static metadata `ItemGroup Update` pass runs before any MSBuild `Target`, so
batched items produced zero features and `dotnet test` **silently discovered
zero tests**. Add a glob by writing it out, and verify the discovered test count
changed.

## Fixtures

A fixture is a specification tree, and it is **built, not copied**: `SpechtTree`
in `test/tests/Shared/` constructs the files a test needs — frontmatter, sections,
tables, a companion `.feature`, child items — and writes them to a temporary
root the test owns. Every path inside a fixture, and every path in an expected
report, is relative to that root; an absolute path in either is the defect
brief § 9 names.

**A path a test compares as a string is normalized first**, through the file
system it came from: `fileSystem.Path.GetFullPath(...)`. The `SpechtTree` folder
constants carry `/` (`.specht/schema`) and `Path.Combine` keeps it, so the
comparison fails on Windows only - and the pull-request build does not run
Windows, so `main` is where it shows
([lesson 0006](../../../../.spec/lessons/0006-a-path-compared-as-a-string-is-normalized-first.md)).
A path handed to a file-system API needs nothing; the API normalizes it.

**A project generated at run time targets the bundled framework.** A project a
test or benchmark writes and restores from an isolated feed targets
`net$(BundledNETCoreAppTargetFrameworkVersion)`, never a literal framework: the
pinned SDK carries packs for its own framework only, and an isolated feed cannot
supply another's. A change to `global.json` or `TargetFrameworks` searches the
tree for `<TargetFramework>` in generated project text. A literal `net10.0`
reached `main` once, where the benchmark alone builds it
([`0109-F4` lesson 0001](../../../../.performance/benchmarks/Startup/.spec/lessons/0001-a-generated-project-targets-the-bundled-framework.md)).

**An MSBuild property is read from its result file.** A test that needs a
property's value passes `-getResultOutputFile:<path>` beside `-getProperty` and
reads the file, which holds the value alone. It never parses `dotnet msbuild`
console output: the CLI prints MSBuild-server and other diagnostics there, and
under load one landed after the value and became a framework name
([lesson 0014](../../../../.spec/lessons/0014-read-an-msbuild-property-from-its-result-file.md)).

**A test never writes to the runner's own command files.** The runner parses
the files `GITHUB_ENV`, `GITHUB_OUTPUT`, `GITHUB_STEP_SUMMARY` and
`GITHUB_PATH` name after the step. A build a test starts writes nothing to
them: `version.json` sets `cloudBuild.setVersionVariables` to `false`, and
`RunnerCommandFilesIntegrationTests` proves it. A test that simulates a runner,
setting `GITHUB_ACTIONS=true`, gives it private `GITHUB_ENV`, `GITHUB_OUTPUT`,
`GITHUB_STEP_SUMMARY` and `GITHUB_PATH` files under its own scratch directory
and deletes them. Child builds that appended version variables to the real
`GITHUB_ENV` preceded two failed runs that had passed every test
([lesson 0015](../../../../.spec/lessons/0015-a-test-never-shares-the-runners-command-files.md)).

Never a copy of a real repository's `.spec/` tree, this one's included: a copied
tree carries every rule's happy path at once and pins the test to whatever that
tree happened to contain. No test touches the network, a live provider, or the
wall clock.

## Never add

- A test project whose project name does not end in `tests`.
- A `<Compile Include>` of another project's source (ADR-0010, track T).
- A test class with no `Tier` trait, or with both.
- A claim marked `Covered` by a scenario alone while the mechanism beneath it
  has no unit test, or a "no unit tier" verdict that names no code read.
- A `*.Tests.cs` file under `src/`.
- A batched or wildcarded `ReqnrollFeatureFile` glob.
- A mocking library, when a delegate seam would do.
- A hand-rolled file-system fake for code that takes an `IFileSystem`;
  `MockFileSystem` does it.
- A `Unit` trait on a test that runs a command through `CommandAppTester`.
- A `ServiceCollection`, `TypeRegistrar` or `CommandAppTester` assembled in a
  test outside the factory (ADR-0007; from item `0144`).
- A check passed into the factory, or a canned report handed to the check
  command.
- A hand-rolled factory method for test data an AutoFixture can build.
- A subject, or the object graph beneath it, constructed by hand in more than one
  test, or a manifest literal repeated between them. That the neighbouring tests
  do it is no exception.
- Copied facts that differ only in their data, where a `[Theory]` would do.
- A test class calling another test class's static helper.
- `Thread.Sleep`, a retry loop, or an ambient clock read.
- A fixture copied from a real `.spec/` tree, or an absolute path in one.
- A string comparison of a path built with `Path.Combine` and not normalized.
- A literal `<TargetFramework>` in a project generated at run time and restored
  from an isolated feed.
- A `-getProperty` value parsed from `dotnet msbuild` console output.
- A test that simulates a runner with the runner's own `GITHUB_ENV`,
  `GITHUB_OUTPUT`, `GITHUB_STEP_SUMMARY` or `GITHUB_PATH`.

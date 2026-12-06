---
title: "Specification: Documentation site"
description: "A static documentation site, built with DocFX from 0002-F1's generated API reference and the docs/*.md pages, and published from CI to GitHub Pages at a stable public URL"
type: feature
id: "F2"
epic: "0002"
spec_status: draft
status: ready-for-architecture
priority: med
value: 3
risk: 3
rank: 51
scored_by: "vane"
scored_on: "2026-09-29"
domain: "Documentation"
author: "spec-author"
milestone: null
children: []
depends_on: ["F1"]
blocks: []
spikes: []
created: "2026-10-07"
updated: "2026-12-05"
github_issue: null
synced_at: null
---

# Specification: Documentation site

## 1. Business Goal

<!-- last written by: spec-author, 2026-11-06 (the deferral lifted, decision 0001) -->

A consumer adopting `specht` reads its API reference and its usage pages only by cloning the repository and opening `docs/` or a build artifact; there is nothing to link to. This Feature removes that: it builds a site from `0002-F1`'s generated API reference and the `docs/*.md` pages, and publishes it from CI to a URL that stays the same across releases.

## 2. User Needs

<!-- last written by: spec-author, 2026-12-05 (A-3 amended, decision 0002) -->

| #   | Persona                                      | Need                                                       | Pain Point Today                                                  |
| --- | -------------------------------------------- | ---------------------------------------------------------- | ----------------------------------------------------------------- |
| 1   | A maintainer evaluating or adopting `specht` | A browsable site covering the commands and the API surface | No site exists; `0002-F1`'s output is a local build artifact only |
| 2   | A contributor or a consumer's agent          | A canonical, linkable URL for `specht`'s documentation     | Nothing to link to until this Feature ships                       |

### Assumptions

| ID  | Assumption                                                                                                                             |
| --- | -------------------------------------------------------------------------------------------------------------------------------------- |
| A-1 | DocFX is the site framework (OQ-2, `0002-F1` decision 0002). astro.build, named in an offhand grooming remark, was not chosen.         |
| A-2 | This Feature consumes `0002-F1`'s generated reference and the `docs/*.md` pages; it generates no documentation content itself.         |
| A-3 | GitHub Pages hosts the site at the repository's default address, published from each release (OQ-1, OQ-3, OQ-4; decisions 0001, 0002). |

## 3. Acceptance Criteria

<!-- last written by: spec-author, 2026-12-05 (B-002 amended, decision 0002) -->

| ID    | Claim                                                                                                                                                                        | Source                                        | Status    |
| ----- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------- | --------- |
| B-001 | Given `0002-F1`'s generated API reference and the `docs/*.md` pages, this Feature builds a static site with DocFX whose content comes from them alone.                       | owner requirements, 2026-09-29; decision 0001 | Active    |
| B-002 | Given a release builds in CI, this Feature publishes that release's site to the repository's default GitHub Pages address, a public URL that stays the same across releases. | owner requirements, 2026-09-29; decision 0002 | Active    |
| B-003 | Given `0002-F1` has not shipped, or the owner has not lifted the deferral, no work on this Feature starts - no scaffold, no pipeline, no dependency.                         | owner requirements, 2026-09-29; decision 0001 | Withdrawn |

## 4. Constraints

<!-- last written by: spec-author, 2026-11-06 (C-1 and C-2 amended, decision 0001) -->

| ID  | Constraint                                                                                                       | Rules Out                                                                                             |
| --- | ---------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------- |
| C-1 | The site's API reference is `0002-F1`'s generated output; building the site waits on the work that generates it. | A site with hand-written content standing in for the generated reference.                             |
| C-2 | The site framework is DocFX. Before design starts, an ADR records the alternatives considered and the trade-off. | A second site framework or a Node toolchain for the site; design starting before that ADR is written. |

## 5. Out of Scope

<!-- last written by: spec-author, 2026-12-05 (row 3 added, decision 0002) -->

| #   | Item                                                        | Exclusion Reason                                                            |
| --- | ----------------------------------------------------------- | --------------------------------------------------------------------------- |
| 1   | Generating the API reference or writing usage docs          | `0002-F1`; this Feature only publishes what `0002-F1` produces.             |
| 2   | Any specification under `docs/` as site content             | A specification is the agreement, not a usage page (epic `0002`).           |
| 3   | Publishing the site on a push to `main`, or a custom domain | The owner ruled each release and the default Pages address (decision 0002). |
| 4   | Enabling GitHub Pages in the repository's settings          | The owner's repository setting, not this Feature's code (decision 0002).    |

## 6. Concern Separation

<!-- last written by: implementer, 2026-12-04 (item 0407, ADR-0037); implementer, 2026-12-05 (item 0408) -->

| #   | Concern                                                                                                                     | Classification | Where                                                                                                                 |
| --- | --------------------------------------------------------------------------------------------------------------------------- | -------------- | --------------------------------------------------------------------------------------------------------------------- |
| 1   | What the site says: the usage pages and the API reference (B-001, C-1, § 5 row 1)                                           | Business       | Top-level `docs/*.md` (`0002-F1`), and `.artifacts/api/` from `ApiReference` (`0002-F1`)                              |
| 2   | Which files are content and which are not (B-001, § 5 row 2)                                                                | Business       | The `build.content` entries of `docs/docfx.json`                                                                      |
| 3   | How a reader moves through the site: the navigation and the landing page (B-001)                                            | Both           | `docs/site/toc.yml`, `docs/site/index.md`                                                                             |
| 4   | Which framework builds the site, at which version, with which templates (C-2)                                               | Technical      | `.config/dotnet-tools.json`, the `build` section of `docs/docfx.json`, ADR-0037                                       |
| 5   | Running the site build as a target, where it writes, that it carries no absolute path and publishes nothing                 | Technical      | `DocumentationSite` in `.build/SpechtBuild.Documentation.cs`, `.artifacts/site/`                                      |
| 6   | When the site is published: each pushed `v*` tag, once its GitHub Release exists; nothing else publishes (B-002, § 5 row 3) | Business       | The `pages` job's `needs` and `if` in `ReleaseMiddleware`, `.build/SpechtBuild.Release.cs`                            |
| 7   | Where the site is served: the repository's default Pages address, the same across releases (B-002, § 5 row 3)               | Business       | GitHub's, from the repository's owner and name; no file in this repository names it                                   |
| 8   | Building the site in the release build and carrying it from the build job to the deploying job (B-002, C-1)                 | Technical      | `Release`'s dependency on `DocumentationSite`; the site upload in the `build` job and its download in the `pages` job |
| 9   | Deploying with the least privilege: one job holds `pages` and `id-token` write, no other job or workflow holds `pages`      | Technical      | The `pages` job's `permissions`, and `PagesDeploymentJob` for its `environment`, `.build/PagesDeploymentJob.cs`       |
| 10  | Pages enabled with GitHub Actions as its source, and the `github-pages` environment admitting `v*` tags (§ 5 row 4)         | Technical      | The repository's settings, by the owner; a precondition, not code                                                     |

## 7. Technical Design

<!-- last written by: implementer, 2026-12-04 (item 0407, ADR-0037); implementer, 2026-12-05 (item 0408) -->

**The site (B-001; item 0407, [ADR-0037](../../../.spec/adr/0037-docfx-writes-the-api-reference-as-markdown-from-the-projects.md), accepted).** ADR-0037 is the record C-2 asks for: DocFX builds the site, from the pinned `docfx` `2.82.0` the reference already uses (decisions 1 and 6). Its decision 5 puts the site's `build` section in the same `docs/docfx.json`; its decision 6 leaves to this item how the site consumes the reference and how it keeps `source_base_path` out. Both are answered below, inside that record's scope, so this item adds no ADR.

- **The configuration.** `docs/docfx.json` gains a `build` section beside its `metadata` section. Its `content` has three entries, each resolved against `docs/`:
  - `src` `.`, `files` `["*.md"]`, `dest` `.`: the top-level `docs/*.md` pages, the documentation index `docs/README.md` among them (`0002-F1` C-6). The glob does not descend, so `docs/rules/`, `docs/schema/`, `docs/site/`, `docs/.spec/` and `docs/.issue/` are not content (§ 5 row 2).
  - `src` `../.artifacts/api`, `files` `["**/*.md", "toc.yml"]`, `dest` `api`: `0002-F1`'s Markdown reference as `ApiReference` writes it, rendered as it lies (C-1). The site runs no `metadata` of its own and generates no ManagedReference YAML; the cross-reference map ADR-0037 § Consequences gives up is not one B-001 needs.
  - `src` `site`, `files` `["toc.yml", "index.md"]`, `dest` `.`: the two configuration files below.

  `template` is `["default", "modern"]`; `disableGitFeatures` is `true`, so no page carries a repository, branch or commit; `output` is `../.artifacts/site`.

- **Configuration, not content.** B-001 allows no page written by hand in place of the content. Two files under `docs/site/` exist only because DocFX needs them, and neither says anything of the tool:
  - `docs/site/toc.yml` is the site's navigation: two entries, `Documentation` to `../README.md`, the documentation index, and `API reference` to `../../.artifacts/api/`, the reference's own generated `toc.yml`. DocFX resolves a toc's links against the toc's source folder.
  - `docs/site/index.md` is the landing page DocFX serves at the site's root. It is a YAML header and no body: the repository's `title`, `description` and `type`, and DocFX's `redirect_url: README.html`, from which DocFX writes `index.html` as a meta refresh to the documentation index.

  Every other page is content: one `.html` per top-level `docs/*.md` page and per reference page.

- **`docfx build` runs only the build.** With both sections in one file, `dotnet docfx build docs/docfx.json` reads the `build` section and does not run `metadata`; `dotnet docfx docs/docfx.json`, with no subcommand, runs both (checked 2026-12-04 on DocFX `2.82.0`). The site target therefore depends on `ApiReference` for the reference rather than regenerating it, and `ApiReference`'s `docfx metadata` still builds no site (`0002-F1` B-004).
- **The target.** `DocumentationSite`, in `.build/SpechtBuild.Documentation.cs` beside `ApiReference`, depends on `ApiReference`, empties `.artifacts/site/`, runs `dotnet docfx build docs/docfx.json` from the root through NUKE's `DotNet`, then deletes `.artifacts/site/manifest.json`. It writes only under `.artifacts/` (`0055-F1` C-5); DocFX writes no cache beside the configuration.
- **No absolute path, no timestamp (`0002-F1` C-4).** `manifest.json`'s `source_base_path` is the build folder's absolute path and the only one in the output; a static host does not read the manifest, so the target removes it, and no file left in `.artifacts/site/` carries a path. The output carries no timestamp, and two builds of one tree are byte-identical. DocFX's log names files by absolute path, as `ApiReference`'s does; that is the build log, not the artifact (ADR-0037 § Consequences).
- **Warnings do not fail the target.** A build logs 81 warnings: the 27 "Duplicate parameter" warnings ADR-0037 records, and the rest invalid file links from top-level `docs/*.md` pages to files that are not content, such as `.spec/`, `.issue/`, `src/` and `docs/rules/`. The pages render and those links stay as written. No claim fails the build on a warning.
- **Publishes nothing (B-001).** The target has no push, upload or deploy step. Publishing the site is B-002, below.
- **Not in the default build.** `DocumentationSite` runs when named or when `Release` reaches it (B-002, below), never from `./build.sh`'s default target (`0002-F1` B-005, item `0406`). B-001 asks for the site, not for every build to carry it.
- **ADR-0025 stands.** The rule pages under `docs/rules/` are not content, and this item does not revisit ADR-0025.

**Publishing (B-002; item 0408, decision 0002).** A pushed `v*` tag runs `release.yml`; its `build` job builds the site and keeps it as an artifact, and a new `pages` job deploys that artifact to GitHub Pages once the `release` job has published the GitHub Release. Everything below is in `ReleaseMiddleware`, `.build/SpechtBuild.Release.cs`, from which `.github/workflows/release.yml` is regenerated by `./build.sh Compile`; the workflow is never edited by hand. The decision is Feature-local - one Feature's publishing, in one workflow - so it takes no ADR.

- **The release build builds the site.** `Release` depends on `DocumentationSite` in place of `ApiReference`, which `DocumentationSite` already depends on, so the generator emits a `documentationSite` step in the `build` job and the `Release` step skips it. `0002-F1` B-005 still holds: `Release` reaches `ApiReference` through the site, and `Default` reaches neither.
- **The site leaves the build job as a plain artifact.** After the `documentationSite` step, an `UploadArtifactStep` uploads `.artifacts/site` as the artifact `site`, `if-no-files-found` `error`, retention one day, `include-hidden-files` `true`, as the `nupkg` upload beside it does for a path under `.artifacts/`. It runs on every `release.yml` run, so a `workflow_dispatch` run builds and keeps the site but publishes nothing.
- **The `pages` job deploys it.** Added to `release.yml` after `comparison`:
  - `needs` `release` and `if` `ReleaseCondition`: a pushed `v*` tag only, and only after the GitHub Release exists. A `workflow_dispatch` run or a push to `main` publishes nothing (§ 5 row 3). Waiting on `release` rather than on `build` is a judgement call: the site describes a release, so it goes live after the package is on NuGet and the GitHub Release is published, never ahead of a release that then fails.
  - Runs on `ubuntu-latest`, not the self-hosted pool. `actions/upload-pages-artifact` archives with `gtar` on macOS and `tar` on Linux, and the self-hosted macOS runner has no `gtar` (checked 2026-12-05).
  - `permissions` `pages: write` and `id-token: write`, every other permission `none`. It checks nothing out, so it needs no `contents`; downloading an artifact of its own run takes no permission.
  - `concurrency` group `pages`, `cancel-in-progress` `false`: two tags pushed close together deploy in turn, and a deploy in flight is not cancelled.
  - `environment` `github-pages`, with `url` `${{ steps.deployment.outputs.page_url }}`: `actions/deploy-pages` deploys only from a job that targets that environment. `RocketSurgeonsGithubActionsJob` has no deployment-environment property - its `Environment` is the job's `env` - so `PagesDeploymentJob`, `.build/PagesDeploymentJob.cs`, writes that key after the base job's, as `TimeLimitedJob` writes `timeout-minutes`. It serves the one `pages` job; the environment's name and URL are written in it, not passed in.
  - Steps, in order: `DownloadArtifactStep` of `site` into `.artifacts/site`; `actions/upload-pages-artifact@v5`, `path` `.artifacts/site`, which archives the folder's contents as the `github-pages` artifact; `actions/deploy-pages@v5`, `id` `deployment`, which deploys it. Both are the actions' current majors, referenced by major tag as the workflow's other actions are.
- **No target deploys.** The deploy is GitHub's OIDC exchange inside its own actions, which a NUKE target cannot express, so the `pages` job runs no `./build.cmd` and no target; it is the hand-written job AGENTS.md allows for what the attribute cannot express.
- **No other job holds `pages`.** `build`, `publish`, `release` and `comparison` in `release.yml`, and every job of `ci.yml`, `main.yml`, `mirror.yml` and `renovate.yml`, keep `pages: none`.
- **The address (B-002).** A project site is served at `https://<owner>.github.io/<repository>/`, derived from the repository's owner and name, so every release replaces the site's content at the same address. No file in this repository names it: `deploy-pages` reports it as `page_url`, and the job's environment URL carries it. DocFX writes every link relative (checked 2026-12-05: no `href` or `src` under `.artifacts/site/` starts with `/`), so the site needs no base path for the repository's sub-path.
- **The same site, so C-2 and `0002-F1` C-4 hold.** What is deployed is the `.artifacts/site/` `DocumentationSite` writes, byte for byte: no path and no timestamp is added on the way. The two Pages actions are GitHub's deploy plumbing, a shell `tar` and an artifact upload; they build nothing, so the site has no Node toolchain and no second framework. `upload-pages-artifact` leaves out dot-files by default, and the site has none.
- **The owner's settings, a precondition, not delivered (§ 5 row 4).** Pages enabled with "GitHub Actions" as its source; the Pages API returned 404 on 2026-12-05. GitHub creates the `github-pages` environment with deployment branches limited to the default branch, so a rule admitting the tag pattern `v*` is added to it, or a tag push's deploy is rejected. Until both are set, a release's `pages` job fails and nothing else in the release changes.
- **What a test reaches.** The build graph, from the build host's `--help` as `DocumentationTargetPlacementIntegrationTests` reads it: `Release` reaches `DocumentationSite`, `Default` does not. The generated `release.yml`, as `ReleaseComparisonWorkflowIntegrationTests` reads it: the upload after `documentationSite`; the `pages` job's `needs`, `if`, runner, permissions, concurrency, environment and three steps, with no checkout and no secret; `pages: none` everywhere else. What no test reaches: the deploy itself and the address answering. Both need the owner's settings, a real tag and the network, and a test is offline; they are seen on the first release after this item merges.

## 8. Testing Strategy

<!-- last written by: test-writer, 2026-12-04 (item 0407) -->

B-002 is item `0408`'s; its scenario's steps have no definitions, so `test/acceptance/reqnroll.json` (`missingOrPendingStepsOutcome: Ignore`) reports it skipped.

- **The seam (B-001).** `test/acceptance/Docs/DocumentationSiteSteps.cs` writes a synthetic tree to a temporary directory: an engine and a tool project at the paths `docs/docfx.json` names, each with a documented public type; `docs/README.md` and a second top-level page; and, as content the site must not take, a rule page under `docs/rules/` and a specification under `docs/.spec/`. The repository's `docs/docfx.json`, `docs/site/toc.yml`, `docs/site/index.md`, tool manifest, `global.json` and NUKE files are copied beside them, with a `nuget.config` whose one source is NuGet's own package folder, so the run reaches no network. The repository's entry script runs `DocumentationSite` with `--root` at that tree, skipping the self-check, as `0002-F1`'s scenarios run `ApiReference`.
- **Its content is that reference and those pages (B-001, C-1).** The target succeeds; `.artifacts/site/` has `README.html` and the second page carrying their text, and `api/<name>.html` for every page `ApiReference` wrote under `.artifacts/api/`, the public types' doc comments among them; no page carries the rule page's or the specification's text (§ 5 row 2).
- **No page is written by hand in their place (B-001).** Every `.html` file under `.artifacts/site/` is `index.html`, a `toc.html`, a top-level page whose `docs/<name>.md` exists, or `api/<name>.html` whose `.artifacts/api/<name>.md` exists. `index.html` refreshes to `README.html` and has no body.
- **No absolute path, no timestamp, not tracked (`0002-F1` C-4).** No file under `.artifacts/site/` carries the temporary directory's name or an ISO date-time, and `manifest.json` is absent. Asked of this repository's git, `.artifacts/site/` is ignored.
- **Publishes nothing (item `0407`, § 7).** Only `DocumentationSite`, `ApiReference` and `Restore` succeed, and every file the run creates or changes outside `bin/`, `obj/` and `.nuke/temp/` is under `.artifacts/api/` or `.artifacts/site/`.
- **The configuration (B-001, C-1, § 5 row 2, `0002-F1` C-4).** `DocumentationSiteIntegrationTests` reads the committed files: `docs/docfx.json`'s `build` section turns git features off and writes under `../.artifacts/`; of its content entries inside `docs/`, the one at `docs/` itself takes `*.md` alone and none takes a glob that descends; an entry reads `../.artifacts/api` and none reads `../src`; `docs/site/index.md` is a YAML header with `redirect_url: README.html` and no body; and every `href` of `docs/site/toc.yml` is `../README.md` or under `../../.artifacts/api/`. The synthetic tree has no git, so the scenario cannot see the first.

One line per claim, its mechanism, and its unit test or why it has none:

- **B-001** - mechanisms: the content mapping in `docs/docfx.json`'s `build` section, which decides what is a page; the two configuration files; and the target in `.build/SpechtBuild.Documentation.cs`, which empties `.artifacts/site/`, runs `dotnet docfx build docs/docfx.json` from the root and deletes `manifest.json`. The mapping and the configuration files are pinned by the integration tests and run as committed by the scenario. The target's emptying, command and deletion have no unit test: § 7 writes them inline in a NUKE target, where no test reaches them (see below).
- **B-002** - item `0408`; no test yet.

What the design makes hard to test, for `implementer`:

- `DocumentationSite` (§ 7), like `ApiReference` (`0002-F1` § 8), empties a folder, runs DocFX and deletes `manifest.json` inline in a NUKE target, so neither the order nor the deletion C-4 depends on has a unit seam; each is seen only through a run of the entry script. `SelfCheckTool` in `.build/`, which takes an `IFileSystem` and a process delegate and is unit tested in `test/build.tests` over a `MockFileSystem`, is the shape that would give them one. Until it exists, B-001 stays `Partial`.
- That `DocumentationSite` is not in the default build has no test: `Build`, `Default`'s target, is a member of the internal `SpechtBuild`, and no test in `test/build.tests` reads a target's dependencies. The scenario sees only that the site target pulls in no publishing target.
- The scenario reads DocFX `2.82.0`'s output shape: a top-level `toc.html`, a meta-refresh `index.html` and `api/<name>.html` per Markdown page. A DocFX upgrade that changes these fails the scenario, loudly.
- One scenario run builds the reference and the site through the real entry script; the two builds of one tree are not compared byte for byte, so C-4's determinism rests on the timestamp check, the configuration tests and ADR-0037's spike.

## 9. Traceability Matrix

<!-- last written by: spec-author, 2026-10-07; test-writer, 2026-12-04 (item 0407) -->

| Claim ID | Scenario                                           | Test                                                          | Status    |
| -------- | -------------------------------------------------- | ------------------------------------------------------------- | --------- |
| B-001    | The site is built from the generated documentation | `DocumentationSiteSteps`, `DocumentationSiteIntegrationTests` | Partial   |
| B-002    | The site is published to a stable public URL       | Missing                                                       | Missing   |
| B-003    | Nothing starts before the deferral is lifted       | None                                                          | Withdrawn |

## 10. Lessons / Spec Deltas

<!-- last written by: spec-author, 2026-12-05 (decision 0002) -->

- 2026-11-06, the repository owner lifted the deferral and resolved OQ-1 and OQ-2 ([decision 0001](decisions/0001-the-deferral-is-lifted-and-the-site-is-published-to-github-pages.md); `0002-F1` decision 0002 for DocFX). B-003 withdrawn, and its `@B-003` scenario removed; its § 9 row reads `Withdrawn`. B-001 amended: it read "the commands' usage docs" and "in the framework OQ-2 decides", and now names the `docs/*.md` pages and DocFX; no item cited it, so its Status stays `Active`. C-1 amended: it ruled out starting while `0002-F1` is not done, and now holds only the content dependency. C-2 amended: it ruled out any framework by default, and now names DocFX and keeps the ADR. A-1 to A-3 amended. § 1 no longer calls the Feature deferred. § 5 row 2, any work before the deferral was lifted, is replaced by the exclusion of specifications as site content. OQ-3 and OQ-4 opened.
- 2026-12-05, the repository owner resolved OQ-3 and OQ-4 ([decision 0002](decisions/0002-the-site-publishes-from-each-release-to-the-default-pages-address.md)). Correction: decision 0001 and OQ-1's resolution say the repository is private; `gh repo view` reported it `PUBLIC` on 2026-12-05, and decision 0001 is left as written. B-002 amended: it read "Given the site builds in CI" and "through a CI pipeline to a public URL", and now names a release and the repository's default GitHub Pages address; item `0408` carries it and is in progress, so its Status stays `Active`. A-3 amended. § 5 rows 3 and 4 added. The `@B-002` scenario amended to match.

## 11. Open Questions

<!-- last written by: spec-author, 2026-12-05 (OQ-3 and OQ-4 resolved, decision 0002) -->

| ID   | Question                                                                                                                                                                            | Blocks | Resolution                                                                                                                                                                                                                       |
| ---- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| OQ-1 | Where is the site hosted and published - GitHub Pages or another target? Deferred until this Feature is unblocked.                                                                  | B-002  | Resolved 2026-11-06 by the repository owner (decision 0001): GitHub Pages, published from CI. The repository is private today, so a public URL depends on the owner's GitHub plan (OQ-3).                                        |
| OQ-2 | Which static-site framework? astro.build is a candidate only (A-1); the answer is an ADR with the alternatives considered (C-2).                                                    | B-001  | Resolved 2026-11-06 by the repository owner (`0002-F1` decision 0002): DocFX. Considered and turned down: Astro Starlight. The ADR C-2 asks for is still written before design starts.                                           |
| OQ-3 | The repository is private. Does the owner's GitHub plan let a GitHub Pages site from it be read at a public URL, or does the repository become public before the site is published? | B-002  | Resolved 2026-12-05 by the repository owner (decision 0002): "the repository is public; the site is served at the default GitHub Pages address." Pages is not yet enabled on the repository; enabling it is the owner's setting. |
| OQ-4 | Does CI publish the site on each push to `main`, or from each release? The first shows what `main` builds; the second shows what the shipped tool accepts.                          | B-002  | Resolved 2026-12-05 by the repository owner (decision 0002): "Publish from the Release target in release.yml." A push to `main` publishes nothing.                                                                               |

## 12. Sign-off

<!-- last written by: spec-reviewer, 2026-12-04 (item 0407) -->

| Section     | Status | Reviewer      | Note                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| ----------- | ------ | ------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1-5         | 🟢     | spec-reviewer | Round 1 (2026-12-04) - approved, reviewing `origin/main...5158a50f` for item 0407. The diff changes no claim, constraint, out-of-scope row or open question; B-003 stays withdrawn with its number retired, and no id is renumbered. Nothing in § 5 is delivered: the content globs take only top-level `docs/*.md`, so `docs/.spec/`, `docs/site/.spec/`, `docs/rules/` and `docs/.issue/` are not pages, and the API reference is read from `.artifacts/api` as `ApiReference` writes it (row 1, C-1). Publishing (B-002) is left to item `0408`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| 6-9, B-001  | 🟢     | spec-reviewer | Round 1 (2026-12-04) - approved for B-001; B-002 is still pending, so `spec_status` is not flipped. § 6 and § 7 match the diff and accepted ADR-0037, whose decisions 5 and 6 leave the site's `build` section and its handling of `source_base_path` to this item, so no ADR is owed (C-2): `docs/docfx.json` gains `build` with three content entries, `disableGitFeatures` `true` and output `../.artifacts/site`; `DocumentationSite` depends on `ApiReference`, empties `.artifacts/site/`, runs only `docfx build` and deletes `manifest.json`; no workflow and no default-build target names it. `docs/site/toc.yml` and `docs/site/index.md` are configuration: two links to the index and the generated reference, and a header with `redirect_url` and no body. The site on disk from this branch has 16 HTML pages at its root, 14 one per top-level `docs/*.md` plus `index.html` and `toc.html`; no machine path, no ISO timestamp, no `manifest.json`; its only repository links are in `docs/roadmap.md`'s own text (`0002-F1` C-4). The five `DocumentationSiteIntegrationTests` and the `@B-001` scenario ran and passed under `net11.0`, with `@B-002` skipped as § 8 says; the test class has its one `Tier` trait; the steps add nothing on `Never add`; no inline comment, absolute path or vendor name is committed; every commit opens `Delivers 0407`. § 9 `Partial` is right and matches `0002-F1`'s B-002 and B-004: § 8 names the code read, and the emptying, the `build`-only command and the `manifest.json` deletion are pinned only through a run of the entry script. Non-blocking (implementer, then test-writer): a seam shaped like `SelfCheckTool` with a unit test would make the row `Covered`. Non-blocking (test-writer): no test asserts that `DocumentationSite` stays out of `Default`, and no test runs the target twice to show C-4's byte-for-byte determinism; § 8 records both gaps. Non-blocking (implementer): `specht-conventions` § Build and test still lists neither `ApiReference` nor `DocumentationSite`. |
| Tasks, 0407 | 🟡     | spec-reviewer | Round 1 (2026-12-04) - `0407` carries B-001 once and stores no `priority`, `rank` or `blocks`. Its § 9 criterion holds and C-1, C-2 and `0002-F1` C-4 are preserved. The item is still `in-progress` with `closed` `null`; it must be `done` with its `closed` date before the pull request opens. The reviewer did not run `./build.sh Format`, `./build.sh Specht` or `./build.sh`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |

## Tasks

Cut 2026-11-06 into [`../.issue/`](../.issue/), on the repository owner's ruling of that date: `0407` carries B-001 and `0408` carries B-002.

## Scoring

| Field | Value | Basis                                                                                                                      |
| ----- | ----- | -------------------------------------------------------------------------------------------------------------------------- |
| value | 3     | Carried from the owner's intake scoring, 2026-09-29: a real but deferred need - a published site, not the tool's function. |
| risk  | 3     | Carried from the same scoring: undecided framework (C-2) and hosting target (OQ-1, OQ-2). rank = 3×20 − 3×3 + 0×5 = 51.    |

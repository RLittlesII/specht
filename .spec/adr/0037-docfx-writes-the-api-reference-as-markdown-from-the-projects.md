---
title: "ADR-0037: DocFX writes the API reference as Markdown from the projects"
description: "DocFX, the owner's ruling in 0002-F1 decision 0002, generates the API reference and builds the documentation site; Astro Starlight with a separate XML-to-Markdown generator is the alternative turned down. DocFX 2.82.0 is pinned in the local tool manifest, reads src/specht and src/tool as projects at net11.0, and writes Markdown under .artifacts/api/ with git features off, so the reference carries no path, branch or timestamp. Accepted."
type: adr
---

# ADR-0037: DocFX writes the API reference as Markdown from the projects

## Status

accepted - 2026-12-04. Decider: the repository owner, answering in session
the question "Do you accept ADR-0037 as written, Markdown output and the log
reading of C-4 included?" with "Accept ADR-0037". Proposed the same day by
implementer, for item `0405`. The owner's earlier ruling is the framework:
DocFX generates the API reference and builds the documentation site (`0002-F1`
[decision 0002](../../docs/.spec/decisions/0002-docfx-generates-the-api-reference.md),
2026-11-06, resolving `0002-F1` OQ-1's generator half and `0002-F2` OQ-2).
This record does not re-decide it. The output format, the inputs, the
framework read, the pin and the configuration were implementer's proposal,
accepted as written; `0002-F1` OQ-1 left the format to implementer.

It is the record `0002-F2` C-2 asks for before the site's design starts, and
the site's item `0407` cites it.

## Context

- `0002-F1` B-002: the build's documentation target writes an API reference
  generated from the XML doc comments of the current public surface under
  `.artifacts/`. B-004: the target publishes nothing. C-1: generation is a
  NUKE target. C-2: the output is a build artifact only. C-4: the reference
  is deterministic, carries no absolute path or timestamp, and is never
  committed.
- `0055-F1` C-5: a target writes only under `.artifacts/`, `bin/` and `obj/`.
- `global.json` pins SDK `11.0.100`; every project but `.build` targets
  `net10.0` and `net11.0`. `Directory.Build.props` sets
  `GenerateDocumentationFile` for every project, with `CS1591` suppressed
  until `0404`.
- A spike on 2026-12-04 ran DocFX `2.82.0`, installed into a throwaway tool
  manifest under `.artifacts/`, against `src/specht/specht.csproj` and
  `src/tool/tool.csproj`. Its observations:
  - The package ships `net10.0` and `net11.0` builds. `docfx metadata` reads
    the two projects from source on SDK `11.0.100` and exports 305 items in
    about 17 seconds. No build of the assemblies and no XML documentation
    file is needed; the assembly-and-XML route was not tried because the
    project route worked.
  - With no `TargetFramework` property DocFX reads `net10.0`. One page,
    `Specht.Tool.Features.ShippedFiles`, renders a regular-expression
    constant differently under `net10.0` and `net11.0`; every other page is
    the same.
  - The default format, ManagedReference YAML, writes a `source` block per
    member. In a worktree its `path` is the absolute path of the declaring
    file (268 files). In a plain clone with a remote it is relative to the
    configuration, beside a `remote` block naming the repository URL and the
    current branch. With `disableGitFeatures: true` the `source` block is not
    written.
  - `outputFormat: markdown` writes one page per namespace and type and a
    `toc.yml`: no `source` block, no repository path, no branch, no commit of
    this repository and no timestamp, in a worktree and in a clone with a
    remote alike. Its links are to `learn.microsoft.com` for framework types
    and, for one referenced package type, to that package's source at the
    commit its pinned version records.
  - Two runs of the Markdown form are byte-identical, and the same with
    `disableGitFeatures: true`.
  - `dest` resolves against the configuration file, and DocFX writes nothing
    beside the configuration and nothing under `src/` outside `bin/` and
    `obj/`.
  - DocFX's own log names files by absolute path in its warnings. The spike
    logged 27, all "Duplicate parameter", from members in
    `src/specht/Discovery/SpechtDiscovery.cs` that carry `<inheritdoc />`
    beside their own `<param>` tags.
  - `docfx build` over the Markdown output with the default and modern
    templates renders it as pages with no warning, and writes a
    `manifest.json` whose `source_base_path` is the absolute path of the
    build's folder.

## Decision drivers

- C-4: the reference must be the same bytes for the same tree, on any
  machine and any branch, with no path and no timestamp.
- B-002: the reference is something a person reads under `.artifacts/`, not
  an intermediate only a later build can read.
- One tool for the reference and the site, the owner's reason for DocFX
  (decision 0002).
- A pinned tool, never a floating version (item `0405`).

## Considered options

The framework, already ruled by the owner and recorded here as `0002-F2`
C-2 asks:

1. DocFX for the reference and the site. One .NET tool, run as a NUKE
   target, and no Node toolchain.
2. Astro Starlight for the site, with a separate generator turning the XML
   doc comments into Markdown. Turned down by the owner: it needs Node and a
   second tool to produce the reference DocFX produces.

The trade-off taken: DocFX's templates and theming are its own and less
flexible than a Node site framework's, in exchange for one .NET tool, pinned
like the others, and no second toolchain in the build.

The reference's format, implementer's:

1. ManagedReference YAML, DocFX's default. The input DocFX's own site build
   resolves cross-references from, but not a page a person reads, and it
   needs git features off to meet C-4.
2. Markdown, `outputFormat: markdown`. Readable as it lies under
   `.artifacts/`, free of paths and branches with git features on or off,
   and a page set `docfx build` renders.
3. HTML through `docfx build`. A site build in this Feature's target, which
   C-2 rules out, and its `manifest.json` carries an absolute path.

The input, implementer's:

1. The projects, read from source. Works on SDK `11.0.100`.
2. The built assemblies with their XML documentation files. Needs a build
   first, and is the fallback were the project route to fail on a later SDK.

## Decision

1. **DocFX is pinned as a local tool.** `.config/dotnet-tools.json` gains
   `docfx` at `2.82.0` with `rollForward` `false`, beside `husky`, `nbgv` and
   `specht.tool`; `Restore`'s `dotnet tool restore` installs it and the
   target runs it as `dotnet docfx`. No global install and no floating
   version. A version bump is a pull request that re-runs the target.
2. **The reference is generated from the projects.** DocFX reads
   `src/specht/specht.csproj` and `src/tool/tool.csproj` from source, with
   `TargetFramework` `net11.0`, the framework the build's tests run under.
   One framework, because the two targets have one public surface and one
   page differs between them.
3. **The format is Markdown.** `outputFormat: markdown`, written to
   `.artifacts/api/`, one page per namespace and type and a `toc.yml`.
4. **C-4 is met by the format and one setting.** The Markdown form writes no
   source location; `disableGitFeatures: true` keeps DocFX from reading the
   repository's remote, branch and commit at all, so a later DocFX that adds
   source links to the Markdown form still writes none. The target empties
   `.artifacts/api/` before it runs, so a removed type leaves no page.
   `.artifacts/` is ignored by git.
5. **One configuration, `docs/docfx.json`, holds the `metadata` section
   only.** `docfx metadata` reads only that section, so this Feature's
   target cannot build a site. `0002-F2`'s site build adds its `build`
   section to the same file in item `0407`.
6. **The site is DocFX's, from the same pinned tool.** How it consumes the
   reference, the Markdown pages or a ManagedReference run of its own, and
   how it keeps the absolute `source_base_path` out of what it publishes, are
   `0407`'s design.

## Consequences

Gained:

- A reference a person can open under `.artifacts/api/` without a site
  build.
- The same bytes on every machine and branch, so `0406`'s default build can
  carry it with nothing to strip.
- No build of the assemblies before the reference, and no dependency on
  `0404`'s documentation-file change.

Paid:

- About 17 seconds per run; `0406` adds it to the default build.
- DocFX's log lines carry absolute paths. They are the build log, not the
  artifact, as `dotnet build`'s warnings are; C-4 holds of the artifact.
- The 27 "Duplicate parameter" warnings stand until the comments in
  `SpechtDiscovery.cs` drop either `<inheritdoc />` or their own tags; no
  claim makes them fail the target.
- The Markdown form gives up DocFX's cross-reference map (`xrefmap.yml`)
  between the reference and other pages, which the YAML form feeds a site
  build.
- A second framework's reference is not generated; a `net10.0`-only member
  would not appear.

## What would reverse it

- A DocFX version or SDK on which the project route fails: read the built
  assemblies and their XML documentation files instead, and amend decision 2.
- The site needs cross-references the Markdown form cannot give: `0407`
  generates ManagedReference YAML with git features off for its own build,
  and this record's decision 3 stands for the artifact, or a later record
  moves the artifact to YAML.
- The two targets' public surfaces diverge: generate per framework and amend
  decision 2.
- A later owner ruling reverses decision 0002 and replaces DocFX: a new
  record supersedes this one.

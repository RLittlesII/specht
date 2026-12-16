---
title: "Specht.CodeAnalysis package"
description: "Install the Specht analyzer and code fixes into a consumer project"
type: reference
---

# Specht.CodeAnalysis

Install `Specht.CodeAnalysis` as a private `PackageReference` in projects that
should load the analyzer and code fixes. The package includes MSBuild integration
that finds the nearest `.specht/manifest.json` above the project directory and
supplies consumer analysis inputs to Roslyn.

```xml
<PackageReference Include="Specht.CodeAnalysis" Version="$(SpechtVersion)" PrivateAssets="all" />
```

Set `SpechtRoot` when the project is outside the repository tree or when the
nearest manifest is not the intended repository. Add extra input files through
`SpechtAdditionalRecords`; each item must set `SpechtInputKind` to the input role
and may set `SpechtRelativePath` when the path cannot be derived from the root.
Add `SpechtTestEvidence` items for explicit test evidence; the package delivers
them under the `test-evidence` input kind. Declare both item types in the project
body.

Installing the package selects no traceability analysis; the manifest's
`codeAnalysis` section does. A manifest without it reports
[SPCT0014](docs/SPCT0014.md), an information notice, and no traceability
finding. With no manifest above the project, the build's warning is the only
signal.

On a clean checkout no evidence exists yet. The first build recognises test methods
provisionally and succeeds with mandatory enforcement and warnings as errors. Run
`dotnet test --list-tests`, then `dotnet test`; the logger writes
`obj/specht-test-evidence/<project>-<framework>.json`. Supply that file as
`SpechtTestEvidence` to rebuild with authoritative recognition, and run `specht
evidence obj/specht-test-evidence` to reconcile. An artifact that does
not match the build's project, framework, configuration, sources or policy is
ignored and recognition stays provisional.

For an xUnit v2/VSTest test project the package registers the `specht` VSTest
logger: it adds its `build/vstest/<tfm>` folder to `VSTestTestAdapterPath` and
`specht` to `VSTestLogger`. Passing `--logger` or `--settings` on `dotnet test`
replaces the registered logger, so no evidence is written unless the command also
names `--logger specht`.

`SpechtCollectTestEvidence` defaults to `true`. Set it to `false`, in any letter
case, to drop the runner integration and keep the analyzer: no MTP builder hook,
`Specht.TestEvidence.Mtp.dll` reference or `specht-collector/` output files, no
`specht` logger or `build/vstest/` adapter path, and no runner configuration. `SpechtTestEvidence` and every other input still
reach the analysis, so evidence collected another way still counts. An opted-out
project reads as one with no evidence collected: recognition stays provisional
and `specht evidence` reports incomplete.

```xml
<PropertyGroup>
  <SpechtCollectTestEvidence>false</SpechtCollectTestEvidence>
</PropertyGroup>
```

For tagged `.feature` files as the claim catalogue, see
[native Gherkin claim input](https://github.com/RLittlesII/specht/blob/main/docs/native-gherkin-claims.md)
for manifest settings and the clean-checkout evidence sequence.

Diagnostic severity and suppression use standard Roslyn configuration. The
package adds no application runtime dependency.

Only a project and target framework that a `codeAnalysis.projects` entry
declares is analysed. A project or target framework left out of `projects`,
or every compilation when `projects` is empty, reports
[SPCT0015](docs/SPCT0015.md) once, at information severity: its bindings are
not validated and nothing in it counts as coverage.

The package also rejects ordinary `//` comments on class and method declaration
surfaces with [SPCT0013](docs/SPCT0013.md), an enabled warning that needs no
manifest or specification inputs. XML documentation (`///`) remains allowed;
bodies, separate file headers and suppression explanations remain outside this rule.

## Compiler and build setup

The analyzer reads `<spec>`, `<implements>`, `<verifies>` and `<follows>` from
structured XML documentation, which the compiler builds only when the project
generates a documentation file. Without it `///` lines are ordinary comments:
no binding is read, and SPCT0013 reports them on declarations. The package does
not change parse options. Set the property in each project that carries links:

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <NoWarn>$(NoWarn);CS1591</NoWarn>
</PropertyGroup>
```

Generating the file turns on CS1591 for every undocumented public member, an
error under `TreatWarningsAsErrors`. Specht needs the parsing, not CS1591:
add it to `NoWarn` unless the project already enforces documented members.
Setting `DocumentationMode` alone has no effect.

SPCT0001 and SPCT0014 are reported on an AdditionalFile, such as
`.specht/manifest.json`, and SPCT0010 to SPCT0012 on a `.feature` claim file, not on C# source.
`.editorconfig` sections, `[*]` included, do not reach them. Set their severity
in a global analyzer configuration file, or suppress them with `NoWarn`. Under
`TreatWarningsAsErrors` a `warning` still fails the build, so lower SPCT0001 to
`suggestion` or `none`:

```xml
<ItemGroup>
  <GlobalAnalyzerConfigFiles Include="$(MSBuildThisFileDirectory)specht.globalconfig" />
</ItemGroup>
```

```ini
is_global = true
dotnet_diagnostic.SPCT0001.severity = suggestion
```

Diagnostics reported on C# source follow ordinary `.editorconfig` sections.

### Schema files

The package delivers each file under `.specht/schema/` as a schema. A file the
manifest's `frontmatterSchemas` names is the schema for each kind that names
it; any other file is the schema its name gives, less `.schema.json` or
`.json`, unless `frontmatterSchemas` names a file for that kind. A file the
manifest names for the Feature, ADR or configuration schema must be present, or
an input set explicitly to that kind must stand in for it, or SPCT0001 reports
it. To use a schema from elsewhere, set its kind explicitly; that wins over the
manifest:

```xml
<ItemGroup>
  <SpechtAdditionalRecords Include="contracts/feature.json" SpechtInputKind="schema:feature" />
</ItemGroup>
```

### Excluded inputs

The analyzer drops a delivered specification under a directory the manifest's
`exclusions` names, the checker's two forms: a bare name at any depth, or a path
from the root when the entry begins with `/`. It is dropped however it was
delivered, `SpechtAdditionalRecords` included; a Feature the `codeAnalysis`
policy selects whose specification is dropped is SPCT0001. Scenario and ADR
inputs stay as delivered. With no `exclusions` key nothing more is dropped.

`SpechtInputExclude` keeps the package's inputs, schema files included, out of
the build; the package appends its build and tool folders to it. Set it before
the import or extend it in the project body:

```xml
<PropertyGroup>
  <SpechtInputExclude>$(SpechtInputExclude);$(SpechtRoot)/docs/**</SpechtInputExclude>
</PropertyGroup>
```

### Mappings and checker obligations

`codeAnalysis.mappings` tells the analyzer, and `specht evidence`, where to
read; no check rule reads it. A mapping does not change what the check
requires. Id grammars
describe the specification tree, so they stay at the top level, read by both
([ADR-0023](https://github.com/RLittlesII/specht/blob/main/.spec/adr/0023-codeanalysis-is-the-only-csharp-specific-manifest-section.md)):
`identifiers.feature` and `identifiers.epic`, and from schema `0.4.0` the claim
record `ids.claim`, mapped as `/ids/claim`
([configuration](https://github.com/RLittlesII/specht/blob/main/docs/configuration.md#id-records)).
Declaring `identifiers.epic` for the analyzer also makes the checker read the
tree as having epics: it requires the epic frontmatter schema and, under a
recorded `spechtSchema`, an `epic` hash. When the tree has epics, meet those
obligations; when it has none, declare no epic grammar and select Features
without `epic`. A grammar copied under `codeAnalysis` hides it from the checker
and leaves two settings to disagree.

See the [diagnostic reference](docs/README.md) for each published diagnostic,
its reporting conditions, and available code fixes.

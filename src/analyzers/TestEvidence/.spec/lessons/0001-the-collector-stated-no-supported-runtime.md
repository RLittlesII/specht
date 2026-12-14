---
title: "Lesson 0001: The collector stated no supported runtime or platform version"
description: "The MTP collector aborted a net10.0 session and broke a build on Microsoft.Testing.Platform 2.5.2 because no claim said which frameworks and platform versions it supports"
type: lesson
kind: product
---

# Lesson 0001: The collector stated no supported runtime or platform version

**Date:** 2026-12-13
**Kind:** product

## Symptom

Report #651, reproduced by spike 0456 on a synthetic consumer of the published
`Specht.CodeAnalysis` `0.9.1-preview`, showed two failures. A net10.0 xUnit v3
MTP test project aborted `dotnet test` with exit 134: the collector's static
initialization could not load System.Text.Json 11.0.0.0, and no test ran. A
test project resolving Microsoft.Testing.Platform 2.5.2 failed to compile with
CS1705, because the runner assembly referenced 2.5.3.0, with MSB3277 conflicts
for Microsoft.Testing.Platform and System.Text.Json.

## Root cause

The runner folder shipped the collector compiled against System.Text.Json 11
without that assembly, and the net10.0 shared framework carries 10. The runner
assembly was a plain compile reference built against the repository's own
Microsoft.Testing.Platform patch, whose assembly version tracks the patch.

The specification left both open. § 7 "First-party build and runner
collection" said the targets place and register the collector for MTP test
applications, and stated no target framework, no Microsoft.Testing.Platform
version and no effect on the consumer's resolved dependencies. No claim
covered the collector's runtime, so the packed consumer was never built on
net10.0 or an older 2.x.

## Spec delta

B-031 to B-037 state the supported shape: net10.0 and net11.0 on
Microsoft.Testing.Platform 2.x from 2.0.0, an older supported 2.x compiling
cleanly, only the registration assembly referenced, the consumer's resolved
versions unchanged, no registration on another framework, and a failing
collector that neither fails the session nor writes an artifact. C-6 rules out
moving a consumer's resolved dependency, and § 5 rows 10 and 11 exclude other
platform majors and the VSTest logger's runtime.
[Decision 0011](../decisions/0011-mtp-collector-supported-range-and-isolation.md)
records the range and the isolation.

## Claim

- [0201-F3 B-031 and B-032](../README.md#9-traceability-matrix) — § 9.

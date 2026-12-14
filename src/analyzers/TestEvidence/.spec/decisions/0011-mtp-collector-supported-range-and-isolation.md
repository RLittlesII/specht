---
title: "Decision 0011: The MTP collector's supported range and isolation"
description: "The MTP collector supports net10.0 and net11.0 test applications on Microsoft.Testing.Platform 2.x from 2.0.0, references only a registration assembly at compile time, loads the collector in isolation, and never fails the session"
type: decision
---

# Decision 0011: The MTP collector's supported range and isolation

**Date:** 2026-12-13
**Decided by:** The delivery of item 0481, from spike 0456's reproduction of
report #651; recorded by spec-author. Not an owner ruling.

## The call

1. The MTP collector supports Microsoft.Testing.Platform test applications that
   target net10.0 or net11.0 on Microsoft.Testing.Platform 2.0.0 or a later 2.x.
2. On any other target framework the package registers no collector and adds
   no reference.
3. Microsoft.Testing.Platform 1.x, and any major other than 2, is not
   supported.
4. The package adds one runner assembly to the consumer's compile references:
   a registration assembly built per target framework against
   Microsoft.Testing.Platform 2.0.0 and the shared framework only.
5. The collector and its own dependencies sit beside the test output without a
   compile reference. The registration loads them in an isolated load context
   that resolves from their folder and defers Microsoft.Testing.Platform and the
   shared framework to the application's own.
6. A collector failure, a load failure included, never aborts the session or
   changes its outcome; no evidence artifact is written for that session.

## Why

Report #651 measured two failures on the published package. The collector
needs System.Text.Json 11 and the net10.0 shared framework carries 10, and the
runner folder ships none, so its static initialization aborts a net10.0 session
before any test runs. The runner assembly referenced Microsoft.Testing.Platform
at the version the repository builds with, and that assembly version tracks
the patch, so a consumer resolving 2.5.2 failed to compile against 2.5.3, with
assembly version conflicts for Microsoft.Testing.Platform and System.Text.Json
from the plain compile references.

The analyzer project targets netstandard2.0 and its JSON dependency requires
System.Text.Json and System.Collections.Immutable 11, so the collector cannot
drop to the net10.0 versions. Isolating the collector's closure leaves the
consumer's resolved versions untouched; compiling the registration against the
lowest 2.x makes every later 2.x a compatible reference. Reading the targets
also showed that the builder hook was registered on every target framework
while the reference existed only for net10.0 and net11.0, so another framework
could not compile its generated entry point.

## Rejected

- Shipping System.Text.Json 11 in the runner folder as a compile reference: it
  moves the consumer's resolved version (C-6) and keeps the version conflicts.
- Building the runner against the consumer's Microsoft.Testing.Platform patch:
  the package cannot know it, and each later patch would break older consumers.

## Affects

B-031 to B-037; C-6; § 5 rows 10 and 11; § 7 "First-party build and runner
collection"; OQ-12; item 0481; lesson 0001.

## Reversal

None.

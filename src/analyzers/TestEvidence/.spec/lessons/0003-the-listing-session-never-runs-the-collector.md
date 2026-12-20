---
title: "Lesson 0003: The listing session never runs the MTP collector"
description: "B-045's first design expected an MTP --list-tests session to record discovery complete, but the platform builds no data consumer or session handler for a listing request, so no artifact is ever written there"
type: lesson
kind: product
---

# Lesson 0003: The listing session never runs the MTP collector

**Date:** 2026-12-20
**Kind:** product

## Symptom

Under OQ-13's first resolution, option (A), § 7 expected the MTP
`dotnet test --list-tests` session to write an artifact with discovery
`complete`, and treated the missing write, seen in item 0450's reproduction
(§ 10, 2026-12-14), as a collector defect for item 0497 to find. Delivering
0497 found that no artifact is ever written in a listing session.

## Root cause

Microsoft.Testing.Platform 2.5.3 builds data consumers and test-session
lifetime handlers in `TestHostBuilder.BuildTestFrameworkCoreAsync` only when
`IsForDiscoveryRequest` is false, and `--list-tests` sets it. Neither
`TestEvidenceMtpCollector` nor `TestEvidenceMtpSessionHandler` is constructed
in a listing session, so there is no defect in the collector. B-045's design
rested on a platform behaviour that had not been observed: the 2026-12-14
reproduction recorded that the cause was not investigated.

## Spec delta

OQ-13 is re-resolved to option (B), in specification commit `50286395`: a run
with no command-line test filter, in which the runner supplied every case,
records discovery complete. B-045 is amended in place, keeping its id, and
§ 5 row 15 excludes extension-supplied filters. § 7 records the platform cause.

## Claim

- [0201-F3 B-045](../README.md#9-traceability-matrix) — § 9.

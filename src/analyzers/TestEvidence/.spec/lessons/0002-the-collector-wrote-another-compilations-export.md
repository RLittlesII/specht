---
title: "Lesson 0002: The collector wrote another compilation's export as the test artifact"
description: "The MTP collector wrote a referenced production assembly's export at the test project's artifact path and recorded no assembly path, because no claim said which export or which path it takes"
type: lesson
kind: product
---

# Lesson 0002: The collector wrote another compilation's export as the test artifact

**Date:** 2026-12-17
**Kind:** product

## Symptom

Item 0450's reproduction (§ 10, 2026-12-14): when the test assembly carried no
compilation export, the MTP collector wrote a referenced production assembly's
export at the test project's artifact path, under that assembly's identity. It
recorded no assembly path, so `specht evidence` could not establish the
artifact's bytes and marked every MTP artifact stale.

## Root cause

The collector took the first loaded assembly carrying an export, and took the
assembly path from the export, where it is null. No claim said which export the
collector reads or which assembly path it records.

## Spec delta

B-042 to B-044 state that the collector reads only the test application's own
export, writes no test artifact without it, and records the test assembly's
repository-relative path.
[Decision 0012](../decisions/0012-compilation-only-artifacts-and-the-test-applications-own-export.md)
point 3 records the call.

## Claim

- [0201-F3 B-042, B-043 and B-044](../README.md#9-traceability-matrix) — § 9,
  through § 8's planned tests.

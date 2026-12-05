---
title: "Decision 0003: The API reference runs in the release build, not every build"
description: "The repository owner ruled that API reference generation is part of the build but only of the release build, through NUKE targeting; B-005 moves generation from the default build to Release and leaves enforcement on every compile"
type: decision
---

# Decision 0003: The API reference runs in the release build, not every build

**Date:** 2026-12-05
**Decided by:** spec-author, on the repository owner's review of pull request #984 (review 6203821036); only the quoted words are the owner's, and what is marked spec-author's below was not put to the owner

## The call

The repository owner wrote, reviewing pull request #984 on 2026-12-05 (review 6203821036):

> This seems fundamentally wrong. Yes we want the Api Reference to be part of
> the build. But they way you have it configured it's part of EVERY build. I
> feel like it's ONLY relevant in the release build. Can we reconcile this and
> still use proper nuke targeting?

What the owner wrote, and nothing more:

- A statement: the API reference is wanted as part of the build, and as
  configured in pull request #984 it is part of every build.
- A stated view, "I feel like": it is only relevant in the release build.
- A request, put as a question: reconcile this and still use proper NUKE
  targeting.

Spec-author's, reading that view and request, not the owner's:

- **The release build is the `Release` target** in
  `.build/SpechtBuild.Release.cs`, and generation joins it as a dependency.
- **B-005 is amended in place.** Generation (B-002's target) runs as part of
  `Release`, not of `./build.sh`'s default target. Enforcement (B-001,
  `CS1591`) is unchanged: it is part of every compile, the default build
  included. The owner spoke of the API reference only.
- **The `@B-005` scenario is retitled** to the release build, and an
  `@boundary` scenario states that the default build does not run the
  documentation target.
- **The documentation target still runs alone when named**, as B-002 and
  B-004's scenarios run it.
- **In CI, only the release workflow runs it.** The workflows that invoke the
  default build's graph lose the step; the workflow that invokes `Release`
  keeps it. Both are generated, so this follows from the graph (C-1) and is
  `implementer`'s to design in § 6 and § 7.

## Why

The owner's words above, read by spec-author as the direction to follow. Spec-author's reading of "the build" in B-005's old
text was `./build.sh` with no target; the owner's is the release build.

## Rejected

- **Generation on the default build** (item `0406` as first delivered, pull
  request #984): rejected by the owner as part of every build.
- **A workflow step outside the build graph** (spec-author's, not put to the
  owner): the owner asked for NUKE targeting, and C-1 rules it out.

## Affects

B-005 (amended), the `@B-005` scenarios, item `0406`; § 6 rows 10 and 11 and
§ 7's documentation-in-the-build design, owed by `implementer`; § 9's B-005
row, owed by `test-writer`.

## Reversal

None.

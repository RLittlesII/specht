---
title: "Decision 0011: the pages job also holds id-token write"
description: "Accepted by the owner 2026-12-06: 0002-F2's pages job in release.yml deploys the documentation site with GitHub's OIDC token, so C-7 lets it hold id-token write beside pages write and nothing else; proposed by spec-author from 0002-F2 decision 0002"
type: decision
---

# Decision 0011: the pages job also holds id-token write

**Status:** accepted 2026-12-06 by the repository owner: "Yes, approve C-7".
In force from that date. The owner gave the ruling in a working session on
2026-12-06, after PR #989 had merged; no pull-request review carries it.

**Date:** 2026-12-05, proposed; 2026-12-06, accepted
**Proposed by:** spec-author, reading `0002-F2` decision 0002 for item 0408
**Decided by:** the repository owner, 2026-12-06: "Yes, approve C-7"

## The question

The owner ruled `0002-F2` OQ-4 "From each release", whose option read:
"Publish from the Release target in release.yml. This matches where the API
reference now runs." (`0002-F2` decision 0002). Item 0408 builds it as a
`pages` job in `release.yml` (`0002-F2` B-002, § 7 "Publishing"). Its last
step, `actions/deploy-pages`, authenticates with the workflow's OIDC token, so
the job needs `id-token: write` beside `pages: write`.

C-7, as it read on 2026-12-05, granted `id-token: write` to the `publish` job
only, and said every other job held neither it nor contents write. The `pages`
job broke C-7 as written. The owner had ruled where the site publishes from,
not on C-7.

## The decision

1. **The `pages` job may hold `id-token: write`.** C-7 names it beside
   `publish` as the only jobs granted it.
2. **The `pages` job holds `pages: write` and `id-token: write` and no other
   scope**: no contents write, no package write.
3. **C-7's other grants are unchanged.** `publish` keeps `id-token: write`,
   `release` alone holds contents write, and no job holds package write.

## Why

A workflow that publishes the site from each release needs a job in it that
holds the OIDC token `deploy-pages` asks for. C-7 exists so that no job that
runs the repository's code or creates the Release can obtain a nuget.org push
key. The `pages` job runs no target and checks nothing out (`0002-F2` § 7), so
its grant does not reach a gate, the Release step or `0109-F5`'s comparison.

## Rejected

- **A second workflow for the site.** It would leave C-7 as written, at the
  cost of the owner's ruling, which names `release.yml`.
- **Leaving C-7 as written.** The `pages` job could not deploy.

## Not changed

- **The description and § 1, "nothing else publishes".** § 1 names the
  failure state of a package pushed by hand, and C-1 states the rule: a
  package reaches a feed only through a pushed `v*` tag and this Feature's
  run. The site is no package, and the `pages` job is `0002-F2`'s, not this
  Feature's.
- **B-002, B-005 and B-008.** The `pages` job needs `release` and runs only
  for a pushed `v*` tag, so a failed gate, a branch push or a dry run skips it.
- **§ 5 rows 7 and 8.** The `pages` job runs no target, and is a job of the
  same run, not a second workflow.
- **C-9.** It names the `build`, `release` and `publish` jobs only.

## Consequences

The `pages` job runs on the self-hosted pool, `[self-hosted, macOS, ARM64]`
(`0002-F2` § 7), so `0109-F5` C-12, which rules out a further runner provider
in the release run for any job but `publish`, is untouched.

## Affects

- `0055-F6`: C-7 amended, in force from 2026-12-06; § 10 entry.
- `0002-F2`: B-002 and item 0408, which this permits.
- `0055-F6` § 7 and § 8, which said `id-token: write` appeared in the
  `publish` job alone, now name the `pages` job beside it; their owners
  updated them in item 0408.

## Reversal

None.

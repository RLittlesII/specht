---
title: "Decision 0002: The site publishes from each release to the default Pages address"
description: "The owner ruled that the site publishes from the Release target in release.yml and is served at the repository's default GitHub Pages address; the repository is public"
type: decision
---

# Decision 0002: The site publishes from each release to the default Pages address

**Date:** 2026-12-05
**Decided by:** the repository owner, choosing between offered options; what is marked spec-author's below was not put to the owner

## The call

The repository owner ruled, 2026-12-05:

1. **OQ-4: from each release.** The owner chose "From each release", whose
   option read: "Publish from the Release target in release.yml. This matches
   where the API reference now runs."
2. **OQ-3: yes, the default Pages URL.** The owner chose "Yes, default Pages
   URL", whose option read: "Resolve OQ-3: the repository is public; the site
   is served at the default GitHub Pages address."

Checked 2026-12-05, not a ruling: `gh repo view` reports the repository
`PUBLIC`. GitHub Pages is not yet enabled on it; the Pages API returns 404.
Decision 0001's "the repository is private today" was true when written and
is no longer.

Spec-author's, on those rulings:

- **A release is a pushed `v*` tag.** `release.yml`, generated from
  `.build/SpechtBuild.Release.cs`, runs on one; the Release target already
  depends on `ApiReference`.
- **The default GitHub Pages address of a project site is
  `https://<owner>.github.io/<repository>/`.** It is derived from the
  repository's owner and name, not from a release, so it stays the same
  across releases, as B-002 asks.
- **B-002 is narrowed, not split.** Its situation becomes a release building
  in CI and its URL the default Pages address; it still asserts one thing,
  that the site is published there.
- **A push to `main` publishes nothing.** That is the reading the owner's
  choice excludes; it is recorded in § 5 so it is not built.
- **Enabling Pages is the owner's repository setting,** not item `0408`'s
  code. Until it is enabled, a publish from a release has nowhere to deploy.

## Why

The owner's option text gives the reason for OQ-4: the Release target is
where the API reference now runs. For OQ-3 the owner recorded no reason
beyond the ruling.

## Rejected

- **Publishing on each push to `main`** (OQ-4's other option): the owner
  chose each release.
- **A custom domain:** not asked for; the owner chose the default address.

## Affects

B-002 (amended), A-3 (amended), § 5 row 3 (added), OQ-3 and OQ-4
(resolved), the `@B-002` scenario, item `0408`.

## Reversal

None.

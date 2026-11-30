---
title: "Decision 0008: B-010 and B-013 are restated to what is observable"
description: "B-010 names the path that could not be written rather than a reason, and B-013 states the one combination of input failures that can occur; no behaviour changes"
type: decision
---

# Decision 0008: B-010 and B-013 are restated to what is observable

**Date:** 2026-11-30
**Decided by:** `spec-author`, on the test-writer's and implementer's notes in
delivering items `0385` and `0386`; a restatement within decisions 0004 and
0005, not an owner call

## The call

1. B-010's "writes the reason on stderr" becomes "writes on stderr a line
   naming that path as not written". Decision 0004 call 3 took the line from
   `specht evidence`, which names its report and gives no cause. The file
   system's message is withheld because it carries an absolute path (C-4).
2. B-013 becomes "Given a `specht onboard` request without `--output` to which
   B-008, B-011 or B-012 also applies, this Feature reports only B-009's usage
   line and exits `2`." A root that is not a directory holds no manifest, and
   a root without a manifest holds no invalid one, so decision 0005's
   root-before-manifest order has no case that can occur. The usage-first
   order, the case that can, is unchanged.

## Why

A claim a test cannot fail is not a claim. The earlier wording of B-010 named
a cause the agreed precedent never printed, and B-013 ordered failures that
cannot occur together.

## Rejected

- **An open question for B-010.** Raising one would ask the owner to choose
  between the agreed precedent and a cause the agreement never chose.
- **Keeping the root-before-manifest order in B-013.** It states nothing a
  test can observe.

## Affects

- `0001-F15` B-010 and B-013, restated, ids kept; B-010's scenario step;
  B-013's examples aligned; items `0385` and `0386`, delivered, unchanged.

## Reversal

None.

---
title: "Lesson 0018: One open pull request per lane"
description: "Four open pull requests edited one specification at once, because the lane rule ordered a lane's items but did not hold the next one until the previous merged"
type: lesson
kind: process
---

# Lesson 0018: One open pull request per lane

**Date:** 2026-12-16
**Kind:** process

## Symptom

`/next` on 2026-12-14 put items 0482, 0483 and 0484 in one lane, all three
editing the 0201-F6 specification, `src/codeanalysis/.spec/README.md`. Item
0480, which edits the same specification, ran at the same time in a separate
session. One delivery session worked 0482, 0483 and 0484 in turn but opened
each pull request (#1028, #1029, #1030) before the previous one merged, beside
0480's #1027. Four open pull requests edited one specification's tables, so
every merge left the rest conflicting: each merged `main` in and rebuilt again.
After one merge the acceptance build failed: 0482 and 0483 each defined the
step text `Then no finding is reported for that binding`, fixed in 0483 commit
`4273175e`.

## Root cause

The lane rule said a lane's items run in rank order. Nothing said the next item
must not start, or its pull request open, until the previous one merged, so
"in sequence" was read as one session at a time, not one open pull request at
a time. And 0480, predicted to be in another lane, shared the write set; no
check of the open pull requests' files caught it before it was taken.

## Spec delta

None. No Feature specification changes and `specht`'s behaviour is untouched.
Item [`0503`](../../.issue/0503-one-open-pull-request-per-lane.yml) carries
the rule.

## Claim

None - a process lesson proves nothing about the tool. Review is what enforces
the rule under § Skill.

## Skill

`specht-conventions` `references/delivery.md` § "Choosing the next item",
**One open pull request per lane**: a lane holds at most one item in progress
or in review; the next is taken only after the previous pull request merges,
and branches from the updated `main`; two sessions never take from one lane; a
session given a lane's items waits for each merge; and an item whose write set
an open pull request edits waits. `next` § "Parallel lanes" and `deliver-change`
step 3 carry the portable form.

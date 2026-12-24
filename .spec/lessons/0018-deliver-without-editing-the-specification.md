---
title: "Lesson 0018: Deliver without editing the specification"
description: "Four open pull requests collided on one specification because each delivery also edited it; the specification is now written once, before the items, and a delivery changes none of it"
type: lesson
kind: process
---

# Lesson 0018: Deliver without editing the specification

**Date:** 2026-12-16
**Kind:** process

## Symptom

Items 0480, 0482, 0483 and 0484 deliver the 0201-F6 specification,
`src/codeanalysis/.spec/README.md`. Their pull requests, #1027 to #1030, were
open at once, and every merge left the rest conflicting on that file: each
merged `main` in and rebuilt again. After one merge the acceptance build
failed: 0482 and 0483 each defined the step text
`Then no finding is reported for that binding`, fixed in 0483 commit
`4273175e`.

## Root cause

Each delivery pull request also edited the specification: § 3, § 5, § 6, § 8,
§ 9, § 10, § 11 and § 12 between them. Four branches writing one file's tables
collide whatever order they run in. Holding each pull request until the
previous one merged would only hide that; it would not let two parts of one
Feature be built at once.

The repository owner, on pull request #1037: "This isn't about pull requests.
We should be able to work on two parts of a feature without causing merge
conflicts."

## Spec delta

None. No Feature specification changes and `specht`'s behaviour is untouched.
Item [`0503`](../../.issue/0503-deliver-without-editing-the-specification.yml)
carries the rule.

## Claim

None - a process lesson proves nothing about the tool. Review is what enforces
the rule under § Skill.

## Skill

`specht-conventions` `references/delivery.md` § "Specification first, once":
one specification change lands before a Feature's items are cut, carrying its
claims, constraints, boundaries, design, a § 8 naming each claim's planned
test, every § 9 row with `Missing`, decisions and scenarios; a delivery item
changes code, tests and its own item file only; one close-out specification
change after the last item merges fills § 9 and sets `status: done`; a gap found during delivery lands as a specification change first;
and an implementation review is recorded in the item, § 12 holding the
specification's own review. `deliver-change`, `spec-and-traceability`, `next`,
the role contracts and the section-ownership table carry the same rule.

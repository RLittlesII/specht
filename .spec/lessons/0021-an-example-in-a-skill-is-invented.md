---
title: "Lesson 0021: An example in a skill is invented"
description: "A testing rule was illustrated with a type of this codebase, which a rename would make stale; no skill said what an example may name"
type: lesson
kind: process
---

# Lesson 0021: An example in a skill is invented

**Date:** 2026-12-26
**Kind:** process

## Symptom

Pull request #1095 added a rule to `specht-conventions` § Testing
([lesson 0020](0020-the-subject-under-test-comes-from-a-fixture.md)) and
illustrated it with the minter and its fixture, types of this codebase. The
repository owner's review 6518281121 said:

> Why do we need to add this here? We shouldn't have to reference specific code in the codebase that might change and require more maintenance. Use a dummy example.

## Root cause

`coding-conventions` § Skills says a restated fact drifts and which kinds of
skill may name a path or command. It said nothing of examples, so one was taken
from the code at hand. The rule did not depend on that type, and renaming it
would have left the skill wrong.

## Spec delta

None. No Feature specification changes and `specht`'s behavior is untouched.

## Claim

None - a process lesson proves nothing about the tool. Review against the
`Never add` list is what enforces the rule.

## Skill

[`coding-conventions`](../../.agents/skills/coding-conventions/SKILL.md)
§ "Skills" holds the rule, with a `Never add` entry. The example in
[`specht-conventions` § Testing](../../.agents/skills/specht-conventions/references/testing.md)
now names an invented type.

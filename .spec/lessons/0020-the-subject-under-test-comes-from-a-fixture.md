---
title: "Lesson 0020: The subject under test comes from a fixture too"
description: "Tests on pull request #1095 built the minter and its collaborators by hand, a shape fifty tests had copied; the fixture rule named only the values a test hands the code under test, so no contract stopped it"
type: lesson
kind: process
---

# Lesson 0020: The subject under test comes from a fixture too

**Date:** 2026-12-26
**Kind:** process

## Symptom

Pull request #1095 (item `0501`, `0001-F19`) added tests that built the
minter, its held ids, discovery, stores and parsers by hand. The repository
owner's review 6516893308 (2026-12-26) said:

> We still haven't grasped the consistent use of Autofixtures ...

and, on `var minter = new Minter(` in
`test/tests/Identifiers/Minter.Sequence.Unit.Tests.cs`:

> Autofixtures?

It is a repeated correction: the owner asked for AutoFixtures on pull requests
#4 and #208 ([lesson 0010](0010-a-rule-is-linked-from-the-role-that-acts-on-it.md)).

The shape was not new. At commit `2a0792a9`, `test/tests` held `new Minter(` 50
times and `new HeldIds(` 56 times; the pull request added three and four of
them. It also added its manifests as repeated JSON literals and through private
string factories.

## Root cause

- **The rule was silent on the subject.** `specht-conventions` § Testing asked
  for a fixture for "a value a test hands the code under test". It said nothing
  of the subject itself, the collaborators it is built from, or a text such as
  a manifest. Its `Never add` list named only "test data".
- **The contracts carried only that rule.** `test-writer` step 5 linked it for
  "test data and theory rows", and otherwise asks for inline arrangement, so
  copying the neighbouring test's construction broke nothing it says.
  `spec-reviewer` reads the diff against the `Never add` list, which had no
  entry for the subject, and approved the build.
- **The factories were already forbidden.** Step 5 says a private helper that
  builds data is not an exception. The rule's examples are records the
  generator builds, and a factory returning JSON text was not recognized as one.

## Spec delta

No claim changes and `specht`'s behavior is untouched. One sentence of
`0001-F19` § 7, which gave the hand-built construction of `HeldIds`, now names
its fixture.
The tests are reworked by `test-writer` on the same branch, their assertions and
rows unchanged.

## Claim

None - a process lesson proves nothing about the tool. Review against the
`Never add` list is what enforces the rule.

## Skill

[`specht-conventions` § Testing](../../.agents/skills/specht-conventions/references/testing.md)
holds the rule, in its AutoFixtures bullets and its `Never add` list: a subject
more than one test builds comes from a fixture, object graph included, and so
does a manifest text.

The two contracts link it and do not restate it:

- [`test-writer`](../../.agents/roles/test-writer.md) step 5 sends the subject
  there beside test data, and its refusal of a fixture with one call site says
  that the second test makes the fixture due.
- [`spec-reviewer`](../../.agents/roles/spec-reviewer.md) § "Look for" already
  reads a test diff against the `Never add` list entry by entry, so the new
  entry reaches it with no edit to the contract.

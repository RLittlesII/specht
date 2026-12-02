---
title: "Decision 0031: the record folder keys are recordFolders, rootRecordFolders and recordFile"
description: "The implementer's § 7 names for the three record folder values at schema 0.5.0 are ratified under A-3, with their entry forms and shipped defaults, and a record type other than decision, adr or lesson is invalid under B-110"
type: decision
---

# Decision 0031: the record folder keys are recordFolders, rootRecordFolders and recordFile

**Date:** 2026-12-02
**Decided by:** spec-author, ratifying the implementer's § 7 proposal under A-3 (item `0466`); the repository owner was not asked

## The call

The three record folder values of B-103 are named:

- `recordFolders`, an array; each entry a string, a folder name beside a
  specification, or an object `{ "name": <string>, "type": <string> }`;
  default `["decisions", "adr", "lessons"]`;
- `rootRecordFolders`, an array of the same two entry forms, each name a
  root-relative path of a repository-wide record folder; default
  `[".spec/adr", ".spec/lessons"]`;
- `recordFile`, a string, the record file shape, `{id}` standing for the
  record number and `*` for any text; default `"{id}-*.md"`.

Each is a top-level manifest key, read from a pin at `0.5.0` or later. The
three are tool-owned and default-filled: the `0.5.0` shipped manifest carries
them with these defaults (`0101-F7` decision 0009 (c), `0101-F7` C-13).

A stated record type other than `decision`, `adr` or `lesson` is invalid:
B-110 is amended to reject it, naming the key.

## Why

The author's reading, not the owner's words. Top level puts the three beside
`taskFiles`, `epicFiles` and `companionFiles`, the other file shapes discovery
reads, and outside `identifiers`, so `0001-F4` B-004 is untouched, as decision
0030 did for the work-item keys. The string form keeps the shipped lists as
short as the folder names; the object form carries B-109's type. `{id}` is the
placeholder the `ids` forms already use, and the record number grammar is the
`ids` record's (`0101-F7` decision 0008), so no grammar key is added.

The three types are the only ones an `ids` record gives a grammar to
(`0101-F7` C-6). A folder of any other type has no grammar to read its
numbers through, so accepting it would defer the fault to `SPEC3005`, which
could not judge the folder. Rejecting it at the manifest is B-110's existing
outcome, so the amendment adds a condition, not a claim.

## Rejected

**A nested `records` object holding the three.** Weighed by spec-author. No
top-level key is an object grouping peers of this kind, and a rejection would
name a path, not a key (decision 0030).

**Accepting any stated type string.** Weighed by spec-author. It leaves a
folder no `ids` record describes, and the fault surfaces later or not at all.

## Affects

- § 7 `### The record folder values at schema 0.5.0`; B-103 to B-105, B-109
  to B-111, B-117 and B-118 by the keys they name.
- B-110, amended; B-022 and B-023 already list it.
- `manifest.feature`: a second `@B-110` scenario for a type outside the three.

## Reversal

None.

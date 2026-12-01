---
title: "Decision 0009: record folders are declared as proposed and an empty name list is invalid"
description: "OQ-8's proposals (a), (c), (d), (e), (f) and (g) are accepted as written, and a manifest that declares an empty list of record folder names is invalid"
type: decision
---

# Decision 0009: record folders are declared as proposed and an empty name list is invalid

**Date:** 2026-12-01
**Decided by:** the repository owner (2026-12-01, answering `0101-F7` OQ-8 and `0001-F6` OQ-16); recorded by spec-author

## The call

OQ-8's proposals are accepted as written:

- (a) A record folder is a folder with a declared name beside a discovered
  specification, in any layout, or a folder at a root path the manifest
  names; a `0001-F6` delta.
- (c) The record values are default-filled and tool-owned.
- (d) A declared record file shape replaces the default.
- (e) A folder reached twice is read once; a root record folder path that is
  absolute or leaves the root makes the manifest invalid.
- (f) The `0001-F6` C-1 amendment reaches B-010, so git's exclude pathspecs
  do not hide a named root record folder.
- (g) An exclusion that names a record folder itself holds, and the folder is
  not read.

A manifest that declares an empty list of record folder names is invalid.

## Why

Stated by the owner, by selecting the option "Accept, empty list invalid".

The rest is the author's reading, not the owner's words:

- The grammar part of (c) is decision 0008's.
- Both options put to the owner presuppose that a declared list replaces the
  default list whole.
- The answer names the folder-name list. Whether an empty list of root record
  folders is invalid too is not stated; it is `0001-F5` OQ-34.

## Rejected

**An empty list switches that half of the rule off.** Not selected by the
owner.

## Affects

- `0101-F7` OQ-8 (resolved); A-2, C-13, § 5 row 17; the Sources of B-008,
  B-009, B-013, B-014, B-017, B-019 to B-022, B-028.
- `0001-F5` B-103 to B-106; `0001-F6` B-016 to B-020 and C-1; `0001-F6`
  OQ-16 (resolved).

## Reversal

None.

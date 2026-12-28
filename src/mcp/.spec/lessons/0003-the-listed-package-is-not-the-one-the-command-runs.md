---
title: "Lesson 0003: the listed package is not always the one the command runs"
description: "The host found the pin by package id and ran it by command name; another package that supplies the same command first ran in its place"
type: lesson
kind: product
---

# Lesson 0003: the listed package is not always the one the command runs

**Date:** 2026-12-28
**Kind:** product

## Symptom

With `specht.tool` pinned and `other.tool`, which also supplies a command
`specht`, listed in a nearer manifest or earlier in the same one, a call ran
`other.tool`. If that program printed an acceptable version, it passed the
minimum check. An adversary review found it; no test failed (item `0506`).

## Root cause

`dotnet tool list` names packages; `dotnet tool run specht` takes the first
entry that declares the command. B-017 and A-2 treated the two as one lookup,
and B-026 let the program state its own version.

## Spec delta

`0132-F3`: A-2 reads the pin, its version and whose command `specht` is from the
rows of `dotnet tool list`. B-017 is narrowed to a pin that alone supplies
`specht`; B-057 to B-059 refuse the rest. B-060 and B-061 take a pinned tool's
version from its row. § 5 rows 24 and 25 say what is not built, and rows 26 to 28
the known limits: an entry the listing hides can still run another package.

## Claim

`0132-F3` B-057 to B-061 — § 9

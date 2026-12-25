---
title: "Lesson 0002: a harness that sets the opt-out hides its absence"
description: "The host started dotnet processes with telemetry on; B-004's evidence read the host's own process, and the fake tools' environment set the opt-out itself"
type: lesson
kind: process
---

# Lesson 0002: a harness that sets the opt-out hides its absence

**Date:** 2026-12-24
**Kind:** process

## Symptom

Every call starts `dotnet tool list`, and for a pinned tool
`dotnet tool run specht`, with the session's environment unchanged, so the
.NET CLI could send usage telemetry from a session B-004 says makes no
outbound network call. An adversary review found it by reading the code; no
test failed (item `0507`).

## Root cause

- B-004 was read as the host's own process. Its evidence lists that process's
  sockets and `specht.mcp.dll`'s references; neither sees a child process, and
  § 8 recorded only that a call finished before the read is missed.
- `FakeTools.Environment` in `test/acceptance/AcceptanceTool.cs` sets
  `DOTNET_CLI_TELEMETRY_OPTOUT=1`. The host passes its environment on, so
  under test each child was opted out by the harness and not by the host.

## Spec delta

`0132-F3` § 3: B-056, every `dotnet` process the host starts is opted out,
with its scenario and § 9 row. § 4: C-1 rules out telemetry from a process the
host starts. § 5 row 23 excludes the `dotnet` the client starts. B-004 is
unchanged and covers what the host starts.

## Claim

`0132-F3` B-056 — § 9

## Skill

`test-from-scenarios` § "A harness hides what it supplies" now states that a
test of a value the code must supply runs without the harness supplying it;
§ "Never add" lists a test that breaks this.

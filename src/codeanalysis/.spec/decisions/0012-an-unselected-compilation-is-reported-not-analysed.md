---
title: "Decision 0012: An unselected compilation is reported, not analysed"
description: "Selection stays opt-in; a compilation no projects entry selects reports one information diagnostic, validates no binding and counts as no coverage"
type: decision
---

# Decision 0012: An unselected compilation is reported, not analysed

**Date:** 2026-12-10
**Decided by:** Repository owner; claim wording, the diagnostic's text and the
reasons below drafted by spec-author

## The call

Outside report #651 point 9: with `codeAnalysis.projects` empty, a consumer
saw no binding diagnostics and nothing saying why. Item 0457 reproduced it on
2026-12-10. A compilation is selected only when its project path and target
framework match a declared `projects` entry; otherwise binding analysis
returns before it starts. An undeclared project, an undeclared target
framework of a declared project and an empty `projects` array each gave zero
diagnostics, SPCT0001 included. `specht evidence` reads only declared
projects, so an undeclared project's tests count as no coverage.

The repository owner answered four questions the same day by selecting an
option. The labels are the owner's words:

| Question                                    | Owner's selection       |
| ------------------------------------------- | ----------------------- |
| Scope of analysis for an undeclared project | "Keep opt-in selection" |
| What the consumer is told                   | "New Info diagnostic"   |
| Explicit bindings in an undeclared project  | "Stay unvalidated"      |
| An empty `projects` array                   | "Same as undeclared"    |

In the recorder's reading, so:

- 0201-F6 C-3 is preserved, not superseded. Only a declared project and
  target framework pair is analysed and enforced.
- A compilation with valid supplied analysis policy whose project path and
  target framework match no `projects` entry reports a new diagnostic, the
  unselected-compilation diagnostic, once for that compilation (B-070). Its
  default severity is information, and standard Roslyn severity configuration
  raises or lowers it like any other rule (B-071; decisions 0001 and 0002).
- A declared project compiled for a target framework its entry does not list
  is unselected for that compilation (B-072).
- An empty `projects` array is valid policy; every compilation is unselected
  and reports the diagnostic, with no input failure (B-073).
- An explicit binding in an unselected compilation is not validated (B-074),
  and no binding or test in it counts as coverage (B-075). Unselected is
  never verified coverage.

The diagnostic's message, drafted by spec-author, names the project path,
root-relative, and the target framework, and says that no binding in the
compilation is validated or counted as coverage. Its rule id is not minted
here: the delivery item takes the next free `SPCT` id when it is built.

## Why

Silence was the defect, not the scope. A consumer who forgets a project, or
adds a target framework, cannot tell an unselected compilation from a clean
one. One diagnostic per compilation removes that without changing what is
analysed, so C-3's explicit scope and every existing verdict stand.

Information is the default because an unselected compilation is a
consumer's choice as often as a mistake: a production project, a tool or a
sample may be left out on purpose, and a warning in each would push a
consumer to suppress it. A consumer who wants the gap to fail promotes the
rule (B-007).

## Ruled out

- Analysing every compiling project by default: supersedes C-3 and makes
  enforcement scope implicit. Not the owner's selection.
- Warning as the default severity: not the owner's selection.
- Documenting the behaviour with no diagnostic: leaves the silence the report
  names. Not the owner's selection.
- Validating explicit bindings in an unselected compilation: the owner
  selected "Stay unvalidated".
- Rejecting an empty `projects` array as SPCT0001: the owner selected "Same
  as undeclared".
- Treating an unselected compilation's bindings or tests as coverage, or as
  covered with a caveat: an unselected compilation is never verified
  coverage.

## Correction, 2026-12-14: the message was set at delivery

Recorded by spec-author. The header and the call above say the diagnostic's
message was drafted by spec-author; no message text was drafted at agreement,
and this record holds none. Item 0482 set the wording at delivery and took the
rule id SPCT0015. The owner's selections above are unchanged.

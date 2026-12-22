---
title: "Decision 0008: Snowflake takes an opt-in `base32-upper` encoding from schema 0.5.1"
description: "The owner's two selections of December 21 2026 for item 0459: encoding gains the value base32-upper, which writes the same Snowflake number in upper-case base32; it joins the unpublished schema 0.5.1 patch, lower pins refuse it, the default stays lower case, and a consumer that opts in writes the id grammar that admits it"
type: decision
---

# Decision 0008: Snowflake takes an opt-in `base32-upper` encoding from schema 0.5.1

**Date:** 2026-12-21
**Decided by:** the repository owner, in session, by selecting two options an agent wrote for item `0459`; only the selections are the owner's, and the quoted option text is the agent's; the claims, constraints and readings below are spec-author's on those selections; recorded by spec-author

## The call

1. **How a manifest opts in: "New encoding value (Recommended)".** The option read: "`encoding` gains a third value for uppercase. One setting, no invalid combinations such as uppercase with `none`. Constraint C-15 already allows a third encoding by specification change." Its preview showed an `adr` record with `"plain": "ADR-{id}"`, `"id": "[0-9A-HJKMNP-TV-Z]{13}"` and `"mint": {"strategy": "snowflake", "encoding": "base32-upper"}`, minting `ADR-037JD1G2CKBM0`.
2. **Schema and grammars: "0.5.1, consumer sets grammar (Recommended)".** The option read: "Joins the unpublished 0.5.1 patch beside `sequence`; lower pins refuse it. A consumer opting in also writes an uppercase `id` grammar, as uppercase Nano ID needs today. No existing verdict changes."

Spec-author's reading of those selections, not the owner's words:

- `base32-upper` writes each base32 digit `base32` writes, in the other letter case, over `0123456789ABCDEFGHJKMNPQRSTVWXYZ` (B-104). The number, and so the time it holds (B-007), is the same.
- It keeps `base32`'s 13 characters, leading zeros included (B-105), so the text order of ids in this one encoding is still their creation order.
- Only what the encoding writes is upper case. The head is the record's `plain` or `form` as written (B-063, B-065, B-066).
- A Nano ID type that names it gets no id, as with `base32` (B-106). A `sequence` type takes no encoding at all (B-093).
- Under a pin below `0.5.1`, naming it for any type is id settings the pin does not accept, exit `3`, the top-level `mint` key below `0.4.0` included (B-107), as B-094 refuses `sequence`.
- A record that names it and keeps the shipped `id` gets no id (B-108, an instance of B-068 for the shipped records). An all-digit draw is the one exception, since both cases write it alike.

## Why

The owner's selections are the reason. Spec-author's reading: one value of one setting cannot contradict itself, and an opt-in value in a patch leaves every tree that does not name it on its verdicts (`0001-F7` C-11, decision 0022).

No ADR is written and ADR-0033 is not superseded. The change is one Feature's, ADR-0033's strategies, decorators and default stand, and C-15, which carries its two encodings, leaves a further one to a specification delta. Its reason for a single letter case, that two ids never name one file on a case-insensitive file system, still holds: each encoding writes one case, and the guard compares in any case (B-034).

## Rejected

The options the owner did not select; the costs are spec-author's account:

- **A separate `case` member.** It admits combinations that mean nothing, such as upper case with `none`.
- **An `alphabet` member in the `snowflake` settings.** It admits alphabets that change what a digit means or break text order, for a need that is letter case alone.
- **Schema `0.6.0` with widened default grammars.** It would make every consumer's claim grammar admit upper-case ids, a change of verdict for trees that never opt in.

## Consequences

- A record's `id` replaces the shipped one (`0001-F5` B-097). A tree that already holds ids of the type keeps the shipped alternatives beside the upper-case one, or the check stops admitting the ids it has.
- `0.5.1` must gain the encoding before a published package carries that version (`0001-F7` C-1). Item `0511` is on the same finish line as item `0498` for that reason.

## Affects

Need 7; B-054 (amended); B-104 to B-108 (added); C-15 (amended); C-28 (added); § 5 rows 32 and 33; § 9 rows B-104 to B-108; the `.feature` file; items `0459` and `0511`.

## Reversal

None. It extends the two encodings C-15 offered and changes neither.

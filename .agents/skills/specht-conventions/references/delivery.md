---
title: Delivery in specht
description: The local .issue/ work-item tracker, the status vocabulary, which fields are authored and where rank is computed, branch and pull-request conventions, and why a claim citation belongs in the commit message
type: reference
---

# Delivery

Extends [`deliver-change`](../../deliver-change/SKILL.md).

## The tracker is local `.issue/` items

GitHub issues and milestones are a read-only mirror of the items and
`.issue/.goal` (`0055-F9`), **never the tracker**. PR labels
categorize release notes only; the local item owns delivery state. A
`<id>-<slug>.yml` work item stands in for an issue: the item owns delivery state,
the Feature's `.spec/README.md` owns content, and neither duplicates the other.
The schema, the status vocabulary and the rank definition live in
[`.spec/templates/item.yml`](../../../../.spec/templates/item.yml) — not restated here.

```
specification and scenarios  →  grooming  →  .issue/ items  →  tests  →  implementation  →  PR
```

The specification exists first and stands alone — a `type: feature` item is cut
from its § 3 claims after agreement, and cites the claim ids it delivers, never
their text. A bug, spike or chore starts at the item instead, with `spec: null`.

A `type: refactor` item starts at the item too. It changes structure, never
behaviour, so it carries `claims: []`, names in `spec:` the Feature whose code it
restructures (or null when it spans several), and its acceptance criteria cite the
constraints it preserves in the [exemption](#exemptions) form. A change that needs
a scenario amended is not a refactor.

### Where an item goes

| Item                                                    | Path                              |
| ------------------------------------------------------- | --------------------------------- |
| A Feature item, or a task, test or bug delivering one   | `<home>/.issue/`, beside `.spec/` |
| A refactor of one Feature's code                        | `<home>/.issue/`, beside `.spec/` |
| A bug, spike, chore or refactor belonging to no Feature | `.issue/` at the repository root  |

The same blast-radius split `.spec/adr/` and `.spec/lessons/` use. Find any item
with `**/.issue/<id>-*.yml`.

### Claiming an id

Ids are four digits, repository-wide, and share one number space with the epics
under `epics/`. `.issue/.sequence` holds the **last id claimed**: take the next
number and write it back in the same commit that adds the item. **Claim after
rebasing** — an id is taken the moment someone else merges it. `main` is not
the only claimant: an open pull request holds ids too, and
[Reserve an id before a branch claims it](#reserve-an-id-before-a-branch-claims-it)
says how to count them. Ids are never reused, and a closed item stays as
permanent history.

## Removing an item leaves its issue on the board

The mirror closes as not planned the open issue of an item or an epic whose
file is gone, labels it `stale` and never deletes it (`0055-F9` B-033, B-064).
Until B-064's row in that specification's § 9 is `Covered`, the script leaves it
open in its milestone, and it counts as open work on the public board. A pull
request that removes an item or an epic therefore names, in its report to the
owner, the issues it leaves behind, found by the id in each issue's
`specht-item` marker. After the merge the author reads the `### Stale` lines of
the mirror run on `main`; while B-064 is not `Covered` the author hands the
owner those issue numbers to close as not planned, and once it is the author
confirms each is closed. A mirrored issue is never closed or edited by hand to
skip that step.
A status read compares the queue's open count for a milestone with the board's
open issues for it before it calls them the same
([lesson 0002](../../../../.github/mirror/.spec/lessons/0002-a-removed-item-leaves-its-issue-on-the-board.md)).

## Each step of brief § 8 is a pull request

The order of work is fixed and each step is one pull request whose description
names the brief § 2 requirement it serves. Step 2 — importing the engine — is
recorded at commit `e7dba24`; that commit and the synthetic golden report are
the baseline every later step is measured against (Should-7; `0001-F1`
decision 0004). The import comparison is recorded once, at that commit.

## Status

`status: in-progress` is the only signal an item is taken. **Set it before the
branch, before the worktree, and before the first edit**, and never pick up an
item that already carries it. Bump `updated:` on every edit.

| Status                     | Means                                                             |
| -------------------------- | ----------------------------------------------------------------- |
| `needs-decomposition`      | Epic or Feature not yet split into single-responsibility children |
| `ready-for-architecture`   | child item exists, single-responsibility, awaiting design         |
| `ready-for-implementation` | design and scaffold in place, safe to implement                   |
| `ready`                    | dependencies resolved, pick-up-able                               |
| `in-progress`              | taken                                                             |
| `in-review`                | pull request open, awaiting a reviewer                            |
| `blocked`                  | a blocker must be resolved first                                  |
| `done`                     | delivered; `closed:` carries the date                             |

**`done` and `closed:` are written by the pull request that delivers the item,
before it is opened** — after the merge nobody is present to flip them. A pull
request closes every item its work finishes, not only the one it was cut for.

The design sections are owned by [`implementer`](../../../roles/implementer.md);
any text naming another role for them is historical, and the role contract is
authoritative.

## What is authored, and what is derived

| Field                        | Where             | Rule                                                               |
| ---------------------------- | ----------------- | ------------------------------------------------------------------ |
| `status`, `closed`           | the item          | authored; the item is the delivery record                          |
| `value`, `risk`              | the item          | authored; `risk` is never inherited from a parent                  |
| `priority`, `rank`, `blocks` | the item          | never stored; the queue script computes rank and priority each run |
| `claims`                     | the item          | ids only; the claim text lives in the spec's § 3                   |
| `priority`                   | the specification | authored in its frontmatter, permanently                           |
| `github_issue`, `synced_at`  | the specification | `null` — the mirror finds each issue by its marker (ADR-0022)      |

An item's rank moves when any item in its Feature's closure changes `status`,
`risk` or `depends_on`, in any Feature. Nothing is recomputed by hand: the next
run of the script in [Choosing the next item](#choosing-the-next-item) reads
the change.

## Specification first, once

1. **One specification change precedes the items.** When a Feature's work is
   cut into items, one pull request lands first carrying every § 3 claim, the
   § 4 constraints, the § 5 boundaries, § 6 and § 7, § 8 naming each claim's
   planned test in its per-claim line, every § 9 row with `Missing`, the
   decisions and the `.feature` scenarios. Items are cut only after it merges.
   A design pass for an item still `ready-for-architecture` is a specification
   change of its own, landed before the item is taken.
2. **A delivery item changes no specification.** Its pull request changes code,
   tests and its own item file, and edits neither § 8 nor § 9. Several items of
   one Feature therefore run in parallel without conflicting on the
   specification.
3. **One close-out specification change ends the Feature.** After the
   Feature's last item merges, it fills § 9's Test and Status cells and sets the
   Feature's `status: done`.
4. **A gap stops the item.** A claim, scenario, constraint, design or open
   question found wrong or missing during delivery lands as a specification
   change first, as `AGENTS.md` rule 1 requires; the item resumes from the
   updated `main`. It is never folded into the delivery pull request.
5. **An implementation review is recorded in the item.** The verdict goes in
   the item's `reviews:` and the pull-request review. § 12 holds the
   specification's own review.

Rationale: [lesson 0018](../../../../.spec/lessons/0018-deliver-without-editing-the-specification.md).

**Why § 9 waits for the close-out.** This repository's manifest declares
`tests`, so the check reports a § 9 Test cell naming a test no test file holds
(`SPEC4009`), a `Missing` status whose named tests all resolve (`SPEC4010`),
and a `Missing` cell once the Feature's `status` is `done` (`SPEC7001`). A
planned test name in § 9 therefore fails the check until the test exists, and
§ 9 must change once it does; § 8 carries the plan until the close-out. The
repository owner chose "Close-out spec change (Recommended)" on 2026-12-16.

## One at a time

One item `in-progress` at a time, per person or session. Items of one Feature
run in parallel when they share no write set. A task that cannot be finished
without a sibling finishing first is a decomposition problem, not a small task —
take it back to grooming rather than stacking.

Branch from `main` as `<id>/<short-description>`, from the item id — or
`spec/<feature-slug>` when authoring a specification, which has no item to take
an id from.

## Reserve an id before a branch claims it

An id is permanent once it is on `main`. Before that it is a claim only its own
branch can see, and two branches cut from the same `main` take the same "next"
number. Git does not report it: two records sharing a number under different
file names merge cleanly
([lesson 0005](../../../../.spec/lessons/0005-an-id-is-not-reserved-until-it-merges.md)).

This covers every number a branch takes: a work item, a claim, constraint or
open question in an existing specification, and a `decisions/`, `adr/` or
`lessons/` file.

**Check before claiming.** Read what `main` holds _and_ what every open pull
request adds in that number space:

```sh
gh pr list --state open --json number,title,files
```

For an item, the next id is one above the highest id on `main` or in any open
pull request - not one above `.issue/.sequence` on `main`.

**Reserve by landing first.** `main` is protected, so a reservation is a pull
request, not a push: one that bumps `.issue/.sequence` and names the range and
what it is for in its commit message. It changes one line, so it merges before
the work starts. A session that cannot wait takes the range above every open
pull request's highest id, and says so in its pull-request description.

**One writer per specification.** Two branches that both amend the same
Feature's specification are sequenced, never run in parallel: both edit one
file, and its claim, constraint, question and `decisions/` numbers have no
sequence file. Delivery items change no specification, so they run in parallel
once their item ids are reserved. The root `.spec/adr/` and `.spec/lessons/` numbers
are shared by every branch and are checked as above.

**When a clash is found anyway:**

1. The pull request that merges first keeps its ids. The unmerged one renumbers
   its own new ids before it merges, never after.
2. Renumber on the branch **before** merging `main`, while every such id in the
   tree is unambiguously the branch's own.
3. Follow every citation: specifications, `@B-` tags, items, `README.md` and
   decision records.
4. Leave a reviewer's earlier § 12 rows verbatim, for the reviewer to annotate.
5. Record the renumber in that specification's § 10.
6. State the new numbers in the merge commit's message and in the pull-request
   text - the squash is built from commit messages, and the earlier commits
   carry the old numbers.

**A stacked pull request whose base was squash-merged** is brought up to date by
merging `main`. When `main`'s tree equals what the branch already merged, that
merge changes no file.

## Choosing the next item

Extends [`next`](../../next/SKILL.md). One command reads every `.issue/` item
and prints the answer:

```sh
python3 .agents/skills/specht-conventions/scripts/next.py   # --top N, --width N, --root DIR
```

The default answer is Feature focused, as `next` defines. The script's item
tables support that answer. Use `--top 100000` when comparing Features so the
default eight-item view does not hide their remaining work. For a Feature
rollup, reuse the script's `read_items`, `rank`, `reach` and `score` functions:
open children come from `parent`, and the closure includes their transitive
prerequisites. Keep own children and external prerequisite items separate;
preserve `blocked`, `in-progress` and `in-review` states. Resolve the Feature's
stable id from its specification frontmatter; the container item's number is
not the Feature id. Do not implement a second scoring formula in the answer.

It prints a choice, not one item: first a "Pick one per lane" table, one row
per lane with its head, the items queued behind it and the write set it holds,
then the startable table, the blocked list, the "Blocked by status" list and
the taken list. Both tables carry a Toward column after Priority: the Feature
the rank comes from and, in brackets, the cost left in its closure, or `-` for
an item no Feature needs. A Gates column follows it: the ids of the open items
whose `depends_on` names the item directly, or `-`. It replaces the stored
`blocks` field. A blocked line reads `- 0062 (medium 83) …`.

It needs nothing but Python 3's standard library and reads the tree it lives
in, so a worktree answers for its own branch. It walks hidden folders - most
items live under `.build/`, `.github/` and `.config/` - and strips a trailing
`# comment` from every field before comparing it.

| It treats              | As                                                                                        |
| ---------------------- | ----------------------------------------------------------------------------------------- |
| startable              | `ready`, `ready-for-architecture`, `ready-for-implementation`, every `depends_on` `done`  |
| taken                  | `in-progress`, `in-review`                                                                |
| a container            | any item another open item names as `parent` - scored as a Feature, never offered as next |
| a missing `depends_on` | a blocker, printed with a `?`                                                             |
| blocked by status      | `blocked`, with no open `depends_on`                                                      |

`rank` and `priority` are computed on every run from `value`, `risk`,
`depends_on`, `parent` and `status`, and stored nowhere; the definition stays
in [`.spec/templates/item.yml`](../../../../.spec/templates/item.yml).

**The milestones** are `.issue/.goal`, in release order: a bare version line
(`0.3.0`) opens a milestone and the item ids under it, one per line, are its
finish line; `#` starts a comment. The first milestone is the current one, the
product goal. Every open item on a listed id's dependency path takes that
milestone's version as its priority, the earliest milestone winning when a
dependency crosses two; a flat list with no version line is one milestone and
prints `high`. The file names selected delivery items; listing a Feature
container pulls its open children into that milestone. Closing a milestone
deletes its section; the next one is current.
What each milestone makes better is [`docs/roadmap.md`](../../../../docs/roadmap.md),
which cites the Features by id and holds no ids of its own. Moving the finish
line is an edit to the goal file; the mirror's `goal` label follows the current
milestone (`0055-F9` B-010), and each milestone is mirrored to a GitHub
milestone of the same title (`0055-F9` B-055).

**Releasing a milestone** is one pull request: it bumps the minor in
`version.json` and deletes that milestone's section from `.issue/.goal`
together. The mirror reopens a GitHub milestone on every run for as long as the
goal file names it (`0055-F9` B-055), so closing it by hand on GitHub does not
hold; it closes only once its section is gone (`0055-F9` B-060). Release `0.3.0`
bumped `version.json` without the deletion, and the owner closed the GitHub
milestone four times before the section was removed.

**Lanes.** Two startable items share a lane when they name the same `spec:`, or
when their homes fall under the same entry of `SHARED_WRITE_SETS` at the top of
the script: `.build/ContinuousIntegration`, `.build/Releasing` and `.github`
share the generated workflows (`.build/SpechtBuild.GitHubActions.cs` and the committed
`.github/workflows/`, which every such branch regenerates), and the rest of
`.build` shares `.build/SpechtBuild.cs`. A new generated workflow or a new hand-edited
build file adds an entry there in the pull request that creates it.

The script also lanes items by `spec:`, which is conservative: a delivery item
changes no specification ([Specification first, once](#specification-first-once)),
so two items naming one `spec:` that share no other write set can run at once.

## Cite the item and the claim in the commit message

The repository allows **squash** and **rebase** merges and no merge commits.
Squash is configured `COMMIT_OR_PR_TITLE` + **`COMMIT_MESSAGES`** — the squashed
body is built from the commit messages, not the pull-request body.

So a citation that lives only in the pull-request body survives **neither** merge
path. **Every commit on a branch** carries the citation as the first line of
its body: `Delivers <id>` — or `Specifies <feature path>` when authoring a
specification — with the claims it satisfies. A commit that is a subject and no
body is a defect, however long the subject. Neither a commit nor a pull-request
body closes a mirrored issue with `Closes`; the mirror closes it from the item.

A squash of one commit takes that commit's body. A squash of several builds a
`* <subject>` list, each entry followed by its commit's body, so the squashed
body opens with the list and not with the citation. The citation inside that
list satisfies the rule.

The rule is checked on the merged commit, not on the branch
([lesson 0007](../../../../.spec/lessons/0007-a-citation-is-checked-on-the-merged-commit.md)):

- **Merge without overriding the squash body** - no `--body`, no cleared text
  box - and read the squash message before confirming.
- **An auto-merge stores its body when it is enabled.** Read what it stored:
  `gh pr view <n> --json autoMergeRequest`.
- **After the merge**, `git fetch`, then `git log -1 --format=%B origin/main`
  shows the citation. A miss is recorded, in a lesson or in the item: `main`'s
  history is not rewritten.

The subject is `<type>(<id>): <summary>` — the delivered item's `type`
(`feature`, `task`, `test`, `bug`, `spike`, `refactor`) and its id, never a conventional-commit
type or a component scope (`feat(ci):`). The pull-request title takes the same
form, because a squash of more than one commit takes its subject from the title.

```
bug(0004): relativize the report path before writing it

Delivers 0004. Satisfies 0001-F1 B-012. Constraints preserved: 0001-F1 C-3.
```

A refactor satisfies no claim; its body carries the exemption instead:

```
refactor(0123): extract the discovery walk

Delivers 0123.
No .feature change needed: refactor — extracted the discovery walk;
the same file set is returned in the same order and the report is unchanged.
Constraints preserved: 0001-F1 C-9.
```

The pull-request body is still where the reviewer reads what changed upstream —
it is just not where the citation can live alone.

## Exemptions

A behaviour change no scenario states claims an exemption by citing the
constraints it preserves, in the fixed format:

```
No .feature change needed: refactor — extracted the discovery walk;
the same file set is returned in the same order and the report is unchanged.
Constraints preserved: <epic>-F<n> C-<n>, <epic>-F<n> C-<n>
```

Reaching for it to avoid writing a scenario is forbidden outright. Nothing
automates the check; review enforces it.

## Before opening the pull request

```sh
./build.sh Format      # verifies rather than fixes; CI runs SpecCheck, then this, before anything compiles
./build.sh SpecCheck   # if the change touched a specification, a schema or a template
./build.sh             # Compile + Test
```

Apply exactly one emoji release category label to the pull request, selected by
its delivered result rather than its title prefix. The category vocabulary and
ordering are authoritative in [`.github/release.yml`](../../../../.github/release.yml).
An agreement or ADR belongs under Specifications; guides and contributor rules
belong under Documentation. A benchmark records measurement, not an improvement.
Renovate also retains its plain `dependencies` label (`0055-F4 B-011`), which
maps to the same category. The catch-all keeps an unmatched PR visible but is
not a substitute for choosing a category before merge.

Set the item `in-review` — and `done` with its `closed:` date, if this pull
request finishes it — then open the pull request and **watch the checks**. A
failing check is yours.

## Responding to review

One round is: commit, push, resolve. Each thread the commit addresses gets exactly
one reply, in the fixed format, and is then resolved:

```
addressed: <short sha>
```

No prose, no explanation, no thanks - the diff at that sha is the explanation,
and the reviewer reopens the thread if it is not. A thread you are not going to
act on is answered with why, and left open for the reviewer to close.

## Delivery report publication

The report's content and contributor handoffs are owned by
[`deliver-change`](../../deliver-change/SKILL.md) § "The delivery report".
Save its source at `.artifacts/<id>/delivery-report.md`, with the Markdown
frontmatter required by `AGENTS.md`. Keep repository file references relative to
the root; source reports remain gitignored.

Publish the finished report as an Artifact and hand over its link, as `AGENTS.md`
§ "Deliverables" requires. Revise the existing publication when delivery
continues; do not create a second Artifact for the same report. If publication is
unavailable, retain the source, hand over its accessible file link, and state that
publication remains pending. Specifications, scenarios and epic files stay in git.

## Never add

- A GitHub issue, label or milestone as a tracker.
- A mirrored issue, label or milestone edited by hand, or read back into an item.
- An item id not claimed from `.issue/.sequence`, or a reused one.
- An id claimed by reading `main` alone while a pull request is open.
- A second branch amending a Feature's specification while another is open on
  it.
- A renumber after the merge, or one made after merging `main` into the branch.
- A branch or an edit before the item is `in-progress`.
- Two items in progress at once that share a write set.
- A specification edit in a delivery pull request: a claim, scenario,
  constraint, design, § 9 row, open question, lesson row or § 12 row.
- An implementation review's verdict written into a specification's § 12.
- A `type: feature` item without `spec:` and the `claims:` it delivers.
- Claim text copied into an item — cite the id.
- A `priority`, `rank` or `blocks` field stored on an item.
- A deleted item — a closed one stays as history.
- A pull request that removes an item or an epic without naming the mirrored
  issues it leaves open.
- A claim citation that exists only in the pull-request body.
- A commit that is a subject and no body.
- A merge that overrides the squash body, or one whose merged message was not
  read.
- A merge commit.
- A pull request that spans two steps of brief § 8, or one whose description
  names no § 2 requirement.
- A review thread resolved before its commit is pushed, or with a reply that is
  not `addressed: <sha>`.

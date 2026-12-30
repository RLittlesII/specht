Feature: The manifest carries the roles
  As the maintainer of a repository on the specification model
  I want the sections, markers, keys and grammars the rules read to come from a manifest I own
  So that the same rules gate my tree with my names, and the baseline run is unchanged

  Background:
    Given a repository root holding a manifest and the three frontmatter schemas
    And the manifest is the default one this repository checks itself with

  @B-001
  Scenario: A section is read by role
    Given the manifest renames the claims section to "3. Claims" in its section list and its claims role
    And the root holds a specification whose claims table sits under "3. Claims"
    When the check runs
    Then the claims are read from that section
    And no missing-section violation is reported

  @B-002
  Scenario: Table headers are read by role
    Given the manifest's headers for the matrix role name the third column "Proof"
    And the root holds a specification whose traceability table has a "Proof" column in third place
    And the root holds a second specification whose traceability table has a "Test" column in third place
    When the check runs
    Then the table-header rule reports the second specification
    And it does not report the first

  @B-002
  Scenario: Table headers follow a renamed section
    Given the manifest renames the matrix section to "9. Coverage" in its section list and its matrix role
    And the root holds a specification whose "9. Coverage" table lacks one of the matrix role's columns
    When the check runs
    Then the table-header rule reports that specification

  @B-003
  Scenario: Markers are read from the manifest
    Given the manifest's missing-test cell value is "TBD"
    And the root holds a specification that is approved and done with a "TBD" cell in its traceability table
    When the check runs
    Then the approved-with-missing-coverage rule reports that row

  @B-004
  Scenario: Frontmatter keys are read from the manifest
    Given the manifest pins schema version "0.3.0"
    Given the frontmatter schemas are read from the root
    And the manifest's Feature key roles and the root's Feature schema both name the children key "tasks"
    And the root holds a specification whose "tasks" names an item that does not exist
    When the check runs
    Then the unresolved-child rule reports it

  @B-004
  Scenario: A Feature's delivery status is read by the manifest's key
    Given the manifest pins schema version "0.3.0"
    And the frontmatter schemas are read from the root
    And the manifest's Feature key roles and the root's Feature schema both name the status key "delivery"
    And the root holds a specification whose "delivery" is done with a "Missing" cell in its traceability table
    When the check runs
    Then the approved-with-missing-coverage rule reports that row

  @B-005
  Scenario: Identity and edge forms are read from the manifest
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the frontmatter schemas are read from the root
    And the manifest and the root's Feature schema both declare the qualified edge form with a colon between the epic and the Feature id
    And the root holds a specification whose dependency edge is written "0002:F1"
    When the check runs
    Then the edge resolves to Feature F1 of epic 0002
    And no frontmatter violation is reported

  @B-005
  Scenario: Without epics, an edge resolves by the declared local form
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the frontmatter schemas are read from the root
    And the manifest and the root's Feature schema both declare the local edge form with a hash before the Feature id
    And the root holds a specification whose dependency edge is written "#F1"
    When the check runs
    Then the edge resolves to Feature F1
    And no frontmatter violation is reported

  @B-006
  Scenario: Item ids follow the task grammar
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the frontmatter schemas are read from the root
    And the manifest's task grammar and the root's frontmatter schemas all carry a three-digit sequence
    And the root holds items "0001-001" and "0001-002" beside a specification
    When the check runs
    Then both items are read with epic "0001"
    And the per-epic sequence is reported contiguous
    And no frontmatter violation is reported

  @B-006
  Scenario: Without epics, item ids follow the task grammar
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the frontmatter schemas are read from the root
    And the manifest's task grammar and the root's frontmatter schemas all carry a three-digit sequence
    And the root holds items "0001-001" and "0001-002" beside a specification
    When the check runs
    Then both items are read whole
    And the per-Feature sequence is reported contiguous
    And no frontmatter violation is reported

  @B-007
  Scenario: Claim tags follow the claim grammar
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim grammar accepts a four-digit claim number
    And the root holds a specification declaring claim "B-0001"
    And its companion carries a scenario tagged "@B-0001"
    And its companion also carries a scenario tagged "@B-0002"
    When the check runs
    Then the tag resolves to the claim
    And the unresolved-tag rule reports "@B-0002" with identifier "B-0002"

  @B-008
  Scenario: Frontmatter schemas are loaded by the manifest's file names
    Given the frontmatter schemas are read from the root
    And the root holds a specification with no violations
    And the manifest names the Feature schema file "feature.json"
    And the schema folder holds that file and not the default name
    When the check runs
    Then every specification's frontmatter is checked against "feature.json"

  @B-047 @B-022 @B-023 @boundary
  Scenario Outline: A schema file name that is not a plain file name is rejected
    Given the manifest names the Feature schema file "<value>"
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the schema file name rejection for "feature" and "<value>"
    And the standard output is empty

    Examples:
      | value                 |
      | /feature.json         |
      | ../feature.json       |
      | nested/feature.json   |
      | nested\\feature.json  |
      | feature..json         |
      | ..                    |
      | C:\\feature.json      |
      | \\feature.json        |
      | \\\\host\\feature.json |

  @B-075 @B-022 @B-023
  Scenario Outline: An empty or dot schema file name is rejected
    Given the manifest pins schema version "0.3.0"
    And the manifest names the Feature schema file "<value>"
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the schema file name rejection for "feature" and "<value>"
    And the standard output is empty

    Examples:
      | value |
      |       |
      | .     |

  @B-009
  Scenario: Messages name the manifest's values
    Given the manifest renames the claims section to "3. Claims" in its section list and its claims role
    And the root holds a specification with no "3. Claims" section
    When the check runs
    Then the missing-section message names "3. Claims"
    And it names the manifest by its path under the root

  @B-009
  Scenario: A message numbers a section by its title's leading number
    Given the manifest renames the matrix section to "7. Matrix" in its section list and its matrix role
    And the root holds a specification with a claim that has no row in "7. Matrix"
    When the check runs
    Then the missing-row message names "§ 7"

  @B-009
  Scenario: A message names an unnumbered section by its title
    Given the manifest renames the claims section to "Claims" in its section list and its claims role
    And the root holds a specification whose scenario tag names no claim under "Claims"
    When the check runs
    Then the unresolved-tag message names "## Claims"

  @B-009
  Scenario: A message names a frontmatter key by the manifest's name
    Given the manifest pins schema version "0.3.0"
    And the frontmatter schemas are read from the root
    And the manifest and on-disk schemas name the item id key "work_id"
    And the root holds an item whose "work_id" does not match its file name
    When the check runs
    Then the item-placement message names "work_id"

  @B-009
  Scenario: A message names a marker by the manifest's text
    Given the manifest's missing-test marker is "Untested"
    And the root holds a specification with a claim that has no row in its traceability table
    When the check runs
    Then the missing-row message names "Untested"

  @B-010
  Scenario: A rule's severity is lowered from the manifest
    Given the manifest sets the out-of-order-section rule to warning severity
    And the root holds a specification with its sections out of order
    When the tool runs as a command on the root
    Then the violation is reported at warning severity
    And the exit code is 0

  @B-011
  Scenario: A rule is disabled from the manifest
    Given the manifest disables the out-of-order-section rule
    And the root holds a specification with its sections out of order
    When the check runs
    Then nothing is reported for that rule
    And the count of rules evaluated excludes it

  @B-012
  Scenario: An unknown key is invalid
    Given the manifest carries a key the engine does not know
    When the check runs
    Then the manifest is rejected
    And the rejection names that key

  @B-013
  Scenario: An unknown rule id is invalid
    Given the manifest lists rule settings for an id outside the pinned version's vocabulary
    When the check runs
    Then the manifest is rejected
    And the rejection names that rule id

  @B-013 @boundary
  Scenario: Under 0.3.0 a three-digit rule id is an unknown id
    Given the manifest pins schema version "0.3.0"
    And the manifest lists rule settings for SPEC031
    When the check runs
    Then the manifest is rejected
    And the rejection names SPEC031

  @B-014
  Scenario: A grammar that does not compile is invalid
    Given the manifest pins schema version "0.3.0"
    Given the manifest's claim grammar is not a valid expression
    When the check runs
    Then the manifest is rejected
    And the rejection names the claim grammar

  @B-014 @B-022 @B-023
  Scenario Outline: Every grammar is compiled before a check
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the manifest's <grammar> grammar is not a valid expression
    When the check runs
    Then the manifest is rejected
    And the rejection names the <grammar> grammar
    And the run exits with the invalid-manifest code
    And only the rejection is written to stderr

    Examples:
      | grammar       |
      | task          |
      | feature       |
      | epic          |
      | constraint    |
      | open-question |

  @B-015
  Scenario: A role naming an absent section is invalid
    Given the manifest maps the claims role to a title that is not in its section list
    When the check runs
    Then the manifest is rejected
    And the rejection names the claims role

  @B-016
  Scenario: The default manifest reproduces the baseline verdicts
    Given the baseline tree the engine's tests build
    And the golden report of the violations the engine gave on that tree when the copy landed
    When the check runs with the default manifest
    Then the same violations are reported, in the same order, each with the same rule id, severity, file, line, identifier and message

  @B-017 @boundary
  Scenario: A rule cannot be added from the manifest
    Given the manifest declares a rule by a type name and a library file
    And that library file exists under the root
    And the library's rule leaves a mark under the root when it runs
    When the check runs
    Then the manifest is rejected
    And the rejection names that rule id
    And the mark does not exist

  @B-018 @boundary
  Scenario: An invalid manifest stops the run before any rule
    Given the manifest carries a key the engine does not know
    And the root holds a specification with three violations
    When the check runs
    Then the manifest is rejected
    And none of the three violations is reported

  @B-019
  Scenario: A key left out of the manifest takes the default
    Given the manifest declares no claim grammar
    And the root holds a specification declaring claim "B-0001"
    When the check runs
    Then the malformed-claim-id rule reports "B-0001" against the default claim grammar

  @B-020
  Scenario: An annotation key is ignored
    Given the manifest carries a "$comment" key and a "$schema" key
    And the root holds a specification with no violations
    When the check runs
    Then the manifest is accepted
    And no violation is reported

  @B-021
  Scenario: A malformed exclusion entry is invalid
    Given the manifest's exclusion list holds the entry "build/output"
    When the check runs
    Then the manifest is rejected
    And the rejection names "build/output"

  @B-022
  Scenario: A rejected manifest exits with the invalid-manifest code
    Given the manifest carries a key the engine does not know
    When the tool runs as a command on the root
    Then the exit code is 3

  @B-023
  Scenario: A rejected manifest's only output is the rejection, on stderr
    Given the manifest carries a key the engine does not know
    When the tool runs as a command on the root
    Then the standard error carries the rejection, naming that key
    And the standard output is empty

  @B-024
  Scenario: With epics, identity is the epic and the id
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the root holds a specification declaring epic "0001" and id "F2"
    When the check runs
    Then the specification is read as "0001-F2"

  @B-069
  Scenario: With epics, a Feature with no epic keeps its rendered identity
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the root holds two specifications in different folders, both declaring id "F2" and no epic
    When the check runs
    Then the duplicate-identity rule reports "-F2" once on each specification

  @B-025
  Scenario: Without epics, identity is the id alone
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds a specification declaring id "F2" and no epic
    When the check runs
    Then the specification is read as "F2"

  @B-025 @boundary
  Scenario: Without epics, the folder a specification sits in gives it no epic
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds a specification declaring id "F2" and no epic, in a folder named "0001-epic"
    When the check runs
    Then the specification is read as "F2"

  @B-049 @boundary
  Scenario: Below schema 0.3.0, a manifest without the epic grammar keeps the epic in an identity
    Given the manifest pins schema version "0.2.1"
    And the manifest declares no epic grammar
    And the root holds a specification declaring epic "0001" and id "F2"
    When the check runs
    Then the specification is read as "0001-F2"

  @B-026
  Scenario: Without epics, a repeated id is a duplicate identity
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds two specifications in different folders, both declaring id "F2" and no epic
    When the check runs
    Then the duplicate-identity rule reports "F2" once on each specification
    And each report names both paths

  @B-027
  Scenario: Without epics, no specification is left out of the identity and edge checks
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds a specification declaring id "F2" and no epic, which depends on "F9"
    And no specification declares id "F9"
    When the check runs
    Then the unresolved-dependency rule reports "F9" on that specification

  @B-028
  Scenario: Without epics, a local edge resolves by id
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds a specification "F1" that depends on "F2"
    And a specification "F2" that lists "F1" as blocked by it
    When the check runs
    Then no dependency violation is reported

  @B-029 @boundary
  Scenario: Without epics, a qualified edge names no Feature
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds a specification "F1" that depends on "0002/F2"
    And a specification "F2" that lists "F1" as blocked by it
    When the check runs
    Then the unresolved-dependency rule reports "0002/F2" on specification "F1"

  @B-030
  Scenario: Without epics, an item's parent is its Feature's id
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds a specification "F2" with an item beside it whose parent is "F2"
    When the check runs
    Then no item-parent violation is reported

  @B-031
  Scenario: With epics, a bare parent is reported
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the root holds a specification declaring epic "0001" and id "F2", with an item beside it whose parent is "F2"
    When the check runs
    Then the item-parent rule reports that item

  @B-032
  Scenario: Without epics, items are numbered per Feature
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the manifest's task grammar carries no epic part
    And the root holds specifications "F1" and "F2", each with its own items numbered 01 and 02
    When the check runs
    Then no item-sequence violation is reported

  @B-032
  Scenario: Without epics, items are numbered per Feature even where the task grammar names an epic part
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the manifest's task grammar names an epic part
    And the root holds specification "F1" with items "0001-01" and "0001-02", and specification "F2" with item "0001-03"
    When the check runs
    Then the item-sequence rule reports that Feature F2's items skip 01

  @B-070
  Scenario: Without epics, an item no Feature holds is not sequenced
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds an item numbered 02 in a folder that holds no specification
    When the check runs
    Then no item-sequence violation is reported

  @B-071
  Scenario: Without epics, a sequence gap names the Feature
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds specification "F1" with items "0001-01" and "0001-03"
    When the check runs
    Then the sequence-gap message says Feature "F1"'s item sequence skips 02, and that tasks are numbered per Feature

  @B-033
  Scenario: Without epics, no epic schema file is needed
    Given the frontmatter schemas are read from the root
    And the manifest declares no epic grammar
    And the root holds no epic frontmatter schema
    When the check runs
    Then the root is checked
    And nothing is reported about a missing schema

  @B-034
  Scenario: Without epics, epic files are not checked
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds an epic file whose frontmatter would fail the epic schema
    When the check runs
    Then the epic-frontmatter rule reports nothing

  @B-034
  Scenario: Without epics, an epic file without frontmatter is not reported
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds an epic file with no frontmatter
    When the check runs
    Then the frontmatter-present rule reports nothing on the epic file

  @B-034 @boundary
  Scenario: Without epics, an epic document named to the frontmatter command is still checked
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds an epic file whose frontmatter would fail the epic schema
    When the frontmatter command checks that file as an epic
    Then the epic-frontmatter rule reports it

  @B-035
  Scenario Outline: With epics, a missing epic is reported
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the root holds a specification in the <layout> layout declaring id "F2" and no epic
    When the check runs
    Then the path-identity rule reports that specification at the line of its id, under identity "-F2"
    And the message says the frontmatter has no epic while the manifest declares the epic grammar

    Examples:
      | layout   |
      | features |
      | epics    |

  @B-036
  Scenario: Claim tags follow the manifest's tag form
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim tag form is "@req:{claim}"
    And the root holds a specification declaring claim "B-001"
    And its companion carries a scenario tagged "@req:B-001" and a scenario tagged "@req:B-002"
    When the check runs
    Then the first tag resolves to the claim
    And the unresolved-tag rule reports the second tag and nothing else

  @B-036 @boundary
  Scenario: A tag outside the manifest's tag form is not a claim tag
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim tag form is "@req:{claim}"
    And the root holds a specification declaring claim "B-001"
    And its companion carries a scenario tagged "@B-002"
    When the check runs
    Then no unresolved-tag violation is reported

  @B-037
  Scenario: Claim tags resolve ignoring case when the manifest says so
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest reads claim tags ignoring letter case
    And the root holds a specification declaring claim "B-001"
    And its companion carries a scenario tagged "@b-001" and a scenario tagged "@b-002"
    When the check runs
    Then the first tag resolves to the claim
    And the unresolved-tag rule reports the second tag and nothing else

  @B-037 @boundary
  Scenario: Claim tags are read in exact case unless the manifest says otherwise
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the root holds a specification declaring claim "B-001"
    And its companion carries a scenario tagged "@b-002"
    When the check runs
    Then no unresolved-tag violation is reported

  @B-037 @boundary
  Scenario: Reading tags ignoring case leaves a claim's own id exact
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest reads claim tags ignoring letter case
    And the root holds a specification declaring claim "b-001"
    When the check runs
    Then the malformed-claim-id rule reports "b-001"

  @B-038
  Scenario: A tag form without a claim placeholder is invalid
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim tag form is "@req:"
    When the check runs
    Then the manifest is rejected
    And the rejection names the claim tag form

  @B-038 @boundary
  Scenario: A tag form cannot carry two claims
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim tag form is "@{claim}:{claim}"
    When the check runs
    Then the manifest is rejected
    And the rejection names the claim tag form

  @B-037 @B-036
  Scenario: Case folding includes the literal tag form and diagnostics preserve spelling
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim tag form is "@req:{claim}"
    And the manifest reads claim tags ignoring letter case
    And the root holds a specification declaring claim "B-001"
    And its companion carries a scenario tagged "@REQ:b-001" and a scenario tagged "@REQ:b-002"
    When the check runs
    Then the first tag resolves to the claim
    And the unresolved-tag rule reports "@REQ:b-002" with identifier "b-002"

  @B-036 @boundary
  Scenario: Literal punctuation in a tag form is not a regular expression
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim tag form is "@req.[{claim}]"
    And the root holds a specification declaring claim "B-001"
    And its companion carries a scenario tagged "@req.[B-001]" and a scenario tagged "@req.[B-002]"
    When the check runs
    Then the first tag resolves to the claim
    And the unresolved-tag rule reports "@req.[B-002]" with identifier "B-002"

  @B-049 @boundary
  Scenario Outline: Older pins retain their claim tag scanner
    Given the manifest pins the claim-tag schema version "<pin>"
    And the manifest's claim grammar accepts a four-digit claim number
    And the root holds a specification declaring claim "B-0001"
    And its companion carries a scenario tagged "@B-0001" and a scenario tagged "@B-002"
    When the check runs
    Then the unresolved-tag rule reports "@B-002" with identifier "B-002"

    Examples:
      | pin   |
      | 0.1.0 |

  @B-049 @B-022 @B-023 @boundary
  Scenario Outline: Older pins reject the new tag keys
    Given the manifest pins the claim-tag schema version "<pin>"
    And the manifest's claim tag form is "@req:{claim}"
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard output is empty
    And the tag rejection on stderr names "claim"

    Examples:
      | pin   |
      | 0.1.0 |

  @B-038 @B-022 @B-023
  Scenario Outline: Invalid tag forms are rejected before a check
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest's claim tag form is "<form>"
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard output is empty
    And the tag rejection on stderr names "<form>"

    Examples:
      | form             |
      | @req:            |
      | @{claim}:{claim} |

  @B-012 @B-022 @B-023 @boundary
  Scenario Outline: Claim tag settings belong to the claim object
    Given the manifest pins the claim-tag schema version "0.2.0"
    And the manifest declares the flat tag setting "<key>"
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard output is empty
    And the tag rejection on stderr names "<key>"

    Examples:
      | key                |
      | tag                |
      | tagIgnoreCase      |
      | claimTagForm       |
      | claimTagIgnoreCase |

  @B-039
  Scenario: Table headers keyed by a section title are invalid
    Given the manifest declares table headers under "9. Traceability Matrix" and not under a role
    When the check runs
    Then the manifest is rejected
    And the rejection names "9. Traceability Matrix"

  @B-040
  Scenario: An empty marker is invalid
    Given the manifest's draft sign-off marker is empty
    When the check runs
    Then the manifest is rejected
    And the rejection names the draft marker

  @B-073 @B-022 @B-023
  Scenario Outline: A marker of white space alone is invalid
    Given the manifest pins schema version "0.3.0"
    And the manifest's <marker> marker is white space alone
    When the check runs
    Then the manifest is rejected
    And the rejection names the <marker> marker
    And the run exits with the invalid-manifest code
    And only the rejection is written to stderr

    Examples:
      | marker  |
      | draft   |
      | missing |
      | covered |
      | done    |

  @B-049 @boundary
  Scenario: Below schema 0.3.0, a marker of white space alone is not rejected
    Given the manifest pins schema version "0.2.1"
    And the manifest's draft marker is white space alone
    When the check runs
    Then the manifest is accepted

  @B-072
  Scenario Outline: A name the engine does not read inside roles or markers is kept, unread
    Given the manifest pins schema version "<pin>"
    And the manifest's <key> carry the name "<name>", which no rule reads
    And the root holds a specification with no violations
    When the check runs
    Then the manifest is accepted
    And no violation is reported

    Examples:
      | pin   | key     | name        |
      | 0.1.0 | roles   | constraints |
      | 0.2.0 | roles   | constraints |
      | 0.2.1 | roles   | constraints |
      | 0.3.0 | roles   | constraints |
      | 0.1.0 | markers | pending     |
      | 0.2.0 | markers | pending     |
      | 0.2.1 | markers | pending     |
      | 0.3.0 | markers | pending     |

  @B-072 @boundary
  Scenario: An unread marker name is kept even when its text is empty
    Given the manifest pins schema version "0.3.0"
    And the manifest's markers carry the name "pending" with an empty text
    When the check runs
    Then the manifest is accepted

  @B-041
  Scenario: An empty file-shape list is invalid
    Given the manifest's companion file list is empty
    When the check runs
    Then the manifest is rejected
    And the rejection names the companion file list

  @B-042
  Scenario: Without epics, path identity checks the Feature folder alone
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the manifest's epics layout declares which path segments carry the epic and the Feature id
    And the root holds a specification in that layout whose Feature folder matches its id and whose epic folder is named nothing like its frontmatter
    And the root holds a second specification in that layout whose Feature folder does not match its id
    When the check runs
    Then the path-identity rule reports the second specification for its Feature folder
    And the path-identity rule reports nothing else

  @B-043
  Scenario: A path identity that is not a segment position is invalid
    Given the manifest's epics layout declares the position of its epic segment as "second"
    When the check runs
    Then the manifest is rejected
    And the rejection names the epics layout and its epic segment

  @B-043 @boundary
  Scenario: A path identity naming anything but the epic and the Feature is invalid
    Given the manifest's epics layout declares a path segment for a "team" beside its epic and its Feature
    When the check runs
    Then the manifest is rejected
    And the rejection names the epics layout and "team"

  @B-074
  Scenario: From schema 0.3.0, an annotation inside a path identity is ignored
    Given the manifest pins schema version "0.3.0"
    And the manifest's epics layout declares its epic and Feature segments and an annotation "$comment"
    When the check runs
    Then the manifest is accepted
    And the epics layout's path identity is read as it is without the annotation

  @B-043 @B-049 @boundary
  Scenario: Below schema 0.3.0, an annotation inside a path identity is invalid
    Given the manifest pins schema version "0.2.1"
    And the manifest's epics layout declares its epic and Feature segments and an annotation "$comment"
    When the check runs
    Then the manifest is rejected
    And the rejection names the epics layout and "$comment"

  @B-045
  Scenario: A rule level outside the three is invalid
    Given the manifest sets the out-of-order-section rule to "loud"
    When the check runs
    Then the manifest is rejected
    And the rejection names that rule id
    And the rejection names "loud"

  @B-045 @boundary
  Scenario: A rule set to error severity is not rejected
    Given the manifest sets the out-of-order-section rule to error severity
    And the root holds a specification with no violations
    When the check runs
    Then the manifest is accepted

  @B-046
  Scenario: A rule's severity is raised from the manifest
    Given a rule that reports its violations at warning severity
    And the manifest sets that rule to error severity
    And the root holds a specification that rule reports
    When the check runs with that rule
    Then that rule's violation is reported at error severity

  @B-044
  Scenario: A rule the manifest sets no level for keeps its own severity
    Given the manifest sets no level for the out-of-order-section rule
    And the root holds a specification with its sections out of order
    When the tool runs as a command on the root
    Then the violation is reported at error severity
    And the exit code is 1


  @B-004 @boundary
  Scenario: Feature and item key spellings are independent
    Given the manifest pins schema version "0.3.0"
    And the manifest and on-disk schemas name the Feature id key "feature_id" and the item id key "work_id"
    And the root holds a Feature and an item using those respective keys
    When the check runs
    Then the Feature and item identities are read from their own kind's key
    And no identity mismatch is reported

  @B-048
  Scenario: Omitted values follow the pinned defaults
    Given the tool ships two schema versions with different missing-test markers
    And the manifest pins the older version and omits the missing-test marker
    When the manifest is loaded
    Then its missing-test marker is the older version's marker

  @B-048 @boundary
  Scenario: An explicit value wins over the pinned default
    Given the tool ships two schema versions with different missing-test markers
    And the manifest pins the older version and sets its missing-test marker to "TBD"
    When the manifest is loaded
    Then its missing-test marker is "TBD"

  @B-049 @boundary
  Scenario Outline: Older pins keep their manifest interpretation
    Given the tool ships schema version "0.3.0" alongside "<pin>"
    And the manifest pins schema version "<pin>"
    And the root exercises a group-less task grammar, a malformed edge and a custom sequence width
    When the check runs
    Then the verdict and manifest rejection behavior equal the recorded behavior for "<pin>"

    Examples:
      | pin   |
      | 0.1.0 |
      | 0.2.0 |
      | 0.2.1 |

  @B-050 @boundary
  Scenario: A task grammar requires its sequence group
    Given the manifest pins schema version "0.3.0"
    And its task grammar is a valid expression with no named sequence group
    When the check runs
    Then the manifest rejection names the task grammar and the missing sequence group
    And the run exits with the invalid-manifest code
    And only the rejection is written to stderr

  @B-050 @boundary
  Scenario: A manifest re-pinned to 0.3.0 keeps its older group-less task grammar and is rejected
    Given the manifest pins schema version "0.3.0"
    And its task grammar is "^[0-9]{4}-[0-9]{2}$", the grammar the default manifests of earlier versions declare
    When the check runs
    Then the manifest rejection names the task grammar and the missing sequence group
    And the run exits with the invalid-manifest code

  @B-051 @boundary
  Scenario: An epic task grammar requires its epic group
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And its task grammar names the sequence group but not the epic group
    When the check runs
    Then the manifest rejection names the task grammar and the missing epic group
    And the run exits with the invalid-manifest code
    And only the rejection is written to stderr

  @B-052 @boundary
  Scenario Outline: A form requires each expected placeholder exactly once
    Given the manifest pins schema version "0.3.0"
    And its "<form>" form is "<value>"
    When the check runs
    Then the manifest rejection names "<form>" and "<value>"
    And the run exits with the invalid-manifest code
    And only the rejection is written to stderr

    Examples:
      | form          | value             |
      | identity      | {id}              |
      | qualifiedEdge | {epic}/{id}/{id}  |
      | localEdge     | fixed             |

  @B-019
  Scenario: An omitted form follows the pinned default
    Given the manifest pins schema version "0.3.0"
    And the manifest omits the qualified-edge form
    When the manifest is loaded
    Then its qualified-edge form is "{epic}/{id}"

  @B-053
  Scenario: A sequence gap message follows the captured width
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the task grammar and on-disk schemas carry a three-digit sequence
    And the root holds items "0001-001" and "0001-004" beside a specification
    When the check runs
    Then the sequence-gap message names the missing number "002"

  @B-053
  Scenario: Without epics, a sequence gap message follows the captured width
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the task grammar and on-disk schemas carry a three-digit sequence
    And the root holds items "0001-001" and "0001-004" beside a specification
    When the check runs
    Then the sequence-gap message names the missing number "002"

  @B-054
  Scenario: A malformed dependency edge retains its text
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar
    And the root holds a specification whose dependency edge is "F2x"
    And that edge matches neither configured edge form
    When the check runs
    Then the unresolved-edge rule reports identifier "F2x"

  @B-054
  Scenario: Without epics, a malformed dependency edge retains its text
    Given the manifest pins schema version "0.3.0"
    And the manifest declares no epic grammar
    And the root holds a specification whose dependency edge is "F2x"
    And that edge matches neither configured edge form
    When the check runs
    Then the unresolved-edge rule reports identifier "F2x"

  @B-068
  Scenario: The default task grammar names its groups
    Given the manifest pins schema version "0.3.0"
    And the manifest declares the epic grammar and no task grammar
    When the check runs
    Then the manifest is not rejected
    And its task grammar names the epic and sequence groups


  @B-048 @boundary
  Scenario: An omitted pin selects the original version's defaults
    Given the tool ships schema version "0.1.0" and a newer version with different defaults
    And the manifest omits its schema version and missing-test marker
    When the manifest is loaded
    Then its schema version is "0.1.0"
    And its missing-test marker is version "0.1.0"'s marker

  @B-048 @boundary
  Scenario: A declared table map is not filled with other default entries
    Given the tool ships two schema versions with different table defaults
    And the manifest pins the older version and declares only its own matrix table headers
    When the manifest is loaded
    Then its table map contains exactly the declared matrix entry and headers

  @B-048 @boundary
  Scenario: Omitted names in a partial role map follow the pinned defaults
    Given the tool ships two schema versions with different role titles
    And the manifest pins the older version and renames only the claims role to "3. Claims"
    When the manifest is loaded
    Then the claims role is "3. Claims"
    And the other roles use the older version's titles

  @B-048 @boundary
  Scenario: A consumer inherits no pinned default rule levels
    Given the tool ships two schema versions with different missing-test markers
    And the older version's default sets the missing-test rule to warning
    And the manifest pins the older version and declares an empty rule map
    When the manifest is loaded
    Then its rule map is empty

  @B-055
  Scenario: The test files and their declaration forms are a manifest setting
    Given the manifest pins schema version "0.2.0"
    And the manifest declares the test files "test/**/*.cs" and the declaration form "void {test}("
    When the check runs
    Then the manifest is accepted

  @B-055
  Scenario: The declaration forms may be left out
    Given the manifest pins schema version "0.2.0"
    And the manifest declares the test files "test/**/*.cs" and no declaration forms
    When the check runs
    Then the manifest is accepted

  @B-055 @boundary
  Scenario: Under schema 0.1.0 the test files are an unknown key
    Given the manifest pins schema version "0.1.0"
    And the manifest declares the test files "test/**/*.cs"
    When the check runs
    Then the manifest is rejected
    And the rejection names the tests key
    And the run exits with the invalid-manifest code

  @B-056
  Scenario Outline: A declaration form without exactly one test placeholder is invalid
    Given the manifest pins schema version "0.2.0"
    And the manifest declares the test files "test/**/*.cs" and the declaration form "<form>"
    When the check runs
    Then the manifest rejection names "<form>"
    And the run exits with the invalid-manifest code

    Examples:
      | form                |
      | void Test(          |
      | {test} and {test}   |

  @B-057
  Scenario: Scenario title matching is a manifest setting that defaults to off
    Given the manifest pins schema version "0.2.0"
    And the manifest says nothing of scenario title matching
    When the manifest is loaded
    Then scenario title matching is off

  @B-057
  Scenario: Scenario title matching can be turned on
    Given the manifest pins schema version "0.2.0"
    And the manifest turns scenario title matching on
    When the manifest is loaded
    Then scenario title matching is on

  @B-058
  Scenario: The status markers default to their own names
    Given the manifest pins schema version "0.2.0"
    And the manifest names no covered, partial, waived, withdrawn or superseded marker
    When the manifest is loaded
    Then those markers are "Covered", "Partial", "Waived", "Withdrawn" and "Superseded"

  @B-058
  Scenario: A status marker the manifest names replaces its default
    Given the manifest pins schema version "0.2.0"
    And the manifest's covered marker is "Done"
    When the manifest is loaded
    Then the covered marker is "Done"
    And the partial marker is "Partial"

  @B-059
  Scenario: Section owners name only sections the manifest lists
    Given the manifest pins schema version "0.2.0"
    And the manifest names spec-author as the owner of "3. Acceptance Criteria"
    When the check runs
    Then the manifest is accepted

  @B-059
  Scenario Outline: An owner entry the sections do not bear out is invalid
    Given the manifest pins schema version "0.2.0"
    And the manifest's owners map "<title>" to <roles>
    When the check runs
    Then the manifest rejection names "<title>"
    And the run exits with the invalid-manifest code

    Examples:
      | title                  | roles           |
      | 3. Claims              | spec-author     |
      | 3. Acceptance Criteria | an empty list   |

  @B-059 @boundary
  Scenario: The manifest has no default section owners
    Given the manifest pins schema version "0.2.0"
    And the manifest names no owners
    When the manifest is loaded
    Then no section has an owner

  @B-060
  Scenario: Required specification directories default to none
    Given the manifest pins schema version "0.2.0"
    And the manifest names no required specification directories
    When the manifest is loaded
    Then the required specification directories are an empty list

  @B-061
  Scenario: A rule whose own level is off reports only when raised
    Given the manifest pins schema version "0.2.0"
    And the manifest sets no level for the waiver rule
    And the root holds a specification with a waived row that names no approver
    When the check runs
    Then the waiver rule reports nothing

  @B-061
  Scenario: A rule whose own level is off reports when the manifest raises it
    Given the manifest pins schema version "0.2.0"
    And the manifest sets the waiver rule to warning
    And the root holds a specification with a waived row that names no approver
    When the check runs
    Then the waiver rule reports that row at warning severity

  @B-061
  Scenario: The default manifest sets the waiver and retired-claim rules to off
    Given the default manifest of schema version "0.2.0"
    When its rule settings are read
    Then the waiver rule and the retired-claim rule are set to off

  @B-062
  Scenario: A rule whose own level is off and not raised is not counted
    Given the manifest pins schema version "0.2.0"
    And the manifest sets no level for the waiver rule
    When the check runs
    Then the count of rules evaluated excludes the waiver rule

  @B-063
  Scenario: The done marker defaults to its own name
    Given the manifest pins schema version "0.3.0"
    And the manifest names no done marker
    When the manifest is loaded
    Then the done marker is "done"

  @B-063
  Scenario: A done marker the manifest names replaces its default
    Given the manifest pins schema version "0.3.0"
    And the manifest's done marker is "delivered"
    When the manifest is loaded
    Then the done marker is "delivered"

  @B-064 @B-022 @B-023
  Scenario: An empty done marker is invalid
    Given the manifest pins schema version "0.3.0"
    And the manifest's done marker is empty
    When the check runs
    Then the manifest is rejected
    And the rejection names the done marker
    And the run exits with the invalid-manifest code
    And only the rejection is written to stderr


  @B-065 @B-002
  Scenario: The working schema checks the sign-off table headers
    Given the manifest pins schema version "0.2.0"
    And the manifest declares no table headers
    And the root holds a specification whose sign-off table has a "Decision" column in second place
    When the check runs
    Then the table-header rule expects "Section | Status | Reviewer | Note" for the sign-off section

  @B-066
  Scenario: A table role left out keeps the pinned default headers
    Given the manifest pins schema version "0.2.0"
    And the manifest declares only its matrix table headers
    When the manifest is loaded
    Then the sign-off table headers are "Section | Status | Reviewer | Note"
    And the matrix table headers keep the declared names

  @B-066 @boundary
  Scenario: Explicit sign-off headers replace their whole default list
    Given the manifest pins schema version "0.2.0"
    And the manifest declares sign-off headers "Area | Verdict | Approver | Reason"
    When the manifest is loaded
    Then the sign-off table headers are "Area | Verdict | Approver | Reason"

  @B-067 @boundary
  Scenario: An older pin keeps its table-map replacement behavior
    Given the manifest pins schema version "0.1.0"
    And the manifest declares only its matrix table headers
    When the manifest is loaded
    Then the table map contains no sign-off entry
    And the matrix table headers keep the declared names

  @B-076
  Scenario: CI and Release enforce their own claim prefixes
    Given the schema supports Feature claim prefixes
    And the repository uses its default claim grammar
    And CI declares claim_prefix "CI-AC-" and claim "CI-AC-001"
    And Release declares claim_prefix "RELEASE-AC-" and claim "RELEASE-AC-001"
    When the check runs
    Then both Features' claims pass the claim ID check
    When CI also declares "RELEASE-AC-001"
    And the check runs
    Then SPEC4003 reports the new CI claim at its declaration, naming "RELEASE-AC-001" and the required prefix "CI-AC-"
    And Release's claim still passes the claim ID check

  @B-076 @boundary
  Scenario: A claim prefix includes its literal punctuation and case
    Given the schema supports Feature claim prefixes
    And the repository uses its default claim grammar
    And the manifest reads claim tags ignoring case
    And CI declares claim_prefix "CI.AC-" and claims "CI.AC-001", "CIXAC-002" and "ci.ac-003"
    When the check runs
    Then the claim ID check reports "CIXAC-002" and "ci.ac-003" only

  @B-004 @B-076
  Scenario: The manifest names the Feature's prefix key
    Given the schema supports Feature claim prefixes
    And the manifest and the selected Feature schema name the claim prefix key "criterion_prefix"
    And the repository uses its default claim grammar
    And CI declares criterion_prefix "CI-AC-" and claim "RELEASE-AC-001"
    When the check runs
    Then SPEC4003 reports the CI claim at its declaration, naming "RELEASE-AC-001" and the required prefix "CI-AC-"

  @B-077 @boundary
  Scenario: A Feature can omit the prefix
    Given the schema supports Feature claim prefixes
    And the repository uses its default claim grammar
    And CI declares claim_prefix "CI-AC-"
    And another Feature declares no prefix and has claims "B-001" and "bad-id"
    When the check runs
    Then the claim ID check reports only "bad-id" in the Feature without a prefix

  @B-078
  Scenario Outline: An invalid prefix is a Feature frontmatter error
    Given the schema supports Feature claim prefixes
    And the CI Feature frontmatter contains the line '<declaration>'
    When the check runs
    Then SPEC1002 reports the invalid claim prefix in the CI specification

    Examples:
      | declaration              |
      | claim_prefix: ""         |
      | claim_prefix: "   "      |
      | claim_prefix: ["CI-AC-"] |

  @B-049 @boundary
  Scenario: An older pin gives a custom frontmatter field no prefix semantics
    Given the manifest pins schema version "0.2.1"
    And the frontmatter schemas are read from the root
    And the root's Feature schema permits a text field named "claim_prefix"
    And CI declares claim_prefix "CI-AC-" and claim "B-001"
    When the check runs
    Then the CI claim passes the claim ID check

  @B-079
  Scenario: A Feature prefix keeps the default numbered suffix
    Given the schema supports Feature claim prefixes
    And the manifest uses all shipped defaults
    And CI declares claim_prefix "CI-AC-"
    And CI declares the following claims:
      | Claim ID    |
      | CI-AC-001   |
      | CI-AC-001a  |
      | CI-AC-01    |
      | CI-AC-0001  |
      | CI-AC-001A  |
      | CI-AC-001aa |
      | B-002       |
    When the check runs
    Then the claim ID check accepts only "CI-AC-001" and "CI-AC-001a"

  @B-080
  Scenario: The matrix and companion resolve the complete prefixed ID
    Given the schema supports Feature claim prefixes
    And the manifest uses all shipped defaults
    And CI declares claim_prefix "CI-AC-" and claim "CI-AC-001a"
    And CI's matrix cites "CI-AC-001a" and "CI-AC-002"
    And CI's companion tags its scenarios with "@CI-AC-001a" and "@CI-AC-002"
    When the check runs
    Then the only unresolved matrix reference is "CI-AC-002"
    And the only unresolved claim tag is "@CI-AC-002", with identifier "CI-AC-002"

  @B-037 @B-080 @boundary
  Scenario: A case-insensitive companion tag resolves the full prefixed ID
    Given the schema supports Feature claim prefixes
    And the repository uses its default claim grammar
    And the manifest reads claim tags ignoring case
    And CI declares claim_prefix "CI-AC-" and claim "CI-AC-001a"
    And its companion tags scenarios with "@ci-ac-001A" and "@ci-ac-002"
    When the check runs
    Then the only unresolved claim tag is "@ci-ac-002", with identifier "ci-ac-002"

  @B-077 @B-079 @B-080
  Scenario: The Feature declaration selects the claim grammar
    Given the schema supports Feature claim prefixes
    And the repository's claim-ID regex is "^(CI-AC-|REQ-)[0-9]{4}$"
    And CI declares claim_prefix "CI-AC-"
    And Release omits the prefix
    And each Feature declares "CI-AC-001a", "CI-AC-0001" and "REQ-0001"
    And CI's matrix and companion cite "CI-AC-001a"
    And Release's matrix and companion cite "REQ-0001"
    When the check runs
    Then the only well-formed CI claim is "CI-AC-001a"
    And the well-formed Release claims are "CI-AC-0001" and "REQ-0001"
    And both Features' matrix references and companion claim tags resolve

  @B-081
  Scenario Outline: An ids record is accepted from schema 0.4.0
    Given the manifest pins schema version "0.4.0"
    And the manifest's ids key holds a record for <types>
    When the check runs
    Then the manifest is accepted

    Examples:
      | types                                                       |
      | claim IDs                                                   |
      | scenario IDs                                                |
      | claim, constraint, open question, scenario and decision IDs |
      | ADR and lesson numbers                                      |

  @B-082 @B-022 @B-023
  Scenario Outline: An older pin rejects the ids key
    Given the manifest pins schema version "<version>"
    And the manifest's ids key holds a record for claim IDs
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the rejection naming the ids key
    And the standard output is empty

    Examples:
      | version |
      | 0.3.0   |
      | 0.3.1   |

  @B-083 @B-022 @B-023
  Scenario Outline: A malformed ids key is rejected
    Given the manifest pins schema version "0.4.0"
    And the manifest's ids key <shape>
    When the check runs
    Then the manifest is rejected
    And the rejection names <member>

    Examples:
      | shape                                       | member                    |
      | is a list                                   | the ids key               |
      | holds a record for task IDs                 | the task member           |
      | gives claim IDs a text in place of a record | the claim record          |
      | gives claim IDs a record with a prefix      | the claim record's prefix |
      | gives claim IDs a record with a size        | the claim record's size   |

  @B-020 @B-081 @boundary
  Scenario: An annotation in an ids record is ignored
    Given the manifest pins schema version "0.4.0"
    And the manifest gives claim IDs a record of a plain text, an id pattern and a "$comment" annotation
    When the check runs
    Then the manifest is accepted

  @B-084 @B-022 @B-023
  Scenario Outline: A plain text or form that is not one closing id is rejected
    Given the manifest pins schema version "0.4.0"
    And the manifest gives <type> the <member> "<text>"
    When the check runs
    Then the manifest is rejected
    And the rejection names <type> and "<text>"

    Examples:
      | type        | member     | text                   |
      | claim IDs   | form       | ACTIVITY-{id}          |
      | claim IDs   | form       | {prefix}-{prefix}-{id} |
      | claim IDs   | form       | {id}-{prefix}          |
      | claim IDs   | form       | {prefix}-{id}-x        |
      | claim IDs   | form       | {prefix}-{seq}-{id}    |
      | claim IDs   | plain text | {prefix}-{id}          |
      | claim IDs   | plain text | B-{id}-{id}            |
      | claim IDs   | plain text | B-                     |
      | ADR numbers | form       | {prefix}-{id}          |

  @B-085 @B-022 @B-023
  Scenario Outline: An ids record id that is not a usable pattern is rejected
    Given the manifest pins schema version "0.4.0"
    And the manifest gives claim IDs a record whose id pattern is <pattern>
    When the check runs
    Then the manifest is rejected
    And the rejection names claim IDs and that pattern

    Examples:
      | pattern                        |
      | the empty text                 |
      | a number                       |
      | "[0-9", which does not compile |

  @B-086
  Scenario: The claim record sets a prefixed Feature's claim grammar
    Given the manifest pins schema version "0.4.0"
    And the claim record has the form "{prefix}-{id}" and an id of six or thirteen base32 characters
    And Activity declares claim_prefix "ACTIVITY"
    And Activity declares the following claims:
      | Claim ID               |
      | ACTIVITY-k3x9ab        |
      | ACTIVITY-0d2kq8v1m3n4p |
      | ACTIVITY-001           |
      | ACTIVITY001            |
      | ACTIVITY-K3X9AB        |
      | ACTIVITY-k3x9a         |
      | B-k3x9ab               |
    When the check runs
    Then the claim ID check accepts only "ACTIVITY-k3x9ab" and "ACTIVITY-0d2kq8v1m3n4p"

  @B-086 @B-077 @boundary
  Scenario: A Feature without a prefix reads the claim record's plain text
    Given the manifest pins schema version "0.4.0"
    And the claim record has the form "{prefix}-{id}", the plain text "B-{id}" and an id of three digits
    And Activity declares claim_prefix "ACTIVITY"
    And another Feature declares no prefix and has claims "B-001" and "ACTIVITY-001"
    When the check runs
    Then the claim ID check reports only "ACTIVITY-001" in the Feature without a prefix

  @B-087
  Scenario: A claim outside the claim record's form names the authored ID and the head
    Given the manifest pins schema version "0.4.0"
    And the claim record has the form "{prefix}-{id}" and an id of six or thirteen base32 characters
    And Activity declares claim_prefix "ACTIVITY" and claim "ACTIVITY-001"
    When the check runs
    Then SPEC4003 reports the claim at its declaration, naming "ACTIVITY-001" and the required prefix "ACTIVITY-"

  @B-088
  Scenario: The matrix and companion resolve claim IDs the claim record shapes
    Given the manifest pins schema version "0.4.0"
    And the claim record has the form "{prefix}-{id}" and an id of six or thirteen base32 characters
    And Activity declares claim_prefix "ACTIVITY" and claim "ACTIVITY-k3x9ab"
    And Activity's matrix cites "ACTIVITY-k3x9ab" and "ACTIVITY-m7p2qr"
    And Activity's companion tags its scenarios with "@ACTIVITY-k3x9ab" and "@ACTIVITY-m7p2qr"
    When the check runs
    Then the only unresolved matrix reference is "ACTIVITY-m7p2qr"
    And the only unresolved claim tag is "@ACTIVITY-m7p2qr", with identifier "ACTIVITY-m7p2qr"

  @B-089
  Scenario Outline: Schema 0.4.0's default grammars admit minted ids
    Given the manifest pins schema version "0.4.0" and declares no <type> record
    Then for a Feature that declares no claim prefix the shipped default <type> grammar admits "<admitted>"
    And it rejects "<rejected>"

    Examples:
      | type          | admitted         | rejected     |
      | claim         | B-k3x9ab         | B-k3x9a      |
      | claim         | B-0d2kq8v1m3n4p  | B-K3X9AB     |
      | constraint    | C-k3x9ab         | C-k3x9abc    |
      | constraint    | C-0d2kq8v1m3n4p  | k3x9ab       |
      | open question | OQ-k3x9ab        | OQ-k3x9ai    |
      | open question | OQ-0d2kq8v1m3n4p | Q-k3x9ab     |
      | scenario      | S-k3x9ab         | S-k3x9a      |
      | scenario      | S-0d2kq8v1m3n4p  | s-k3x9ab     |
      | decision      | k3x9ab           | D-k3x9ab     |
      | decision      | 0d2kq8v1m3n4p    | k3x9abcd     |
      | ADR           | k3x9abmn         | k3x9ab       |
      | ADR           | 0d2kq8v1m3n4p    | ADR-k3x9abmn |
      | lesson        | k3x9abmn         | k3x9abmno    |
      | lesson        | 0d2kq8v1m3n4p    | k3x9abmnu    |

  @B-090
  Scenario Outline: Schema 0.4.0's default grammars keep every 0.3.1 id
    Given the manifest pins schema version "0.4.0" and declares no <type> record
    Then for a Feature that declares no claim prefix the shipped default <type> grammar admits "<id>"

    Examples:
      | type          | id     |
      | claim         | B-001  |
      | claim         | B-042a |
      | constraint    | C-1    |
      | constraint    | C-120  |
      | open question | OQ-7   |
      | open question | OQ-78  |

  @B-091
  Scenario: Records the check does not read leave the check unchanged
    Given the manifest pins schema version "0.4.0"
    And the manifest gives constraint, open question, decision, ADR and lesson IDs records of their own
    And it opts claim IDs in to minting
    And Activity declares claim_prefix "ACTIVITY" and claim "ACTIVITY-001"
    When the check runs
    Then the report equals the report for the same tree with those records and the opt-in removed

  @B-092 @B-022 @B-023
  Scenario Outline: Schema 0.4.0 rejects the old id settings
    Given the manifest pins schema version "0.4.0"
    And the manifest holds <old setting>
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the rejection
    And the standard output is empty

    Examples:
      | old setting                          |
      | a mint key that opts claim IDs in    |
      | a claim grammar under identifiers    |
      | a scenario grammar under identifiers |
      | a decision grammar under identifiers |

  @B-092 @boundary
  Scenario: Schema 0.4.0 keeps the task, Feature and epic grammars under identifiers
    Given the manifest pins schema version "0.4.0"
    And the manifest declares task, Feature and epic grammars under identifiers
    When the check runs
    Then the manifest is accepted

  @B-093
  Scenario Outline: The rejection names the ids record to move to
    Given the manifest pins schema version "0.4.0"
    And the manifest holds <old setting>
    When the check runs
    Then the rejection names the ids record for <type>

    Examples:
      | old setting                                | type              |
      | a mint key that opts ADR numbers in        | ADR numbers       |
      | a constraint grammar under identifiers     | constraint IDs    |
      | an open question grammar under identifiers | open question IDs |

  @B-094 @B-022 @B-023
  Scenario Outline: Claim and scenario records with one head are rejected
    Given the manifest pins schema version "0.4.0"
    And the claim record has the <member> "<claim>" and the scenario record the <member> "<scenario>"
    When the check runs
    Then the manifest is rejected
    And the rejection names the claim and scenario records

    Examples:
      | member     | claim         | scenario      |
      | plain text | X-{id}        | X-{id}        |
      | form       | {prefix}-{id} | {prefix}-{id} |

  @B-095
  Scenario: A scenario tag with a longer head is not read as a claim tag
    Given the manifest pins schema version "0.4.0"
    And the claim record has the form "{prefix}-{id}" and an id that admits any text
    And the scenario record has the form "{prefix}-SCENARIO-{id}"
    And Activity declares claim_prefix "ACTIVITY" and claim "ACTIVITY-k3x9ab"
    And Activity's companion tags one scenario with "@ACTIVITY-k3x9ab" and "@ACTIVITY-SCENARIO-m7p2qr"
    When the check runs
    Then no claim tag in Activity's companion is unresolved

  @B-097
  Scenario: An ids record fills what it leaves out from the shipped record
    Given the manifest pins schema version "0.4.0"
    And the claim record holds only an id of six base32 characters
    And a Feature without a prefix declares claims "B-k3x9ab" and "C-k3x9ab"
    When the check runs
    Then the claim ID check reports only "C-k3x9ab"

  @B-098
  Scenario: The shipped claim form keeps the prefix with no separator
    Given the manifest pins schema version "0.4.0" and declares no claim record
    And Activity declares claim_prefix "CI-AC-" and claims "CI-AC-001", "CI-AC-k3x9ab" and "CI-AC-1"
    When the check runs
    Then the claim ID check accepts only "CI-AC-001" and "CI-AC-k3x9ab"

  @B-099
  Scenario Outline: Schema 0.4.0's default grammars admit the numbered ids in the tree
    Given the manifest pins schema version "0.4.0" and declares no <type> record
    Then the shipped default <type> grammar admits "<admitted>"
    And it rejects "<rejected>"

    Examples:
      | type     | admitted | rejected |
      | scenario | S-1      | S-       |
      | scenario | S-120    | S-12a    |
      | decision | 0005     | 005      |
      | ADR      | 0036     | ADR-0036 |
      | lesson   | 0001     | 00001    |

  @B-100
  Scenario Outline: A Feature whose prefix gives its claims and scenarios one head is reported
    Given the manifest pins schema version "0.4.0" and declares no scenario record
    And the claim record has the form "<claim form>"
    And Activity declares claim_prefix "<prefix>" and claim "B-001"
    When the check runs
    Then the claim ID check reports Activity's claim prefix, naming the head "S-"
    And it reports no claim of Activity

    Examples:
      | claim form    | prefix |
      | {prefix}{id}  | S-     |
      | {prefix}-{id} | S      |

  @B-101
  Scenario: A claim ID that would read as a scenario tag is reported
    Given the manifest pins schema version "0.4.0"
    And the claim record has the form "{prefix}-{id}" and an id that admits any text
    And the scenario record has the form "{prefix}-SCENARIO-{id}"
    And Activity declares claim_prefix "ACTIVITY" and claims "ACTIVITY-k3x9ab" and "ACTIVITY-SCENARIO-m7p2qr"
    When the check runs
    Then the claim ID check reports only "ACTIVITY-SCENARIO-m7p2qr"

  @B-100 @B-101 @boundary
  Scenario: A claim head that begins a longer scenario head is not reported
    Given the manifest pins schema version "0.4.0"
    And the claim record has the form "{prefix}-{id}"
    And the scenario record has the form "{prefix}-SCENARIO-{id}"
    And Activity declares claim_prefix "ACTIVITY" and claim "ACTIVITY-k3x9ab"
    And Activity's companion tags one scenario with "@ACTIVITY-k3x9ab" and "@ACTIVITY-SCENARIO-m7p2qr"
    When the check runs
    Then the check reports nothing for Activity

  @B-102
  Scenario: The constraints and open-questions roles default to their sections
    Given the manifest pins schema version "0.5.0"
    And the manifest names no constraints role and no open-questions role
    When the manifest is loaded
    Then the constraints role is "4. Constraints"
    And the open-questions role is "11. Open Questions"

  @B-103
  Scenario: The record values default to the shipped record folders
    Given the manifest pins schema version "0.5.0"
    And the manifest names no record folders and no record file shape
    When the manifest is loaded
    Then the record folders beside a specification are "decisions", "adr" and "lessons"
    And the repository-wide record folders are ".spec/adr" and ".spec/lessons"
    And a record file is named with a record number, a hyphen, any text and ".md"

  @B-104
  Scenario: An empty list of record folder names is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest's list of record folder names is empty
    When the check runs
    Then the manifest is rejected
    And the rejection names the record folder list

  @B-105
  Scenario Outline: A repository-wide record folder outside the repository is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest names <path> as a repository-wide record folder
    When the check runs
    Then the manifest is rejected
    And the rejection names the repository-wide record folder list

    Examples:
      | path                              |
      | an absolute path                  |
      | a path that leaves the repository |

  @B-106
  Scenario Outline: An older pin rejects the record and work-item values
    Given the manifest pins schema version "0.4.0"
    And the manifest declares <values>
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the rejection naming that key

    Examples:
      | values              |
      | its record folders  |
      | its work-item files |

  @B-107
  Scenario: Work-item values are never filled
    Given the manifest pins schema version "0.5.0"
    And the manifest declares no work-item files and names no sequence file
    When the manifest is loaded
    Then it declares no work-item files and names no sequence file

  @B-107
  Scenario: Work-item files may be declared without a sequence file
    Given the manifest pins schema version "0.5.0"
    And the manifest declares work-item files with their id grammar and names no sequence file
    When the manifest is loaded
    Then the manifest is accepted

  @B-108
  Scenario Outline: Work-item files and their id grammar are declared together
    Given the manifest pins schema version "0.5.0"
    And the manifest declares <one> and not <the other>
    When the check runs
    Then the manifest is rejected
    And the rejection names the work-item values

    Examples:
      | one                    | the other              |
      | work-item files        | a work-item id grammar |
      | a work-item id grammar | work-item files        |

  @B-109
  Scenario: An added record folder declares its record type
    Given the manifest pins schema version "0.5.0"
    And the manifest adds the record folder "rfcs" with the record type "decision"
    When the manifest is loaded
    Then the record folder "rfcs" has the record type "decision"

  @B-110
  Scenario: An added record folder with no record type is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest adds the record folder "rfcs" with no record type
    When the check runs
    Then the manifest is rejected
    And the rejection names the record folder list

  @B-110
  Scenario: A record folder with a record type outside the three is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest adds the record folder "rfcs" with the record type "rfc"
    When the check runs
    Then the manifest is rejected
    And the rejection names the record folder list

  @B-111
  Scenario: An empty list of repository-wide record folders is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest's list of repository-wide record folders is empty
    When the check runs
    Then the manifest is rejected
    And the rejection names the repository-wide record folder list

  @B-112
  Scenario: A sequence file without work-item files is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest names a sequence file and declares no work-item files
    When the check runs
    Then the manifest is rejected
    And the rejection names the work-item values

  @B-113
  Scenario: An empty list of work-item files is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest's list of work-item files is empty
    When the check runs
    Then the manifest is rejected
    And the rejection names the work-item values

  @B-114
  Scenario Outline: A sequence file path outside the repository is invalid
    Given the manifest pins schema version "0.5.0"
    And the manifest names the sequence file by <path>
    When the check runs
    Then the manifest is rejected
    And the rejection names the sequence file

    Examples:
      | path                              |
      | an absolute path                  |
      | a path that leaves the repository |

  @B-115
  Scenario: A sequence file needs a work-item grammar of digits
    Given the manifest pins schema version "0.5.0"
    And the manifest declares work-item files whose ids are a letter and four digits
    And the manifest names a sequence file
    When the check runs
    Then the manifest is rejected
    And the rejection names the work-item values

  @B-116
  Scenario Outline: The digits-only grammars beside a sequence file
    Given the manifest pins schema version "0.5.0"
    And the manifest declares work-item files whose id grammar is <grammar>
    And the manifest names a sequence file
    When the manifest is loaded
    Then the manifest is accepted

    Examples:
      | grammar      |
      | `\d+`        |
      | `[0-9]+`     |
      | `\d{4}`      |
      | `^[0-9]{4}$` |
      | `^\d+$`      |

  @B-117
  Scenario: A default record folder keeps its default type
    Given the manifest pins schema version "0.5.0"
    And the manifest declares the record folders "decisions" and "rfcs", "rfcs" with the record type "decision"
    When the manifest is loaded
    Then the record folder "decisions" has the record type "decision"

  @B-118
  Scenario: A stated type overrides a default record folder's
    Given the manifest pins schema version "0.5.0"
    And the manifest declares the record folder "adr" with the record type "decision"
    When the manifest is loaded
    Then the record folder "adr" has the record type "decision"

  @B-119
  Scenario: A digit outside ASCII does not match a work-item grammar
    Given the manifest pins schema version "0.5.0"
    And the manifest declares work-item files whose id grammar is `\d{4}`
    And a work-item file whose id is four Arabic-Indic digits
    When the work-item files are read
    Then that file's id does not match the work-item id grammar

  @B-120
  Scenario Outline: A Feature or epic ids record is accepted from schema 0.5.1
    Given the manifest pins schema version "0.5.1"
    And the manifest gives <type> a record of <members>
    When the check runs
    Then the manifest is accepted

    Examples:
      | type        | members                                  |
      | Feature IDs | a plain text                             |
      | Feature IDs | a plain text and an opt-in to minting    |
      | epic IDs    | an opt-in to minting                     |
      | epic IDs    | a plain text and a "$comment" annotation |

  @B-121
  Scenario Outline: A Feature or epic plain text left out is the shipped one
    Given the manifest pins schema version "0.5.1"
    And the manifest's ids key <shape>
    When the manifest is loaded
    Then the plain text of <type> is "<plain>"

    Examples:
      | shape                                              | type        | plain |
      | holds no record for Feature IDs                    | Feature IDs | F{id} |
      | gives Feature IDs a record of an opt-in to minting | Feature IDs | F{id} |
      | holds no record for epic IDs                       | epic IDs    | {id}  |
      | gives epic IDs a record of an opt-in to minting    | epic IDs    | {id}  |

  @B-122 @B-022 @B-023
  Scenario Outline: A grammar or form in a Feature or epic ids record is rejected
    Given the manifest pins schema version "0.5.1"
    And the manifest's ids key gives <type> a record with <a member>
    When the check runs
    Then the manifest is rejected
    And the rejection names <member>

    Examples:
      | type        | a member      | member                    |
      | Feature IDs | an id pattern | the feature record's id   |
      | Feature IDs | a form        | the feature record's form |
      | epic IDs    | an id pattern | the epic record's id      |
      | epic IDs    | a form        | the epic record's form    |
      | epic IDs    | a prefix      | the epic record's prefix  |

  @B-083 @boundary
  Scenario Outline: A schema before 0.5.1 rejects a Feature or epic ids record
    Given the manifest pins schema version "0.5.0"
    And the manifest gives <type> a record of a plain text
    When the check runs
    Then the manifest is rejected
    And the rejection names <member>

    Examples:
      | type        | member             |
      | Feature IDs | the feature member |
      | epic IDs    | the epic member    |

  @B-123
  Scenario: Feature and epic ids records leave the check unchanged
    Given the manifest pins schema version "0.5.1"
    And the manifest gives Feature and epic IDs records of their own
    And it opts Feature and epic IDs in to minting
    And a tree with one malformed Feature ID and one malformed epic ID
    When the check runs
    Then the report equals the report for the same tree with those records and the opt-in removed

  @B-123 @boundary
  Scenario: An epic ids record does not declare an epic tier
    Given the manifest pins schema version "0.5.1"
    And the manifest declares no epic grammar
    And it opts epic IDs in to minting
    And a Feature that belongs to no epic
    When the check runs
    Then the report equals the report for the same tree with the opt-in removed

  @B-124
  Scenario Outline: An item ids record is accepted from schema 0.5.1
    Given the manifest pins schema version "0.5.1"
    And the manifest gives work-item IDs a record of <members>
    When the check runs
    Then the manifest is accepted

    Examples:
      | members                                                 |
      | a plain text and an id pattern                          |
      | a plain text, an id pattern and an opt-in to minting    |
      | a plain text, an id pattern and a "$comment" annotation |

  @B-083 @boundary
  Scenario: A schema before 0.5.1 rejects an item ids record
    Given the manifest pins schema version "0.5.0"
    And the manifest gives work-item IDs a record of a plain text and an id pattern
    When the check runs
    Then the manifest is rejected
    And the rejection names the item member

  @B-084 @B-022 @B-023
  Scenario: A form in an item ids record is rejected
    Given the manifest pins schema version "0.5.1"
    And the manifest gives work-item IDs a record of a plain text, an id pattern and the form "{prefix}-{id}"
    When the check runs
    Then the manifest is rejected
    And the rejection names work-item IDs and "{prefix}-{id}"

  @B-125 @B-022 @B-023
  Scenario Outline: An item ids record without its plain text or id pattern is rejected
    Given the manifest pins schema version "0.5.1"
    And the manifest gives work-item IDs a record of <members>
    When the check runs
    Then the manifest is rejected
    And the rejection names <missing>

    Examples:
      | members              | missing                                     |
      | an id pattern        | the item record's plain text                |
      | a plain text         | the item record's id pattern                |
      | an opt-in to minting | the item record's plain text and id pattern |

  @B-126
  Scenario: An item ids record leaves the check unchanged
    Given the manifest pins schema version "0.5.1"
    And the manifest declares work-item files whose id grammar is `\d{4}`
    And the manifest gives work-item IDs a record whose id pattern admits three digits alone
    And it opts work-item IDs in to minting
    And a tree with one work item whose id is four digits and one whose id is three
    When the check runs
    Then the report equals the report for the same tree with that record removed

  @B-127
  Scenario: The stamp text defaults to the shipped wording
    Given the manifest pins schema version "0.6.0"
    And the manifest names no stamp text
    When the manifest is loaded
    Then a section stamp begins with "last written by:"

  @B-127
  Scenario: A repository names its own stamp text
    Given the manifest pins schema version "0.6.0"
    And the manifest names the stamp text "section owner:"
    When the manifest is loaded
    Then a section stamp begins with "section owner:"

  @B-128
  Scenario: The stamp roles default to the shipped template's
    Given the manifest pins schema version "0.6.0"
    And the manifest lists no stamp roles
    When the manifest is loaded
    Then the stamp roles are "spec-author", "implementer", "test-writer" and "spec-reviewer"

  @B-128
  Scenario: A repository names its own stamp roles
    Given the manifest pins schema version "0.6.0"
    And the manifest lists the stamp roles "spec-author" and "benchmarker"
    When the manifest is loaded
    Then the stamp roles are "spec-author" and "benchmarker"

  @B-129
  Scenario: The stamp date form defaults to the frontmatter date form
    Given the manifest pins schema version "0.6.0"
    And the manifest names no stamp date form
    When the manifest is loaded
    Then a stamp date is four digits, two digits and two digits, joined by hyphens

  @B-129
  Scenario: A repository names its own stamp date form
    Given the manifest pins schema version "0.6.0"
    And the manifest names a stamp date form of two digits, two digits and four digits, joined by dots
    When the manifest is loaded
    Then a stamp date is two digits, two digits and four digits, joined by dots

  @B-130 @B-022 @B-023
  Scenario Outline: A blank stamp text is rejected
    Given the manifest pins schema version "0.6.0"
    And the manifest names a stamp text that is <text>
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the rejection naming that key

    Examples:
      | text        |
      | empty       |
      | white space |

  @B-131 @B-022 @B-023
  Scenario Outline: An empty list of stamp roles, or a blank role in it, is rejected
    Given the manifest pins schema version "0.6.0"
    And the manifest lists <roles>
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the rejection naming that key

    Examples:
      | roles                                 |
      | no roles in a list of stamp roles     |
      | an empty role among its stamp roles   |
      | a white-space role in its stamp roles |

  @B-132 @B-022 @B-023
  Scenario: A stamp date form that does not compile is rejected
    Given the manifest pins schema version "0.6.0"
    And the manifest names a stamp date form with an unclosed group
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the rejection naming that key

  @B-133 @B-022 @B-023 @boundary
  Scenario Outline: A schema before 0.6.0 rejects the stamp values
    Given the manifest pins schema version "0.5.1"
    And the manifest declares <value>
    When the tool runs as a command on the root
    Then the exit code is 3
    And the standard error carries only the rejection naming that key

    Examples:
      | value             |
      | a stamp text      |
      | its stamp roles   |
      | a stamp date form |

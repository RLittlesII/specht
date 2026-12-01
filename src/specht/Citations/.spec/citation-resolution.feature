Feature: Citation resolution
  As the reviewer of a change following a cited key
  I want the key answered with where it points, its text and its status, or told plainly that it names nothing or several things
  So that a citation is checked in one call instead of by a search through the tree

  Background:
    Given a repository whose tree holds Feature 0001-F2, with claim B-044, constraint C-3 and open question OQ-8
    And Feature 0001-F7, whose adr folder holds record 0002 and whose lessons folder holds record 0001
    And Feature 0228-F2, whose decisions folder holds record 0001
    And repository-wide ADRs 0002 and 0029 and repository-wide lesson 0001

  @B-001
  Scenario: A Feature key resolves to its specification
    When the key "0001-F2" is resolved
    Then the answer is resolved
    And it gives the specification's path, line 1, its title and both its statuses

  @B-002
  Scenario: A claim key resolves to its row
    When the key "0001-F2 B-044" is resolved
    Then the answer is resolved
    And it gives the specification's path, the claim's line, its text and its status

  @B-003
  Scenario: A constraint key resolves to its row
    When the key "0001-F2 C-3" is resolved
    Then the answer gives the constraint's path, line, text and what it rules out

  @B-004
  Scenario: An open-question key resolves to its row
    Given open question OQ-8 has a dated resolution
    When the key "0001-F2 OQ-8" is resolved
    Then the answer gives the question's path, line, text and resolution
    And it says the question is resolved

  @B-005
  Scenario Outline: A Feature-local record key resolves to its file
    When the key "<key>" is resolved
    Then the answer is resolved to the <kind> record in that Feature's <folder> folder

    Examples:
      | key                   | kind     | folder    |
      | 0228-F2 decision 0001 | decision | decisions |
      | 0001-F7 ADR-0002      | ADR      | adr       |
      | 0001-F7 lesson 0001   | lesson   | lessons   |

  @B-006
  Scenario Outline: A record key without a Feature key names a repository-wide record
    When the key "<key>" is resolved
    Then the answer is resolved to the repository-wide <kind> numbered <number>

    Examples:
      | key         | kind   | number |
      | ADR-0029    | ADR    | 0029   |
      | lesson 0001 | lesson | 0001   |

  @B-006 @boundary
  Scenario: A record key without a Feature key never names a Feature-local record
    Given no repository-wide ADR is numbered 0005
    And Feature 0001-F7's adr folder holds record 0005
    When the key "ADR-0005" is resolved
    Then the answer is missing

  @B-007
  Scenario: A local key resolves within the citing specification
    When the key "B-044" is resolved as cited from Feature 0001-F2's specification
    Then the answer is resolved to claim B-044 of 0001-F2

  @B-007 @boundary
  Scenario: A local key is not resolved against another specification
    Given Feature 0001-F7 declares no claim B-044
    When the key "B-044" is resolved as cited from Feature 0001-F7's specification
    Then the answer is missing

  @B-008
  Scenario: A local key without a citing specification is missing
    When the key "B-044" is resolved with no citing specification
    Then the answer is missing

  @B-009
  Scenario: A resolved record carries its title and status
    Given repository-wide ADR 0029 is titled and accepted
    When the key "ADR-0029" is resolved
    Then the answer gives the record's title and its status

  @B-010
  Scenario Outline: A resolved claim carries its traceability status
    Given claim B-044's traceability row <row>
    When the key "0001-F2 B-044" is resolved
    Then the answer gives <status>

    Examples:
      | row               | status                        |
      | reads Covered     | Covered as its § 9 status     |
      | reads Missing     | Missing as its § 9 status     |
      | does not exist    | no § 9 status                 |

  @B-011
  Scenario: A withdrawn claim resolves with its status
    Given claim B-044 is withdrawn
    When the key "0001-F2 B-044" is resolved
    Then the answer is resolved
    And it gives the withdrawn status

  @B-012
  Scenario: A minted id resolves
    Given a manifest whose claim grammar admits a minted id
    And Feature 0001-F2 declares the minted claim id B-k3m9qz
    When the key "0001-F2 B-k3m9qz" is resolved
    Then the answer is resolved to that claim's row

  @B-013 @boundary
  Scenario: Leading zeros make another id
    When the key "0001-F2 C-03" is resolved
    Then the answer is missing

  @B-014
  Scenario: A key naming nothing is missing
    When the key "0009-F9" is resolved
    Then the answer is missing and names the key
    And the command fails with the not-found exit code

  @B-015
  Scenario: A missing id names the specification that was found
    When the key "0001-F2 B-999" is resolved
    Then the answer is missing
    And it gives the path of Feature 0001-F2's specification

  @B-016
  Scenario: Text that is no key is missing
    When the text "see the manifest" is resolved
    Then the answer is missing and says the text is no key
    And the command fails with the not-found exit code

  @B-017
  Scenario: A Feature key two specifications carry is ambiguous
    Given a second specification whose frontmatter also identifies it as 0001-F2
    When the key "0001-F2" is resolved
    Then the answer is ambiguous
    And it gives both specifications' paths in path order

  @B-018
  Scenario: An id declared twice is ambiguous
    Given Feature 0001-F2 declares claim B-044 on two rows
    When the key "0001-F2 B-044" is resolved
    Then the answer is ambiguous
    And it gives both rows' lines

  @B-019
  Scenario: A record number taken twice is ambiguous
    Given Feature 0228-F2's decisions folder holds two records numbered 0001
    When the key "0228-F2 decision 0001" is resolved
    Then the answer is ambiguous
    And it gives both records' paths

  @B-020
  Scenario: An ambiguous answer fails
    Given a second specification whose frontmatter also identifies it as 0001-F2
    When the key "0001-F2" is resolved
    Then the command fails with the violations exit code

  @B-021 @boundary
  Scenario Outline: A repository-wide and a Feature-local record share a number
    When the key "<key>" is resolved
    Then the answer is resolved to the <scope> ADR numbered 0002
    And the answer is not ambiguous

    Examples:
      | key              | scope                    |
      | ADR-0002         | repository-wide          |
      | 0001-F7 ADR-0002 | 0001-F7's Feature-local  |

  @B-022
  Scenario: A moved specification resolves at its new path
    Given Feature 0228-F2's specification and its records move to another folder, their frontmatter unchanged
    When the keys "0228-F2" and "0228-F2 decision 0001" are each resolved
    Then each answer gives a path under the new folder

  @B-023
  Scenario: A legacy-layout specification resolves the same
    Given a specification at "epics/0003/F1/spec.md" declaring claim B-001
    When the key "0003-F1 B-001" is resolved
    Then the answer is resolved to that claim's row

  @B-024
  Scenario: The JSON answer validates against the published schema
    When the key "0001-F2 B-044" is resolved as JSON
    Then the output is one JSON document
    And it validates against the published resolution schema
    And it carries the key, the outcome and the candidate's kind, path, line, text and status

  @B-025
  Scenario Outline: A missing or ambiguous JSON answer is still a document
    Given <tree>
    When the key "<key>" is resolved as JSON
    Then the output is one JSON document whose outcome is <outcome>

    Examples:
      | tree                                                                 | key     | outcome   |
      | no further specification                                             | 0009-F9 | missing   |
      | a second specification whose frontmatter also identifies it as 0001-F2 | 0001-F2 | ambiguous |

  @B-026
  Scenario: The text answer gives one line per candidate
    Given Feature 0001-F2 declares claim B-044 on two rows
    When the key "0001-F2 B-044" is resolved
    Then two lines are printed
    And each begins with the specification's path and its row's line

  @B-027
  Scenario: The verdict does not change the exit code
    Given the tree holds a violation the check reports as an error
    When the key "0001-F2 B-044" is resolved
    Then the command succeeds

  @B-028
  Scenario Outline: A broken root fails as the check does
    Given <fault>
    When the key "0001-F2" is resolved
    Then the command fails with the <code> exit code

    Examples:
      | fault                       | code             |
      | the root holds no manifest  | missing-manifest |
      | a manifest the check rejects | invalid-manifest |

  @B-029
  Scenario: The same tree gives the same answer
    When the key "0001-F2 B-044" is resolved as JSON twice
    Then the two outputs are byte-identical

  @B-030
  Scenario: Resolution writes nothing
    When the key "0001-F2 B-044" is resolved
    Then no file is created, modified or deleted

  @B-031
  Scenario: The answer has one shape under every pin
    Given the same tree under two shipped schema pins
    When the key "0001-F2 B-044" is resolved as JSON under each
    Then the two documents carry the same members

  @B-032
  Scenario Outline: A qualified citation naming nothing is reported
    Given the manifest pins a schema version carrying the qualified-citation rule
    And Feature 0228-F2's specification reads "<text>"
    When the check runs
    Then the dangling-citation rule reports that line, with <identifier> as its identifier

    Examples:
      | text                     | identifier    |
      | as `0001-F2` B-999 holds | 0001-F2 B-999 |
      | as 0009-F9 C-1 requires  | 0009-F9 C-1   |

  @B-032 @boundary
  Scenario: A qualified citation that resolves is not reported
    Given the manifest pins a schema version carrying the qualified-citation rule
    And Feature 0228-F2's specification reads "as `0001-F2` B-044 holds"
    When the check runs
    Then the dangling-citation rule reports nothing

  @B-033
  Scenario Outline: A record citation naming nothing is reported
    Given the manifest pins a schema version carrying the qualified-citation rule
    And Feature 0228-F2's specification reads "<text>"
    When the check runs
    Then the dangling-citation rule reports that line

    Examples:
      | text                         |
      | under ADR-0999               |
      | as `0001-F7` decision 0042   |
      | per lesson 0999              |

  @B-034 @boundary
  Scenario: An ambiguous citation is left to the duplicate rules
    Given the manifest pins a schema version carrying the qualified-citation rule
    And a second specification whose frontmatter also identifies it as 0001-F2
    And Feature 0228-F2's specification reads "as `0001-F2` B-044 holds"
    When the check runs
    Then the dangling-citation rule reports nothing for that line
    And the duplicate-identity rule reports the two specifications

  @B-035 @boundary
  Scenario: A record citation resolves by file name alone
    Given the manifest pins a schema version carrying the qualified-citation rule
    And repository-wide ADR 0029's file is empty
    And Feature 0228-F2's specification reads "under ADR-0029"
    When the check runs
    Then the dangling-citation rule reports nothing

  @B-036
  Scenario: The qualified-citation rule is a warning by default
    Given the manifest pins a schema version carrying the qualified-citation rule and sets no level for it
    And Feature 0228-F2's specification reads "as `0001-F2` B-999 holds"
    When the check runs
    Then the dangling-citation finding is a warning

  @B-037 @boundary
  Scenario: Under a pin without the rule nothing changes
    Given the manifest pins a schema version that does not carry the qualified-citation rule
    And Feature 0228-F2's specification reads "as `0001-F2` B-999 holds"
    When the check runs
    Then the dangling-citation rule reports nothing
    And the report is the one the tool gave that tree before this rule existed

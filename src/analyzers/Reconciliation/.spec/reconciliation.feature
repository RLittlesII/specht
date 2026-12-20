@0201-F5
Feature: Traceability reconciliation

  @B-001
  Scenario: Direct test chain
    Given a claim bound to a discovered test through the common runner-evidence contract and a matching result with no scenario policy
    When the evidence gate is requested for the declared scope
    Then reconciliation presents the claim-to-method-to-case-to-result chain without requiring Reqnroll

  @B-002
  Scenario: Incomplete scope
    Given a declared repository scope omitting a required test project or input
    When the evidence gate is requested for the declared scope
    Then the report marks coverage incomplete and identifies the missing input

  @B-003
  Scenario: Outcome distinction
    Given a resolved binding with a failed, skipped or absent test result
    When the evidence gate is requested for the declared scope
    Then the report keeps that outcome distinct from a passing result

  @B-004
  Scenario: Policy gaps
    Given an explicit policy requiring a link absent from a claim's evidence
    When the evidence gate is requested for the declared scope
    Then the report identifies that missing link instead of treating reference resolution as complete coverage

  @B-005
  Scenario: Optional scenarios
    Given scenario bridge evidence supplied for part of a declared scope
    When the evidence gate is requested for the declared scope
    Then those scenario links augment the direct chains without inventing links for other tests

  @B-006
  Scenario: Unbound claim
    Given a declared specification claim requiring test evidence with no test binding at all
    When the evidence gate is requested for the declared scope
    Then reconciliation reports the missing evidence starting from that claim even when no method names it

  @B-007 @boundary
  Scenario: Ineligible target evidence
    Given a resolving target classified as ineligible by the binding lifecycle policy
    And a binding to that target
    When evidence is reconciled for the current scope
    Then that binding does not satisfy a current evidence requirement
    And the historical link retains the target identity and lifecycle state

  @B-008
  Scenario: Default test requirement
    Given a non-exempt current claim in a selected Feature
    And no valid test binding to that claim
    When coverage requirements are evaluated
    Then the claim has missing required test evidence

  @B-009
  Scenario Outline: Optional link requirements
    Given a current claim with no "<kind>" link
    And the consumer "<policy>" that link requirement
    When coverage requirements are evaluated
    Then the missing link is "<outcome>"

    Examples:
      | kind           | policy                  | outcome                      |
      | implementation | has not enabled         | not a required-link gap      |
      | scenario       | has not enabled         | not a required-link gap      |
      | implementation | has explicitly enabled  | reported as a required gap   |
      | scenario       | has explicitly enabled  | reported as a required gap   |

  @B-010 @boundary
  Scenario: Visible coverage exemption
    Given an explicit coverage exemption with a reason
    When coverage is presented
    Then the exemption and reason remain visible
    And the exemption is classified as exempt rather than covered

  @B-010 @boundary
  Scenario: An exempt test link leaves the scenario requirement active
    Given an explicit coverage exemption with a reason
    And a required scenario link with explicit bridge evidence
    When coverage is presented
    Then the test link is exempt and the scenario link is satisfied

  @B-011
  Scenario Outline: Declared compilation completeness
    Given a declared set of project and target-framework combinations
    And "<availability>"
    When analysis completeness is evaluated
    Then the analysis is "<state>"

    Examples:
      | availability                                      | state      |
      | current required inputs for every combination     | complete   |
      | a project combination omitted                     | incomplete |
      | a target-framework combination omitted            | incomplete |
      | stale required inputs for one combination         | incomplete |

  @B-011 @boundary
  Scenario: Older export beside current export
    Given a stale export beside a current export for the same declared combination
    When analysis completeness is evaluated
    Then the analysis is "complete"
    And the stale export remains visible without displacing current evidence

  @B-011 @boundary
  Scenario: Selected record absent from the input index
    Given a declared compilation export omits the selected claim record from its input index
    When analysis completeness is evaluated
    Then the analysis is "incomplete"
    And the missing record is identified as a required input

  @B-012 @boundary
  Scenario Outline: Stale evidence state
    Given "<state>" discovery or result evidence
    When evidence is reconciled
    Then the evidence remains visibly "<state>"
    And it does not establish current discovery or execution

    Examples:
      | state      |
      | stale      |
      | mismatched |

  @B-013 @boundary
  Scenario Outline: Binding and execution independence
    Given a valid binding with "<state>" test results
    When evidence is reconciled
    Then binding validity is evaluated independently of the execution-evidence state
    And the results are not treated as passing

    Examples:
      | state      |
      | absent     |
      | stale      |
      | mismatched |

  @B-014
  Scenario Outline: Trace report surface
    Given supplied traceability evidence
    When specht evidence is requested with "<format>" output
    Then reconciliation is presented in that format

    Examples:
      | format         |
      | human summary  |
      | versioned JSON |

  @B-014
  Scenario: Caller-named JSON report
    Given supplied traceability evidence
    When specht evidence writes a caller-named report
    Then that report contains the same versioned JSON as stdout

  @B-014 @boundary
  Scenario: Unwritable caller-named report
    Given supplied traceability evidence
    When specht evidence cannot write the caller-named report
    Then the command reports the write failure without exposing an absolute path

  @B-014 @boundary
  Scenario: External evidence directory
    Given supplied traceability evidence
    When evidence is supplied from an external directory containing two exports
    Then both external exports have distinct root-safe labels

  @B-014 @boundary
  Scenario: Overlapping evidence selections
    Given supplied traceability evidence
    When the same export is selected by file and directory
    Then it is reconciled once

  @B-015 @boundary
  Scenario: Checker report isolation
    Given the existing checker report contract
    When the separate trace report is introduced
    Then the checker report contract is unchanged

  @B-016 @boundary
  Scenario: Consume supplied evidence
    Given discovery and result artifacts from a normal test workflow
    When reconciliation runs
    Then it consumes those artifacts without launching test execution

  @B-017
  Scenario Outline: Passing outcomes required by default
    Given complete current inputs and required links for a selected claim
    And its required test case has outcome "<outcome>"
    When the supplied evidence is reconciled by specht evidence
    Then the default trace gate "<gate>"
    And binding validity and execution outcome remain separate

    Examples:
      | outcome | gate      |
      | passed  | succeeds  |
      | failed  | fails     |
      | skipped | fails     |
      | notRun  | fails     |
      | aborted | fails     |
      | absent  | fails     |

  @B-018 @boundary
  Scenario: Planned rows
    Given a required claim whose outline has an active Examples block that passed and a planned Examples block that was skipped
    When the supplied evidence is reconciled by specht evidence
    Then the planned rows are reported as planned
    And the planned rows neither cover the claim nor fail the default trace gate

  @B-019
  Scenario Outline: Active row beside planned rows
    Given a required claim whose outline has a planned Examples block and an active row whose case was "<outcome>"
    When the supplied evidence is reconciled by specht evidence
    Then the default trace gate fails for that active row

    Examples:
      | outcome |
      | skipped |
      | absent  |

  @B-020 @B-021 @boundary
  Scenario: Partitioned runs
    Given projects A and B compile the same claim files holding one visual and one nonvisual case
    And project A owns "not @visual" and project B owns "@visual"
    And the discovered case keys are A.nonvisual, A.visual, B.nonvisual and B.visual
    And A.nonvisual passed in project A's run and B.visual passed in project B's run
    And A.visual and B.nonvisual were not selected by their runs
    When the supplied evidence is reconciled by specht evidence
    Then the default trace gate succeeds
    And A.visual and B.nonvisual are counted neither as passed nor as failures
    And no case key is merged with another project's key

  @B-017 @B-021
  Scenario Outline: Owned key missing or not passing
    Given projects A and B own "not @visual" and "@visual" over the same claim files
    And A.nonvisual passed in project A's run
    And B.visual <outcome> in project B's run
    When the supplied evidence is reconciled by specht evidence
    Then the default trace gate fails for B.visual
    And A.visual does not stand in for B.visual

    Examples:
      | outcome          |
      | failed           |
      | was skipped      |
      | has no outcome   |

  @B-022
  Scenario: Omitted owning run
    Given projects A and B own "not @visual" and "@visual" over the same claim files
    And A.nonvisual passed in project A's run
    And project B has no current evidence
    When the supplied evidence is reconciled by specht evidence
    Then the default trace gate fails as incomplete input naming project B
    And project B's owned keys are not reported as passed

  @B-018 @boundary
  Scenario: Claim whose only cases are planned
    Given a required claim whose outline has only planned Examples blocks
    When the supplied evidence is reconciled by specht evidence
    Then the claim has no covering case
    And the default trace gate fails for the claim's missing test evidence

  @B-020 @boundary
  Scenario: Bound test with no owned case
    Given a bound test whose every discovered case is owned by no project
    When the supplied evidence is reconciled by specht evidence
    Then the default trace gate fails for that test as having no owned case

  @B-023
  Scenario: Positional evidence paths
    Given supplied traceability evidence in two locations
    When specht evidence is requested with both locations as positional arguments
    Then both are supplied as evidence

  @B-025
  Scenario: Evidence paths in command-line order
    Given supplied traceability evidence in two locations
    When specht evidence is requested with both locations as positional arguments
    Then both are supplied in command-line order, with no error

  @B-025 @boundary
  Scenario: Same export named twice
    Given supplied traceability evidence
    When the same export is named twice as positional arguments
    Then it is reconciled once

  @B-026 @boundary
  Scenario: No evidence path
    Given a declared scope and no evidence path
    When specht evidence is requested
    Then the command fails with incomplete input and reports that no evidence was supplied

  @B-027
  Scenario: Evidence help shows positional paths
    Given a request for specht evidence help
    When the help is shown
    Then the optional positional paths are in the usage and no evidence option is offered

  @B-028
  Scenario: Native claims reconciled
    Given a consumer whose claims are declared in Gherkin claim files and whose Feature records have no claims table
    And a passing test bound to each declared claim
    When the supplied evidence is reconciled by specht evidence
    Then every claim the claim files declare is reported with its test chain
    And the default trace gate succeeds

  @B-038
  Scenario Outline: Claim file set read alike by the analyzer and specht evidence
    Given a claim file set whose glob is spelled "<spelling>"
    When the analyzer builds its native claim catalogue and specht evidence reconciles the supplied evidence
    Then both read the same claim files from that set

    Examples:
      | spelling                                         |
      | with a leading ./                                |
      | with an empty segment                            |
      | with a backslash                                 |
      | with .. inside the root                          |
      | ending in **                                     |
      | ending in ** over the Feature record's directory |

  @B-029 @boundary
  Scenario Outline: Withdrawn or superseded native claim
    Given a native claim carrying the consumer's "<state>" tag and no test bound to it
    When the supplied evidence is reconciled by specht evidence
    Then the claim is not selected and no evidence is required for it

    Examples:
      | state      |
      | withdrawn  |
      | superseded |

  @B-030 @boundary
  Scenario: Native claims of a Feature that is not current
    Given a claim file set naming a Feature record whose lifecycle is not current
    When the supplied evidence is reconciled by specht evidence
    Then none of that Feature's native claims is selected

  @B-031
  Scenario: Native claim location
    Given a native claim declared on a Scenario in a claim file
    When the supplied evidence is reconciled by specht evidence
    Then the claim's source is that claim file's path and the line of that Scenario

  @B-032 @boundary
  Scenario: Planned mark in a claim file
    Given a native claim whose Scenario carries the consumer's planned tag
    And its discovered case was skipped and no scenario record names it
    When the supplied evidence is reconciled by specht evidence
    Then the case is not reported as planned
    And the default trace gate fails for that case

  @B-033 @boundary
  Scenario: Native claim whose every case is marked planned
    Given a native claim whose every case a claim file marks planned
    And no test bound to that claim
    When the supplied evidence is reconciled by specht evidence
    Then the claim has missing required test evidence

  @B-034
  Scenario Outline: Claim file the reader rejects
    Given a selected Feature's claim file that "<defect>"
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming that claim file

    Examples:
      | defect                                 |
      | cannot be read                         |
      | is not valid Gherkin                   |
      | declares a language other than English |

  @B-035
  Scenario Outline: Selected Feature without claim files
    Given a selected Feature "<gap>"
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming the manifest

    Examples:
      | gap                                  |
      | that no claim file set names         |
      | whose claim file set matches no file |

  @B-039
  Scenario: Claim file two claim file sets match
    Given a claim file that two claim file sets match
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming that claim file

  @B-040
  Scenario: Claim file set whose Feature record cannot be read
    Given a selected Feature whose claim file set matches a claim file
    And that claim file set names a Feature record that cannot be read
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming that Feature record

  @B-041
  Scenario Outline: Claim file tagged for another identity
    Given a claim file of a current selected Feature whose "<scope>" tag names another identity than its claim file set
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming that claim file

    Examples:
      | scope   |
      | Feature |
      | epic    |

  @B-042
  Scenario Outline: Malformed native claim key
    Given a consumer reading native claims whose "<defect>"
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming the manifest

    Examples:
      | defect                                           |
      | claim source is not Gherkin                      |
      | claim tag has no claim placeholder               |
      | scope tag has no placeholder of its own          |
      | planned tag list holds a tag without a leading @ |

  @B-043
  Scenario Outline: Malformed claim file set entry
    Given a consumer reading native claims whose claim file set "<defect>"
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming the manifest

    Examples:
      | defect                                          |
      | has no glob                                     |
      | names a Feature outside its grammar             |
      | names an epic though the manifest declares none |
      | names a Feature another claim file set names    |

  @B-044
  Scenario: Markdown claim input without a claims section
    Given a consumer whose claims are declared in Feature records and whose manifest maps no claims section
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming the manifest

  @B-045
  Scenario Outline: Claim grammar from the ids claim record
    Given a consumer whose manifest maps its ids claim record and no older claim grammar
    And a selected Feature whose current claim ID is <claim>
    When the supplied evidence is reconciled by specht evidence
    Then the claim is <outcome>

    Examples:
      | claim                                                                 | outcome                                           |
      | the record's plain text ahead of its id, then a whole match of its id | reconciled                                        |
      | a whole match of its id under different leading text                  | reported as violating its grammar, not reconciled |

  @B-046
  Scenario: Older claim grammar without an ids claim record
    Given a consumer whose manifest maps the older claim grammar and no ids claim record
    When the supplied evidence is reconciled by specht evidence
    Then claim IDs are read and validated by the older claim grammar
    And the report is the one specht evidence gave before the ids claim record was read

  @B-047 @boundary
  Scenario Outline: Ids claim record the analyzer rejects
    Given a consumer whose manifest maps an ids claim record that <defect>
    When the supplied evidence is reconciled by specht evidence
    Then the command fails with invalid input naming the manifest

    Examples:
      | defect                                            |
      | sits beside the older claim grammar               |
      | has no plain text                                 |
      | has no id                                         |
      | has plain text that does not end with its only id |
      | has an id that is not a usable pattern            |

  @B-036
  Scenario: Declared production project without evidence
    Given a declared test project whose current evidence passed every required case
    And a declared production project that is not a test project
    And no current evidence for the production project
    When the supplied evidence is reconciled by specht evidence
    Then the default trace gate succeeds
    And no compilation is reported missing for the production project

  @B-037 @boundary
  Scenario: Implementation link required without production evidence
    Given the consumer has explicitly enabled the implementation link requirement
    And no current evidence carries a claim's implementation bindings
    When the supplied evidence is reconciled by specht evidence
    Then that claim's implementation link is reported as a required gap

  @B-048
  Scenario: Compilation-only artifact of a declared production project
    Given a current compilation-only artifact of a declared production project
    And a declared test project whose current evidence passed every required case
    When the supplied evidence is reconciled by specht evidence
    Then neither deferred cases nor a missing compilation are reported for the production project

  @B-049
  Scenario: Implementation link satisfied by a compilation-only artifact
    Given a current compilation-only artifact carrying a claim's resolved implementation binding
    And the consumer has explicitly enabled the implementation link requirement
    When the supplied evidence is reconciled by specht evidence
    Then that claim's implementation link is reported satisfied

  @B-050 @boundary
  Scenario: Compilation-only artifact never satisfies a test link
    Given a current compilation-only artifact carrying a binding to a claim
    And no test artifact carries a test binding to that claim
    When the supplied evidence is reconciled by specht evidence
    Then that claim's test link is reported missing

  @B-051 @boundary
  Scenario: Compilation-only artifact that is not current
    Given a compilation-only artifact whose production assembly changed after it was written
    And it carries a claim's resolved implementation binding
    And no current evidence carries that claim's implementation binding
    And the consumer has explicitly enabled the implementation link requirement
    When the supplied evidence is reconciled by specht evidence
    Then the compilation-only artifact is reported stale and its bindings are excluded
    And that claim's implementation link is reported missing

  @B-052 @boundary
  Scenario: Satisfied implementation link adds no case or outcome
    Given a claim whose implementation link only a current compilation-only artifact satisfies
    When the supplied evidence is reconciled by specht evidence
    Then no case and no outcome are added to that claim

  @B-053 @boundary
  Scenario: Compilation-only artifact of an undeclared project
    Given a well-formed compilation-only artifact of a project the consumer has not declared
    And it carries a claim's resolved implementation binding
    And the consumer has explicitly enabled the implementation link requirement
    When the supplied evidence is reconciled by specht evidence
    Then no link of that claim is satisfied from it
    And no finding is reported for it

  @B-053 @boundary
  Scenario: Unreadable artifact naming an undeclared project
    Given a supplied compilation-only artifact that cannot be read and names a project the consumer has not declared
    When the supplied evidence is reconciled by specht evidence
    Then it is reported as invalid input at its evidence path

  @B-054 @boundary
  Scenario: Compilation-only artifact never stands in for a required test artifact
    Given a current compilation-only artifact of a declared test project whose evidence is required
    And no test artifact of that project is supplied
    When the supplied evidence is reconciled by specht evidence
    Then that project's compilation is reported missing

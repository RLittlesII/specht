@0201-F3
Feature: Test evidence adapters

  @B-001
  Scenario: xUnit fact
    Given a bound xUnit fact in a selected test project without Reqnroll
    When the declared analysis is requested
    Then its discovered test case is linked to that method and claim

  @B-002
  Scenario: xUnit theory
    Given a bound xUnit theory discovering two data rows without Reqnroll
    When the declared analysis is requested
    Then both test cases link to the same bound method without treating them as two methods

  @B-003
  Scenario: Playwright dotnet
    Given a bound Playwright .NET test with conforming runner evidence and no Reqnroll
    When the declared analysis is requested
    Then the discovered case links through its CSharp method to the declared claim

  @B-004 @boundary
  Scenario: Unavailable evidence
    Given a selected test project with missing collection integration or insufficient case and method metadata
    When the declared analysis is requested
    Then evidence is reported as unavailable or unresolved rather than empty complete coverage

  @B-005
  Scenario: Stable correlation
    Given two discovered cases with duplicate display names but distinct runner identities
    When the declared analysis is requested
    Then they remain distinct and correlate through runner identity and method metadata

  @B-006
  Scenario Outline: Evidence identity matching
    Given supplied "<artifact>" carrying source, assembly and configuration identities
    When it is used for current analysis
    Then its identities are checked against the current analysis inputs

    Examples:
      | artifact  |
      | discovery |
      | results   |

  @B-007
  Scenario Outline: Framework-independent runner evidence
    Given conforming runner evidence from "<framework>"
    When case and method identities are mapped
    Then the common evidence contract is used without a framework-name allowlist

    Examples:
      | framework                              |
      | xUnit                                  |
      | NUnit                                  |
      | MSTest                                 |
      | Playwright .NET hosted by a test runner |
      | another .NET test framework             |

  @B-008 @boundary
  Scenario: Runtime-only case enumeration
    Given a bound parameterized test whose cases are available only at execution
    When the runner has not supplied those cases
    Then case enumeration remains incomplete
    And no cases or case counts are invented

  @B-009
  Scenario: Versioned runner evidence
    Given collected test evidence in versioned JSON
    When its identities are read
    Then runner case IDs and method metadata are available
    And project, framework, source, assembly, configuration, adapter version and run identities are available

  @B-010
  Scenario: VSTest theory discovery
    Given a bound xUnit v2 theory with two inline data rows in a VSTest test project
    When its cases are discovered under VSTest
    Then each theory case is recorded with its own stable runner case identity
    And both cases link to the same bound method

  @B-011
  Scenario: VSTest theory execution
    Given a bound xUnit v2 theory with two inline data rows in a VSTest test project
    When its cases are executed under VSTest
    Then each case's outcome is recorded against that case's own runner identity

  @B-012
  Scenario: Method compiled from outside the project
    Given a bound test method whose source file sits outside its test project's directory and is linked into that project
    When its cases are discovered
    Then the method identity resolves to the bound method
    And its source location is the linked file's repository-relative path

  @B-013 @boundary
  Scenario Outline: Nonpassing VSTest outcomes
    Given a bound VSTest case that <outcome>
    When its evidence is collected
    Then the case is recorded with that outcome
    And the case is never recorded as passed

    Examples:
      | outcome          |
      | failed           |
      | was skipped      |
      | was not executed |

  @B-014 @boundary
  Scenario: Undiscovered VSTest cases
    Given a bound test method for which VSTest discovered no case
    When its evidence is collected
    Then its discovery is reported as unavailable or incomplete
    And it is reported as neither passing nor a complete empty set

  @B-015 @boundary
  Scenario Outline: One case never masks another
    Given a bound xUnit v2 theory whose first case passed and whose second case <outcome>
    When its evidence is collected
    Then each case keeps its own outcome
    And no single method-level outcome replaces them

    Examples:
      | outcome          |
      | failed           |
      | was skipped      |
      | was not executed |

  @B-016
  Scenario: Reqnroll-generated VSTest cases
    Given Reqnroll-generated tests for a Scenario Outline with two example rows executed under VSTest
    When their evidence is collected
    Then both generated cases and their outcomes are recorded in the common evidence contract
    And no binding is required on the generated code

  @B-017 @boundary
  Scenario: Clean checkout builds before evidence
    Given a clean checkout with no evidence artifact and no evidence cache
    And a selected xUnit v2 project run by VSTest whose test method carries an authored verifies relationship
    And mandatory enforcement requires a verifies relationship on every test method
    And warnings are treated as errors
    When the projects are built before any evidence is collected
    Then the build succeeds without a diagnostic suppression
    And a verifies relationship with a malformed claim or an unresolved claim is still reported

  @B-022
  Scenario: Reconciliation before any evidence
    Given a clean checkout with no evidence artifact and no evidence cache
    And a selected xUnit v2 project run by VSTest whose test method carries an authored verifies relationship
    And mandatory enforcement requires a verifies relationship on every test method
    And warnings are treated as errors
    When reconciliation is requested before any evidence is collected
    Then reconciliation is incomplete
    And its diagnosis names the build, discovery and run steps that produce the evidence

  @B-018 @boundary
  Scenario: Stale evidence
    Given an evidence artifact produced before a test source file changed
    When reconciliation is requested
    Then the evidence is reported as stale with a diagnosis naming the rebuild, discovery and run steps that regenerate it
    And the build treats the artifact as provisional and still succeeds

  @B-019
  Scenario: Clean-checkout bootstrap
    Given a clean checkout with no evidence artifact and no evidence cache
    And a selected xUnit v2 project run by VSTest whose test method carries an authored verifies relationship
    And mandatory enforcement requires a verifies relationship on every test method
    And warnings are treated as errors
    When the documented build, discovery, run and analysis sequence is followed, with the produced artifact supplied to the build
    Then the analysis holds current passing evidence for the authored verifies relationship
    And the rebuild with the artifact supplied succeeds
    And no hand-written evidence or diagnostic suppression was needed

  @B-020 @B-021 @B-025
  Scenario: Partitioned runs over shared claim files
    Given projects A and B compile the same central claim files holding one visual and one nonvisual case
    And project A declares the required-case scope "not @visual" and its run selects "Category!=visual"
    And project B declares the required-case scope "@visual" and its run selects "Category=visual"
    When both runs' evidence is collected
    Then four case keys are discovered: A.nonvisual, A.visual, B.nonvisual and B.visual
    And each case records its categories and, separately, whether its run selected it
    And every case keeps its project, assembly and source provenance
    And project A owns A.nonvisual and project B owns B.visual
    And no case key is merged with another project's key

  @B-026
  Scenario: Selection narrower than the required scope
    Given project A declares the required-case scope "not @visual"
    And project A's run selected only part of the nonvisual cases
    When its evidence is collected
    Then the run is reported incomplete for the owned keys it did not select

  @B-023 @boundary
  Scenario: Release excludes the test sources
    Given a global package reference present in every project
    And a Release configuration that excludes the test sources and test packages
    When the Release configuration is built
    Then the build succeeds without a diagnostic suppression

  @B-024 @boundary
  Scenario: Debug evidence is not Release evidence
    Given an evidence artifact left by an earlier Debug build
    When the Release configuration is built
    Then the Debug evidence artifact is not used as Release evidence
    And the build succeeds without a diagnostic suppression

  @B-031
  Scenario Outline: Collector on a supported test application
    Given a Microsoft.Testing.Platform test application targeting "<framework>" on Microsoft.Testing.Platform "<platform>"
    And the package is referenced
    When its tests are run
    Then the tests run with the collector registered
    And an evidence artifact records the outcomes of the tests it ran

    Examples:
      | framework | platform |
      | net10.0   | 2.0.1    |
      | net10.0   | 2.5.2    |
      | net10.0   | 2.5.3    |
      | net11.0   | 2.0.1    |
      | net11.0   | 2.5.2    |
      | net11.0   | 2.5.3    |

  @B-032
  Scenario: Older supported platform version
    Given a Microsoft.Testing.Platform test application whose resolved Microsoft.Testing.Platform is a 2.x below the version the package is built with
    When it is built with the package referenced
    Then the build reports no compiler error and no assembly version conflict from the package

  @B-033
  Scenario: Only the registration assembly is referenced
    Given a Microsoft.Testing.Platform test application on a supported target framework
    When it is built with the package referenced
    Then the only assembly the package adds to its compile references is the collector's registration assembly

  @B-034
  Scenario: Resolved dependency versions unchanged
    Given a Microsoft.Testing.Platform test application that resolves its own System.Text.Json and Microsoft.Testing.Platform versions
    When it is built with the package referenced
    Then it resolves the same versions of both as it does without the package

  @B-035 @boundary
  Scenario: Unsupported target framework
    Given a Microsoft.Testing.Platform test application targeting a framework other than net10.0 or net11.0
    When it is built and its tests are run with the package referenced
    Then no collector is registered
    And it builds and runs its tests as it does without the package

  @B-036 @boundary
  Scenario: A failing collector never fails the session
    Given a supported test application whose collector cannot be loaded
    When its tests are run
    Then the tests run and the session's outcome is the same as without the collector

  @B-037 @boundary
  Scenario: A failing collector writes no artifact
    Given a supported test application whose collector fails during the session
    When its tests are run
    Then no evidence artifact is written for that session

  @B-038
  Scenario: Type-level binding exported
    Given a production class whose declaration documents that it implements a claim
    When its compilation export is generated
    Then the export carries that implementation binding with the class's identity and repository-relative location

  @B-039
  Scenario Outline: Member binding exported
    Given a production <member> whose declaration documents that it implements a claim
    When its compilation export is generated
    Then the export carries that implementation binding with the member's identity and repository-relative location

    Examples:
      | member   |
      | property |
      | field    |
      | event    |

  @B-040
  Scenario: Compilation-only artifact for a referenced production assembly
    Given a supported test application whose output folder holds a production assembly with a compilation export of its own
    When its tests are run
    Then a compilation-only artifact for the production compilation is written in the run's evidence folder

  @B-041
  Scenario: Compilation-only artifact read
    Given a compilation-only artifact written for a production compilation
    When the evidence readers read it
    Then it is accepted as that compilation's identities, methods, bindings and inputs
    And it carries no cases and no results, in a discovery state no test artifact records

  @B-042
  Scenario: The test application's own export
    Given a Microsoft.Testing.Platform test application whose assembly carries a compilation export
    And a referenced production assembly with a compilation export of its own is loaded during the session
    When its tests are run
    Then the test project's artifact carries the test application's compilation and none of the production assembly's

  @B-043 @boundary
  Scenario: Test application without an export of its own
    Given a Microsoft.Testing.Platform test application whose assembly carries no compilation export
    And a referenced production assembly with a compilation export of its own
    When its tests are run
    Then no artifact is written at the test project's artifact path
    And a compilation-only artifact for the production compilation is still written in the run's evidence folder

  @B-044
  Scenario: Test assembly path recorded
    Given a Microsoft.Testing.Platform test application whose session writes an artifact
    When its tests are run
    Then the artifact records the test assembly's repository-relative path

  @B-045
  Scenario: Discovery complete after an unfiltered run
    Given a Microsoft.Testing.Platform test application whose runner supplies every case it discovers
    When its tests are run with no test filter on the command line
    Then its artifact records discovery complete, not deferred

  @B-045 @boundary
  Scenario Outline: Runs that keep discovery deferred
    Given a Microsoft.Testing.Platform test application whose runner supplies every case it discovers
    When its tests are run <condition>
    Then its artifact records discovery deferred

    Examples:
      | condition                                          |
      | with a test filter on the command line             |
      | as an IDE server session                           |
      | with no command-line options reaching the evidence |
      | reporting a case with no method identity           |

  @B-046
  Scenario: Compilation-only artifact raises no deferred cases
    Given a current compilation-only artifact written for a production compilation
    When it is supplied to specht evidence
    Then no deferredCases finding is reported for it

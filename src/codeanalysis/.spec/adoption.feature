@0201-F6
Feature: Consumer analysis adoption

  @B-001
  Scenario: Selected scope
    Given a consumer selecting a subset of projects and declarations for enforcement
    When the declared analysis is requested
    Then only that selected scope is required to carry bindings and the scope is visible in evidence

  @B-002
  Scenario: Editor build parity
    Given the same valid pinned configuration and specification inputs supplied in editor and build
    When the declared analysis is requested
    Then the same binding yields the same resolution verdict

  @B-003
  Scenario: Invalid inputs
    Given a selected analysis scope with missing or invalid manifest or specification inputs
    When the declared analysis is requested
    Then analysis reports the input failure rather than silently reporting clean coverage

  @B-004
  Scenario: Optional Reqnroll
    Given a consumer selecting xUnit and Playwright .NET analysis without the scenario bridge
    When the declared analysis is requested
    Then adoption requires no Reqnroll installation

  @B-005
  Scenario Outline: Default warning findings
    Given "<finding>" within the selected enforcement scope
    And no severity override for that rule
    When the diagnostic is reported
    Then its default severity is warning

    Examples:
      | finding                         |
      | an invalid binding              |
      | an incomplete binding           |
      | an unresolved target            |
      | an ambiguous target             |
      | an unsupported binding placement |
      | a lifecycle-ineligible target   |
      | conflicting type defaults       |
      | a missing required binding      |

  @B-006
  Scenario: Informational duplicate findings
    Given duplicate valid relationships
    And no severity override for the duplicate rule
    When the duplicate diagnostic is reported
    Then its default severity is information

  @B-007
  Scenario Outline: Per-rule severity override
    Given a consumer selecting "<severity>" for one rule
    When that rule's diagnostic is reported
    Then it uses the selected severity

    Examples:
      | severity    |
      | information |
      | warning     |
      | error       |

  @B-008
  Scenario Outline: Standard Roslyn suppression
    Given a suppressible analyzer diagnostic
    And a consumer suppression using "<mechanism>"
    When diagnostics are presented
    Then the standard Roslyn suppression is honored without a custom suppression protocol

    Examples:
      | mechanism           |
      | analyzer configuration |
      | pragma warning      |
      | SuppressMessage     |

  @B-009 @boundary
  Scenario: Suppressed invalid binding
    Given an invalid binding whose diagnostic is suppressed
    When evidence validity is evaluated
    Then the binding remains invalid

  @B-010 @boundary
  Scenario: Suppressed missing evidence
    Given a required evidence link that is missing
    And the diagnostic for that missing link is suppressed
    When required-link completeness is evaluated
    Then that link is still missing

  @B-011 @boundary
  Scenario: Suppression preserves scope
    Given an explicitly declared analysis scope
    And a suppressed diagnostic within that scope
    When analysis scope is presented with the evidence
    Then the declared scope remains unchanged

  @B-012
  Scenario: Explicit binding validation
    Given an analyzed project with an invalid explicit binding
    And the declaration is outside the scope requiring authored bindings
    When binding analysis runs
    Then the explicit binding is still validated

  @B-013 @boundary
  Scenario: Generated authoring boundary
    Given generated code with no authored binding
    When missing-binding requirements are evaluated
    Then no authored binding is required on that generated code

  @B-014 @boundary
  Scenario: Shared infrastructure boundary
    Given shared infrastructure outside explicitly selected authoring enforcement scope
    When missing-binding requirements are evaluated
    Then its methods are not required to carry bindings merely because they are shared infrastructure

  @B-014
  Scenario: Explicitly selected shared infrastructure
    Given a consumer explicitly selects shared infrastructure methods for authored binding enforcement
    When missing-binding requirements are evaluated
    Then those methods require authored bindings

  @B-015 @boundary
  Scenario: Reasoned exemptions
    Given a requested coverage exemption with no explicit reason
    When coverage policy is validated
    Then that exemption is rejected

  @B-016
  Scenario: Consumer record inputs
    Given enabled analysis with actual consumer specification and ADR record values
    And build integration supplies the selected manifest, records and configured schemas through AdditionalFiles
    When bindings are resolved
    Then analysis reads the consumer record contents rather than treating schemas as the record inventory

  @B-017
  Scenario Outline: Required input failure
    Given enabled analysis with "<defect>" required inputs
    And no severity override for the input-failure rule
    When analysis runs
    Then an error diagnostic is reported
    And analysis is unavailable or incomplete rather than clean

    Examples:
      | defect       |
      | missing      |
      | invalid      |
      | incompatible |

  @B-018
  Scenario Outline: Input change invalidation
    Given an existing analysis verdict
    When "<input>" changes
    Then the affected analysis verdict is invalidated

    Examples:
      | input         |
      | source        |
      | specification |
      | configuration |

  @B-019
  Scenario: Private package installation
    Given a consumer installing Specht.CodeAnalysis through a private PackageReference
    When the package is consumed
    Then analyzers, code fixes and build integration are available
    And no application runtime dependency is introduced

  @B-020
  Scenario: Aligned package release version
    Given a repository release
    When analysis and tool packages are produced
    Then both use the repository release version
    And both are published to nuget.org

  @B-021
  Scenario: Contract-based compatibility
    Given different installed package versions with compatible schema and evidence contracts
    When interoperability is evaluated
    Then exact package-version equality is not required

  @B-022
  Scenario: Supplied analysis policy
    Given existing consumer configuration, its schemas and explicit analysis mappings
    When analysis policy is read
    Then selected scopes, required links, exemptions and record discovery use that policy
    And existing consumer ID grammars remain authoritative

  @B-023
  Scenario: Configuration responsibility
    Given MSBuild root/input configuration and standard Roslyn reporting configuration
    When analysis is configured
    Then MSBuild determines the repository root and supplied inputs
    And severity and suppression use standard Roslyn controls

  @B-024 @boundary
  Scenario Outline: Consumer schema ownership
    Given a consumer supplying "<schema>" at its own version "<version>"
    When analysis consumes the supplied configuration and records
    Then the supplied consumer schema and version are used
    And no Specht schema adoption, schema upgrade or pin change is required

    Examples:
      | schema                | version |
      | an older Specht schema | 0.1.0  |
      | a known Specht schema  | 0.2.0  |
      | a consumer-owned schema | 0.1.0 |
      | a consumer-owned schema | 7.4.2 |

  @B-025
  Scenario: Package-delivered test evidence
    Given a consumer installing Specht.CodeAnalysis
    And the consumer declares a test evidence file for its build
    When the consumer's project is analyzed
    Then the test methods that evidence identifies are recognised as tests

  @B-026
  Scenario Outline: Required-case scope per project
    Given a selected test project under the consumer's code analysis configuration
    And <declaration>
    When the consumer's policy is read
    Then the project's required-case scope is <scope>

    Examples:
      | declaration                                        | scope                                    |
      | its required-case scope is declared as "not @visual" | the cases whose categories match it      |
      | no required-case scope is declared                 | all cases                                |

  @B-027
  Scenario: Central scenario tree
    Given a consumer keeping its Gherkin scenarios in a central specification tree under its root
    And the consumer sets no scenario input property
    When the consumer's project is analyzed
    Then the scenarios in that tree are delivered as scenario inputs

  @B-028
  Scenario: Enforcement entry without exclusions
    Given a consumer whose enforcement entry names a project, a role, declaration kinds and what to include
    And the entry names nothing to exclude
    When the consumer's policy is read
    Then the entry is accepted
    And it excludes no source

  @B-029
  Scenario Outline: A rejected policy field is named
    Given a consumer whose enforcement entry <fault>
    When the consumer's policy is read
    Then analysis reports an input failure with the message "<message>"

    Examples:
      | fault                                                  | message                                                                   |
      | selects the verifies role for a kind other than testMethod | Enforcement declarationKinds may name only testMethod when role is verifies. |
      | selects an unsupported role                            | Enforcement role must be verifies, implements or follows.                 |
      | selects no declaration kind                            | Enforcement declarationKinds must name at least one declaration kind.     |
      | selects an unsupported declaration kind                | Enforcement declarationKinds names an unsupported declaration kind.       |
      | includes no source                                     | Enforcement include must select at least one source glob.                 |

  @B-029 @boundary
  Scenario: Other input failures keep the generic message
    Given a selected analysis scope with a missing manifest or specification input
    When the consumer's policy is read
    Then analysis reports an input failure with the message "Required consumer input is missing, invalid or incompatible with its explicit mappings."

  @B-030
  Scenario: A renamed schema named by the manifest
    Given a consumer whose manifest names its own file for the Feature schema
    And the consumer sets no input kind on that file
    When the consumer's project is analyzed
    Then the consumer's Feature records are validated against that file
    And the schema is read where the consumer keeps it, with no copy and no fetch

  @B-031
  Scenario: An explicit input kind wins over the manifest
    Given a consumer whose manifest names one file for the Feature schema
    And the consumer explicitly marks a different schema file as the Feature schema
    When the consumer's project is analyzed
    Then the consumer's Feature records are validated against the explicitly marked file

  @B-031
  Scenario: The explicit input-kind workaround keeps working
    Given a consumer whose manifest names its own file for the Feature schema
    And the consumer explicitly marks that same file as the Feature schema
    When the consumer's project is analyzed
    Then the consumer's Feature records are validated against that file
    And no input failure is reported

  @B-031 @boundary
  Scenario: Two schema files explicitly given one kind
    Given a consumer explicitly marking two schema files as the Feature schema
    When the consumer's project is analyzed
    Then analysis reports an input failure

  @B-032 @boundary
  Scenario: A leftover default schema beside a renamed one
    Given a consumer whose manifest names its own file for the Feature schema
    And the default-named Feature schema file is still present
    When the consumer's project is analyzed
    Then the consumer's Feature records are validated against the file the manifest names
    And no input failure is reported

  @B-033
  Scenario Outline: A schema file the manifest does not name
    Given a consumer whose manifest names no schema files
    And a schema file named "<file>"
    When the consumer's project is analyzed
    Then that file is read as the <kind> schema

    Examples:
      | file                      | kind          |
      | feature.schema.json       | Feature       |
      | configuration.schema.json | configuration |
      | adr.schema.json           | ADR           |

  @B-034 @boundary
  Scenario: A manifest-named schema that is not delivered
    Given a consumer whose manifest names its own file for the Feature schema
    And that file is not delivered
    And the default-named Feature schema file is present
    When the consumer's project is analyzed
    Then analysis reports an input failure for the missing Feature schema
    And the default-named file is not used in its place
    And analysis is unavailable rather than clean

  @B-034 @boundary
  Scenario: A manifest-named schema the analysis never reads
    Given a consumer whose manifest names its own file for the task schema
    And that file is not delivered
    When the consumer's project is analyzed
    Then no input failure is reported for the task schema

  @B-035
  Scenario Outline: An unrecognized claim status leaves analysis available
    Given a consumer whose Feature has a claim with the status "<status>"
    And the consumer maps no claim status spellings
    And another claim of that Feature is Active
    When the consumer's project is analyzed
    Then no input failure is reported
    And a binding to the claim with that status is reported as ineligible
    And a binding to the Active claim is eligible

    Examples:
      | status  |
      | Draft   |
      | Retired |
      | Actve   |
      | active  |

  @B-036
  Scenario Outline: An unrecognized Feature lifecycle leaves analysis available
    Given a consumer whose Feature has the lifecycle "retired"
    And that Feature's claims are read from <source>
    When the consumer's project is analyzed
    Then no input failure is reported
    And a binding to a claim of that Feature is reported as ineligible

    Examples:
      | source                     |
      | its claims table           |
      | native Gherkin claim files |

  @B-037
  Scenario Outline: A mapped claim status
    Given a consumer that maps the claim status spelling "<spelling>" to the <state> state
    And a claim of its Feature has the status "<spelling>"
    When the consumer's project is analyzed
    Then no input failure is reported
    And a binding to that claim is reported as <verdict>

    Examples:
      | spelling | state     | verdict    |
      | Proposed | active    | eligible   |
      | Retired  | withdrawn | ineligible |

  @B-038 @boundary
  Scenario Outline: An annotated status is not read by its first word
    Given a consumer whose Feature has a claim with the status "<status>"
    When the consumer's project is analyzed
    Then no input failure is reported
    And a binding to that claim is reported as ineligible

    Examples:
      | status            |
      | Active; see OQ-22 |
      | Active (amended)  |

  @B-039
  Scenario: An empty claim status
    Given a consumer whose Feature has a claim with an empty status
    When the consumer's project is analyzed
    Then no input failure is reported
    And that claim's eligibility is the one the pinned schema gives an omitted lifecycle

  @B-040
  Scenario Outline: A rejected claim status mapping is named
    Given a consumer whose claim status mapping <fault>
    When the consumer's policy is read
    Then analysis reports an input failure with the message "<message>"

    Examples:
      | fault                                           | message                                                                                         |
      | maps an empty spelling                          | Records claimStatuses spellings must be nonempty with no surrounding whitespace.                |
      | maps the built-in status Active                 | Records claimStatuses spellings must not repeat a built-in claim status or a configured marker. |
      | maps the consumer's configured withdrawn marker | Records claimStatuses spellings must not repeat a built-in claim status or a configured marker. |
      | maps a spelling to the state retired            | Records claimStatuses values must be active, amended, withdrawn or superseded.                  |

  @B-041
  Scenario: A named directory excludes a specification
    Given a consumer whose manifest excludes every directory named "drafts"
    And an otherwise invalid specification delivered from a nested "drafts" directory
    When the consumer's project is analyzed
    Then that specification is not analyzed
    And no input failure is reported

  @B-042
  Scenario: An anchored path excludes a specification
    Given a consumer whose manifest excludes the root-relative directory "/archive"
    And an otherwise invalid specification delivered from that directory
    When the consumer's project is analyzed
    Then that specification is not analyzed
    And no input failure is reported

  @B-042 @boundary
  Scenario: An anchored path excludes only that place
    Given a consumer whose manifest excludes the root-relative directory "/archive"
    And an invalid specification delivered from a nested "archive" directory elsewhere
    When the consumer's project is analyzed
    Then that specification is analyzed
    And analysis reports an input failure

  @B-043
  Scenario Outline: An explicit delivery does not override an exclusion
    Given a consumer whose manifest excludes every directory named "drafts"
    And an otherwise invalid specification in a "drafts" directory that the project delivers through <delivery>
    When the consumer's project is analyzed
    Then that specification is not analyzed
    And no input failure is reported

    Examples:
      | delivery                                      |
      | an additional record item                     |
      | an additional file marked as a specification  |

  @B-044 @boundary
  Scenario: Scenarios and ADRs stay as delivered
    Given a consumer whose manifest excludes every directory named "drafts"
    And a scenario file and an ADR delivered from a "drafts" directory
    When the consumer's project is analyzed
    Then the scenario file and the ADR are analyzed as delivered

  @B-045
  Scenario: A consumer input exclusion set before the package is imported
    Given a consumer project that sets its own input exclusion before the package's build integration is imported
    When the consumer's project is built
    Then a file under the consumer's excluded path is not delivered
    And a file under a generated or tool folder is not delivered

  @B-046
  Scenario: An excluded schema file is not delivered
    Given a consumer project whose input exclusion matches a schema file
    When the consumer's project is built
    Then that schema file is not delivered as an analysis input

  @B-047 @boundary
  Scenario Outline: A malformed exclusion list
    Given a consumer whose manifest exclusions are <malformed>
    When the consumer's project is analyzed
    Then analysis reports an input failure on the manifest
    And analysis is unavailable rather than clean

    Examples:
      | malformed                                           |
      | not a list of directory entries                     |
      | a list holding a path with no leading slash         |

  @B-048 @boundary
  Scenario: No exclusions in the manifest
    Given a consumer whose manifest declares no exclusions
    And a specification delivered from a "drafts" directory
    When the consumer's project is analyzed
    Then that specification is analyzed
    And files under generated and tool folders are still not delivered

  @B-049 @boundary
  Scenario: A selected Feature whose specification is excluded
    Given a consumer whose analysis policy selects a Feature
    And the manifest excludes the directory holding that Feature's specification
    When the consumer's project is analyzed
    Then analysis reports an input failure for the missing selected Feature
    And analysis is unavailable rather than clean

  @B-049 @boundary
  Scenario: A claim file set whose Feature record is excluded
    Given a consumer whose native Gherkin claim file set names a Feature as its record
    And the manifest excludes the directory holding that Feature's specification
    When the consumer's project is analyzed
    Then analysis reports an input failure on that Feature's specification
    And analysis is unavailable rather than clean

  @B-050
  Scenario: An unconfigured manifest is reported as information
    Given a consumer with the analysis package installed
    And a manifest that holds no analysis section
    When the consumer's project is compiled
    Then the consumer is told once, at the manifest, that analysis is not configured
    And that finding's default severity is information
    And an ordinary comment on a declaration surface is still reported

  @B-050 @boundary
  Scenario: A configured manifest is not reported as unconfigured
    Given a consumer with the analysis package installed
    And a manifest whose analysis section is valid
    When the consumer's project is compiled
    Then the consumer is not told that analysis is not configured

  @B-051
  Scenario: An unconfigured manifest reports no failure or finding
    Given a consumer with the analysis package installed
    And a manifest that holds no analysis section
    And a malformed binding in the consumer's project
    When the consumer's project is compiled
    Then no input failure is reported
    And no finding is reported for that binding
    And an ordinary comment on a declaration surface is still reported

  @B-052
  Scenario: An unconfigured manifest exports no test evidence
    Given a consumer test project with the analysis package installed
    And a manifest that holds no analysis section
    When the consumer's project is compiled
    Then no test evidence is exported for that project

  @B-053
  Scenario: No manifest leaves the build warning alone
    Given a consumer with the analysis package installed
    And no manifest above the consumer's project
    And a malformed binding in the consumer's project
    When the consumer's project is compiled
    Then the build warns that no manifest was found
    And no input failure is reported
    And the consumer is not told that analysis is not configured
    And no finding is reported for that binding
    And an ordinary comment on a declaration surface is still reported

  @B-054
  Scenario Outline: An empty or invalid analysis section is a selection
    Given a consumer with the analysis package installed
    And a manifest whose analysis section is <section>
    When the consumer's project is compiled
    Then analysis reports an input failure on the manifest
    And analysis is unavailable rather than clean
    And the consumer is not told that analysis is not configured
    And an ordinary comment on a declaration surface is still reported

    Examples:
      | section |
      | empty   |
      | invalid |

  @B-060
  Scenario Outline: Collection stays on by default
    Given a consumer test project run by <runner> that says nothing about collecting test evidence
    When the project is built
    Then Specht evidence collection is registered with its runner
    And the runner is told where to write the evidence

    Examples:
      | runner                     |
      | Microsoft Testing Platform |
      | VSTest                     |

  @B-061
  Scenario Outline: Opting a project out of runner collection
    Given a consumer test project run by <runner> that opts out of collecting test evidence
    When the project is built
    Then no Specht evidence collector is registered with its runner
    And no part of the collector is placed beside the project's tests

    Examples:
      | runner                     |
      | Microsoft Testing Platform |
      | VSTest                     |

  @B-062
  Scenario: No runner configuration when opted out
    Given a consumer test project that opts out of collecting test evidence
    When the project is built
    Then no runner configuration is written for it

  @B-063
  Scenario: Supplied inputs survive the opt-out
    Given a consumer test project that opts out of collecting test evidence
    And the consumer supplies test evidence collected another way
    When the consumer's project is analyzed
    Then the supplied evidence and the consumer's specification inputs reach the analysis

  @B-064
  Scenario: An opted-out project reads as one with no evidence
    Given a consumer test project with mandatory test bindings that opts out of collecting test evidence
    And the consumer supplies no test evidence
    When the project is built, its tests are run and evidence is reconciled
    Then the build succeeds with test recognition provisional
    And reconciliation is reported incomplete, as for a project whose evidence was never collected

  @B-064 @boundary
  Scenario: Opting out is neither coverage nor an exemption
    Given a consumer test project that opts out of collecting test evidence
    And the consumer supplies no test evidence
    When evidence is reconciled
    Then no claim is counted as covered or exempt because of the opt-out
    And no finding reports the opt-out itself

  @B-070
  Scenario: Unselected compilation is reported
    Given a consumer whose analysis policy declares one project
    And another of the consumer's projects that the policy does not declare
    When the undeclared project is compiled
    Then the consumer is told once that this project and target framework are not selected
    And that no binding in it is validated or counted as coverage

  @B-070 @boundary
  Scenario: A selected compilation is not reported as unselected
    Given a consumer whose analysis policy declares a project for one target framework
    When that project is compiled for that target framework
    Then the consumer is not told that the compilation is unselected

  @B-071
  Scenario: Unselected compilation is information by default
    Given a compilation the consumer's analysis policy does not select
    And no severity override for the unselected-compilation rule
    When the consumer is told the compilation is not selected
    Then the finding's default severity is information

  @B-072
  Scenario: Undeclared target framework is unselected
    Given a consumer whose analysis policy declares a project for one target framework
    When that project is compiled for a target framework the policy does not list
    Then the consumer is told once that this project and target framework are not selected

  @B-073
  Scenario: Empty project list
    Given a consumer whose analysis policy declares no projects
    When each of the consumer's projects is compiled
    Then the consumer is told for each compilation that it is not selected
    And no input failure is reported

  @B-074 @boundary
  Scenario: Explicit binding in an unselected compilation
    Given a compilation the consumer's analysis policy does not select
    And a malformed binding in that compilation
    When the compilation is analyzed
    Then no finding is reported for that binding

  @B-075 @boundary
  Scenario: Unselected compilation is not coverage
    Given a compilation the consumer's analysis policy does not select
    And a test in it bound to a selected claim
    When the consumer's evidence is reconciled
    Then that binding does not count toward the claim's coverage

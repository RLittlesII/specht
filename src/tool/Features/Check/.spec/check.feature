Feature: The check command
  As the maintainer of a repository on the specification model
  I want one command that checks my .spec/ tree and tells me the verdict the same way everywhere
  So that a pre-commit hook, a CI step and an agent mid-write all see the same answer

  Background:
    Given a repository root holding a manifest and the three frontmatter schemas

  @B-001
  Scenario: A run prints every violation as a diagnostic line
    Given the root holds a specification whose claim B-002 has no traceability row
    When the check runs
    Then the standard output carries one line per violation
    And each line names the file, the line, the severity, the rule id and the message in the build's diagnostic form
    And the line reporting that claim ends with B-002 in square brackets

  @B-002
  Scenario: A run ends with the summary
    Given the root holds two specifications in the epics layout and one in the features layout
    When the check runs
    Then the standard output ends with the specification count per layout
    And the item count and the count of rule ids evaluated
    And the error count and the warning count

  @B-003
  Scenario: An error-severity violation fails the run
    Given the root holds a specification with one error-severity violation
    When the check runs
    Then the exit code is 1

  @B-003
  Scenario: A clean tree succeeds
    Given the root holds specifications with no violation
    When the check runs
    Then the exit code is 0

  @B-004
  Scenario: Strict mode fails the run on a warning
    Given the root holds a specification with one warning-severity violation and no error
    When the check runs in strict mode
    Then the exit code is 1

  @B-003
  Scenario: A warning alone does not fail a non-strict run
    Given the root holds a specification with one warning-severity violation and no error
    When the check runs without strict mode
    Then the exit code is 0

  @B-005
  Scenario: A root that is not a directory is a missing-input failure
    Given a root path that does not exist
    When the check runs against it
    Then the standard error names that path as it was typed
    And the standard output is empty
    And the exit code is 2

  @B-006
  Scenario: A root without a manifest is a missing-input failure
    Given a root directory with no manifest at the manifest path
    When the check runs against it
    Then the standard error names the manifest path
    And the standard output is empty
    And the exit code is 2

  @B-037
  Scenario: A manifest left at the retired manifest path is a missing-input failure
    Given a root directory with a manifest at the retired manifest path and none at the manifest path
    When the check runs against it
    Then the exit code is 2

  @B-038
  Scenario: The failure says the manifest at the retired manifest path is not read
    Given a root directory with a manifest at the retired manifest path and none at the manifest path
    When the check runs against it
    Then the standard error names the manifest path
    And the standard error says the manifest at the retired manifest path is not read

  @B-039 @boundary
  Scenario: A manifest at the retired manifest path is never read
    Given the root holds a specification with one violation
    And a file that is not a manifest at the retired manifest path
    When the check runs
    Then the standard output, the standard error and the exit code are those of the same root without that file

  @B-007
  Scenario: A manifest that does not parse is an invalid-configuration failure
    Given the root's manifest is not well-formed JSON
    When the check runs
    Then the standard error names the manifest path relative to the root
    And the standard output is empty
    And the exit code is 3

  @B-008
  Scenario: Help names the check's options
    When the tool is asked for help
    Then the output names the root option and the strict option
    And the exit code is 0

  @B-048
  Scenario: Top-level help opens with the Specht wordmark
    When the tool is asked for help
    Then the ASCII Specht wordmark appears above the usage on standard output

  @B-009
  Scenario: The product goes to stdout and the tool's own messages to stderr
    Given the root holds a specification with one violation
    When the check runs without asking for the JSON document
    Then the standard output holds the violation lines and the summary and nothing else
    And nothing about the tool itself appears on the standard output

  @B-010
  Scenario: Three call sites get one verdict
    Given the tool honours rule settings in the manifest
    And a prepared root holding one error-severity and one warning-severity violation
    And the root carries this repository's build files and local tool manifest
    When the check runs against that root from a shell
    And the check runs against that root through the build target
    And the check runs against that root through the pre-commit hook
    Then all three carry the lines the check prints, unchanged and in order
    And a log prefix on each line and a call site's own lines around them are all that differ
    And all three exit with the same code

  @B-011
  Scenario: This repository checks itself with the tool
    Given the tool honours rule settings in the manifest
    And this repository's own tree
    When the build's Specht target runs
    Then the check runs against this repository's root
    And the target exits with the check's exit code

  @B-014
  Scenario: The self-check installs the working checkout
    Given the tool honours rule settings in the manifest
    And a checkout whose working schema the published consumer pin cannot read
    When the build's Specht target runs
    Then it invokes the package built from that checkout through an isolated local manifest
    And the committed consumer tool manifest is unchanged

  @B-046 @boundary
  Scenario: A broken working checker fails its own gate
    Given the tool honours rule settings in the manifest
    And a checkout whose working schema the published consumer pin cannot read
    And the checkout's checker source cannot compile
    When the build's Specht target runs
    Then preparation fails before any checker runs

  @B-047
  Scenario: Working edits replace an earlier package at the same version
    Given the tool honours rule settings in the manifest
    And a checkout whose working schema the published consumer pin cannot read
    And its self-check has already installed the working package
    When the checker source changes without a version change and the self-check runs again
    Then the changed checker is the one that runs

  @B-012 @boundary
  Scenario: A check writes nothing but the named report
    Given the root holds a specification with one violation
    And a snapshot of every file under the root
    When the check runs
    Then no file under the root was created, modified or deleted

  @B-013
  Scenario: No derived path in the output is absolute
    Given the root is a deeply nested directory on this machine
    And the root holds a specification with one violation
    When the check runs from inside the root without naming it
    Then every path on the standard output is relative to the root
    And every path on the standard error is relative to the root
    And no path in either uses the platform's directory separator where it differs from a forward slash

  @B-015
  Scenario: A rule fault exits 1, not -1
    Given the root holds a specification
    And one rule fails while it is evaluated
    When the check runs
    Then the exit code is 1

  @B-016 @boundary
  Scenario: A violation with no identifier prints no brackets
    Given the root holds a specification with no frontmatter
    When the check runs
    Then the line reporting the missing frontmatter ends with its message
    And nothing in square brackets follows the message

  @B-017
  Scenario: The package is named specht.tool
    When the tool is packed
    Then the package is named specht.tool

  @B-018
  Scenario: The package names its repository
    When the tool is packed
    Then the package names the git repository https://github.com/RLittlesII/specht as its source

  @B-019
  Scenario: The package records the commit it was built from
    When the tool is packed
    Then the package records the commit it was packed from

  @B-020
  Scenario: The package names its project page
    When the tool is packed
    Then the package names https://github.com/RLittlesII/specht as its project page

  @B-021
  Scenario: The package states its licence
    When the tool is packed
    Then the package states its licence as MIT

  @B-022
  Scenario: The package names its author
    When the tool is packed
    Then the package names Rodney Littles, II as its author

  @B-023
  Scenario: The package carries a copyright notice
    When the tool is packed
    Then the package's copyright notice names Rodney Littles, II

  @B-024
  Scenario: The package says what the tool does
    When the tool is packed
    Then the package describes the tool as one that checks a repository's specification documents against a versioned schema

  @B-025
  Scenario: The package carries its readme
    When the tool is packed
    Then the package carries the readme it names

  @B-026 @boundary
  Scenario: Nothing in the packed readme points inside the repository
    When the tool is packed
    Then every link in the readme the package carries is a full web address
    And every image in it is a full web address

  @B-027
  Scenario: The package carries its icon
    When the tool is packed
    Then the package carries the icon it names

  @B-028
  Scenario: The package carries its tags
    When the tool is packed
    Then the package carries the tags specification, spec-driven-development, traceability, gherkin and dotnet-tool

  @B-029
  Scenario: The package points at the repository's releases
    When the tool is packed
    Then the package's release notes point at the repository's releases

  @B-030
  Scenario: The packed tool names the commit it was built from
    When the tool is packed
    Then every program file of the tool in the package states a version naming the commit it was built from

  @B-031
  Scenario: The packed tool's sources are found in the repository at that commit
    When the tool is packed
    Then the debug information in the package points each program file's sources at https://github.com/RLittlesII/specht
    And it points them at the commit the tool was built from

  @B-032
  Scenario: A tool built by continuous integration names no directory of the machine that built it
    Given the tool is built the way a continuous-integration run builds it
    When that build is packed
    Then no program file of the tool in the package names a directory of the machine that built it
    And no debug information in the package names one

  @B-033 @boundary
  Scenario: The package carries no specification, scenario or work-item file
    When the tool is packed
    Then the package carries no specification file
    And it carries no scenario file
    And it carries no work-item file

  @B-034
  Scenario: The packed readme opens with what the tool does
    When the tool is packed
    Then the readme the package carries opens with the package's description

  @B-035
  Scenario: The packed readme links to the install document
    When the tool is packed
    Then the readme the package carries links to the install document in the repository

  @B-036 @boundary
  Scenario: The packed readme names no package feed
    When the tool is packed
    Then the readme the package carries holds no package feed's address

  @B-045
  Scenario: The package carries the tool for both target frameworks
    When the tool is packed
    Then the package carries the tool for net10.0
    And it carries the tool for net11.0

  @B-049
  Scenario: The packed tool starts with Tiered PGO off
    When the tool is packed
    Then every package that carries the tool turns Tiered PGO off for net10.0
    And it turns Tiered PGO off for net11.0

  @B-050
  Scenario: The pack writes a package for each listed platform
    When the tool is packed
    Then there is one platform package for each platform the tool lists
    And each is at the version of the top-level package

  @B-051
  Scenario: The top-level package points at every platform package and the portable one
    When the tool is packed
    Then the top-level package points at each platform package
    And it points at the portable package

  @B-052
  Scenario: Each platform package carries precompiled code for its platform
    When the tool is packed
    Then every assembly built here that a platform package carries is precompiled for that platform for net10.0
    And it is precompiled for that platform for net11.0

  @B-053
  Scenario: The pack writes a portable package
    When the tool is packed
    Then there is a portable package at the version of the top-level package

  @B-054 @boundary
  Scenario: No package carries the .NET runtime
    When the tool is packed
    Then no package of the tool carries the .NET runtime

  @B-055
  Scenario: A consumer on a listed platform restores that platform's package
    Given a consumer repository whose local tool manifest pins the packed tool
    And the machine's platform is one the tool lists
    When the consumer restores its tools
    Then the package installed is the one for the machine's platform

  @B-056
  Scenario: A consumer on a listed platform runs the tool as before
    Given a consumer repository on a listed platform that has restored the packed tool
    When the consumer runs the tool through its tool manifest and asks for its version
    Then the standard output is the version line the tool states

  @B-057
  Scenario: A consumer on an unlisted platform restores the portable package
    Given a consumer repository whose local tool manifest pins the packed tool
    And the machine's platform is not one the tool lists
    When the consumer restores its tools
    Then the package installed is the portable package

  @B-058
  Scenario: A consumer on an unlisted platform runs the tool as before
    Given a consumer repository on an unlisted platform that has restored the packed tool
    When the consumer runs the tool through its tool manifest and asks for its version
    Then the standard output is the version line the tool states

  @B-059
  Scenario: The tool list still names the tool and its command
    Given a consumer repository on a listed platform that has restored the packed tool
    When the consumer lists its tools
    Then the list names specht.tool at the pinned version with the command specht

  @B-040
  Scenario: The tool states its version
    When the tool is asked for its version
    Then the standard output is one line
    And that line is the version the tool's program file states

  @B-041
  Scenario: Asking for the version succeeds
    Given the root holds a specification with one violation
    When the tool is asked for its version
    Then the exit code is 0

  @B-042 @boundary
  Scenario: The version does not depend on where the tool is run
    Given a directory with no manifest at the manifest path
    When the tool is asked for its version from inside that directory
    Then the standard output is one line
    And that line is the version the tool's program file states
    And the exit code is 0

  @B-043 @boundary
  Scenario: Asking for the version writes nothing
    Given the root holds a specification with one violation
    And a snapshot of every file under the root
    When the tool is asked for its version from inside the root
    Then no file under the root was created, modified or deleted

  @B-044
  Scenario: Help names the version option
    When the tool is asked for help
    Then the output names the version option

  @B-060
  Scenario Outline: A command line the tool cannot read is a missing-input failure
    When the tool is given <command line>
    Then the exit code is 2

    Examples:
      | command line                            |
      | a command it does not have              |
      | an option typed without its value       |
      | a command typed without its argument    |
      | an option with a value it does not take |

  @B-060
  Scenario: A mistyped option is a missing-input failure
    Given the root holds specifications with no violation
    When the check runs with an option the tool does not have
    Then the exit code is 2

  @B-061
  Scenario Outline: A rejected command line says why on the standard output
    When the tool is given <command line>
    Then the standard output says what the tool rejected
    And the standard error is empty

    Examples:
      | command line                      |
      | a command it does not have        |
      | an option it does not have        |
      | an option typed without its value |

  @B-062 @boundary
  Scenario: A rejected command line checks nothing
    Given the root holds a specification with one violation
    When the check runs with an option the tool does not have
    Then the standard output carries no violation line and no summary

  @B-062 @boundary
  Scenario: A rejected command line writes nothing
    Given a root directory with no manifest at the manifest path
    And a snapshot of every file under the root
    When the tool is asked to initialize the root with an option it does not have
    Then no file under the root was created, modified or deleted

  @B-063 @boundary
  Scenario: An unexpected failure is not reported as missing input
    Given the root holds specifications with no violation
    And a directory stands where the report file is to be written
    When the check runs with that report path
    Then the exit code is not 2

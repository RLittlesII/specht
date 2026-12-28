using AwesomeAssertions;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Tests.Shared;
using Specht.Tool;
using Spectre.Console.Cli.Testing;

namespace Specht.Tests.Check;

/// <summary>
/// A command line the library rejects (<c>0001-F2</c> A-5, B-060 to B-063), through the mapping the host configures: it exits
/// <c>2</c> with the message the library gives unmapped, no command runs, and a failure of a readable line ends as it would
/// without the mapping.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class RejectedCommandLineIntegrationTests
{
    [Theory]
    [ClassData(typeof(RejectedCommandLines))]
    public void LineTheLibraryRejects_WhenRun_ShouldExitTwoWithTheLibrarysOwnMessage(string[] line, string message)
    {
        // Given
        CommandAppTester app = new HostAppFixture();
        CommandAppTester unmapped = new HostAppFixture().WithRejectedCommandLine(null);

        // When
        var result = app.Run(line);

        // Then
        result.ExitCode.Should().Be(ExitCodes.MissingInput, result.Output);
        result.Output.Should().Contain(message).And.Be(unmapped.Run(line).Output);
    }

    [Theory]
    [ClassData(typeof(UnknownOptionLines))]
    public void OptionTheToolDoesNotHave_WhenRun_ShouldExitTwoNamingIt(string[] command, string[] typed, string option)
    {
        // Given
        using var tree = new SpechtTree();
        CommandAppTester app = new HostAppFixture();

        // When
        var result = app.Run([.. command, "--root", tree.Root, .. typed]);

        // Then
        result.ExitCode.Should().Be(ExitCodes.MissingInput, result.Output);
        result.Output.Should().Contain($"Error: Unknown option '{option}'.");
    }

    [Theory]
    [InlineData("--strict", "--", "--bogus")]
    [InlineData("--", "--bogus", "value")]
    [InlineData("--strict", "--", "--strict")]
    [InlineData("--version")]
    [InlineData("-v")]
    public void OptionLeftToTheLibrary_WhenRun_ShouldEndAsItDoesUnmapped(params string[] line)
    {
        // Given
        using var tree = new SpechtTree();
        string[] typed = ["--root", tree.Root, .. line];
        CommandAppTester app = new HostAppFixture();
        CommandAppTester unmapped = new HostAppFixture().WithRejectedCommandLine(null);

        // When
        var result = app.Run(typed);

        // Then
        var expected = unmapped.Run(typed);
        (result.ExitCode, result.Output).Should().Be((expected.ExitCode, expected.Output));
    }

    [Fact]
    public void OptionTheToolDoesNotHave_WhenRun_ShouldNotRunTheCheck()
    {
        // Given
        var ran = false;
        CommandAppTester app = new HostAppFixture().WithCheck((_, _) =>
        {
            ran = true;
            return new SpechtReportFixture();
        });

        // When
        app.Run("--bogus");

        // Then
        ran.Should().BeFalse();
    }

    [Theory]
    [ClassData(typeof(UnexpectedFailures))]
    public void ReadableLineWhoseCommandFailsUnexpectedly_WhenRun_ShouldEndAsItDoesUnmapped(
        Func<string, SchemaSourceSelection?, SpechtReport>? check)
    {
        // Given
        CommandAppTester app = new HostAppFixture().WithCheck(check);
        CommandAppTester unmapped = new HostAppFixture().WithCheck(check).WithRejectedCommandLine(null);

        // When
        var result = app.Run("--strict");

        // Then
        var expected = unmapped.Run("--strict");
        result.ExitCode.Should().NotBe(ExitCodes.MissingInput).And.NotBe(ExitCodes.Success);
        (result.ExitCode, result.Output).Should().Be((expected.ExitCode, expected.Output));
    }
}

using AwesomeAssertions;
using ModelContextProtocol.Protocol;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds the tool <c>check</c> as a function of what the command wrote and how it ended, over a scripted set of programs and no
/// process: the verdict relayed as it was written, what is and is not an error, the result's parts, the tool's declaration and the set
/// the host registers (0132-F4 B-001, B-002, B-011, B-012, B-015, B-019, B-024; 0132-F3 B-024).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class CheckToolUnitTests
{
    [Theory]
    [ClassData(typeof(ExitCodesThatAreAnswers))]
    public async Task AVerdictWithNoTrailingNewline_WhenTheCommandEndsWithACleanOrViolatingCode_ShouldBeRelayedUnchangedAndNotMarkedAnError(int exitCode)
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture()
            .WithVerdict(
                new ProcessResultFixture()
                    .WithExitCode(exitCode)
                    .WithStandardOutput("{\"violations\":1,\"dash\":\"— café\"}")
                    .WithStandardError("ignored"));
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);

        // When
        var result = await tools.CallAsync("check");

        // Then
        var texts = result.Content.OfType<TextContentBlock>().Select(static block => block.Text).ToList();
        result.IsError.Should().NotBe(true);
        texts.Should().Equal("{\"violations\":1,\"dash\":\"— café\"}");
    }

    [Theory]
    [ClassData(typeof(ExitCodesThatAreFailures))]
    public async Task ACommandThatFails_WhenTheCommandEndsWithAFailureCode_ShouldBeAnErrorWhoseTextIsStandardError(int exitCode)
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture()
            .WithVerdict(new ProcessResultFixture().WithExitCode(exitCode).WithStandardOutput("{}").WithStandardError("the manifest is invalid"));
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);

        // When
        var result = await tools.CallAsync("check");

        // Then
        var texts = result.Content.OfType<TextContentBlock>().Select(static block => block.Text).ToList();
        result.IsError.Should().BeTrue();
        texts.Should().Equal("the manifest is invalid");
    }

    [Theory]
    [ClassData(typeof(EmptyVerdicts))]
    public async Task AnEmptyVerdict_WhenTheCommandEndsWithACleanOrViolatingCode_ShouldBeAnErrorThatNamesWhereToReadHowToRestoreTheTool(
        int exitCode,
        bool pinned)
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture()
            .WithPinned(pinned)
            .WithVerdict(
                new ProcessResultFixture()
                    .WithExitCode(exitCode)
                    .WithStandardOutput(string.Empty)
                    .WithStandardError("dotnet standard error marker"));
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);

        // When
        var result = await tools.CallAsync("check");

        // Then
        var texts = result.Content.OfType<TextContentBlock>().Select(static block => block.Text).ToList();
        result.IsError.Should().BeTrue();
        texts.Should().Contain(static text => text.Contains("docs/mcp.md#restore-the-tool", StringComparison.Ordinal));
    }

    [Theory]
    [ClassData(typeof(EmptyVerdicts))]
    public async Task AnEmptyVerdict_WhenTheCommandEndsWithACleanOrViolatingCode_ShouldCarryNoTextTheCommandWrote(int exitCode, bool pinned)
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture()
            .WithPinned(pinned)
            .WithVerdict(
                new ProcessResultFixture()
                    .WithExitCode(exitCode)
                    .WithStandardOutput(string.Empty)
                    .WithStandardError("dotnet standard error marker"));
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);

        // When
        var result = await tools.CallAsync("check");

        // Then
        var texts = result.Content.OfType<TextContentBlock>().Select(static block => block.Text).ToList();
        string.Concat(texts).Should().NotContain("standard error marker");
    }

    [Fact]
    public async Task ACommandThatCannotBeStarted_WhenCheckIsCalled_ShouldBeAnError()
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture().WithPinned(false).WithVerdict(null);
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);

        // When
        var result = await tools.CallAsync("check");

        // Then
        var texts = result.Content.OfType<TextContentBlock>().Select(static block => block.Text).ToList();
        result.IsError.Should().BeTrue();
        texts.Should().ContainSingle().Which.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task APinnedTool_WhenCheckIsCalled_ShouldRunTheCommandWithJsonAndAnswerWithOnePart()
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);

        // When
        var result = await tools.CallAsync("check");

        // Then
        var texts = result.Content.OfType<TextContentBlock>().Select(static block => block.Text).ToList();
        process.Requests.Last().Arguments[^1].Should().Be("--json");
        process.Requests.Last().Arguments.Where(static argument => argument is not ("--json" or "--"))
            .Should().NotContain(static argument => argument.StartsWith("--", StringComparison.Ordinal));
        texts.Should().Equal(process.Verdict!.StandardOutput);
    }

    [Fact]
    public async Task AGlobalTool_WhenCheckIsCalled_ShouldAnswerWithTheVerdictAndTheUnpinnedReportAsSeparateParts()
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture().WithPinned(false);
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);

        // When
        var result = await tools.CallAsync("check");

        // Then
        var texts = result.Content.OfType<TextContentBlock>().Select(static block => block.Text).ToList();
        texts.Should().HaveCount(2);
        texts[0].Should().Be(process.Verdict!.StandardOutput);
        texts[1].Should().Contain("unpinned").And.NotContain(process.Verdict.StandardOutput);
    }

    [Fact]
    public async Task ATreeEditedBetweenTwoCalls_WhenCheckIsCalledAgain_ShouldAnswerWithWhatTheCommandWritesThen()
    {
        // Given
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process);
        var first = await tools.CallAsync("check");
        process.Verdict = new ProcessResultFixture().WithStandardOutput("{\"violations\":0}\n");

        // When
        var second = await tools.CallAsync("check");

        // Then
        first.Content.OfType<TextContentBlock>().Select(static block => block.Text).Should().Equal("{}\n");
        second.Content.OfType<TextContentBlock>().Select(static block => block.Text).Should().Equal("{\"violations\":0}\n");
    }

    [Fact]
    public void TheDeclaration_WhenRead_ShouldNameTheToolCheckAndOfferNoArgumentThatNamesASpecificationOrAPath()
    {
        // Given
        using RegisteredTools tools = new RegisteredToolsFixture();

        // When
        var tool = tools.Declared("check");

        // Then
        tool.Name.Should().Be("check");
        var names = tool.InputSchema.TryGetProperty("properties", out var properties)
            ? properties.EnumerateObject().Select(static property => property.Name).ToList()
            : [];
        names.Should().NotContain(static name => new[] { "spec", "path", "file", "feature", "directory" }
            .Any(word => name.Contains(word, StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void TheRegisteredTools_WhenResolvedFromTheHostsRegistrations_ShouldBeAnswersOrTheMintAndNoWriteAndNoQueue()
    {
        // Given
        using RegisteredTools tools = new RegisteredToolsFixture();

        // When
        var names = tools.Names;

        // Then
        names.Should().Contain("check");
        names.Should().BeSubsetOf(["check", "explain", "rules", "manifest", "facts", "trace", "schema_list", "mint"]);
        names.Should().NotContain(["init", "upgrade", "schema_pin", "format", "rules_set", "report"]);
        names.Should().NotContain(static name => name.Contains("queue", StringComparison.OrdinalIgnoreCase));
    }
}

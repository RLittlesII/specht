using AwesomeAssertions;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds that every tool the host registers answers for the root its call names (0132-F4 B-022, B-027, B-028; 0132-F3 B-042, B-053), over folders
/// on disk and a scripted set of programs.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class ReadingToolsRootIntegrationTests
{
    [Theory]
    [ClassData(typeof(RootedCommands))]
    public async Task ARootBeneathTheSessionRoot_WhenAToolIsCalled_ShouldRunItsCommandInThatRootAndLeaveTheRootOutOfTheCommand(
        string tool,
        string? argument,
        string? value,
        string[] command)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        var result = await tools.CallAsync(tool, Arguments("nested", argument, value));

        // Then
        result.IsError.Should().NotBe(true);
        var ran = process.Requests.Last();
        ran.WorkingDirectory.Should().EndWith(Path.Combine(BoundedTreeFixture.Repository, "nested"));
        ran.Arguments.Skip(4).Should().Equal(command);
    }

    [Theory]
    [ClassData(typeof(RootedCommands))]
    public async Task ARootOutsideTheSessionRoot_WhenAToolIsCalled_ShouldBeAnErrorAndStartNoProgram(
        string tool,
        string? argument,
        string? value,
        string[] command)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        var result = await tools.CallAsync(tool, Arguments("..", argument, value));

        // Then
        result.IsError.Should().BeTrue();
        process.Requests.Should().BeEmpty("the bound comes before {0}", string.Join(' ', command));
    }

    [Theory]
    [ClassData(typeof(RootedCommands))]
    public async Task ARootThatExistsAndStartsWithADash_WhenAToolIsCalled_ShouldBeAnErrorAndStartNoProgram(
        string tool,
        string? argument,
        string? value,
        string[] command)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        ScriptedProcessRun process = new ScriptedProcessRunFixture();
        using RegisteredTools tools = new RegisteredToolsFixture().WithProcess(process).WithRoot(tree.Root);

        // When
        var result = await tools.CallAsync(tool, Arguments("-dashed", argument, value));

        // Then
        result.IsError.Should().BeTrue();
        process.Requests.Should().BeEmpty("the refusal comes before {0}", string.Join(' ', command));
    }

    private static Dictionary<string, object?> Arguments(string root, string? argument, string? value)
    {
        var arguments = new Dictionary<string, object?> { ["root"] = root };
        if (argument is not null)
        {
            arguments[argument] = value;
        }

        return arguments;
    }
}

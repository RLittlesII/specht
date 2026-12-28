using AwesomeAssertions;
using Specht.Tool;
using Spectre.Console.Cli;

namespace Specht.Tests.Check;

/// <summary>Which of the options the library set aside is refused (<c>0001-F2</c> B-060, B-061).</summary>
[Trait("Tier", "Unit")]
public sealed class UnknownOptionInterceptorUnitTests
{
    [Theory]
    [ClassData(typeof(RefusedOptions))]
    public void OptionTypedForTheTool_WhenSetAside_ShouldBeRefusedByName(string[] typed, string[] setAside, string option)
    {
        // Given
        CommandContext context = new CommandContextFixture().WithTyped(typed).WithSetAside(setAside);

        // When
        var intercept = () => new UnknownOptionInterceptor().Intercept(context, new EmptyCommandSettings());

        // Then
        intercept.Should().Throw<UnknownOptionException>().WithMessage($"Unknown option '{option}'.");
    }

    [Theory]
    [ClassData(typeof(AcceptedOptions))]
    public void OptionLeftToTheLibrary_WhenSetAside_ShouldNotBeRefused(string[] typed, string[] setAside)
    {
        // Given
        CommandContext context = new CommandContextFixture().WithTyped(typed).WithSetAside(setAside);

        // When
        var intercept = () => new UnknownOptionInterceptor().Intercept(context, new EmptyCommandSettings());

        // Then
        intercept.Should().NotThrow();
    }
}

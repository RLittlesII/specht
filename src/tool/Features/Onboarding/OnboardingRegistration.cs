using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;

namespace Specht.Tool.Features.Onboarding;

/// <summary>Registers the onboarding slice's mapper, file store and command.</summary>
/// <implements epic="0001" feature="F15" claim="B-001" />
public static class OnboardingRegistration
{
    /// <summary>Adds the mapper that makes the onboarding report and the store that writes its file.</summary>
    /// <param name="services">The host's services.</param>
    /// <returns><paramref name="services"/>.</returns>
    /// <implements epic="0001" feature="F15" claim="B-002" />
    /// <implements epic="0001" feature="F15" claim="B-007" />
    public static IServiceCollection AddOnboarding(this IServiceCollection services) =>
        services.AddSingleton<OnboardingReportMapper>().AddSingleton<OnboardingFileStore>();

    /// <summary>Adds the onboard command and its help description.</summary>
    /// <implements epic="0001" feature="F15" claim="B-001" />
    public static IConfigurator AddOnboarding(this IConfigurator configuration)
    {
        configuration.AddCommand<OnboardCommand>("onboard")
            .WithDescription("Explain every finding of one check, grouped by rule, and write the same report as Markdown to --output.");
        return configuration;
    }
}

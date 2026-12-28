using Microsoft.Extensions.DependencyInjection;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Check;
using Specht.Composition;
using Specht.Evaluation;
using Specht.Manifest;
using Specht.Tests.Shared;
using Specht.Tool;
using Specht.Tool.Features.Check;
using Specht.Tool.Features.Frontmatter;
using Specht.Tool.Features.Init;
using Specht.Tool.Features.Mint;
using Specht.Tool.Features.Rules;
using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Testing;
using Spectre.Console.Testing;

namespace Specht.Tests.Check;

/// <summary>
/// Builds a command tester over the check and the commands beside it, each through its production registration, with the
/// host's own <see cref="RejectedCommandLine"/> unless a test leaves it out to see what the library does alone.
/// </summary>
internal sealed class HostAppFixture : AutoFixtureBase<HostAppFixture>
{
    public HostAppFixture WithCheck(Func<string, SchemaSourceSelection?, SpechtReport>? check) => With(ref _check, check);

    public HostAppFixture WithRejectedCommandLine(RejectedCommandLine? rejected) => With(ref _rejected, rejected);

    public static implicit operator CommandAppTester(HostAppFixture fixture)
    {
        var services = new ServiceCollection().AddSpechtEngine().AddInit().AddMint();
        if (fixture._check is not null)
        {
            services.AddSingleton(fixture._check);
        }

        var console = new TestConsole().Width(80);
        var app = new CommandAppTester(new ConsoleKeepingRegistrar(services, console), console: console);
        app.SetDefaultCommand<CheckCommand>();
        app.Configure(configuration =>
        {
            fixture._rejected?.Configure(configuration);
            configuration.AddInit().AddFrontmatter().AddRules().AddMint();
        });
        return app;
    }

    /// <summary>Registers the console last, as an instance, so the provider does not dispose it before a failure is written to it.</summary>
    private sealed class ConsoleKeepingRegistrar(IServiceCollection services, IAnsiConsole console) : ITypeRegistrar
    {
        /// <inheritdoc />
        public ITypeResolver Build()
        {
            _inner.RegisterInstance(typeof(IAnsiConsole), console);
            return _inner.Build();
        }

        /// <inheritdoc />
        public void Register(Type service, Type implementation) => _inner.Register(service, implementation);

        /// <inheritdoc />
        public void RegisterInstance(Type service, object implementation) => _inner.RegisterInstance(service, implementation);

        /// <inheritdoc />
        public void RegisterLazy(Type service, Func<object> factory) => _inner.RegisterLazy(service, factory);

        private readonly TypeRegistrar _inner = new(services);
    }

    private Func<string, SchemaSourceSelection?, SpechtReport>? _check = static (_, _) => new SpechtReportFixture();

    private RejectedCommandLine? _rejected = new();
}

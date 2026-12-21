using AwesomeAssertions;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.Messages;
using Microsoft.Testing.Platform.Extensions.TestHost;
using Microsoft.Testing.Platform.Services;
using Microsoft.Testing.Platform.TestHost;

namespace Specht.TestEvidence.Mtp.Tests;

/// <summary>
/// The builder hook's guarded load, the guarded collector it registers, and the command-line options it hands the session handler
/// (0201-F3 B-036, B-037, B-045; decision 0011).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class TestEvidenceBuilderHookUnitTests
{
    [Fact]
    public void LoaderThatThrows_WhenTheHookLoadsTheCollector_ShouldRegisterNothingAndNotThrow()
    {
        // Given
        static (IDataConsumer, ITestSessionLifetimeHandler, Action<ICommandLineOptions>) Loader() => throw new BadImageFormatException("not an assembly");

        // When
        var load = static () => TestEvidenceBuilderHook.Load(Loader);

        // Then
        load.Should().NotThrow().Which.Should().BeNull();
    }

    [Fact]
    public void CollectorWhoseIdentityThrows_WhenTheHookLoadsIt_ShouldRegisterNothingAndNotThrow()
    {
        // Given
        var collector = new FakeCollector { ThrowOnIdentity = true };

        // When
        var load = () => TestEvidenceBuilderHook.Load(() => (collector, collector, collector.UseCommandLineOptions));

        // Then
        load.Should().NotThrow().Which.Should().BeNull();
    }

    [Fact]
    public async Task CollectorThatThrowsOnConsume_WhenTheSessionFinishes_ShouldCompleteEveryCallAndNeverAskTheCollectorToWrite()
    {
        // Given
        var collector = new FakeCollector { ThrowOnConsume = true };
        var guarded = TestEvidenceBuilderHook.Load(() => (collector, collector, collector.UseCommandLineOptions))!;
        await guarded.SessionHandler.OnTestSessionStartingAsync(Session.Instance);

        // When
        var session = async () =>
        {
            await guarded.Consumer.ConsumeAsync(collector, new FakeData(), TestContext.Current.CancellationToken);
            await guarded.Consumer.ConsumeAsync(collector, new FakeData(), TestContext.Current.CancellationToken);
            await guarded.SessionHandler.OnTestSessionFinishingAsync(Session.Instance);
        };

        // Then
        await session.Should().NotThrowAsync();
        collector.Consumed.Should().Be(1);
        collector.Finished.Should().BeFalse();
    }

    [Fact]
    public async Task CollectorThatThrowsOnSessionStart_WhenTheSessionRuns_ShouldNeitherConsumeNorWrite()
    {
        // Given
        var collector = new FakeCollector { ThrowOnStart = true };
        var guarded = TestEvidenceBuilderHook.Load(() => (collector, collector, collector.UseCommandLineOptions))!;

        // When
        var session = async () =>
        {
            await guarded.SessionHandler.OnTestSessionStartingAsync(Session.Instance);
            await guarded.Consumer.ConsumeAsync(collector, new FakeData(), TestContext.Current.CancellationToken);
            await guarded.SessionHandler.OnTestSessionFinishingAsync(Session.Instance);
        };

        // Then
        await session.Should().NotThrowAsync();
        collector.Consumed.Should().Be(0);
        collector.Finished.Should().BeFalse();
    }

    [Fact]
    public async Task CollectorThatThrowsWhileWriting_WhenTheSessionFinishes_ShouldNotThrow()
    {
        // Given
        var collector = new FakeCollector { ThrowOnFinish = true };
        var guarded = TestEvidenceBuilderHook.Load(() => (collector, collector, collector.UseCommandLineOptions))!;

        // When
        var finish = () => guarded.SessionHandler.OnTestSessionFinishingAsync(Session.Instance);

        // Then
        await finish.Should().NotThrowAsync();
    }

    [Fact]
    public async Task CollectorThatSucceeds_WhenTheSessionRuns_ShouldForwardEveryCallAndItsIdentity()
    {
        // Given
        var collector = new FakeCollector();
        var guarded = TestEvidenceBuilderHook.Load(() => (collector, collector, collector.UseCommandLineOptions))!;

        // When
        await guarded.SessionHandler.OnTestSessionStartingAsync(Session.Instance);
        await guarded.Consumer.ConsumeAsync(collector, new FakeData(), TestContext.Current.CancellationToken);
        await guarded.SessionHandler.OnTestSessionFinishingAsync(Session.Instance);

        // Then
        collector.Consumed.Should().Be(1);
        collector.Finished.Should().BeTrue();
        guarded.Consumer.Uid.Should().Be(collector.Uid);
        guarded.Consumer.DataTypesConsumed.Should().Equal(collector.DataTypesConsumed);
        guarded.SessionHandler.Uid.Should().Be(collector.Uid);
    }

    [Fact]
    public void CollectorThatSucceeds_WhenGivenCommandLineOptions_ShouldForwardThemToItsSessionHandler()
    {
        // Given
        var collector = new FakeCollector();
        var guarded = TestEvidenceBuilderHook.Load(() => (collector, collector, collector.UseCommandLineOptions))!;
        var options = new FakeCommandLineOptions(null, []);

        // When
        guarded.UseCommandLineOptions(options);

        // Then
        collector.Options.Should().BeSameAs(options);
    }

    [Fact]
    public async Task CollectorThatThrowsOnCommandLineOptions_WhenTheSessionRuns_ShouldNeitherConsumeNorWrite()
    {
        // Given
        var collector = new FakeCollector { ThrowOnOptions = true };
        var guarded = TestEvidenceBuilderHook.Load(() => (collector, collector, collector.UseCommandLineOptions))!;

        // When
        var session = async () =>
        {
            guarded.UseCommandLineOptions(new FakeCommandLineOptions(null, []));
            await guarded.SessionHandler.OnTestSessionStartingAsync(Session.Instance);
            await guarded.Consumer.ConsumeAsync(collector, new FakeData(), TestContext.Current.CancellationToken);
            await guarded.SessionHandler.OnTestSessionFinishingAsync(Session.Instance);
        };

        // Then
        await session.Should().NotThrowAsync();
        collector.Consumed.Should().Be(0);
        collector.Finished.Should().BeFalse();
    }

    private sealed class FakeCollector : IDataConsumer, ITestSessionLifetimeHandler, IDataProducer
    {
        public bool ThrowOnIdentity { get; init; }

        public bool ThrowOnStart { get; init; }

        public bool ThrowOnConsume { get; init; }

        public bool ThrowOnFinish { get; init; }

        public bool ThrowOnOptions { get; init; }

        public ICommandLineOptions? Options { get; private set; }

        public int Consumed { get; private set; }

        public bool Finished { get; private set; }

        /// <inheritdoc />
        public string Uid => ThrowOnIdentity ? throw new InvalidOperationException("identity") : "fake.collector";

        /// <inheritdoc />
        public string Version => "1.0.0";

        /// <inheritdoc />
        public string DisplayName => "Fake collector";

        /// <inheritdoc />
        public string Description => "Records the calls the guard forwards.";

        /// <inheritdoc />
        public Type[] DataTypesConsumed => [typeof(FakeData)];

        /// <inheritdoc />
        public Type[] DataTypesProduced => [typeof(FakeData)];

        /// <inheritdoc />
        public Task<bool> IsEnabledAsync() => Task.FromResult(true);

        /// <inheritdoc />
        public Task ConsumeAsync(IDataProducer dataProducer, IData value, CancellationToken cancellationToken)
        {
            Consumed++;
            return ThrowOnConsume ? throw new InvalidOperationException("consume") : Task.CompletedTask;
        }

        public void UseCommandLineOptions(ICommandLineOptions options) =>
            Options = ThrowOnOptions ? throw new InvalidOperationException("options") : options;

        /// <inheritdoc />
        public Task OnTestSessionStartingAsync(ITestSessionContext context) =>
            ThrowOnStart ? throw new InvalidOperationException("start") : Task.CompletedTask;

        /// <inheritdoc />
        public Task OnTestSessionFinishingAsync(ITestSessionContext context)
        {
            if (ThrowOnFinish)
            {
                throw new InvalidOperationException("finish");
            }

            Finished = true;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeData : IData
    {
        /// <inheritdoc />
        public string DisplayName => "Fake data";

        /// <inheritdoc />
        public string? Description => null;
    }

    private sealed class Session : ITestSessionContext
    {
        public static Session Instance { get; } = new();

        /// <inheritdoc />
        public SessionUid SessionUid { get; } = new("fake-session");

        /// <inheritdoc />
        public CancellationToken CancellationToken => CancellationToken.None;
    }
}

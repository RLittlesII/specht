using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.Messages;
using Microsoft.Testing.Platform.Extensions.TestHost;
using Microsoft.Testing.Platform.Services;

namespace Specht.TestEvidence.Mtp;

internal sealed class GuardedCollector
{
    internal GuardedCollector(IDataConsumer consumer, ITestSessionLifetimeHandler sessionHandler,
        Action<ICommandLineOptions> useCommandLineOptions)
    {
        Consumer = new GuardedDataConsumer(this, consumer);
        SessionHandler = new GuardedSessionHandler(this, sessionHandler);
        _useCommandLineOptions = useCommandLineOptions;
    }

    internal IDataConsumer Consumer { get; }

    internal ITestSessionLifetimeHandler SessionHandler { get; }

    internal void UseCommandLineOptions(ICommandLineOptions options)
    {
        if (Volatile.Read(ref _failed) == 1)
        {
            return;
        }

        try
        {
            _useCommandLineOptions.Invoke(options);
        }
#pragma warning disable CA1031 // A failing collector leaves the session unchanged and writes nothing (0201-F3 B-036, B-037).
        catch (Exception)
#pragma warning restore CA1031
        {
            Interlocked.Exchange(ref _failed, 1);
        }
    }

    private async Task Run(Func<Task> action)
    {
        if (Volatile.Read(ref _failed) == 1)
        {
            return;
        }

        try
        {
            await action().ConfigureAwait(false);
        }
#pragma warning disable CA1031 // A failing collector leaves the session unchanged and writes nothing (0201-F3 B-036, B-037).
        catch (Exception)
#pragma warning restore CA1031
        {
            Interlocked.Exchange(ref _failed, 1);
        }
    }

    private sealed class GuardedDataConsumer(GuardedCollector guard, IDataConsumer inner) : IDataConsumer
    {
        /// <inheritdoc />
        public string Uid { get; } = inner.Uid;

        /// <inheritdoc />
        public string Version { get; } = inner.Version;

        /// <inheritdoc />
        public string DisplayName { get; } = inner.DisplayName;

        /// <inheritdoc />
        public string Description { get; } = inner.Description;

        /// <inheritdoc />
        public Type[] DataTypesConsumed { get; } = inner.DataTypesConsumed;

        /// <inheritdoc />
        public Task<bool> IsEnabledAsync() => Task.FromResult(true);

        /// <inheritdoc />
        public Task ConsumeAsync(IDataProducer dataProducer, IData value, CancellationToken cancellationToken) =>
            guard.Run(() => inner.ConsumeAsync(dataProducer, value, cancellationToken));
    }

    private sealed class GuardedSessionHandler(GuardedCollector guard, ITestSessionLifetimeHandler inner) : ITestSessionLifetimeHandler
    {
        /// <inheritdoc />
        public string Uid { get; } = inner.Uid;

        /// <inheritdoc />
        public string Version { get; } = inner.Version;

        /// <inheritdoc />
        public string DisplayName { get; } = inner.DisplayName;

        /// <inheritdoc />
        public string Description { get; } = inner.Description;

        /// <inheritdoc />
        public Task<bool> IsEnabledAsync() => Task.FromResult(true);

        /// <inheritdoc />
        public Task OnTestSessionStartingAsync(ITestSessionContext context) =>
            guard.Run(() => inner.OnTestSessionStartingAsync(context));

        /// <inheritdoc />
        public Task OnTestSessionFinishingAsync(ITestSessionContext context) =>
            guard.Run(() => inner.OnTestSessionFinishingAsync(context));
    }

    private readonly Action<ICommandLineOptions> _useCommandLineOptions;
    private int _failed;
}

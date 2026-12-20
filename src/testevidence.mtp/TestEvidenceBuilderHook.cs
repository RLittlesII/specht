using System;
using System.IO;
using Microsoft.Testing.Platform.Builder;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.TestHost;
using Microsoft.Testing.Platform.Services;

namespace Specht.TestEvidence.Mtp;

public static class TestEvidenceBuilderHook
{
    public static void AddExtensions(ITestApplicationBuilder builder, string[] arguments)
    {
        var collector = Load(LoadCollector);
        if (collector is null)
        {
            return;
        }

#pragma warning disable RSA1007 // MTP receives extension factories as callbacks.
        builder.TestHost.AddDataConsumer(_ => collector.Consumer);
        builder.TestHost.AddTestSessionLifetimeHandle(serviceProvider =>
        {
            collector.UseCommandLineOptions(serviceProvider.GetCommandLineOptions());
            return collector.SessionHandler;
        });
#pragma warning restore RSA1007
    }

    internal static GuardedCollector? Load(
        Func<(IDataConsumer Consumer, ITestSessionLifetimeHandler SessionHandler, Action<ICommandLineOptions> UseCommandLineOptions)> loader)
    {
        try
        {
            var (consumer, sessionHandler, useCommandLineOptions) = loader();
            return new GuardedCollector(consumer, sessionHandler, useCommandLineOptions);
        }
#pragma warning disable CA1031 // A collector that cannot load leaves the session unchanged (0201-F3 B-036).
        catch (Exception)
#pragma warning restore CA1031
        {
            return null;
        }
    }

    private static (IDataConsumer Consumer, ITestSessionLifetimeHandler SessionHandler, Action<ICommandLineOptions> UseCommandLineOptions)
        LoadCollector()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, CollectorFolder);
        var assembly = new CollectorLoadContext(folder).LoadFromAssemblyPath(Path.Combine(folder, CollectorAssembly));
        var consumer = (IDataConsumer) Activator.CreateInstance(assembly.GetType(CollectorType, throwOnError: true)!)!;
        var sessionHandler = (ITestSessionLifetimeHandler) Activator.CreateInstance(assembly.GetType(SessionHandlerType, throwOnError: true)!)!;
        var useCommandLineOptions = (Action<ICommandLineOptions>) Delegate.CreateDelegate(
            typeof(Action<ICommandLineOptions>), sessionHandler, UseCommandLineOptionsMethod);
        return (consumer, sessionHandler, useCommandLineOptions);
    }

    private const string CollectorFolder = "specht-collector";
    private const string CollectorAssembly = "Specht.TestEvidence.Mtp.Collector.dll";
    private const string CollectorType = "Specht.TestEvidence.Mtp.Collector.TestEvidenceMtpCollector";
    private const string UseCommandLineOptionsMethod = "UseCommandLineOptions";
    private const string SessionHandlerType = "Specht.TestEvidence.Mtp.Collector.TestEvidenceMtpSessionHandler";
}

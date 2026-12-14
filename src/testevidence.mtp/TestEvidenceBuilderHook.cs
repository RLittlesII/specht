using System;
using System.IO;
using Microsoft.Testing.Platform.Builder;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.TestHost;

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
        builder.TestHost.AddTestSessionLifetimeHandle(_ => collector.SessionHandler);
#pragma warning restore RSA1007
    }

    internal static GuardedCollector? Load(Func<(IDataConsumer Consumer, ITestSessionLifetimeHandler SessionHandler)> loader)
    {
        try
        {
            var (consumer, sessionHandler) = loader();
            return new GuardedCollector(consumer, sessionHandler);
        }
#pragma warning disable CA1031 // A collector that cannot load leaves the session unchanged (0201-F3 B-036).
        catch (Exception)
#pragma warning restore CA1031
        {
            return null;
        }
    }

    private static (IDataConsumer Consumer, ITestSessionLifetimeHandler SessionHandler) LoadCollector()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, CollectorFolder);
        var assembly = new CollectorLoadContext(folder).LoadFromAssemblyPath(Path.Combine(folder, CollectorAssembly));
        var consumer = (IDataConsumer) Activator.CreateInstance(assembly.GetType(CollectorType, throwOnError: true)!)!;
        var sessionHandler = (ITestSessionLifetimeHandler) Activator.CreateInstance(assembly.GetType(SessionHandlerType, throwOnError: true)!)!;
        return (consumer, sessionHandler);
    }

    private const string CollectorFolder = "specht-collector";
    private const string CollectorAssembly = "Specht.TestEvidence.Mtp.Collector.dll";
    private const string CollectorType = "Specht.TestEvidence.Mtp.Collector.TestEvidenceMtpCollector";
    private const string SessionHandlerType = "Specht.TestEvidence.Mtp.Collector.TestEvidenceMtpSessionHandler";
}

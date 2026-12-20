using System.Threading.Tasks;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.TestHost;
using Microsoft.Testing.Platform.Services;

namespace Specht.TestEvidence.Mtp.Collector;

public sealed class TestEvidenceMtpSessionHandler : ITestSessionLifetimeHandler
{
    /// <inheritdoc />
    public string Uid => "specht.test-evidence.session";
    /// <inheritdoc />
    public string Version => "1.0.0";
    /// <inheritdoc />
    public string DisplayName => "Specht test evidence session handler";
    /// <inheritdoc />
    public string Description => "Writes collected runner evidence at the end of an MTP test session.";

    /// <inheritdoc />
    public Task<bool> IsEnabledAsync() => Task.FromResult(true);

    public void UseCommandLineOptions(ICommandLineOptions options) => _options = options;

    /// <inheritdoc />
    public Task OnTestSessionStartingAsync(ITestSessionContext context)
    {
        TestEvidenceMtpCollector.StartSession(_options);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task OnTestSessionFinishingAsync(ITestSessionContext context) => TestEvidenceMtpCollector.FinishSessionAsync();

    private ICommandLineOptions? _options;
}

using System;
using System.Collections.Concurrent;
using System.IO;
using System.IO.Abstractions;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.Messages;
using Specht.Analysis.TestEvidence;

namespace Specht.TestEvidence.Mtp.Collector;

public sealed class TestEvidenceMtpCollector : IDataConsumer
{
    public TestEvidenceMtpCollector()
        : this(new FileSystem(), AppContext.BaseDirectory)
    {
    }

    public TestEvidenceMtpCollector(IFileSystem fileSystem, string baseDirectory)
    {
        _fileSystem = fileSystem;
        _baseDirectory = baseDirectory;
    }

    /// <inheritdoc />
    public string Uid => "specht.test-evidence.mtp";
    /// <inheritdoc />
    public string Version => AdapterVersion;
    /// <inheritdoc />
    public string DisplayName => "Specht test evidence collector";
    /// <inheritdoc />
    public string Description => "Collects stable test case and outcome records from Microsoft Testing Platform.";
    /// <inheritdoc />
    public Type[] DataTypesConsumed => [typeof(TestNodeUpdateMessage)];

    /// <inheritdoc />
    public Task<bool> IsEnabledAsync() => Task.FromResult(true);

    /// <inheritdoc />
    public Task ConsumeAsync(IDataProducer dataProducer, IData value, CancellationToken cancellationToken)
    {
        if (value is not TestNodeUpdateMessage update)
        {
            return Task.CompletedTask;
        }

        _sessionId ??= ((DataWithSessionUid) update).SessionUid.Value;
        var node = update.TestNode;
        if (string.IsNullOrWhiteSpace(node.Uid.Value))
        {
            return Task.CompletedTask;
        }

        var method = node.Properties.SingleOrDefault<TestMethodIdentifierProperty>();
        if (method is null)
        {
            Interlocked.Exchange(ref _unrecordedCase, 1);
            return Task.CompletedTask;
        }

        var caseId = node.Uid.Value;
        var metadata = new TestEvidenceRunnerMethodRecord(
            string.IsNullOrEmpty(method.Namespace) ? method.TypeName : method.Namespace + "." + method.TypeName,
            method.MethodName, method.MethodArity,
            method.ParameterTypeFullNames.Select(static type => type.StartsWith("global::", StringComparison.Ordinal)
                ? type : "global::" + type).ToArray());
        Cases[caseId] = new TestEvidenceRunnerCaseRecord(caseId, null, null, node.DisplayName, metadata);

        var state = node.Properties.OfType<TestNodeStateProperty>().FirstOrDefault();
        var outcome = state switch
        {
            PassedTestNodeStateProperty => "passed",
            FailedTestNodeStateProperty => "failed",
            SkippedTestNodeStateProperty => "skipped",
            _ => null,
        };
        if (outcome is not null)
        {
            Results[caseId] = new TestEvidenceRunnerResultRecord(caseId, outcome, state!.Explanation);
        }

        if (node.Properties.Any<DiscoveredTestNodeStateProperty>())
        {
            Interlocked.Exchange(ref _enumerationComplete, 1);
        }

        return Task.CompletedTask;
    }

    public void Export()
    {
        var configPath = _fileSystem.Path.Combine(_baseDirectory, ConfigurationFileName);
        if (!_fileSystem.File.Exists(configPath))
        {
            return;
        }

        using var config = JsonDocument.Parse(_fileSystem.File.ReadAllText(configPath));
        var outputPath = Text(config.RootElement, "outputPath");
        var assemblyPath = Text(config.RootElement, "assemblyPath");
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            return;
        }

        WriteCompilations(outputPath!, string.IsNullOrWhiteSpace(assemblyPath) ? null : assemblyPath);
        if (string.IsNullOrWhiteSpace(assemblyPath))
        {
            return;
        }

        var assemblyFile = _fileSystem.Path.Combine(_baseDirectory, _fileSystem.Path.GetFileName(assemblyPath));
        if (!_fileSystem.File.Exists(assemblyFile))
        {
            return;
        }

        var bytes = _fileSystem.File.ReadAllBytes(assemblyFile);
        using var stream = new MemoryStream(bytes);
        var exported = new TestEvidenceCompilationExportReader().Read(stream);
        if (exported is null)
        {
            return;
        }

        Write(outputPath!, exported.AssemblyName, bytes, assemblyPath!, exported.Json);
    }

    public void Write(string outputPath, string assemblyName, byte[] assembly, string assemblyPath, string exportJson)
    {
        using var payload = JsonDocument.Parse(exportJson);
        var root = payload.RootElement;
        var methods = JsonSerializer.Deserialize<TestEvidenceMethod[]>(root.GetProperty("methods").GetRawText(), JsonOptions) ?? [];
        var bindings = JsonSerializer.Deserialize<TestEvidenceBinding[]>(root.GetProperty("bindings").GetRawText(), JsonOptions) ?? [];
        var inputs = JsonSerializer.Deserialize<TestEvidenceInput[]>(root.GetProperty("inputs").GetRawText(), JsonOptions) ?? [];
        var cases = Cases.Values.OrderBy(static item => item.CaseId, StringComparer.Ordinal).ToArray();
        var outcomes = Results.Values.OrderBy(static item => item.CaseId, StringComparer.Ordinal).ToArray();
        var collection = new TestEvidenceRunnerCollector().Collect("mtp", AdapterVersion, methods, cases,
            _sessionId, Volatile.Read(ref _enumerationComplete) == 1
                || (Volatile.Read(ref _unfiltered) == 1 && Volatile.Read(ref _unrecordedCase) == 0), _sessionId,
            outcomes);
        using var sha = SHA256.Create();
        var assemblyHash = string.Concat(sha.ComputeHash(assembly).Select(static value => value.ToString("x2")));
        var artifact = new TestEvidenceArtifact(
            root.GetProperty("projectPath").GetString()!,
            root.GetProperty("targetFramework").GetString()!,
            root.GetProperty("configurationName").GetString()!,
            root.GetProperty("configurationFingerprint").GetString()!,
            assemblyName, assemblyHash, assemblyPath,
            root.GetProperty("sourceFingerprint").GetString()!,
            root.GetProperty("policyFingerprint").GetString()!, "mtp", AdapterVersion, "1",
            collection.Discovery with { Methods = methods }, bindings, collection.Results, inputs, []);
        _fileSystem.Directory.CreateDirectory(_fileSystem.Path.GetDirectoryName(_fileSystem.Path.GetFullPath(outputPath))!);
        _fileSystem.File.WriteAllText(outputPath, new TestEvidenceArtifactWriter().Write(artifact));
    }

    internal static Task FinishSessionAsync()
    {
        try
        {
            new TestEvidenceMtpCollector().Export();
        }
        finally
        {
            ResetSession();
            Interlocked.Exchange(ref _unfiltered, 0);
        }

        return Task.CompletedTask;
    }

    internal static void StartSession(ICommandLineOptions? options)
    {
        ResetSession();
        Interlocked.Exchange(ref _unfiltered, options is not null && IsUnfiltered(options) ? 1 : 0);
    }

    private static void ResetSession()
    {
        Cases.Clear();
        Results.Clear();
        _sessionId = null;
        Interlocked.Exchange(ref _enumerationComplete, 0);
        Interlocked.Exchange(ref _unrecordedCase, 0);
    }

    private static bool IsUnfiltered(ICommandLineOptions options) =>
        !FilterOptions.Any(options.IsOptionSet)
        && !HasArgument(options, ExplicitOption, "only")
        && (!options.IsOptionSet(ServerOption) || HasArgument(options, ServerOption, "dotnettestcli"));

    private static bool HasArgument(ICommandLineOptions options, string optionName, string argument) =>
        options.IsOptionSet(optionName)
        && options.TryGetOptionArgumentList(optionName, out var arguments)
        && arguments.Length > 0
        && string.Equals(arguments[0], argument, StringComparison.OrdinalIgnoreCase);

    private static string? Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private void WriteCompilations(string outputPath, string? assemblyPath)
    {
        var evidenceFolder = _fileSystem.Path.GetDirectoryName(_fileSystem.Path.GetFullPath(outputPath))!;
        var testAssemblyFileName = assemblyPath is null ? null : _fileSystem.Path.GetFileName(assemblyPath);
        var builder = new TestEvidenceCompilationOnlyArtifactBuilder();
        foreach (var assemblyFile in _fileSystem.Directory.GetFiles(_baseDirectory, "*.dll", SearchOption.TopDirectoryOnly)
            .OrderBy(static file => file, StringComparer.Ordinal))
        {
            var file = _fileSystem.Path.GetFileName(assemblyFile);
            if (string.Equals(file, testAssemblyFileName, StringComparison.Ordinal))
            {
                continue;
            }

            var bytes = _fileSystem.File.ReadAllBytes(assemblyFile);
            using var stream = new MemoryStream(bytes);
            var exported = new TestEvidenceCompilationExportReader().Read(stream);
            if (exported is null)
            {
                continue;
            }

            using var sha = SHA256.Create();
            var hash = string.Concat(sha.ComputeHash(bytes).Select(static value => value.ToString("x2")));
            var path = assemblyPath is null ? null
                : assemblyPath.LastIndexOf('/') is var separator and >= 0 ? assemblyPath.Substring(0, separator + 1) + file : file;
            var artifact = builder.Build(exported, hash, path, "mtp", AdapterVersion, "1");
            _fileSystem.Directory.CreateDirectory(evidenceFolder);
            _fileSystem.File.WriteAllText(_fileSystem.Path.Combine(evidenceFolder, builder.FileName(exported)),
                new TestEvidenceArtifactWriter().Write(artifact));
        }
    }

    private const string AdapterVersion = "1.0.0";
    private const string ConfigurationFileName = "specht.test-evidence.config.json";
    private const string ExplicitOption = "explicit";
    private const string ServerOption = "server";

    private static readonly string[] FilterOptions =
    [
        "treenode-filter", "filter-uid", "filter", "filter-query", "filter-class", "filter-not-class",
        "filter-display-name", "filter-not-display-name", "filter-method", "filter-not-method",
        "filter-namespace", "filter-not-namespace", "filter-trait", "filter-not-trait",
    ];

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private static readonly ConcurrentDictionary<string, TestEvidenceRunnerCaseRecord> Cases = new(StringComparer.Ordinal);
    private static readonly ConcurrentDictionary<string, TestEvidenceRunnerResultRecord> Results = new(StringComparer.Ordinal);
    private static string? _sessionId;
    private static int _enumerationComplete;
    private static int _unfiltered;
    private static int _unrecordedCase;
    private readonly IFileSystem _fileSystem;
    private readonly string _baseDirectory;
}

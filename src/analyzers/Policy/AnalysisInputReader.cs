using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using Json.Schema;
using Specht.Analysis.Bindings;
using Specht.Analysis.Bindings.Gherkin;
using Specht.Model;

namespace Specht.Analysis.Policy;

/// <summary>Reads actual consumer inputs into a fresh catalog, with no shipped-schema lookup or ambient I/O.</summary>
public sealed class AnalysisInputReader
{
    public AnalysisSnapshot Read(IReadOnlyList<AnalysisInput> inputs, CancellationToken cancellationToken = default) =>
        Read(inputs, true, cancellationToken);

    public AnalysisSnapshot Read(IReadOnlyList<AnalysisInput> inputs, bool rootSupplied, CancellationToken cancellationToken = default)
    {
        var path = "analysis/inputs";
        var contentKey = Key(inputs, cancellationToken);
        var configurations = inputs.Where(static input => input.Kind == "configuration").ToArray();
        if (!rootSupplied && configurations.Length == 0)
        {
            return new AnalysisSnapshot(contentKey, AnalysisSelection.NotSupplied);
        }

        if (configurations.Length == 1 && Unselected(configurations[0].Text))
        {
            return new AnalysisSnapshot(contentKey, AnalysisSelection.NotConfigured);
        }

        var configurationPath = path;
        try
        {
            foreach (var input in inputs)
            {
                cancellationToken.ThrowIfCancellationRequested();
                path = _paths.Normalize(input.RelativePath);
                if (input.Text is null && input.Kind != "scenario")
                {
                    throw new ArgumentException("A required consumer input could not be read.");
                }
            }

            if (inputs.GroupBy(input => _paths.Normalize(input.RelativePath), StringComparer.Ordinal).Any(static group => group.Count() != 1))
            {
                throw new ArgumentException("Input provenance is duplicated.");
            }

            path = "analysis/inputs";
            var configuration = One(inputs, "configuration");
            path = configuration.RelativePath;
            configurationPath = path;
            var raw = JsonNode.Parse(configuration.Text!) as JsonObject ?? throw new ArgumentException("Consumer configuration is not an object.");
            var exclusions = Exclusions(raw);
            var delivered = inputs.Where(input => input.Kind != "feature" || !Excluded(_paths.Normalize(input.RelativePath), exclusions)).ToArray();
            var schemas = new Dictionary<string, JsonSchema>(StringComparer.Ordinal);
            var registry = new SchemaRegistry { Fetch = static (_, _) => null };
            var options = new BuildOptions { SchemaRegistry = registry };
            var named = (raw["frontmatterSchemas"] as JsonObject ?? new JsonObject()).ToDictionary(
                static entry => entry.Key, static entry => entry.Value?.GetValue<string>() ?? throw new ArgumentException("A named schema is empty."),
                StringComparer.Ordinal);
            foreach (var (input, kind) in SchemaKinds(inputs, named))
            {
                cancellationToken.ThrowIfCancellationRequested();
                path = input.RelativePath;
                schemas.Add(kind, JsonSchema.FromText(input.Text!, options));
            }

            path = configuration.RelativePath;
            if (named.Keys.Any(kind => kind is "feature" or "adr" or "configuration" && !schemas.ContainsKey(kind)))
            {
                throw new ArgumentException("A schema the manifest names is not supplied.");
            }

            if (schemas.ContainsKey("configuration"))
            {
                Validate(schemas, "configuration", raw);
            }

            var suppliedMappings = inputs.Where(static input => input.Kind == "mappings").ToArray();
            if (suppliedMappings.Length > 1)
            {
                throw new ArgumentException("Analysis mappings are duplicated.");
            }

            path = suppliedMappings.Length == 1 ? suppliedMappings[0].RelativePath : configuration.RelativePath;
            var mapped = suppliedMappings.Length == 1 ? JsonNode.Parse(suppliedMappings[0].Text!)
                : raw["codeAnalysis"]?["mappings"];
            var fields = (mapped as JsonObject ?? throw new ArgumentException("Explicit analysis mappings are missing.")).ToDictionary(
                static entry => entry.Key,
                static entry => entry.Value?.GetValue<string>() ?? throw new ArgumentException("An explicit mapping is empty."), StringComparer.Ordinal);
            var projection = new AnalysisConfigurationReader().Read(raw, fields);
            projection["policy"] ??= raw["codeAnalysis"]?.DeepClone();
            var policy = new AnalysisPolicyReader().Read(projection);
            var settings = projection["policy"]?["records"];
            var records = new AnalysisRecordReader();
            var features = new List<BindingFeature>();
            var findings = Array.Empty<BindingFinding>();
            if (policy.Gherkin is null)
            {
                if (inputs.FirstOrDefault(static input => input.Kind == "scenario" && input.Text is null) is { } unread)
                {
                    path = unread.RelativePath;
                    throw new ArgumentException("A required consumer input could not be read.");
                }

                foreach (var input in delivered.Where(static input => input.Kind == "feature"))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    path = input.RelativePath;
                    var frontmatter = new FrontmatterTextReader().Read(input.Text!);
                    Validate(schemas, "feature", frontmatter.Node);
                    features.Add(records.Feature(input, policy, settings));
                }

                path = configuration.RelativePath;
                foreach (var selected in policy.Features)
                {
                    if (!features.Any(feature => feature.Identity == selected))
                    {
                        throw new ArgumentException("A selected consumer Feature input is missing.");
                    }
                }
            }
            else
            {
                var native = new GherkinCatalogReader().Read(policy, delivered, settings?["featureLifecycleKey"]?.GetValue<string>() ?? "spec_status",
                    (record, frontmatter) =>
                    {
                        path = record.RelativePath;
                        Validate(schemas, "feature", frontmatter);
                    });
                features.AddRange(native.Features);
                findings = native.Findings.ToArray();
                path = configuration.RelativePath;
            }

            var adrs = new List<BindingAdr>();
            foreach (var input in inputs.Where(static input => input.Kind == "adr"))
            {
                cancellationToken.ThrowIfCancellationRequested();
                path = input.RelativePath;
                var frontmatter = new FrontmatterTextReader().Read(input.Text!);
                if (schemas.ContainsKey("adr"))
                {
                    Validate(schemas, "adr", (JsonNode?) frontmatter.Node ?? JsonValue.Create(input.Text));
                }

                adrs.Add(records.Adr(input, policy, settings, features));
            }

            return new AnalysisSnapshot(contentKey, policy, new BindingCatalog(features, adrs, findings), Array.Empty<AnalysisInputFailure>());
        }
        catch (GherkinInputException exception)
        {
            return new AnalysisSnapshot(contentKey, null, null,
                new[] { new AnalysisInputFailure(_paths.Normalize(exception.RelativePath ?? configurationPath), exception.Message) });
        }
        catch (AnalysisPolicyException exception)
        {
            return new AnalysisSnapshot(contentKey, null, null,
                new[] { new AnalysisInputFailure(_paths.Normalize(configurationPath), exception.Message) });
        }
        catch (FormatException)
        {
            return new AnalysisSnapshot(contentKey, null, null,
                new[] { new AnalysisInputFailure(_paths.Normalize(configurationPath), CaseScope.Invalid) });
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or JsonException
            or JsonSchemaException or RefResolutionException or KeyNotFoundException)
        {
            var safe = "analysis/inputs";
            try
            {
                safe = _paths.Normalize(path);
            }
            catch (ArgumentException)
            {
            }

            return new AnalysisSnapshot(contentKey, null, null,
                new[] { new AnalysisInputFailure(safe, "Required consumer input is missing, invalid or incompatible with its explicit mappings.") });
        }
    }

    private static AnalysisInput One(IReadOnlyList<AnalysisInput> inputs, string kind)
    {
        var selected = inputs.Where(input => input.Kind == kind).ToArray();
        return selected.Length == 1 ? selected[0] : throw new ArgumentException("A required analysis input is absent or duplicated.");
    }

    private static bool Unselected(string? text)
    {
        try
        {
            return text is not null && JsonNode.Parse(text) is JsonObject manifest && !manifest.ContainsKey("codeAnalysis");
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException)
        {
            return false;
        }
    }

    private static IReadOnlyList<string> Exclusions(JsonObject raw)
    {
        if (!raw.TryGetPropertyValue("exclusions", out var value))
        {
            return Array.Empty<string>();
        }

        var entries = (value as JsonArray ?? throw new ArgumentException("Manifest exclusions are not a list."))
            .Select(static entry => entry is JsonValue text && text.TryGetValue<string>(out var name)
                ? name : throw new ArgumentException("A manifest exclusion is not a string.")).ToArray();
        return entries.Any(static entry => !entry.StartsWith("/", StringComparison.Ordinal) && entry.Contains("/"))
            ? throw new ArgumentException("A manifest exclusion names a nested path without a leading slash.")
            : entries;
    }

    private static bool Excluded(string relative, IReadOnlyList<string> exclusions)
    {
        var directories = relative.Split('/');
        for (var depth = 1; depth < directories.Length; depth++)
        {
            var directory = string.Join("/", directories, 0, depth);
            var name = directories[depth - 1];
            if (exclusions.Any(entry => entry.StartsWith("/", StringComparison.Ordinal) ? entry.Substring(1) == directory : entry == name))
            {
                return true;
            }
        }

        return false;
    }

    private static string FileKind(string path)
    {
        var name = path.Substring(path.LastIndexOf('/') + 1);
        return name.EndsWith(".schema.json", StringComparison.Ordinal) ? name.Substring(0, name.Length - ".schema.json".Length)
            : name.EndsWith(".json", StringComparison.Ordinal) ? name.Substring(0, name.Length - ".json".Length)
            : name;
    }

    private static void Validate(IReadOnlyDictionary<string, JsonSchema> schemas, string kind, JsonNode? value)
    {
        if (!schemas.TryGetValue(kind, out var schema)
            || !schema.Evaluate(JsonSerializer.SerializeToElement(value), new EvaluationOptions { RequireFormatValidation = true }).IsValid)
        {
            throw new ArgumentException("The supplied consumer schema rejects an input.");
        }
    }

    private static string Key(IReadOnlyList<AnalysisInput> inputs, CancellationToken cancellationToken)
    {
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, Encoding.UTF8, true))
        {
            foreach (var input in inputs.OrderBy(static input => input.RelativePath, StringComparer.Ordinal).ThenBy(static input => input.Kind,
                StringComparer.Ordinal).ThenBy(static input => input.Text, StringComparer.Ordinal))
            {
                cancellationToken.ThrowIfCancellationRequested();
                writer.Write(input.Kind);
                writer.Write(input.RelativePath);
                writer.Write(input.Text is not null);
                writer.Write(input.Text ?? string.Empty);
            }
        }

        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(bytes.ToArray())).Replace("-", string.Empty).ToLowerInvariant();
    }

    private IEnumerable<(AnalysisInput Input, string Kind)> SchemaKinds(IReadOnlyList<AnalysisInput> inputs,
        IReadOnlyDictionary<string, string> named)
    {
        var explicitKinds = inputs.Where(static input => input.Kind.StartsWith("schema:", StringComparison.Ordinal))
            .Select(static input => (Input: input, Kind: input.Kind.Substring("schema:".Length))).ToArray();
        var supplied = new HashSet<string>(explicitKinds.Select(static pair => pair.Kind), StringComparer.Ordinal);
        var unqualified = inputs.Where(static input => input.Kind == "schema")
            .Select(input => (Input: input, Path: _paths.Normalize(input.RelativePath))).ToArray();
        var manifestKinds = unqualified.SelectMany(schema => named.Where(entry => schema.Path == ".specht/schema/frontmatter/" + entry.Value)
            .Select(entry => (schema.Input, Kind: entry.Key))).Where(pair => !supplied.Contains(pair.Kind));
        var fileKinds = unqualified.Where(schema => !named.Values.Any(value => schema.Path == ".specht/schema/frontmatter/" + value))
            .Select(static schema => (schema.Input, Kind: FileKind(schema.Path)))
            .Where(pair => !named.ContainsKey(pair.Kind) && !supplied.Contains(pair.Kind));
        return explicitKinds.Concat(manifestKinds).Concat(fileKinds);
    }

    private readonly AnalysisPaths _paths = new();
}

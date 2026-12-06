using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace Specht.Build.Tests;

/// <summary>
/// The build graph the build host declares, read from its own <c>--help</c>, which lists every target with its direct
/// dependencies and marks the default one, and runs none of them: the release build reaches the target that generates
/// the API reference, the target that builds the site and the target that archives it for Pages, and the default build
/// reaches none of them (0002-F1 B-005, decision 0003; 0002-F2 B-002, decision 0002).
/// </summary>
[Trait("Tier", "Integration")]
public sealed partial class DocumentationTargetPlacementIntegrationTests : IDisposable
{
    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_scratch))
        {
            Directory.Delete(_scratch, recursive: true);
        }
    }

    [Theory]
    [ClassData(typeof(DocumentationTargetBuilds))]
    public async Task ABuild_WhenItsDependenciesAreFollowed_ShouldReachTheDocumentationTargetOnlyFromTheReleaseBuild(
        string build,
        string documentation,
        bool reachesDocumentation)
    {
        // Given
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = _scratch,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            Environment = { ["NO_COLOR"] = "1", ["NUKE_TELEMETRY_OPTOUT"] = "1" },
        };
        foreach (var argument in new[] { BuildHost.Location(), "--root", _scratch, "--help", "--no-logo" })
        {
            start.ArgumentList.Add(argument);
        }

        // When
        using var process = Process.Start(start)!;
        process.StandardInput.Close();
        var stdout = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var stderr = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        var output = await stdout + await stderr;
        var targets = TargetLine().Matches(output).ToDictionary(
            static line => line.Groups["name"].Value,
            static line => line.Groups["dependencies"].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            StringComparer.Ordinal);
        var defaults = TargetLine().Matches(output)
            .Where(static line => line.Groups["default"].Success)
            .Select(static line => line.Groups["name"].Value)
            .ToList();
        defaults.Should().ContainSingle($"the build host marks one default target\n{output}");
        var origin = build == "(default)" ? defaults.Single() : build;
        targets.Should().ContainKey(origin, $"the build host declares the {build} target\n{output}");
        var reached = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>([origin]);
        while (pending.TryPop(out var target))
        {
            if (reached.Add(target))
            {
                foreach (var dependency in targets.GetValueOrDefault(target, []))
                {
                    pending.Push(dependency);
                }
            }
        }

        // Then
        reached.Contains(documentation).Should().Be(
            reachesDocumentation,
            $"the release build runs {documentation} and the default build does not (0002-F1 B-005, 0002-F2 B-002); {build} reached "
            + $"{string.Join(", ", reached.Order(StringComparer.Ordinal))}\n{output}");
    }

    [GeneratedRegex(@"^  (?<name>\w+)(?<default> \(default\))?[ ]*(?:-> (?<dependencies>.+?))?[ \r]*$", RegexOptions.Multiline)]
    private static partial Regex TargetLine();

    private readonly string _scratch = Directory.CreateTempSubdirectory("specht-documentation-target-").FullName;
}

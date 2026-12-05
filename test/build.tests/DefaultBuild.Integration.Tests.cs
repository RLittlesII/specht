using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace Specht.Build.Tests;

/// <summary>
/// The build graph the build host declares, read from its own <c>--help</c>, which lists every target with its direct
/// dependencies and marks the default one, and runs none of them: the default target reaches the compile that enforces
/// doc comments and the target that generates the API reference (0002-F1 B-005, C-1).
/// </summary>
[Trait("Tier", "Integration")]
public sealed partial class DefaultBuildIntegrationTests : IDisposable
{
    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_scratch))
        {
            Directory.Delete(_scratch, recursive: true);
        }
    }

    [Fact]
    public async Task TheDefaultTarget_WhenItsDependenciesAreFollowed_ShouldReachDocumentationEnforcementAndGeneration()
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
        var reached = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>(defaults);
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
        reached.Should().Contain("Compile", $"the default build compiles, which is where CS1591 is an error (B-005, B-001)\n{output}");
        reached.Should().Contain("ApiReference", $"the default build runs the documentation target, with no separate step (B-005, C-1)\n{output}");
    }

    [GeneratedRegex(@"^  (?<name>\w+)(?<default> \(default\))?[ ]*(?:-> (?<dependencies>.+?))?[ \r]*$", RegexOptions.Multiline)]
    private static partial Regex TargetLine();

    private readonly string _scratch = Directory.CreateTempSubdirectory("specht-default-build-").FullName;
}

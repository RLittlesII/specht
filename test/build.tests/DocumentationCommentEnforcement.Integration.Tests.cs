using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace Specht.Build.Tests;

/// <summary>
/// The properties the repository's build files give a project, read from MSBuild's result file: the public surface of the
/// engine and the tool reports <c>CS1591</c> as an error, and a project outside it keeps the warning suppressed
/// (0002-F1 B-001, C-3, A-5).
/// </summary>
[Trait("Tier", "Integration")]
public sealed class DocumentationCommentEnforcementIntegrationTests : IDisposable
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
    [ClassData(typeof(DocumentationCommentProjects))]
    public async Task AProject_WhenItsPropertiesAreEvaluated_ShouldReportCs1591AsAnErrorOnlyOnThePublicSurface(string project, bool publicSurface)
    {
        // Given
        var root = FindRepositoryRoot();
        var result = Path.Combine(_scratch, "properties.json");
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argument in new[]
                 {
                     "msbuild", Path.Combine([root, .. project.Split('/')]), "-getProperty:NoWarn", "-getProperty:TreatWarningsAsErrors",
                     "-getProperty:GenerateDocumentationFile", $"-getResultOutputFile:{result}", "-nologo",
                 })
        {
            start.ArgumentList.Add(argument);
        }

        // When
        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var stderr = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        process.ExitCode.Should().Be(0, await stdout + await stderr);
        using var document = JsonDocument.Parse(await File.ReadAllTextAsync(result, TestContext.Current.CancellationToken));
        var properties = document.RootElement.GetProperty("Properties");
        var suppressed = properties.GetProperty("NoWarn").GetString()!
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // Then
        properties.GetProperty("GenerateDocumentationFile").GetString()
            .Should().BeEquivalentTo("true", "the compiler reports CS1591 only for a project that writes its documentation file (B-001)");
        properties.GetProperty("TreatWarningsAsErrors").GetString()
            .Should().BeEquivalentTo("true", "CS1591 is reported as an error, not a warning (B-001)");
        suppressed.Contains("1591").Should().Be(
            !publicSurface,
            publicSurface
                ? $"{project} is the public surface, so an undocumented public member fails its build (B-001, A-5)"
                : $"{project} is outside the public surface, so enforcement does not reach it (C-3, A-5)");
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "specht.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not locate the repository root.");
    }

    private readonly string _scratch = Directory.CreateTempSubdirectory("specht-cs1591-").FullName;
}

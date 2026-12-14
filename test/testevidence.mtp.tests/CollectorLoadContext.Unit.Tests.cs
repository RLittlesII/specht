using System.Reflection;
using AwesomeAssertions;

namespace Specht.TestEvidence.Mtp.Tests;

/// <summary>Which assembly names the collector's load context resolves from its folder (0201-F3 B-031, B-034; decision 0011).</summary>
[Trait("Tier", "Unit")]
public sealed class CollectorLoadContextUnitTests
{
    [Theory]
    [InlineData("Specht.TestEvidence.Mtp.Collector")]
    [InlineData("Specht.Analysis")]
    [InlineData("System.Text.Json")]
    [InlineData("system.collections.immutable")]
    public void AssemblyTheFolderCarries_WhenResolved_ShouldLoadFromTheCollectorFolder(string name)
    {
        // Given
        var assembly = new AssemblyName(name + ", Version=11.0.0.0");

        // When
        var resolves = CollectorLoadContext.ResolvesFromFolder(assembly, Carried);

        // Then
        resolves.Should().BeTrue();
    }

    [Theory]
    [InlineData("Microsoft.Testing.Platform")]
    [InlineData("Microsoft.Testing.Platform.MSBuild")]
    [InlineData("System.Runtime")]
    [InlineData("Microsoft.CodeAnalysis")]
    public void PlatformOrAssemblyTheFolderLacks_WhenResolved_ShouldDeferToTheApplicationsContext(string name)
    {
        // Given
        var assembly = new AssemblyName(name);

        // When
        var resolves = CollectorLoadContext.ResolvesFromFolder(assembly, Carried);

        // Then
        resolves.Should().BeFalse();
    }

    private static readonly HashSet<string> Carried = new(
        ["Specht.TestEvidence.Mtp.Collector", "Specht.Analysis", "System.Text.Json", "System.Collections.Immutable", "Microsoft.Testing.Platform",
            "Microsoft.Testing.Platform.MSBuild"],
        StringComparer.OrdinalIgnoreCase);
}

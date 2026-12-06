using System.Formats.Tar;
using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;

namespace Specht.Build.Tests;

/// <summary>The site archive the release's <c>pages</c> job deploys (0002-F2 B-002, C-2).</summary>
[Trait("Tier", "Unit")]
public sealed class PagesArchiveUnitTests
{
    [Fact]
    public void ABuiltSite_WhenArchived_ShouldHoldEveryFileOfTheSiteUnderItsRelativeName()
    {
        // Given
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.artifacts/site/README.html"] = new("<p>readme</p>"),
            ["repo/.artifacts/site/toc.html"] = new("<p>toc</p>"),
            ["repo/.artifacts/site/api/Specht.SpechtCheck.html"] = new("<p>check</p>"),
        });
        var site = fileSystem.Path.GetFullPath("repo/.artifacts/site");
        var archive = fileSystem.Path.GetFullPath("repo/.artifacts/pages/artifact.tar");

        // When
        new PagesArchive(fileSystem).Write(site, archive);

        // Then
        var entries = new Dictionary<string, string>(StringComparer.Ordinal);
        using var reader = new TarReader(new MemoryStream(fileSystem.File.ReadAllBytes(archive)));
        while (reader.GetNextEntry() is { } entry)
        {
            using var content = new StreamReader(entry.DataStream!);
            entries.Add(entry.Name, content.ReadToEnd());
        }

        entries.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["README.html"] = "<p>readme</p>",
            ["toc.html"] = "<p>toc</p>",
            ["api/Specht.SpechtCheck.html"] = "<p>check</p>",
        });
    }

    [Fact]
    public void ABuiltSite_WhenArchivedTwice_ShouldWriteTheSameBytesInOrdinalOrderWithEveryTimeAtTheEpoch()
    {
        // Given
        var fileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            ["repo/.artifacts/site/toc.html"] = new("<p>toc</p>"),
            ["repo/.artifacts/site/api/Specht.SpechtCheck.html"] = new("<p>check</p>"),
            ["repo/.artifacts/site/README.html"] = new("<p>readme</p>"),
            ["repo/.artifacts/site/Zebra.html"] = new("<p>zebra</p>"),
        });
        var site = fileSystem.Path.GetFullPath("repo/.artifacts/site");
        var first = fileSystem.Path.GetFullPath("repo/.artifacts/pages/first.tar");
        var second = fileSystem.Path.GetFullPath("repo/.artifacts/pages/second.tar");

        // When
        new PagesArchive(fileSystem).Write(site, first);
        new PagesArchive(fileSystem).Write(site, second);

        // Then
        var entries = new List<GnuTarEntry>();
        using var reader = new TarReader(new MemoryStream(fileSystem.File.ReadAllBytes(first)));
        while (reader.GetNextEntry() is { } entry)
        {
            entries.Add(entry.Should().BeOfType<GnuTarEntry>().Subject);
        }

        fileSystem.File.ReadAllBytes(second).Should().Equal(fileSystem.File.ReadAllBytes(first));
        entries.Select(static entry => entry.Name).Should().Equal("README.html", "Zebra.html", "api/Specht.SpechtCheck.html", "toc.html");
        entries.Should().AllSatisfy(static entry =>
        {
            entry.ModificationTime.Should().Be(DateTimeOffset.UnixEpoch);
            entry.AccessTime.Should().Be(DateTimeOffset.UnixEpoch);
            entry.ChangeTime.Should().Be(DateTimeOffset.UnixEpoch);
        });
    }
}

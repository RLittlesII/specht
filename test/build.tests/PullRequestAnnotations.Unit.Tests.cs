using AwesomeAssertions;

namespace Specht.Build.Tests;

/// <summary>The annotations a pull request's own violations produce, at both rule id widths (0055-F2 B-006, C-6).</summary>
[Trait("Tier", "Unit")]
public sealed class PullRequestAnnotationsUnitTests
{
    [Theory]
    [ClassData(typeof(PullRequestAnnotationsCases))]
    public void ViolationsInAChangedAndAnUnchangedFile_WhenAnnotated_ShouldAnnotateOnlyTheChangedFileAtItsLine(string severity, string rule)
    {
        // Given
        var annotations = new PullRequestAnnotations(new HashSet<string> { "area/.spec/README.md" });
        string[] output =
        [
            $"other/.spec/README.md(7): {severity} {rule}: claim has no row [B-002]",
            $"area/.spec/README.md(12): {severity} {rule}: claim has no row [B-001]",
        ];

        // When
        var commands = annotations.From(output);

        // Then
        commands.Should().Equal($"::{severity} file=area/.spec/README.md,line=12,title={rule}::claim has no row [B-001]");
    }
}

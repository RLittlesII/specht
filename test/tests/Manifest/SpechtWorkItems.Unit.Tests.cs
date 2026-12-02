using AwesomeAssertions;
using Specht.Manifest;

namespace Specht.Tests.Manifest;

/// <summary>
/// <see cref="SpechtWorkItems.IdOf"/>, the id a work-item file name claims (<c>0101-F8</c> C-1, C-4, C-5, B-009; § 7 "The id
/// of a work item", item <c>0472</c>): read through the manifest's grammar alone, as the longest prefix it matches whole.
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtWorkItemsUnitTests
{
    [Theory]
    [ClassData(typeof(WorkItemFileNames))]
    public void AWorkItemFileName_WhenItsIdIsRead_ShouldBeTheLongestPrefixTheGrammarMatchesWholeOrNone(string grammar, string fileName, string? expected)
    {
        // Given
        var workItems = new SpechtWorkItems(["**/.issue/*.yml"], grammar, null);

        // When
        var id = workItems.IdOf(fileName);

        // Then
        id.Should().Be(expected);
    }
}

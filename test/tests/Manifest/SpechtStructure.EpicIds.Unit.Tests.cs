using AwesomeAssertions;
using Specht.Manifest;
using Specht.Tests.Shared;

namespace Specht.Tests.Manifest;

/// <summary>
/// The one expression <see cref="SpechtStructure"/> builds from the manifest's epic grammar, which an epic's id matches whole or
/// not at all (<c>0001-F19</c> B-100, A-13, § 7; <c>0101-F8</c> C-15; item <c>0501</c>).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtStructureEpicIdsUnitTests
{
    [Theory]
    [ClassData(typeof(EpicGrammars))]
    public void AnEpicGrammar_WhenItsExpressionIsTriedOnIds_ShouldMatchOnlyTheOnesItMatchesWhole(string grammar, string[] ids, string[] expected)
    {
        // Given
        var structure = EngineServices.Parser().Parse($$"""{ "schemaVersion": "0.5.1", "identifiers": { "epic": "{{grammar}}" } }""");

        // When
        var expression = structure.EpicIdExpression();

        // Then
        ids.Where(id => expression.IsMatch(id)).Should().Equal(expected);
    }
}

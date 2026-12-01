using System.Text.Json.Nodes;
using AwesomeAssertions;
using Specht.Manifest;
using Specht.Tests.Shared;

namespace Specht.Tests.Manifest;

/// <summary>
/// The constraints and open-questions roles at schema <c>0.5.0</c>, read in memory over the shipped catalog
/// (<c>0001-F5</c> B-102): each left out reads as its default, one the manifest names replaces that default alone, a pin
/// below <c>0.5.0</c> holds neither, and from <c>0.5.0</c> a role whose title <c>sections</c> does not list is rejected
/// naming the role (B-015).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class SpechtManifestParserSectionRolesUnitTests
{
    [Theory]
    [ClassData(typeof(SectionRoleDefaults))]
    public void ASectionRoleLeftOut_WhenParsedAtSchema050_ShouldReadAsItsDefault(string role, string title)
    {
        // Given
        var parser = EngineServices.Parser();
        var manifest = new JsonObject { ["schemaVersion"] = "0.5.0", ["roles"] = new JsonObject { ["claims"] = "3. Acceptance Criteria" } };

        // When
        var structure = parser.Parse(manifest.ToJsonString());

        // Then
        structure.Roles.Should().ContainKey(role).WhoseValue.Should().Be(title);
    }

    [Fact]
    public void ASectionRoleTheManifestNames_WhenParsedAtSchema050_ShouldReplaceThatDefaultAlone()
    {
        // Given
        var parser = EngineServices.Parser();
        var sections = parser.Parse(new JsonObject { ["schemaVersion"] = "0.5.0" }.ToJsonString()).Sections;
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["sections"] = new JsonArray(sections.Select(static title => (JsonNode?) (title == "4. Constraints" ? "4. Limits" : title)).ToArray()),
            ["roles"] = new JsonObject { ["constraints"] = "4. Limits" },
        };

        // When
        var structure = parser.Parse(manifest.ToJsonString());

        // Then
        structure.Roles["constraints"].Should().Be("4. Limits");
        structure.Roles["openQuestions"].Should().Be("11. Open Questions");
        structure.Roles["claims"].Should().Be("3. Acceptance Criteria");
        structure.Roles["matrix"].Should().Be("9. Traceability Matrix");
        structure.Roles["signOff"].Should().Be("12. Sign-off");
    }

    [Theory]
    [ClassData(typeof(PinsBeforeSectionRoles))]
    public void APinBelowZeroFiveZeroNamingNoSectionRole_WhenParsed_ShouldHoldNeitherTheConstraintsNorTheOpenQuestionsRole(string pin)
    {
        // Given
        var parser = EngineServices.Parser();
        var manifest = new JsonObject { ["schemaVersion"] = pin };

        // When
        var structure = parser.Parse(manifest.ToJsonString());

        // Then
        structure.Roles.Should().NotContainKey("constraints").And.NotContainKey("openQuestions");
    }

    [Theory]
    [ClassData(typeof(SectionRoleDefaults))]
    public void ASectionRoleWhoseTitleTheSectionsDoNotList_WhenParsedAtSchema050_ShouldBeRejectedNamingTheRole(string role, string title)
    {
        // Given
        var parser = EngineServices.Parser();
        var sections = parser.Parse(new JsonObject { ["schemaVersion"] = "0.5.0" }.ToJsonString()).Sections;
        var manifest = new JsonObject
        {
            ["schemaVersion"] = "0.5.0",
            ["sections"] = new JsonArray(sections.Select(entry => (JsonNode?) (entry == title ? "Renamed" : entry)).ToArray()),
        };

        // When
        var parse = () => parser.Parse(manifest.ToJsonString());

        // Then
        parse.Should().ThrowExactly<SpechtManifestException>().Which.Message.Should().Contain($"'{role}'").And.Contain(title);
    }
}

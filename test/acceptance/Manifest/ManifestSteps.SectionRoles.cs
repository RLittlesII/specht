using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Manifest;

/// <summary>
/// The constraints and open-questions roles at schema 0.5.0 (0001-F5 B-102; item 0465). Both are taken out of the
/// default manifest's <c>roles</c> in memory, and "the manifest is loaded" parses it with the engine's parser.
/// </summary>
public sealed partial class ManifestSteps
{
    [Given("the manifest names no constraints role and no open-questions role")]
    public void GivenTheManifestNamesNoConstraintsRoleAndNoOpenQuestionsRole()
    {
        Named("roles").Remove("constraints");
        Named("roles").Remove("openQuestions");
    }

    [Then("the constraints role is {string}")]
    public void ThenTheConstraintsRoleIs(string title) => Structure.Roles.Should().ContainKey("constraints").WhoseValue.Should().Be(title);

    [Then("the open-questions role is {string}")]
    public void ThenTheOpenQuestionsRoleIs(string title) => Structure.Roles.Should().ContainKey("openQuestions").WhoseValue.Should().Be(title);
}

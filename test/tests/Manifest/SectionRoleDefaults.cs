namespace Specht.Tests.Manifest;

/// <summary>
/// The two section roles schema <c>0.5.0</c> adds and the title each one left out reads as (<c>0001-F5</c> B-102):
/// <c>constraints</c> as <c>4. Constraints</c> and <c>openQuestions</c> as <c>11. Open Questions</c>.
/// </summary>
public sealed class SectionRoleDefaults : TheoryData<string, string>
{
    /// <summary>Initializes the constraints and open-questions rows.</summary>
    public SectionRoleDefaults()
    {
        Add("constraints", "4. Constraints");
        Add("openQuestions", "11. Open Questions");
    }
}

namespace Specht.Model;

/// <summary>The Gherkin element a claim tag declares a claim on.</summary>
/// <implements epic="0201" feature="F7" claim="B-008" />
public enum GherkinClaimElement
{
    /// <summary>A tag on the <c>Feature:</c> line, which declares a claim on every scenario of the file.</summary>
    Feature,

    /// <summary>A tag on a <c>Rule:</c> line, which declares a claim on every scenario of that rule.</summary>
    Rule,

    /// <summary>A tag on a <c>Scenario:</c> line, which declares a claim on that one scenario.</summary>
    Scenario,

    /// <summary>A tag on a <c>Scenario Outline:</c> line, which declares a claim on every case of its examples.</summary>
    ScenarioOutline,
}

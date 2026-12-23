using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;
using Specht.Tests.Shared;

namespace Specht.Acceptance.Identifiers;

/// <summary>
/// Steps for the sequence strategy's entry into schema <c>0.5.1</c> (<c>0001-F19</c> B-093 to B-095, item <c>0498</c>). A type is
/// opted in under the top-level <c>mint</c> key below schema <c>0.4.0</c> and in its <c>ids</c> record from it, where a
/// top-level <c>mint</c> is B-075's refusal. The sequence entry holds a start of 1 and a width of 4. Where it holds an
/// encoding or a number of attempts too, the check accepts the manifest (A-15), so an invalid-manifest exit is the
/// request's refusal and not the pin's.
/// </summary>
public sealed partial class IdGenerationSteps
{
    [Given("^it opts ADR numbers in to the sequence strategy$")]
    public void GivenItOptsAdrNumbersInToTheSequenceStrategy()
    {
        if (ReadsIds())
        {
            Record("adr", static record => record["mint"] = SequenceEntry());
        }
        else
        {
            OptIn("adr", SequenceEntry().ToJsonString(), "^[0-9]{4}$");
        }
    }

    [Given("^it opts ADR numbers in to the sequence strategy with (the encoding \"none\"|a number of attempts of 8)$")]
    public void GivenItOptsAdrNumbersInToTheSequenceStrategyWith(string setting)
    {
        var entry = SequenceEntry();
        if (setting.StartsWith("the encoding", StringComparison.Ordinal))
        {
            entry["encoding"] = "none";
        }
        else
        {
            entry["attempts"] = 8;
        }

        Record("adr", record => record["mint"] = entry);

        var check = () => EngineServices.Parser().Parse(ReadManifest().ToJsonString());
        check.Should().NotThrow("the check accepts the manifest the request is refused under");
    }

    [Given("^it opts lesson numbers in to Nano ID$")]
    public void GivenItOptsLessonNumbersInToNanoId()
    {
        if (ReadsIds())
        {
            GivenTheManifestOptsATypeInToNanoId("lesson numbers");
        }
        else
        {
            GivenAManifestThatOptsATypeInToNanoId("lesson numbers");
        }
    }

    private static JsonObject SequenceEntry() =>
        new() { ["strategy"] = "sequence", ["sequence"] = new JsonObject { ["start"] = 1, ["width"] = 4 } };

    private bool ReadsIds() => Version.Parse(ReadManifest()["schemaVersion"]!.GetValue<string>()) >= IdsVersion;
}

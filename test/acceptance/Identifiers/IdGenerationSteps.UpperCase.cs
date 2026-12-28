using System.Globalization;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Reqnroll;

namespace Specht.Acceptance.Identifiers;

/// <summary>
/// Steps for the encoding <c>base32-upper</c> (<c>0001-F19</c> B-104 to B-108, item <c>0511</c>). A type is opted in under the
/// top-level <c>mint</c> key below schema <c>0.4.0</c>, with a grammar that admits either letter case, and in its <c>ids</c>
/// record from it. A Snowflake entry names its datacenter, worker and sequence start, so the number is known, unless the
/// scenario says the opt-in is all the record holds.
/// </summary>
/// <remarks>
/// A scenario that states the time, or says one number is drawn for two types, runs its requests in process, as for item
/// <c>0419</c>; every other launches the built tool. Where a request is refused, its Given asserts that the check accepts the
/// manifest (A-15) and holds the text the reason on standard error names, so the refusal seen is the one the scenario is about:
/// the encoding's setting below <c>0.5.1</c> (B-107), the encoding itself for a Nano ID (B-106), and the shipped record's
/// <c>id</c> (B-108).
/// </remarks>
public sealed partial class IdGenerationSteps
{
    [Given("^it opts (ADR numbers|lesson numbers) in to Snowflake with the encoding \"([^\"]*)\"$")]
    public void GivenItOptsATypeInToSnowflakeWithTheEncoding(string type, string encoding)
    {
        var name = TypeOf(type);
        var entry = new JsonObject { ["strategy"] = "snowflake", ["snowflake"] = EveryField(), ["encoding"] = encoding };
        if (ReadsIds())
        {
            Record(name, record => record["mint"] = entry);
        }
        else
        {
            OptIn(name, entry.ToJsonString(), "^[0-9A-Za-z]{13}$");
        }

        if (encoding == UpperCase && Version.Parse(ReadManifest()["schemaVersion"]!.GetValue<string>()) < new Version(0, 5, 1))
        {
            RefusedFor(ReadsIds() ? $"ids.{name}.mint.encoding" : $"mint.{name}.encoding");
        }
    }

    [Given("^it opts ADR numbers in to Snowflake with the encoding \"([^\"]*)\" and an epoch of (\\d{4}-\\d{2}-\\d{2})$")]
    public void GivenItOptsAdrNumbersInToSnowflakeWithTheEncodingAndAnEpochOf(string encoding, string epoch)
    {
        GivenItOptsATypeInToSnowflakeWithTheEncoding("ADR numbers", encoding);
        Record("adr", record => record["mint"]!["snowflake"]!["epoch"] = epoch);
    }

    [Given("^its ADR record admits 13 characters of upper-case base32$")]
    public void GivenItsAdrRecordAdmits13CharactersOfUpperCaseBase32() =>
        Record("adr", static record => record["id"] = $"[{Base32.ToUpperInvariant()}]{{13}}");

    [Given("^the same Snowflake number is drawn for both$")]
    public void GivenTheSameSnowflakeNumberIsDrawnForBoth() => Fixed.Readings = [Noon("2026-11-07")];

    [Given("^the time is (one second after midnight|midnight) on (\\d{4}-\\d{2}-\\d{2}), universal time$")]
    public void GivenTheTimeIsMidnightOrOneSecondAfterItOn(string time, string date) =>
        Fixed.Readings = [Midnight(date).AddSeconds(time == "midnight" ? 0 : 1)];

    [Given("^it opts ADR numbers in to Nano ID with the encoding \"([^\"]*)\"$")]
    public void GivenItOptsAdrNumbersInToNanoIdWithTheEncoding(string encoding)
    {
        GivenTheManifestOptsATypeInToNanoId("ADR numbers");
        Record("adr", record => record["mint"]!["encoding"] = encoding);
        RefusedFor($"'{encoding}'");
    }

    [Given("^its only record for " + Kind + " opts it in to Snowflake with the encoding \"([^\"]*)\"$")]
    public void GivenItsOnlyRecordForATypeOptsItInToSnowflakeWithTheEncoding(string type, string encoding)
    {
        GivenItsOnlyRecordForATypeOptsItInWithNoSizeOrEncoding(type, "Snowflake");
        Record(TypeOf(type), record => record["mint"]!["encoding"] = encoding);
        RefusedFor($"ids.{TypeOf(type)}.id");
    }

    [Then("^the minted number after its prefix, read as upper-case base32, is the Snowflake number$")]
    public void ThenTheMintedNumberAfterItsPrefixReadAsUpperCaseBase32IsTheSnowflakeNumber()
    {
        AfterPrefix(LastRequest).Should().MatchRegex($"^[{Base32.ToUpperInvariant()}]+$", LastRequest.Run.Stderr);
        ShouldHoldTheEntrysFields();
    }

    [Then("^the two minted numbers after their prefixes differ in letter case alone$")]
    public void ThenTheTwoMintedNumbersAfterTheirPrefixesDifferInLetterCaseAlone()
    {
        var upper = AfterPrefix(("adr", _requests["adr"]));
        var lower = AfterPrefix(("lesson", _requests["lesson"]));

        upper.Should().NotBeEmpty(_requests["adr"].Stderr).And.NotBe(lower);
        upper.Should().BeEquivalentTo(lower, _requests["lesson"].Stderr);
    }

    [Then("^the minted number after its prefix is the Snowflake number's base32 digits with 0 ahead of them up to 13 characters$")]
    public void ThenTheMintedNumberAfterItsPrefixIsTheSnowflakeNumbersBase32DigitsWithZeroAheadOfThem()
    {
        var snowflake = Entry("adr")["snowflake"]!;
        var milliseconds = (long) (Fixed.Readings[0] - Midnight(snowflake["epoch"]!.GetValue<string>())).TotalMilliseconds;
        var number = (milliseconds << 22)
            | (snowflake["datacenter"]!.GetValue<long>() << 17)
            | (snowflake["worker"]!.GetValue<long>() << 12)
            | snowflake["sequenceStart"]!.GetValue<long>();
        var digits = string.Empty;
        for (; number > 0; number >>= 5)
        {
            digits = char.ToUpper(Base32[(int) (number & 31)], CultureInfo.InvariantCulture) + digits;
        }

        AfterPrefix(LastRequest).Should().Be(digits.PadLeft(13, '0'), LastRequest.Run.Stderr);
    }

    private const string UpperCase = "base32-upper";
}

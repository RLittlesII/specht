using System.Text.Json.Nodes;
using Specht.Discovery;
using Specht.Manifest;
using Specht.Model;

namespace Specht.Identifiers;

/// <summary>
/// Mints one id for a type from that type's own settings, its <c>mint</c> entry below schema 0.4.0 and its <c>ids</c> record's
/// <c>mint</c> from it (<c>0001-F19</c> C-12, C-21), through the strategy the settings name, inside the formatting decorator,
/// the validation decorator and the collision guard (C-4). It reads the manifest it is handed, the names the tree holds and the
/// clock, and writes nothing but the numbers the sequence strategy reserves in the clone (C-1, C-11, C-22).
/// </summary>
/// <param name="random">The random source every strategy it builds draws from.</param>
/// <param name="held">Where the guard reads the ids each type already holds in the tree.</param>
/// <param name="clock">The clock the Snowflake strategy reads.</param>
/// <param name="sequences">Where the sequence strategy keeps the numbers the clone has reserved.</param>
/// <implements epic="0001" feature="F19" claim="B-008" />
/// <implements epic="0001" feature="F19" claim="B-034" />
public sealed class Minter(IRandomSource random, HeldIds held, IClock clock, SequenceStateStore sequences)
{
    /// <summary>
    /// Mints one id for <paramref name="type"/>: below schema 0.4.0 from the manifest's <c>mint</c> and <c>identifiers</c>
    /// members, and from it from the type's <c>ids</c> record, whose <c>mint</c> names the settings and whose head and grammar the
    /// id takes for the claim prefix the Feature declares (A-9, C-19, C-21).
    /// </summary>
    /// <param name="manifest">The manifest: its structure, and the effective document the settings are read from.</param>
    /// <param name="type">The id type.</param>
    /// <param name="root">The repository root the guard reads held ids under.</param>
    /// <param name="feature">The folder, relative to the root, of the Feature a per-Feature id is minted for, or nothing.</param>
    /// <returns>The id.</returns>
    /// <exception cref="IdRefusedException">
    /// The settings mint no id (an <see cref="IdNotOptedInException"/> where the type is not opted in), the request names no
    /// Feature (an <see cref="IdFeatureNotNamedException"/>), a folder that holds none (an
    /// <see cref="IdFeatureNotFoundException"/>) or a Feature for an <c>item</c>, a <c>feature</c> or an <c>epic</c> (an
    /// <see cref="IdFeatureRefusedException"/>), a candidate is refused, or the tree holds every candidate the guard draws.
    /// </exception>
    /// <implements epic="0001" feature="F19" claim="B-001" />
    /// <implements epic="0001" feature="F19" claim="B-002" />
    /// <implements epic="0001" feature="F19" claim="B-007" />
    /// <implements epic="0001" feature="F19" claim="B-008" />
    /// <implements epic="0001" feature="F19" claim="B-009" />
    /// <implements epic="0001" feature="F19" claim="B-010" />
    /// <implements epic="0001" feature="F19" claim="B-011" />
    /// <implements epic="0001" feature="F19" claim="B-012" />
    /// <implements epic="0001" feature="F19" claim="B-018" />
    /// <implements epic="0001" feature="F19" claim="B-029" />
    /// <implements epic="0001" feature="F19" claim="B-033" />
    /// <implements epic="0001" feature="F19" claim="B-034" />
    /// <implements epic="0001" feature="F19" claim="B-035" />
    /// <implements epic="0001" feature="F19" claim="B-036" />
    /// <implements epic="0001" feature="F19" claim="B-037" />
    /// <implements epic="0001" feature="F19" claim="B-038" />
    /// <implements epic="0001" feature="F19" claim="B-039" />
    /// <implements epic="0001" feature="F19" claim="B-040" />
    /// <implements epic="0001" feature="F19" claim="B-041" />
    /// <implements epic="0001" feature="F19" claim="B-042" />
    /// <implements epic="0001" feature="F19" claim="B-043" />
    /// <implements epic="0001" feature="F19" claim="B-047" />
    /// <implements epic="0001" feature="F19" claim="B-048" />
    /// <implements epic="0001" feature="F19" claim="B-053" />
    /// <implements epic="0001" feature="F19" claim="B-054" />
    /// <implements epic="0001" feature="F19" claim="B-055" />
    /// <implements epic="0001" feature="F19" claim="B-056" />
    /// <implements epic="0001" feature="F19" claim="B-057" />
    /// <implements epic="0001" feature="F19" claim="B-058" />
    /// <implements epic="0001" feature="F19" claim="B-059" />
    /// <implements epic="0001" feature="F19" claim="B-060" />
    /// <implements epic="0001" feature="F19" claim="B-061" />
    /// <implements epic="0001" feature="F19" claim="B-063" />
    /// <implements epic="0001" feature="F19" claim="B-065" />
    /// <implements epic="0001" feature="F19" claim="B-066" />
    /// <implements epic="0001" feature="F19" claim="B-067" />
    /// <implements epic="0001" feature="F19" claim="B-068" />
    /// <implements epic="0001" feature="F19" claim="B-070" />
    /// <implements epic="0001" feature="F19" claim="B-071" />
    /// <implements epic="0001" feature="F19" claim="B-072" />
    /// <implements epic="0001" feature="F19" claim="B-073" />
    /// <implements epic="0001" feature="F19" claim="B-074" />
    /// <implements epic="0001" feature="F19" claim="B-075" />
    /// <implements epic="0001" feature="F19" claim="B-076" />
    /// <implements epic="0001" feature="F19" claim="B-077" />
    /// <implements epic="0001" feature="F19" claim="B-078" />
    /// <implements epic="0001" feature="F19" claim="B-079" />
    /// <implements epic="0001" feature="F19" claim="B-080" />
    /// <implements epic="0001" feature="F19" claim="B-093" />
    /// <implements epic="0001" feature="F19" claim="B-094" />
    /// <implements epic="0001" feature="F19" claim="B-100" />
    /// <implements epic="0001" feature="F19" claim="B-101" />
    /// <implements epic="0001" feature="F19" claim="B-104" />
    /// <implements epic="0001" feature="F19" claim="B-105" />
    /// <implements epic="0001" feature="F19" claim="B-106" />
    /// <implements epic="0001" feature="F19" claim="B-107" />
    /// <implements epic="0001" feature="F19" claim="B-108" />
    /// <implements epic="0001" feature="F19" claim="B-109" />
    /// <implements epic="0001" feature="F19" claim="B-110" />
    /// <implements epic="0001" feature="F19" claim="B-111" />
    /// <implements epic="0001" feature="F19" claim="B-112" />
    /// <implements epic="0001" feature="F19" claim="B-113" />
    /// <implements epic="0001" feature="F19" claim="B-114" />
    /// <implements epic="0001" feature="F19" claim="B-115" />
    /// <implements epic="0001" feature="F19" claim="B-116" />
    /// <implements epic="0001" feature="F19" claim="B-117" />
    /// <implements epic="0001" feature="F19" claim="B-118" />
    /// <implements epic="0001" feature="F19" claim="B-119" />
    /// <implements epic="0001" feature="F19" claim="B-120" />
    /// <implements epic="0001" feature="F19" claim="B-121" />
    /// <implements epic="0001" feature="F19" claim="B-122" />
    /// <implements epic="0001" feature="F19" claim="B-128" />
    /// <implements epic="0001" feature="F19" claim="B-129" />
    /// <implements epic="0001" feature="F19" claim="B-130" />
    /// <implements epic="0001" feature="F19" claim="B-131" />
    /// <implements epic="0001" feature="F19" claim="B-132" />
    /// <implements epic="0001" feature="F19" claim="B-133" />
    /// <implements epic="0001" feature="F19" claim="B-134" />
    /// <implements epic="0001" feature="F19" claim="B-135" />
    public string Mint(SpechtManifestDocument manifest, string type, string root, string? feature)
    {
        CheckSequence(manifest);
        CheckEncoding(manifest);
        return manifest.Structure.Ids is { } records
            ? MintFromRecord(manifest.Structure, records, manifest.Document, type, root, feature)
            : MintBelowIds(manifest.Document, type, root, manifest.Structure.Discovery, feature);
    }

    /// <summary>
    /// Refuses a manifest any of whose entries names the sequence strategy under a pin below schema 0.5.1 (B-094, C-26), or
    /// beside an <c>encoding</c> or an <c>attempts</c> from it (B-093, C-21), or in a <c>feature</c> record (B-113), whatever type
    /// is requested (A-15).
    /// </summary>
    /// <param name="manifest">The manifest whose pin and entries are read.</param>
    /// <exception cref="IdRefusedException">An entry is refused; the message names it.</exception>
    /// <implements epic="0001" feature="F19" claim="B-093" />
    /// <implements epic="0001" feature="F19" claim="B-094" />
    /// <implements epic="0001" feature="F19" claim="B-113" />
    private static void CheckSequence(SpechtManifestDocument manifest)
    {
        var records = manifest.Structure.Ids is not null;
        var accepted = manifest.Structure.SchemaVersion.CompareTo(SpechtManifestParser.SequenceVersion) >= 0;
        var settings = manifest.Document[records ? "ids" : "mint"] as JsonObject;
        foreach (var type in records ? RecordTypes : Types)
        {
            var entry = records ? MintOf(settings, type) : settings?[type] as JsonObject;
            if (StrategyOf(entry) != "sequence")
            {
                continue;
            }

            var key = records ? $"ids.{type}.mint" : $"mint.{type}";
            if (!accepted)
            {
                throw new IdRefusedException(
                    $"'{key}' names the strategy 'sequence', which schema {SpechtManifestParser.SequenceVersion} is the first to accept.");
            }

            if (new[] { "encoding", "attempts" }.FirstOrDefault(entry!.ContainsKey) is { } member)
            {
                throw new IdRefusedException($"'{key}.{member}' is set, and the strategy 'sequence' takes no '{member}'.");
            }

            if (type == IdTypes.Feature)
            {
                throw new IdRefusedException($"'{key}' names the strategy 'sequence', and no 'feature' id is minted with it.");
            }
        }
    }

    /// <summary>
    /// Refuses a manifest pinned below schema 0.5.1 any of whose entries names the encoding <c>base32-upper</c> (B-107, C-28),
    /// whatever strategy the entry names, or none, and whatever type is requested (A-15).
    /// </summary>
    /// <param name="manifest">The manifest whose pin and entries are read.</param>
    /// <exception cref="IdRefusedException">An entry is refused; the message names its encoding.</exception>
    /// <implements epic="0001" feature="F19" claim="B-107" />
    private static void CheckEncoding(SpechtManifestDocument manifest)
    {
        if (manifest.Structure.SchemaVersion.CompareTo(SpechtManifestParser.SequenceVersion) >= 0)
        {
            return;
        }

        var records = manifest.Structure.Ids is not null;
        var settings = manifest.Document[records ? "ids" : "mint"] as JsonObject;
        foreach (var type in Types.Concat(NotMinted))
        {
            var entry = records ? MintOf(settings, type) : settings?[type] as JsonObject;
            if (entry?["encoding"] is JsonValue value && value.TryGetValue<string>(out var encoding) && encoding == "base32-upper")
            {
                throw new IdRefusedException(
                    $"'{(records ? $"ids.{type}.mint" : $"mint.{type}")}.encoding' is 'base32-upper', "
                    + $"which schema {SpechtManifestParser.SequenceVersion} is the first to accept.");
            }
        }
    }

    /// <summary>
    /// Refuses a manifest whose <c>item</c> record names a strategy other than <c>sequence</c> (B-128), or names it with no
    /// work-item files declared (B-130), whatever type is requested (A-15). A record that names no strategy opts nothing in.
    /// </summary>
    /// <param name="structure">The manifest's structure, whose work-item files are read.</param>
    /// <param name="ids">The document's <c>ids</c> member.</param>
    /// <exception cref="IdRefusedException">The record is refused; the message names the setting.</exception>
    /// <implements epic="0001" feature="F19" claim="B-128" />
    /// <implements epic="0001" feature="F19" claim="B-130" />
    private static void CheckItem(SpechtStructure structure, JsonObject ids)
    {
        if (StrategyOf(MintOf(ids, IdTypes.Item)) is not { } name)
        {
            return;
        }

        if (name != "sequence")
        {
            throw new IdRefusedException($"'ids.item.mint.strategy' names '{name}', and an 'item' id is minted with 'sequence' alone.");
        }

        if (structure.WorkItems is null)
        {
            throw new IdRefusedException("'ids.item.mint' opts 'item' in, and the manifest declares no 'workItemFiles' to number above.");
        }
    }

    /// <summary>
    /// Refuses a manifest whose <c>epic</c> record names a strategy with no epic grammar declared (B-114), whatever type is
    /// requested (A-15). A record that names no strategy opts nothing in.
    /// </summary>
    /// <param name="structure">The manifest's structure, which holds whether it declares an epic grammar.</param>
    /// <param name="ids">The document's <c>ids</c> member.</param>
    /// <exception cref="IdRefusedException">The record is refused; the message names the grammar.</exception>
    /// <implements epic="0001" feature="F19" claim="B-114" />
    private static void CheckEpic(SpechtStructure structure, JsonObject ids)
    {
        if (StrategyOf(MintOf(ids, IdTypes.Epic)) is not null && !structure.DeclaresEpicGrammar)
        {
            throw new IdRefusedException("'ids.epic.mint' opts 'epic' in, and the manifest declares no 'identifiers.epic' for its ids to match.");
        }
    }

    /// <summary>
    /// The record an opted-in type's ids are written by: one of the seven effective records, or for <c>item</c>, which has no
    /// shipped record, the one the document holds. A <c>feature</c> or an <c>epic</c> takes the document's <c>plain</c> and, as
    /// its record holds no <c>id</c>, its <c>identifiers</c> member, which matches the whole id (<c>0001-F19</c> C-29).
    /// </summary>
    /// <implements epic="0001" feature="F19" claim="B-100" />
    /// <implements epic="0001" feature="F19" claim="B-109" />
    /// <implements epic="0001" feature="F19" claim="B-110" />
    private static SpechtIdRecord RecordOf(
        SpechtStructure structure, IReadOnlyDictionary<string, SpechtIdRecord> records, JsonObject ids, string type) => type switch
        {
            IdTypes.Item => new SpechtIdRecord(ids[type]!["plain"]!.GetValue<string>(), null, ids[type]!["id"]!.GetValue<string>()),
            IdTypes.Feature or IdTypes.Epic => new SpechtIdRecord(ids[type]!["plain"]!.GetValue<string>(), null, structure.Identifiers[type]),
            _ => records[type],
        };

    /// <summary>
    /// The grammar a candidate is validated by and the setting a refusal names: for a <c>feature</c> or an <c>epic</c> its
    /// <c>identifiers</c> member over the whole id (C-29), and for any other type its record's head and <c>id</c>.
    /// </summary>
    /// <implements epic="0001" feature="F19" claim="B-068" />
    /// <implements epic="0001" feature="F19" claim="B-110" />
    private static (string Grammar, string Source) GrammarOf(SpechtIdRecord record, string type, string? prefix) =>
        type is IdTypes.Feature or IdTypes.Epic
            ? ($"^(?:{record.Id})$", $"identifiers.{type}")
            : (record.Grammar(prefix), $"ids.{type}.id");

    /// <summary>
    /// The head of a type's record in the document's <c>ids</c> member, whether or not it opts the type in; empty where there is
    /// no record, which an <c>item</c> may lack (A-13).
    /// </summary>
    /// <implements epic="0001" feature="F19" claim="B-119" />
    /// <implements epic="0001" feature="F19" claim="B-120" />
    private static string HeadOf(JsonObject ids, string type) =>
        (ids[type]?["plain"]?.GetValue<string>() ?? SpechtIdRecord.IdPlaceholder)[..^SpechtIdRecord.IdPlaceholder.Length];

    /// <summary>The strategy a <c>mint</c> member names: its <c>strategy</c> when the member is an object and that is a string.</summary>
    /// <param name="member">The member's value.</param>
    /// <returns>The strategy name, or <see langword="null"/> when the member names none.</returns>
    /// <implements epic="0001" feature="F19" claim="B-043" />
    /// <implements epic="0001" feature="F19" claim="B-047" />
    private static string? StrategyOf(JsonNode? member) =>
        member is JsonObject entry && entry["strategy"] is JsonValue value && value.TryGetValue<string>(out var name) ? name : null;

    /// <summary>A record's <c>mint</c> member, when the record and the member are objects.</summary>
    /// <implements epic="0001" feature="F19" claim="B-075" />
    private static JsonObject? MintOf(JsonObject? ids, string type) =>
        ids?[type] is JsonObject record && record["mint"] is JsonObject entry ? entry : null;

    /// <summary>
    /// The head a candidate must not start with (B-076, B-077): the scenario head for a claim, and the claim head for a scenario,
    /// where that head is the longer; nothing otherwise.
    /// </summary>
    /// <implements epic="0001" feature="F19" claim="B-076" />
    /// <implements epic="0001" feature="F19" claim="B-077" />
    private static string? Reserved(string type, SpechtClaimGrammar heads) => type switch
    {
        "claim" when heads.LongerScenarioHead => heads.ScenarioHead,
        "scenario" when heads.Head is { } head && heads.ScenarioHead is { } scenario && head.Length > scenario.Length => head,
        _ => null,
    };

    /// <summary>
    /// Builds the strategy <c>mint[type]</c> names from that entry alone and draws one id from it, once every one of C-13's
    /// types <c>mint</c> opts in has a grammar in <c>identifiers</c>. A member opts its type in when it is one of C-13's types
    /// and an object whose <c>strategy</c> is a string; a member of any other name opts nothing in, whatever <c>identifiers</c>
    /// holds for it (B-079, B-080). The formatting decorator starts each candidate with the entry's prefix, the validation
    /// decorator refuses one the type's <c>identifiers</c> grammar does not match, and the guard draws again while the tree under
    /// <paramref name="root"/> holds the formatted candidate.
    /// </summary>
    /// <param name="manifest">The manifest document, its <c>identifiers</c> filled with the pin's defaults.</param>
    /// <param name="type">The id type, a member of <c>mint</c>.</param>
    /// <param name="root">The repository root the guard reads held ids under.</param>
    /// <param name="discovery">The manifest's discovery inputs, under which the guard lists the places it reads.</param>
    /// <param name="feature">The folder, relative to the root, of the Feature a per-Feature id is minted for, or nothing.</param>
    /// <returns>The id.</returns>
    /// <exception cref="IdRefusedException">
    /// One of C-13's types <c>mint</c> opts in has no grammar, <c>mint</c> opts in <c>epic</c>, <c>feature</c> or
    /// <c>task</c>, the type is none of C-13's types, is not opted in or its entry names no strategy (an
    /// <see cref="IdNotOptedInException"/>), its entry names a strategy other than <c>nanoid</c> or <c>snowflake</c>, the
    /// type is per-Feature and the request names no Feature (an <see cref="IdFeatureNotNamedException"/>) or a folder that
    /// holds none (an <see cref="IdFeatureNotFoundException"/>), the strategy refuses its settings or its clock reads earlier
    /// at a later draw, formatting refuses its <c>prefix</c> or
    /// <c>encoding</c>, the type's <c>identifiers</c> grammar does not match a candidate drawn, the guard refuses its
    /// <c>attempts</c>, or the tree holds every candidate the guard draws.
    /// </exception>
    /// <implements epic="0001" feature="F19" claim="B-001" />
    /// <implements epic="0001" feature="F19" claim="B-002" />
    /// <implements epic="0001" feature="F19" claim="B-007" />
    /// <implements epic="0001" feature="F19" claim="B-008" />
    /// <implements epic="0001" feature="F19" claim="B-009" />
    /// <implements epic="0001" feature="F19" claim="B-010" />
    /// <implements epic="0001" feature="F19" claim="B-011" />
    /// <implements epic="0001" feature="F19" claim="B-012" />
    /// <implements epic="0001" feature="F19" claim="B-018" />
    /// <implements epic="0001" feature="F19" claim="B-029" />
    /// <implements epic="0001" feature="F19" claim="B-033" />
    /// <implements epic="0001" feature="F19" claim="B-034" />
    /// <implements epic="0001" feature="F19" claim="B-035" />
    /// <implements epic="0001" feature="F19" claim="B-036" />
    /// <implements epic="0001" feature="F19" claim="B-037" />
    /// <implements epic="0001" feature="F19" claim="B-038" />
    /// <implements epic="0001" feature="F19" claim="B-039" />
    /// <implements epic="0001" feature="F19" claim="B-040" />
    /// <implements epic="0001" feature="F19" claim="B-041" />
    /// <implements epic="0001" feature="F19" claim="B-042" />
    /// <implements epic="0001" feature="F19" claim="B-043" />
    /// <implements epic="0001" feature="F19" claim="B-047" />
    /// <implements epic="0001" feature="F19" claim="B-048" />
    /// <implements epic="0001" feature="F19" claim="B-053" />
    /// <implements epic="0001" feature="F19" claim="B-054" />
    /// <implements epic="0001" feature="F19" claim="B-055" />
    /// <implements epic="0001" feature="F19" claim="B-056" />
    /// <implements epic="0001" feature="F19" claim="B-057" />
    /// <implements epic="0001" feature="F19" claim="B-058" />
    /// <implements epic="0001" feature="F19" claim="B-059" />
    /// <implements epic="0001" feature="F19" claim="B-060" />
    /// <implements epic="0001" feature="F19" claim="B-061" />
    /// <implements epic="0001" feature="F19" claim="B-079" />
    /// <implements epic="0001" feature="F19" claim="B-080" />
    private string MintBelowIds(JsonObject manifest, string type, string root, SpechtDiscoveryInputs discovery, string? feature)
    {
        var mint = manifest["mint"] as JsonObject;
        var grammars = manifest["identifiers"] as JsonObject;
        foreach (var opted in Types)
        {
            if (StrategyOf(mint?[opted]) is not null && grammars?[opted] is null)
            {
                throw new IdRefusedException($"'mint.{opted}' opts '{opted}' in, and 'identifiers' holds no grammar for it.");
            }
        }

        foreach (var refused in NotMinted)
        {
            if (StrategyOf(mint?[refused]) is not null)
            {
                throw new IdRefusedException($"'mint.{refused}' opts '{refused}' in, and no '{refused}' id is minted under the pinned schema version.");
            }
        }

        if (!Types.Contains(type) || mint?[type] is not JsonObject entry)
        {
            throw new IdNotOptedInException($"The type '{type}' is not opted in under 'mint'.");
        }

        var key = $"mint.{type}";
        var name = StrategyOf(entry) ?? throw new IdNotOptedInException($"'{key}' names no strategy, so '{type}' is not opted in.");
        var location = FeatureOf(type, root, discovery, feature);
        var strategy = StrategyNamed(name, entry, type, key);
        var formatted = new FormattingDecorator(strategy, entry["prefix"], entry["encoding"], name, type, key);
        var validated = new ValidationDecorator(
            formatted, grammars?[type]?.GetValue<string>(), $"identifiers.{type}", type, null, StringComparison.Ordinal);
        return new CollisionGuardDecorator(validated, entry["attempts"], type, held.Of(type, root, discovery, location), key).Next();
    }

    /// <summary>
    /// Mints from the type's <c>ids</c> record once no record's <c>mint</c> names a <c>prefix</c> (B-075): the strategy its
    /// <c>mint</c> names, its head for the Feature's claim prefix ahead of each draw, its grammar and the other type's longer
    /// head as validation, and the guard over the headed candidate (B-063, B-065 to B-068, B-070 to B-077), which for a
    /// <c>claim</c> also holds the claims the check builds from the Feature's claim file sets (B-078). A <c>feature</c> or an
    /// <c>epic</c> is matched whole, its head included, by its <c>identifiers</c> grammar (B-110). A repository-wide type under
    /// the sequence strategy is numbered in <see cref="MintInSequence"/>, and a per-Feature one is refused.
    /// </summary>
    /// <param name="structure">The manifest's structure, which holds the records, the Feature keys and the claim tag case setting.</param>
    /// <param name="records">The seven effective records.</param>
    /// <param name="manifest">The effective document, whose records' <c>mint</c> members hold the settings.</param>
    /// <param name="type">The id type.</param>
    /// <param name="root">The repository root.</param>
    /// <param name="feature">The folder of the Feature a per-Feature id is minted for, or nothing.</param>
    /// <returns>The id.</returns>
    /// <exception cref="IdRefusedException">The request mints no id.</exception>
    /// <implements epic="0001" feature="F19" claim="B-063" />
    /// <implements epic="0001" feature="F19" claim="B-065" />
    /// <implements epic="0001" feature="F19" claim="B-066" />
    /// <implements epic="0001" feature="F19" claim="B-067" />
    /// <implements epic="0001" feature="F19" claim="B-068" />
    /// <implements epic="0001" feature="F19" claim="B-070" />
    /// <implements epic="0001" feature="F19" claim="B-071" />
    /// <implements epic="0001" feature="F19" claim="B-072" />
    /// <implements epic="0001" feature="F19" claim="B-073" />
    /// <implements epic="0001" feature="F19" claim="B-074" />
    /// <implements epic="0001" feature="F19" claim="B-075" />
    /// <implements epic="0001" feature="F19" claim="B-076" />
    /// <implements epic="0001" feature="F19" claim="B-077" />
    /// <implements epic="0001" feature="F19" claim="B-078" />
    /// <implements epic="0001" feature="F19" claim="B-102" />
    /// <implements epic="0001" feature="F19" claim="B-103" />
    /// <implements epic="0001" feature="F19" claim="B-109" />
    /// <implements epic="0001" feature="F19" claim="B-110" />
    /// <implements epic="0001" feature="F19" claim="B-112" />
    /// <implements epic="0001" feature="F19" claim="B-114" />
    /// <implements epic="0001" feature="F19" claim="B-115" />
    /// <implements epic="0001" feature="F19" claim="B-116" />
    /// <implements epic="0001" feature="F19" claim="B-117" />
    /// <implements epic="0001" feature="F19" claim="B-118" />
    /// <implements epic="0001" feature="F19" claim="B-119" />
    /// <implements epic="0001" feature="F19" claim="B-120" />
    /// <implements epic="0001" feature="F19" claim="B-121" />
    /// <implements epic="0001" feature="F19" claim="B-122" />
    /// <implements epic="0001" feature="F19" claim="B-128" />
    /// <implements epic="0001" feature="F19" claim="B-129" />
    /// <implements epic="0001" feature="F19" claim="B-130" />
    /// <implements epic="0001" feature="F19" claim="B-133" />
    /// <implements epic="0001" feature="F19" claim="B-134" />
    /// <implements epic="0001" feature="F19" claim="B-135" />
    private string MintFromRecord(
        SpechtStructure structure, IReadOnlyDictionary<string, SpechtIdRecord> records, JsonObject manifest, string type, string root, string? feature)
    {
        var ids = manifest["ids"]!.AsObject();
        foreach (var recorded in RecordTypes)
        {
            if (MintOf(ids, recorded) is { } optIn && optIn.ContainsKey("prefix"))
            {
                throw new IdRefusedException(
                    $"'ids.{recorded}.mint.prefix' names a prefix, and a '{recorded}' id takes its head from the record's 'plain' or 'form'.");
            }
        }

        CheckItem(structure, ids);
        CheckEpic(structure, ids);
        var key = $"ids.{type}.mint";
        if (!RecordTypes.Contains(type) || MintOf(ids, type) is not { } entry)
        {
            throw new IdNotOptedInException($"No '{type}' id is minted under '{key}': the type is not opted in, or is none this command mints.");
        }

        var name = StrategyOf(entry) ?? throw new IdNotOptedInException($"'{key}' names no strategy, so '{type}' is not opted in.");
        var record = RecordOf(structure, records, ids, type);
        var location = FeatureOf(type, root, structure.Discovery, feature);
        if (name == "sequence")
        {
            var common = held.CommonDirectoryOf(root)
                ?? throw new IdRepositoryNotFoundException($"'{key}' names the strategy 'sequence', and the root lies in no git repository.");
            return location is null
                ? MintInSequence(structure, record, ids, entry, type, key, root, common)
                : throw new IdRefusedException($"'{key}' names the strategy 'sequence', which numbers 'adr', 'lesson', 'item' and 'epic' alone.");
        }

        var strategy = StrategyNamed(name, entry, type, key);
        var heads = structure.ClaimGrammar(location is null ? null : held.ClaimPrefixOf(root, location, structure.FeatureKeys.ClaimPrefix));
        var formatted = new FormattingDecorator(strategy, JsonValue.Create(record.Head(heads.Prefix)), entry["encoding"], name, type, key);
        var (grammar, source) = GrammarOf(record, type, heads.Prefix);
        var validated = new ValidationDecorator(formatted, grammar, source, type, Reserved(type, heads), structure.TagComparison);
        var names = type is IdTypes.Feature or IdTypes.Epic
            ? held.IdentitiesOf(type, root, structure)
            : held.Of(type, root, structure.Discovery, location);
        IReadOnlyList<string> holding = type == "claim" && location is not null ? [.. names, .. held.NativeClaimsOf(root, structure, location)] : names;
        return new CollisionGuardDecorator(validated, entry["attempts"], type, holding, key).Next();
    }

    /// <summary>
    /// Mints the next number of a repository-wide type, whose head and grammar its record gives: the names held are listed first,
    /// and formatting and validation run while the state is held, so a refused candidate reserves nothing (C-4). No guard
    /// follows, since the number is above every one held (C-24). An <c>item</c> and an <c>epic</c> are numbered above the work
    /// items and the epics together and reserve in one state (C-27), and an <c>item</c> is refused where the manifest's work-item
    /// grammar does not read the candidate back whole (B-131, A-13).
    /// </summary>
    /// <exception cref="IdRefusedException">The settings, the state or the candidate is refused, and nothing is reserved.</exception>
    /// <implements epic="0001" feature="F19" claim="B-010" />
    /// <implements epic="0001" feature="F19" claim="B-082" />
    /// <implements epic="0001" feature="F19" claim="B-083" />
    /// <implements epic="0001" feature="F19" claim="B-089" />
    /// <implements epic="0001" feature="F19" claim="B-100" />
    /// <implements epic="0001" feature="F19" claim="B-101" />
    /// <implements epic="0001" feature="F19" claim="B-110" />
    /// <implements epic="0001" feature="F19" claim="B-119" />
    /// <implements epic="0001" feature="F19" claim="B-120" />
    /// <implements epic="0001" feature="F19" claim="B-121" />
    /// <implements epic="0001" feature="F19" claim="B-122" />
    /// <implements epic="0001" feature="F19" claim="B-131" />
    /// <implements epic="0001" feature="F19" claim="B-132" />
    /// <implements epic="0001" feature="F19" claim="B-134" />
    /// <implements epic="0001" feature="F19" claim="B-135" />
    private string MintInSequence(
        SpechtStructure structure,
        SpechtIdRecord record,
        JsonObject ids,
        JsonObject entry,
        string type,
        string key,
        string root,
        string common)
    {
        var settings = new SequenceSettings(entry["sequence"], key);
        var head = record.Head(null);
        var (grammar, source) = GrammarOf(record, type, null);
        var (sequence, numbered, names) = type is IdTypes.Item or IdTypes.Epic
            ? (IdTypes.Item, string.Empty, held.SharedNumbersOf(root, structure, HeadOf(ids, IdTypes.Item), HeadOf(ids, IdTypes.Epic)))
            : (type, head, held.Of(type, root, structure.Discovery, null));
        return sequences.Reserve(common, sequence, state =>
        {
            var strategy = new SequenceStrategy(settings, state, numbered, names);
            var formatted = new FormattingDecorator(strategy, JsonValue.Create(head), null, "sequence", type, key);
            var id = new ValidationDecorator(formatted, grammar, source, type, null, structure.TagComparison).Next();
            if (type == IdTypes.Item && structure.WorkItems!.IdOf(id) != id)
            {
                throw new IdRefusedException(
                    $"'ids.item' gives the id '{id}', which 'workItemGrammar' '{structure.WorkItems.Grammar}' does not read back whole from a file name.");
            }

            return id;
        });
    }

    /// <summary>The Feature a per-Feature type is minted for, as the check lists it; nothing for a repository-wide type.</summary>
    /// <exception cref="IdFeatureRefusedException">The type is <c>item</c>, <c>feature</c> or <c>epic</c> and the request names a Feature.</exception>
    /// <exception cref="IdFeatureNotNamedException">The type is per-Feature and the request names no Feature.</exception>
    /// <exception cref="IdFeatureNotFoundException">The folder named holds no Feature.</exception>
    /// <implements epic="0001" feature="F19" claim="B-057" />
    /// <implements epic="0001" feature="F19" claim="B-058" />
    /// <implements epic="0001" feature="F19" claim="B-059" />
    /// <implements epic="0001" feature="F19" claim="B-060" />
    /// <implements epic="0001" feature="F19" claim="B-115" />
    /// <implements epic="0001" feature="F19" claim="B-129" />
    private SpechtLocation? FeatureOf(string type, string root, SpechtDiscoveryInputs discovery, string? feature) =>
        type is IdTypes.Item or IdTypes.Feature or IdTypes.Epic && feature is not null
            ? throw new IdFeatureRefusedException($"'{type}' ids are repository-wide; mint one without --feature.")
        : !IdTypes.PerFeature.Contains(type) ? null
        : feature is null ? throw new IdFeatureNotNamedException($"A '{type}' id is minted for a Feature, and the request names none.")
        : held.FeatureAt(root, discovery, feature)
            ?? throw new IdFeatureNotFoundException($"The folder named for the '{type}' id holds no Feature's '.spec/'.");

    /// <summary>The strategy an entry names, built from that entry's settings alone.</summary>
    /// <exception cref="IdRefusedException">The name is no strategy the minter builds, or the strategy refuses its settings.</exception>
    /// <implements epic="0001" feature="F19" claim="B-005" />
    /// <implements epic="0001" feature="F19" claim="B-007" />
    /// <implements epic="0001" feature="F19" claim="B-010" />
    private IIdStrategy StrategyNamed(string name, JsonObject entry, string type, string key) => name switch
    {
        "nanoid" => new NanoIdStrategy(entry["nanoid"], type, random, key),
        "snowflake" => new SnowflakeStrategy(entry["snowflake"], type, random, clock, key),
        _ => throw new IdRefusedException($"'{key}' names the strategy '{name}', which is no strategy an id is minted with."),
    };

    /// <summary>The types of the first slice (C-13), the members of <c>mint</c> whose grammar B-043 requires once they opt in.</summary>
    /// <implements epic="0001" feature="F19" claim="B-043" />
    private static readonly string[] Types = [.. IdTypes.RepositoryWide, .. IdTypes.PerFeature];

    /// <summary>The types an <c>ids</c> record is minted for from schema 0.5.1: the seven, <c>item</c>, <c>feature</c> and <c>epic</c>.</summary>
    /// <implements epic="0001" feature="F19" claim="B-075" />
    /// <implements epic="0001" feature="F19" claim="B-093" />
    /// <implements epic="0001" feature="F19" claim="B-100" />
    /// <implements epic="0001" feature="F19" claim="B-109" />
    private static readonly string[] RecordTypes = [.. Types, IdTypes.Item, IdTypes.Feature, IdTypes.Epic];

    /// <summary>The types C-13 leaves out, the members of the top-level <c>mint</c> that refuse every request once they opt in (B-061).</summary>
    /// <implements epic="0001" feature="F19" claim="B-018" />
    /// <implements epic="0001" feature="F19" claim="B-061" />
    private static readonly string[] NotMinted = ["epic", "feature", "task"];
}

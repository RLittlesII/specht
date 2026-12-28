using System.Globalization;
using System.Text.Json.Nodes;
using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Identifiers;

namespace Specht.Tests.Identifiers;

/// <summary>
/// Builds a <see cref="FormattingDecorator"/> for <c>adr</c> around a Nano ID strategy with no settings of its own, drawing
/// <c>0</c>, with no head and no encoding named, until a test overrides what it depends on.
/// </summary>
/// <remarks>
/// Written on <see cref="AutoFixtureBase{TFixture}"/> rather than declared with <c>[AutoFixture]</c>, for the reasons
/// <see cref="HeldIdsFixture"/> gives.
/// </remarks>
internal sealed class FormattingDecoratorFixture : AutoFixtureBase<FormattingDecoratorFixture>
{
    /// <summary>Sets the strategy formatted, Snowflake at <see cref="FixedClock.CheckTime"/> unless a time is given.</summary>
    /// <param name="name">The strategy, <c>nanoid</c> or <c>snowflake</c>.</param>
    /// <param name="settings">The strategy's settings, as JSON, or <see langword="null"/> for none.</param>
    /// <param name="time">The time a Snowflake number is drawn at, or <see langword="null"/>.</param>
    /// <returns>The fixture.</returns>
    public FormattingDecoratorFixture WithStrategy(string name, string? settings = null, string? time = null) =>
        With(ref _name, name)
            .With(ref _settings, settings)
            .With(ref _time, time is null ? FixedClock.CheckTime : DateTimeOffset.Parse(time, CultureInfo.InvariantCulture));

    /// <summary>Sets the text ahead of the draw.</summary>
    /// <param name="head">The text.</param>
    /// <returns>The fixture.</returns>
    public FormattingDecoratorFixture WithHead(string head) => With(ref _head, head);

    /// <summary>Sets the encoding named.</summary>
    /// <param name="encoding">The encoding, as JSON.</param>
    /// <returns>The fixture.</returns>
    public FormattingDecoratorFixture WithEncoding(string encoding) => With(ref _encoding, encoding);

    /// <summary>Sets the random source the strategy draws from.</summary>
    /// <param name="randomSource">The random source.</param>
    /// <returns>The fixture.</returns>
    public FormattingDecoratorFixture WithRandomSource(IRandomSource randomSource) => With(ref _randomSource, randomSource);

    public static implicit operator FormattingDecorator(FormattingDecoratorFixture fixture) => fixture.Build();

    private FormattingDecorator Build()
    {
        var settings = _settings is null ? null : JsonNode.Parse(_settings);
        IIdStrategy strategy = _name == "snowflake"
            ? new SnowflakeStrategy(settings, "adr", _randomSource, new FixedClock(_time))
            : new NanoIdStrategy(settings, "adr", _randomSource);
        return new FormattingDecorator(
            strategy, JsonValue.Create(_head), _encoding is null ? null : JsonNode.Parse(_encoding), _name, "adr");
    }

    private string _name = "nanoid";

    private string? _settings;

    private DateTimeOffset _time = FixedClock.CheckTime;

    private string _head = string.Empty;

    private string? _encoding;

    private IRandomSource _randomSource = new FixedRandomSource(0);
}

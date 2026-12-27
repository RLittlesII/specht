using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Mcp.Features.Host;

namespace Specht.Tests.Mcp;

/// <summary>Builds the root a session answers for, a folder no test creates until a test names its own.</summary>
internal sealed class SessionRootFixture : AutoFixtureBase<SessionRootFixture>
{
    public SessionRootFixture WithValue(string value) => With(ref _value, value);

    public static implicit operator SessionRoot(SessionRootFixture fixture) => new() { Value = fixture._value };

    private string _value = "repository";
}

using Rocket.Surgery.Extensions.Testing.AutoFixtures;
using Specht.Acceptance;

namespace Specht.Tests.Mcp;

/// <summary>
/// Builds the fake <c>specht</c> tools over nothing installed until a test states what is: a local tool manifest pinning a restored or
/// an unrestored tool, manifests that list the entries a test names, one that cannot be read, a manifest without the pin or removed, a global tool, a tool on the path and a watched <c>dotnet</c>. They are
/// applied in that order.
/// </summary>
internal sealed class FakeToolsFixture : AutoFixtureBase<FakeToolsFixture>
{
    public FakeToolsFixture WithPin(string directory, string version = AcceptanceTool.FakeTools.PinnedVersion, bool restored = true) =>
        With(ref _pin, new PinState(directory, version, restored));

    public FakeToolsFixture WithPinThatStates(string directory, string version, string states) =>
        With(ref _pin, new PinState(directory, version, Restored: true, states));

    public FakeToolsFixture WithListed(string directory, bool restored, params AcceptanceTool.ListedTool[] tools) =>
        With(ref _listed, [.. _listed, new ListState(directory, restored, tools)]);

    public FakeToolsFixture WithOtherBeforeThePin(string inner, string way)
    {
        var middle = Path.GetDirectoryName(inner)!;
        var outer = Path.GetDirectoryName(middle)!;
        var pin = new AcceptanceTool.ListedTool(AcceptanceTool.FakeTools.PinnedPackage, AcceptanceTool.FakeTools.PinnedVersion, "specht");
        var other = new AcceptanceTool.ListedTool(AcceptanceTool.FakeTools.OtherPackage, "9.9.9", "specht");

        return way switch
        {
            OtherPackagesBeforeThePin.NearerManifest => WithPin(outer).WithListed(middle, restored: true, other),
            OtherPackagesBeforeThePin.SameManifest => WithPin(outer).WithListed(outer, restored: true, other, pin),
            OtherPackagesBeforeThePin.HiddenByItsNearerEntry => WithPin(outer)
                .WithListed(middle, restored: true, other)
                .WithListed(inner, restored: true, other with { Version = "1.0.0", Command = "foo" }),
            _ => throw new ArgumentOutOfRangeException(nameof(way), way, "No arrangement is known by that name."),
        };
    }

    public FakeToolsFixture WithBrokenManifest(string directory) => With(ref _broken, directory);

    public FakeToolsFixture WithUnpinned(string directory, bool manifestRemoved = false) =>
        With(ref _unpinned, new UnpinState(directory, manifestRemoved));

    public FakeToolsFixture WithUnrestored() => With(ref _unrestored, true);

    public FakeToolsFixture WithGlobal(string version = AcceptanceTool.FakeTools.GlobalVersion) => With(ref _global, version);

    public FakeToolsFixture WithOnPath(string version = AcceptanceTool.FakeTools.PathVersion) => With(ref _onPath, version);

    public FakeToolsFixture WithWatchedDotnet(string? sessionOptOut) => With(ref _watch, new WatchState(sessionOptOut));

    public FakeToolsFixture WithPinnedOrGlobal(bool pinned, string directory, string? version = null) =>
        pinned
            ? WithPin(directory, version ?? AcceptanceTool.FakeTools.PinnedVersion)
            : WithUnpinned(directory).WithGlobal(version ?? AcceptanceTool.FakeTools.GlobalVersion);

    public static implicit operator AcceptanceTool.FakeTools(FakeToolsFixture fixture)
    {
        var tools = new AcceptanceTool.FakeTools();
        if (fixture._pin is { } pin)
        {
            tools.Pin(pin.Directory, pin.Version, pin.Restored, pin.States);
        }

        foreach (var listed in fixture._listed)
        {
            tools.ListTools(listed.Directory, listed.Restored, listed.Tools);
        }

        if (fixture._broken is { } broken)
        {
            tools.BreakManifest(broken);
        }

        if (fixture._unpinned is { } unpinned)
        {
            tools.Unpin(unpinned.Directory, unpinned.ManifestRemoved);
        }

        if (fixture._unrestored)
        {
            tools.Unrestore();
        }

        if (fixture._global is { } global)
        {
            tools.InstallGlobal(global);
        }

        if (fixture._onPath is { } onPath)
        {
            tools.InstallOnPath(onPath);
        }

        if (fixture._watch is { } watch)
        {
            tools.WatchDotnet(watch.SessionOptOut);
        }

        return tools;
    }

    private sealed record PinState(string Directory, string Version, bool Restored, string? States = null);

    private sealed record ListState(string Directory, bool Restored, AcceptanceTool.ListedTool[] Tools);

    private sealed record UnpinState(string Directory, bool ManifestRemoved);

    private sealed record WatchState(string? SessionOptOut);

    private PinState? _pin;

    private ListState[] _listed = [];

    private string? _broken;

    private UnpinState? _unpinned;

    private bool _unrestored;

    private string? _global;

    private string? _onPath;

    private WatchState? _watch;
}

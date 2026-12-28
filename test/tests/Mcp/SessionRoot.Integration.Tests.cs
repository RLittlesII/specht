using AwesomeAssertions;
using Specht.Mcp.Features.Host;
using Specht.Tests.Shared;

namespace Specht.Tests.Mcp;

/// <summary>
/// Holds the bound on a call's root argument over folders and links on disk (0132-F3 C-15, B-009, B-042 to B-044, B-050, B-052): the
/// directory judged is the one every link resolves to, and that is the directory given back.
/// </summary>
[Trait("Tier", "Integration")]
public sealed class SessionRootIntegrationTests
{
    public static bool LinksHaveNoMode => !OperatingSystem.IsMacOS();

    [Theory]
    [ClassData(typeof(RootsThatResolveBeneath))]
    public void AnArgumentThatResolvesBeneathTheSessionRoot_WhenAdmitted_ShouldGiveTheResolvedDirectory(string argument, string resolved)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);

        // When
        var admitted = session.Admit(argument);

        // Then
        admitted.Should().EndWith(Path.Combine(["holder", BoundedTreeFixture.Repository, .. resolved.Split('/')]));
    }

    [Theory]
    [ClassData(typeof(RootsThatResolveToTheSessionRoot))]
    public void AnArgumentThatResolvesToTheSessionRoot_WhenAdmitted_ShouldGiveTheSessionRoot(string argument)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);
        var resolved = Path.GetDirectoryName(session.Admit("nested"));

        // When
        var admitted = session.Admit(argument);

        // Then
        admitted.Should().NotBeNull().And.Be(resolved);
    }

    [Theory]
    [ClassData(typeof(RootsThatAreRefused))]
    public void AnArgumentThatIsNoDirectoryOrIsOutsideTheSessionRoot_WhenAdmitted_ShouldGiveNothing(string argument)
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);

        // When
        var admitted = session.Admit(argument);

        // Then
        admitted.Should().BeNull();
    }

    [Fact(Skip = "Only macOS gives a symbolic link permissions of its own.", SkipWhen = nameof(LinksHaveNoMode))]
    public void ALinkOutOfTheSessionRootThatCannotBeRead_WhenAdmitted_ShouldGiveNothing()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);
        new DirectoryInfo(Path.Combine(tree.Root, BoundedTreeFixture.UnreadableLink)).LinkTarget.Should().BeNull();

        // When
        var admitted = session.Admit(BoundedTreeFixture.UnreadableLink);

        // Then
        admitted.Should().BeNull();
    }

    [Fact]
    public void AFullPathWhoseLetterCaseDiffersFromTheSessionRoots_WhenAdmitted_ShouldGiveNothing()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);
        var renamed = Path.Combine(tree.Root, "..", BoundedTreeFixture.Repository.ToUpperInvariant(), "nested");

        // When
        var admitted = session.Admit(Path.GetFullPath(renamed));

        // Then
        admitted.Should().BeNull();
    }

    [Fact]
    public void NoArgumentAfterOneThatNamedAFolder_WhenAdmitted_ShouldGiveTheSessionRoot()
    {
        // Given
        using SpechtTree tree = new BoundedTreeFixture();
        SessionRoot session = new SessionRootFixture().WithValue(tree.Root);
        var resolved = Path.GetDirectoryName(session.Admit("nested"));

        // When
        var admitted = session.Admit(null);

        // Then
        admitted.Should().NotBeNull().And.Be(resolved);
    }
}

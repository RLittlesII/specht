using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using AwesomeAssertions;
using Specht.Report;
using Specht.Tool.Features.Onboarding;

namespace Specht.Tests.Onboarding;

/// <summary>
/// The store beneath <c>specht onboard --output</c> over an in-memory file system (<c>0001-F15</c> B-019; C-3): a write the
/// file system refuses after it has begun, as a full disk refuses one once the file is truncated, is rethrown and leaves the
/// path as it was, an earlier run's file byte for byte, or no file where there was none. The save and removal it reuses are
/// <see cref="SpechtReportStore"/>'s, whose own tests pin them (<c>0001-F3</c> B-023, B-024, B-044, B-045).
/// </summary>
[Trait("Tier", "Unit")]
public sealed class OnboardingFileStoreUnitTests
{
    [Theory]
    [ClassData(typeof(OnboardingEarlierFiles))]
    public void AWriteRefusedAfterItBegan_WhenSaved_ShouldRethrowAndLeaveThePathAsItWas(string because, string? earlier)
    {
        // Given
        var path = Path.Combine("reports", "onboarding.md");
        var fileSystem = new RefusingMidWriteFileSystem();
        if (earlier is not null)
        {
            fileSystem.AddFile(fileSystem.Path.GetFullPath(path), new MockFileData(earlier));
        }

        var store = new OnboardingFileStore(fileSystem, new SpechtReportStore(fileSystem));

        // When
        var save = () => store.Save("# Onboarding report\n\nthis run's report, longer than half of the earlier one\n", path);

        // Then
        save.Should().Throw<IOException>(because);
        if (earlier is null)
        {
            fileSystem.File.Exists(path).Should().BeFalse(because);
        }
        else
        {
            fileSystem.File.ReadAllText(path).Should().Be(earlier, because);
        }
    }

    private sealed class RefusingMidWriteFileSystem : MockFileSystem
    {
        public RefusingMidWriteFileSystem() => File = new RefusingMidWriteFile(this);

        public override IFile File { get; }
    }

    private sealed class RefusingMidWriteFile(IMockFileDataAccessor accessor) : MockFile(accessor)
    {
        public override void WriteAllText(string path, string? contents)
        {
            base.WriteAllText(path, contents?[..(contents.Length / 2)]);
            throw new IOException("There is not enough space on the disk.");
        }
    }
}

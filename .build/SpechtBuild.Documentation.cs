using Nuke.Common;
using Nuke.Common.IO;
using static Nuke.Common.Tools.DotNet.DotNetTasks;

internal partial class SpechtBuild
{
    private AbsolutePath ApiReferenceDirectory => ArtifactsDirectory / "api";

    private Target ApiReference => definition => definition
        .DependsOn(Restore)
        .Executes(() =>
        {
            ApiReferenceDirectory.CreateOrCleanDirectory();
            DotNet("docfx metadata docs/docfx.json", RootDirectory);
        });
}

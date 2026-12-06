using System.IO.Abstractions;
using Nuke.Common;
using Nuke.Common.IO;
using static Nuke.Common.Tools.DotNet.DotNetTasks;

internal partial class SpechtBuild
{
    private AbsolutePath ApiReferenceDirectory => ArtifactsDirectory / "api";

    private AbsolutePath DocumentationSiteDirectory => ArtifactsDirectory / "site";

    private AbsolutePath PagesArchiveFile => ArtifactsDirectory / "pages" / "artifact.tar";

    private Target ApiReference => definition => definition
        .DependsOn(Restore)
        .Executes(() =>
        {
            ApiReferenceDirectory.CreateOrCleanDirectory();
            DotNet("docfx metadata docs/docfx.json", RootDirectory);
        });

    private Target DocumentationSite => definition => definition
        .DependsOn(ApiReference)
        .Executes(() =>
        {
            DocumentationSiteDirectory.CreateOrCleanDirectory();
            DotNet("docfx build docs/docfx.json", RootDirectory);
            (DocumentationSiteDirectory / "manifest.json").DeleteFile();
        });

    private Target DocumentationSiteArchive => definition => definition
        .DependsOn(DocumentationSite)
        .Executes(() => new PagesArchive(new FileSystem()).Write(DocumentationSiteDirectory, PagesArchiveFile));
}

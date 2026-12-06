using System;
using System.Formats.Tar;
using System.IO;
using System.IO.Abstractions;
using System.Linq;

/// <summary>Writes a built site as the one uncompressed tar archive a GitHub Pages deployment reads.</summary>
/// <param name="fileSystem">The file system the site is read from and the archive written to.</param>
public sealed class PagesArchive(IFileSystem fileSystem)
{
    /// <summary>Archives every file under the site, at its path relative to the site, in ordinal order and with no timestamp.</summary>
    /// <param name="site">The folder the site was built into.</param>
    /// <param name="archive">The archive file to write.</param>
    public void Write(string site, string archive)
    {
        fileSystem.Directory.CreateDirectory(fileSystem.Path.GetDirectoryName(archive)!);
        using var writer = new TarWriter(fileSystem.File.Create(archive), TarEntryFormat.Gnu, leaveOpen: false);
        var files = fileSystem.Directory.EnumerateFiles(site, "*", SearchOption.AllDirectories)
            .Select(file => (File: file, Name: fileSystem.Path.GetRelativePath(site, file).Replace('\\', '/')))
            .OrderBy(static file => file.Name, StringComparer.Ordinal);

        foreach (var (file, name) in files)
        {
            using var data = fileSystem.File.OpenRead(file);
            writer.WriteEntry(new GnuTarEntry(TarEntryType.RegularFile, name)
            {
                ModificationTime = DateTimeOffset.UnixEpoch,
                AccessTime = DateTimeOffset.UnixEpoch,
                ChangeTime = DateTimeOffset.UnixEpoch,
                DataStream = data,
            });
        }
    }
}

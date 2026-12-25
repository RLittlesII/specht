using System.IO.Abstractions;
using System.Text;

namespace Specht.Identifiers;

/// <summary>
/// Persists each type's <see cref="SequenceState"/> as one file under the clone's git common directory, and gives it to one
/// request at a time (<c>0001-F19</c> C-22 to C-24; ADR-0038). It reads no meaning in the text it holds.
/// </summary>
/// <implements epic="0001" feature="F19" claim="B-081" />
/// <implements epic="0001" feature="F19" claim="B-085" />
/// <implements epic="0001" feature="F19" claim="B-127" />
public sealed class SequenceStateStore
{
    /// <summary>Initializes a new instance of the <see cref="SequenceStateStore"/> class.</summary>
    /// <param name="fileSystem">The file system the state is read and written through.</param>
    /// <param name="tries">How many times a request asks for state another request holds before it is refused.</param>
    /// <param name="interval">The milliseconds between two tries.</param>
    /// <implements epic="0001" feature="F19" claim="B-127" />
    public SequenceStateStore(IFileSystem fileSystem, int tries = 200, int interval = 50)
    {
        ArgumentNullException.ThrowIfNull(fileSystem);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tries);
        ArgumentOutOfRangeException.ThrowIfNegative(interval);
        _fileSystem = fileSystem;
        _tries = tries;
        _interval = interval;
    }

    /// <summary>
    /// Hands <paramref name="mint"/> the type's state while no other request holds it, and gives the id it returns once
    /// <see cref="SequenceState.Text"/> has replaced the file. Nothing is written when <paramref name="mint"/> refuses.
    /// </summary>
    /// <param name="common">The clone's git common directory, a full path.</param>
    /// <param name="type">The id type, which names the state's file.</param>
    /// <param name="mint">Reserves from the state and gives the id.</param>
    /// <returns>The id.</returns>
    /// <exception cref="IdRefusedException">
    /// The state stays held by other requests, or cannot be read or written; the message names no absolute path. What
    /// <see cref="SequenceState"/> and <paramref name="mint"/> refuse passes through.
    /// </exception>
    /// <implements epic="0001" feature="F19" claim="B-081" />
    /// <implements epic="0001" feature="F19" claim="B-084" />
    /// <implements epic="0001" feature="F19" claim="B-085" />
    /// <implements epic="0001" feature="F19" claim="B-086" />
    /// <implements epic="0001" feature="F19" claim="B-124" />
    /// <implements epic="0001" feature="F19" claim="B-127" />
    public string Reserve(string common, string type, Func<SequenceState, string> mint)
    {
        var folder = _fileSystem.Path.Combine(common, "specht", "sequence");
        var file = _fileSystem.Path.Combine(folder, type);
        try
        {
            _fileSystem.Directory.CreateDirectory(folder);
            using var held = Hold(file + ".lock")
                ?? throw new IdRefusedException(
                    $"Other requests kept holding 'specht/sequence/{type}' in the clone's git common directory; request the id again.");
            var state = new SequenceState(Read(file), type);
            var id = mint(state);
            Replace(file, state.Text);
            return id;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new IdRefusedException($"'specht/sequence/{type}' in the clone's git common directory cannot be opened, read or written.");
        }
    }

    /// <summary>
    /// Opens the lock file with nothing shared, which the system releases when the request ends however it ends, or gives nothing
    /// once every try has found it held.
    /// </summary>
    /// <implements epic="0001" feature="F19" claim="B-081" />
    /// <implements epic="0001" feature="F19" claim="B-127" />
    private FileSystemStream? Hold(string file)
    {
        for (var left = _tries; left > 0; left--)
        {
            try
            {
                return _fileSystem.FileStream.New(file, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException exception) when (Held.Contains(exception.HResult))
            {
                Thread.Sleep(_interval);
            }
        }

        return null;
    }

    /// <implements epic="0001" feature="F19" claim="B-083" />
    private string? Read(string file)
    {
        try
        {
            return _fileSystem.File.ReadAllText(file);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

    /// <summary>Writes the text beside the file and renames it over, so a reader finds the old text or the new and never a part.</summary>
    /// <implements epic="0001" feature="F19" claim="B-084" />
    /// <implements epic="0001" feature="F19" claim="B-124" />
    private void Replace(string file, string text)
    {
        var temporary = file + ".tmp";
        using (var stream = _fileSystem.FileStream.New(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            stream.Write(Encoding.ASCII.GetBytes(text));
            stream.Flush(flushToDisk: true);
        }

        _fileSystem.File.Move(temporary, file, overwrite: true);
    }

    /// <summary>The codes a held file is refused with: Windows' sharing and lock violations, and Linux's and macOS's <c>EWOULDBLOCK</c>.</summary>
    /// <implements epic="0001" feature="F19" claim="B-127" />
    private static readonly int[] Held = [unchecked((int) 0x80070020), unchecked((int) 0x80070021), 11, 35];

    private readonly IFileSystem _fileSystem;
    private readonly int _tries;
    private readonly int _interval;
}

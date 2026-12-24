using System.IO.Abstractions;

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
    public string Reserve(string common, string type, Func<SequenceState, string> mint) => throw new NotSupportedException();
}

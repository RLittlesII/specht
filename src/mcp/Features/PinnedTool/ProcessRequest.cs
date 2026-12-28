using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Specht.Mcp.Features.PinnedTool;

/// <summary>One program the host asks the system to run (<c>0132-F3</c> § 7).</summary>
/// <param name="FileName">The program, as the system finds it: a name looked up on the path, never a location the host chose.</param>
/// <param name="Arguments">The arguments, one element each.</param>
/// <param name="WorkingDirectory">The directory it runs in, the root the call is answered for.</param>
/// <implements epic="0132" feature="F3" claim="B-056" />
public sealed record ProcessRequest(string FileName, IReadOnlyList<string> Arguments, string WorkingDirectory)
{
    /// <summary>Gets the variables the program gets over the ones it inherits from the session, by name.</summary>
    public IReadOnlyDictionary<string, string> Environment { get; init; } = ReadOnlyDictionary<string, string>.Empty;
}

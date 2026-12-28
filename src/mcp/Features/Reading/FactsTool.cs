using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Specht.Mcp.Features.PinnedTool;

namespace Specht.Mcp.Features.Reading;

/// <summary>
/// The tool <c>facts</c> (<c>0132-F4</c>): the pinned <c>specht facts --json</c>'s standard output for the call's root, relayed as
/// one text block unchanged. It offers one optional argument, the path the facts are read under, keeps nothing of an earlier call and
/// runs nothing but the command it is named for.
/// </summary>
/// <param name="tool">Finds the <c>specht</c> to run and runs it.</param>
/// <implements epic="0132" feature="F4" claim="B-006" />
/// <implements epic="0132" feature="F4" claim="B-010" />
/// <implements epic="0132" feature="F4" claim="B-012" />
/// <implements epic="0132" feature="F4" claim="B-019" />
/// <implements epic="0132" feature="F4" claim="B-022" />
/// <implements epic="0132" feature="F4" claim="B-027" />
public sealed class FactsTool(SpechtTool tool)
{
    /// <summary>The tool's name, the command it serves.</summary>
    public const string Name = "facts";

    /// <summary>Declares the tool to the protocol.</summary>
    /// <returns>The tool, ready to be listed and called.</returns>
    /// <implements epic="0132" feature="F4" claim="B-019" />
    /// <implements epic="0132" feature="F4" claim="B-027" />
    public McpServerTool Declare() =>
        McpServerTool.Create(
            (Func<string?, string?, CancellationToken, Task<CallToolResult>>) FactsAsync,
            new McpServerToolCreateOptions
            {
                Name = Name,
                Description = "The tree's facts: what `specht facts [<path>] --json` prints, each specification of the root with its claims, "
                    + "constraints, out-of-scope rows, open questions, records and sign-off.",
                ReadOnly = true,
                OpenWorld = false,
            });

    /// <summary>Asks the tool for the tree's facts, or for those under the path the caller names.</summary>
    /// <param name="path">A specification or a directory relative to the root; passed to the command as given.</param>
    /// <param name="root">The directory the call is answered for, the session root or a folder beneath it; the session root when omitted.</param>
    /// <param name="cancellationToken">Ends the call when the session ends.</param>
    /// <returns>The facts, with the unpinned report beside them when no pin chose the tool; an error when the path selects nothing or no
    /// tool answered.</returns>
    /// <implements epic="0132" feature="F4" claim="B-006" />
    /// <implements epic="0132" feature="F4" claim="B-010" />
    /// <implements epic="0132" feature="F4" claim="B-012" />
    /// <implements epic="0132" feature="F4" claim="B-022" />
    public async Task<CallToolResult> FactsAsync(
        [Description("A specification or a directory, relative to the root, to read the facts of. Omit it for the whole tree.")]
        string? path = null,
        [Description(ReadingRelay.RootDescription)] string? root = null,
        CancellationToken cancellationToken = default)
    {
        if (path is null)
        {
            return await ReadingRelay.RunAsync(tool, ["facts", "--json"], root, cancellationToken);
        }

        return ReadingRelay.RefuseOption("path", path)
            ?? await ReadingRelay.RunAsync(tool, ["facts", path, "--json"], root, cancellationToken);
    }
}

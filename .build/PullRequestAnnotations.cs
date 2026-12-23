using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

/// <summary>Turns the checker's lines into GitHub annotations for the files a pull request changes (0055-F2 B-006, C-6).</summary>
/// <param name="changedFiles">The repository-relative paths the pull request changes.</param>
public sealed partial class PullRequestAnnotations(IReadOnlySet<string> changedFiles)
{
    /// <summary>Returns one workflow command for each violation in a changed file, in the order the checker printed them.</summary>
    /// <param name="output">The lines the checker printed.</param>
    /// <returns>The workflow commands.</returns>
    public IEnumerable<string> From(IEnumerable<string> output) => output
        .Select(static line => Diagnostic().Match(line))
        .Where(match => match.Success && changedFiles.Contains(match.Groups["file"].Value))
        .Select(static violation =>
        {
            var line = violation.Groups["line"].Success ? $",line={EscapeProperty(violation.Groups["line"].Value)}" : string.Empty;
            return $"::{violation.Groups["severity"].Value} file={EscapeProperty(violation.Groups["file"].Value)}{line}," +
                $"title={EscapeProperty(violation.Groups["rule"].Value)}::{EscapeData(violation.Groups["message"].Value)}";
        });

    internal static string EscapeData(string data) => data.Replace("%", "%25").Replace("\r", "%0D").Replace("\n", "%0A");

    [GeneratedRegex(@"^(?<file>.+?)(\((?<line>\d+)\))?: (?<severity>error|warning) (?<rule>SPEC\d{3,4}): (?<message>.*)$")]
    private static partial Regex Diagnostic();

    private static string EscapeProperty(string value) => EscapeData(value).Replace(":", "%3A").Replace(",", "%2C");
}

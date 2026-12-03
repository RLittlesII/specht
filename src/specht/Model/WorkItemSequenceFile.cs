namespace Specht.Model;

/// <summary>The sequence file the manifest's <c>workItemSequence</c> names, read for its text (<c>0101-F8</c> B-017 to B-026).</summary>
/// <param name="RelativePath">Its resolved path relative to the repository root, its segments separated by <c>/</c>.</param>
/// <param name="Text">Its decoded text.</param>
/// <implements epic="0101" feature="F8" claim="B-018" />
public sealed record WorkItemSequenceFile(string RelativePath, string Text);

namespace Specht.Identifiers;

/// <summary>A request under the sequence strategy from a root that lies in no git repository (<c>0001-F19</c> B-102, B-103).</summary>
/// <param name="message">Why no id is given.</param>
/// <implements epic="0001" feature="F19" claim="B-102" />
/// <implements epic="0001" feature="F19" claim="B-103" />
public sealed class IdRepositoryNotFoundException(string message) : IdRefusedException(message);

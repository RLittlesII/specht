namespace Specht.Identifiers;

/// <summary>A request that names a Feature for a type numbered for the whole repository (<c>0001-F19</c> B-115, B-129).</summary>
/// <param name="message">Why no id is given.</param>
/// <implements epic="0001" feature="F19" claim="B-115" />
/// <implements epic="0001" feature="F19" claim="B-129" />
public sealed class IdFeatureRefusedException(string message) : IdRefusedException(message);

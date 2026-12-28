using System;

namespace Specht.Tool;

/// <summary>A command line carries an option the command it names does not have.</summary>
/// <param name="option">The option's name, without its dashes.</param>
/// <implements epic="0001" feature="F2" claim="B-061" />
internal sealed class UnknownOptionException(string option) : Exception($"Unknown option '{option}'.");

namespace Specht.Tests.Mcp;

/// <summary>What stands in a folder under the name of a program.</summary>
public enum ProgramPlace
{
    /// <summary>A program that may be run.</summary>
    Program,

    /// <summary>A link to a program that may be run.</summary>
    LinkToAProgram,

    /// <summary>A folder.</summary>
    Folder,

    /// <summary>A file nobody may execute.</summary>
    FileNobodyMayExecute,

    /// <summary>A link to nothing.</summary>
    LinkToNothing,
}

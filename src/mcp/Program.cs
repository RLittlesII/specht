using System;
using System.IO;
using System.IO.Abstractions;
using Specht.Mcp;
using Specht.Mcp.Features.PinnedTool;

var programs = new ProgramLookup(
    new FileSystem(),
    Path.GetDirectoryName(Environment.ProcessPath),
    Environment.GetEnvironmentVariable("PATH"));

return await HostFactory.Create(new SystemProcessRun(programs)).RunAsync(args);

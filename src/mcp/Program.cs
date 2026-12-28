using System;
using System.IO;
using Specht.Mcp;
using Specht.Mcp.Features.PinnedTool;

var programs = new ProgramLookup(Path.GetDirectoryName(Environment.ProcessPath), Environment.GetEnvironmentVariable("PATH"));

return await HostFactory.Create(new SystemProcessRun(programs)).RunAsync(args);

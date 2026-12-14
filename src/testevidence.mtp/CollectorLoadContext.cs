using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;

namespace Specht.TestEvidence.Mtp;

internal sealed class CollectorLoadContext : AssemblyLoadContext
{
    internal CollectorLoadContext(string folder)
        : base("Specht test evidence collector")
    {
        _folder = folder;
        _carried = Directory.GetFiles(folder, "*.dll").Select(Path.GetFileNameWithoutExtension).OfType<string>()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    internal static bool ResolvesFromFolder(AssemblyName name, IReadOnlySet<string> carried) =>
        name.Name is { } simpleName
        && carried.Contains(simpleName)
        && !simpleName.Equals(Platform, StringComparison.OrdinalIgnoreCase)
        && !simpleName.StartsWith(Platform + ".", StringComparison.OrdinalIgnoreCase);

    protected override Assembly? Load(AssemblyName assemblyName) =>
        ResolvesFromFolder(assemblyName, _carried) ? LoadFromAssemblyPath(Path.Combine(_folder, assemblyName.Name + ".dll")) : null;

    private const string Platform = "Microsoft.Testing.Platform";
    private readonly string _folder;
    private readonly HashSet<string> _carried;
}

using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class AssemblyExtensions
{
    public static TrnAppVersion GetVersion(this Assembly assembly)
    {
        AssemblyName asmName = assembly.GetName();
        var version = new TrnAppVersion()
        {
            Major = asmName.Version.Major,
            Minor = asmName.Version.Minor,
            Build = asmName.Version.Build,
            Revision = asmName.Version.Revision.ToString()
        };

        return version;
    }

    public static string GetPath(this Assembly assembly)
    {
        string fullPath = Path.GetDirectoryName(assembly.GetPathFileName());
        return fullPath;
    }

    public static string GetFileName(this Assembly assembly)
    {
        string fileName = Path.GetFileName(assembly.GetPathFileName());
        return fileName;
    }

    public static string GetPathFileName(this Assembly assembly)
    {
        string codeBase = assembly.CodeBase;
        UriBuilder uri = new UriBuilder(codeBase);
        string pathFileName = Uri.UnescapeDataString(uri.Path);
        string normalizedPathFileName = Path.Combine(Path.GetDirectoryName(pathFileName), Path.GetFileName(pathFileName));
        return normalizedPathFileName;
    }
}
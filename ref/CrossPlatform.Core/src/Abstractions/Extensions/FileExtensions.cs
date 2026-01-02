using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class FileExtensions
{
    public static string BuildUniqueFileName(this string extension)
    {
        string uniqueName = $"{Guid.NewGuid().ToString("N")}{extension}";
        return uniqueName;
    }

    public static IEnumerable<string> BuildProgressiveFileNames(this int count, string rootName)
    {
        int digits = count.CountDigits();
        string format = $"{rootName}-{{{string.Empty.PadLeft(digits, '0')}}}";

        for (int i = 1; i <= count; i++)
            yield return string.Format(format, i);
    }

    public static IEnumerable<string> BuildProgressiveFileNames(int count, string rootName, string extension)
    {
        string format = $"{rootName}-{{{string.Empty.PadLeft(1, '0')}}}{extension}";

        for (int i = 1; i <= count; i++)
            yield return string.Format(format, i);
    }

    public static string NormalizeFileName(this string fileName)
    {
        string normalized = Regex.Replace(fileName, "[^a-zA-Z0-9_]+", "_", RegexOptions.Compiled);
        return normalized;
    }
}
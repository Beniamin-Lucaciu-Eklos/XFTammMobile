using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class WebExtensions
{
    public static bool IsHttps(this string url)
    {
        return url?.ToLowerInvariant().StartsWith("https:") ?? false;
    }
}
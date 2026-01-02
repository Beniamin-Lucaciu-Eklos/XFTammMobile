using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class EncodingExtensions
{
    public static string ToBase64Url(this byte[] byText)
    {
        string base64Url = byText?.ToBase64()?.Split('=')[0]?.Replace('+', '-')?.Replace('/', '_');
        return base64Url;
    }

    public static byte[] FromBase64Url(this string base64url)
    {
        base64url = base64url.Replace('-', '+').Replace('_', '/');
        switch (base64url.Length % 4)
        {
            case 2: base64url += "=="; break;
            case 3: base64url += "="; break;
        }

        byte[] byText = base64url.FromBase64();
        return byText;
    }

    public static string ToBase64(this byte[] value)
    {
        return Convert.ToBase64String(value);
    }

    public static byte[] FromBase64(this string value)
    {
        return Convert.FromBase64String(value);
    }
}
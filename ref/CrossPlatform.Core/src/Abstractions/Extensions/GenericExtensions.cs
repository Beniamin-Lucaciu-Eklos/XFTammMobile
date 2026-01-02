using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class GenericExtensions
{
    public static bool IsNullOrWhiteSpace(this object value)
    {
        if (value is string)
            return string.IsNullOrWhiteSpace((string)value);
        else
            return value is null;
    }

    public static bool IsNullOrWhiteSpace<T>(this T value)
    {
        if (value is string)
            return string.IsNullOrWhiteSpace(value as string);
        else
            return value is null;
    }
}
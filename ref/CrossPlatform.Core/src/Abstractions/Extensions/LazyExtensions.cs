using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class LazyExtensions
{
    public static T IfValueCreated<T>(this Lazy<T> item, T defaultValue = default(T))
    {
        return item?.IsValueCreated ?? false ? item.Value : defaultValue;
    }

    public static T IfValueCreated<T>(this Lazy<T> item, Func<T, T> selector, T defaultValue = default(T))
    {
        return item?.IsValueCreated ?? false ? selector(item.Value) : defaultValue;
    }

    public static TResult IfValueCreated<T, TResult>(this Lazy<T> item, Func<T, TResult> selector, TResult defaultValue = default(TResult))
    {
        return item?.IsValueCreated ?? false ? selector(item.Value) : defaultValue;
    }

    public static Lazy<T> AsLazy<T>(this T value)
    {
        return new Lazy<T>(() => value);
    }
}

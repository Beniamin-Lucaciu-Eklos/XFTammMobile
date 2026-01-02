using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class FunctionalExtensions
{
    public static bool AsTrueIf<T>(this T source, Func<T, bool> condition)
    {
        return condition(source);
    }

    /// <summary>
    /// Returns value if source is true, otherwise elseValue
    /// </summary>
    public static TResult IfTrue<TResult>(this bool condition, Func<TResult> value, Func<TResult> elseValue)
    {
        return condition ? value() : elseValue();
    }

    /// <summary>
    /// If condition is true returns value, otherwise elseValue
    /// </summary>
    public static TResult If<TSource, TResult>(this TSource _, bool condition, Func<TResult> value, Func<TResult> elseValue)
    {
        return condition ? value() : elseValue();
    }

    /// <summary>
    /// If condition is true returns value, otherwise elseValue
    /// </summary>
    public static TResult If<TSource, TResult>(this TSource source, Func<TSource, bool> condition, Func<TSource, TResult> value, Func<TSource, TResult> elseValue)
    {
        return condition?.Invoke(source) ?? false ? value(source) : elseValue(source);
    }

    /// <summary>
    /// If condition is true performs action
    /// </summary>
    public static void If<T>(this T source, Func<T, bool> condition, Action<T> action)
    {
        if (condition(source))
            action(source);
    }

    /// <summary>
    /// If source is not null returns source, otherwise defaultValue
    /// </summary>
    public static T IfNull<T>(this T? source, Func<T> defaultValue) where T : struct, IConvertible
    {
        return source ?? defaultValue();
    }

    /// <summary>
    /// If source is not null and <see cref="TrnEnum.Value"/> is not null returns <see cref="TrnEnum.Value"/>, otherwise defaultValue
    /// </summary>
    public static T IfNull<T>(this TrnEnum<T> source, Func<T> defaultValue)
        where T : struct, IConvertible
    {
        return source?.Value ?? defaultValue();
    }

    /// <summary>
    /// If source is not null returns value, otherwise the default value of T
    /// </summary>
    public static T IfNotNull<T>(this T source, Func<T> value)
    {
        return source is not null ? value() : default(T);
    }

    /// <summary>
    /// If source is not null returns value, otherwise elseValue
    /// </summary>
    public static T IfNotNull<T>(this T source, Func<T> value, Func<T> elseValue)
    {
        return source is not null ? value() : elseValue();
    }

    /// <summary>
    /// If source is not null returns value, otherwise the default value of TResult
    /// </summary>
    public static TResult IfNotNull<TSource, TResult>(this TSource source, Func<TSource, TResult> value)
    {
        return source is not null ? value(source) : default(TResult);
    }

    /// <summary>
    /// If source is not null returns value, otherwise elseValue
    /// </summary>
    public static TResult IfNotNull<TSource, TResult>(this TSource source, Func<TSource, TResult> value, Func<TResult> elseValue)
    {
        return source is not null ? value(source) : elseValue();
    }

    /// <summary>
    /// If source is not null performs action, otherwise do nothing
    /// </summary>
    public static void IfNotNull<T>(this T source, Action<T> action)
    {
        if (source is not null)
            action(source);
    }

    /// <summary>
    /// If source is not null returns value, otherwise null
    /// </summary>
    public static IEnumerable<TResult> IfNotNull<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> value)
    {
        return source is not null ? source.Select(value) : null;
    }

    public static T ElementAtOrDefault<T>(this IEnumerable<T> source, int index, Func<T> defaultValue)
    {
        if (source?.Count() > 0)
            return source.ElementAt(index);
        else
            return defaultValue();
    }
}
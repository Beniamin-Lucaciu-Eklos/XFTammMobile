using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class DictionaryExtensions
{
    public static TrnKVPair<T, T> ToKVPair<T>(this T value)
    {
        return new TrnKVPair<T, T>(value, value);
    }

    public static TValue TryGetValue<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key)
    {
        TValue ret;
        dictionary.TryGetValue(key, out ret);
        return ret;
    }

    public static TValue GetOrCreateWithoutLock<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
        where TValue : new()
    {
        TValue ret;
        if (!dictionary.TryGetValue(key, out ret))
        {
            ret = new TValue();
            dictionary[key] = ret;
        }
        return ret;
    }

    public static TValue GetOrCreateWithLock<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
        where TValue : new()
    {
        TValue ret;
        lock (dictionary)
        {
            if (!dictionary.TryGetValue(key, out ret))
            {
                ret = new TValue();
                dictionary[key] = ret;
            }
        }
        return ret;
    }
}
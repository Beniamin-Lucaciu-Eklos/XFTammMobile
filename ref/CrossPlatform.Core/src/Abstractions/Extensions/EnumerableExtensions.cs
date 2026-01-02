using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class EnumerableExtensions
{
    public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    {
        HashSet<TKey> seenKeys = new HashSet<TKey>();

        foreach (TSource element in source)
        {
            if (seenKeys.Add(keySelector(element)))
                yield return element;
        }
    }

    /// <summary>
    /// Projects each element of a sequence into a new form, and filters null values
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="items"></param>
    /// <param name="selector"></param>
    /// <returns></returns>
    public static IEnumerable<TResult> SelectNotNull<TResult>(this IEnumerable<string> items, Func<string, TResult> selector)
    {
        foreach (var item in items)
        {
            var result = selector(item);
            if (result is not null)
            {
                yield return result;
            }
        }
    }

    /// <summary>
    /// Projects each element of a sequence into a new form, and filters null values
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="items"></param>
    /// <param name="selector"></param>
    /// <returns></returns>
    public static IEnumerable<TResult> SelectNotNull<T, TResult>(this IEnumerable<T> items, Func<T, TResult> selector)
        where TResult : class
    {
        foreach (var item in items)
        {
            var result = selector(item);
            if (result is not null)
            {
                yield return result;
            }
        }
    }

    /// <summary>
    /// Projects each element of a sequence into a new form, and filters null values
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="items"></param>
    /// <param name="selector"></param>
    /// <returns></returns>
    public static IEnumerable<TResult> SelectNotNull<T, TResult>(this IEnumerable<T> items, Func<T, TResult?> selector)
        where TResult : struct
    {
        foreach (var item in items)
        {
            var result = selector(item);
            if (result.HasValue)
            {
                yield return result.Value;
            }
        }
    }

    public static int Count(this IEnumerable source)
    {
        if (source is null)
            return 0;

        ICollection collection = source as ICollection;

        if (collection is not null)
            return collection.Count;

        int count = 0;

        IEnumerator e = source.GetEnumerator();
        checked
        {
            while (e.MoveNext()) count++;
        }

        return count;
    }

    public static IEnumerable<T> Each<T>(this IEnumerable<T> source, Action<T> action)
    {
        foreach (var item in source)
            action(item);
        return source;
    }

    public static Task EachAsync<T>(this IEnumerable<T> list, Func<T, Task> function)
    {
        return Task.WhenAll(list.Select(function));
    }

    public async static Task<IEnumerable<TOut>> EachAsync<TIn, TOut>(this IEnumerable<TIn> list, Func<TIn, Task<TOut>> function)
    {
        var loopResult = await Task.WhenAll(list.Select(function)).ConfigureAwait(false);

        return loopResult.ToList().AsEnumerable();
    }

    public static List<T> AddF<T>(this List<T> items, T item)
    {
        items.Add(item);
        return items;
    }

    /// <summary>
    /// Obtains the data as a list; if it is already a list, the original object is returned without
    /// any duplication; otherwise, ToList() is invoked.
    /// </summary>
    /// <typeparam name="T">The type of element in the list.</typeparam>
    /// <param name="source">The enumerable to return as a list.</param>
    public static List<T> AsList<T>(this IEnumerable<T> source)
    {
        return source as List<T> ?? source.ToList();
    }

    public static List<T> EnvelopInList<T>(this T item)
    {
        return new List<T>() { item };
    }

    public static T[] EnvelopInArray<T>(this T item)
    {
        return new T[] { item };
    }

    public static void ClearAndAdd<T>(this List<T> items, params T[] itemsToAdd)
    {
        items.Clear();
        items.AddRange(itemsToAdd);
    }

    public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> enumerator, int size)
    {
        T[] batch = null;
        var count = 0;

        foreach (var item in enumerator)
        {
            if (batch is null)
                batch = new T[size];

            batch[count++] = item;
            if (count != size)
                continue;

            yield return batch;

            batch = null;
            count = 0;
        }

        if (batch is not null && count > 0)
            yield return batch.Take(count).ToArray();
    }

    public static IEnumerable<IEnumerable<T>> Partition<T>(this IEnumerable<T> sequence, int size)
    {
        List<T> partition = new List<T>(size);

        foreach (var item in sequence)
        {
            partition.Add(item);
            if (partition.Count == size)
            {
                yield return partition;
                partition = new List<T>(size);
            }
        }

        if (partition.Count > 0)
            yield return partition;
    }

    public static IEnumerable<IDictionary<T, Y>> PartitionDictionary<T, Y>(this IDictionary<T, Y> sequence, int size)
    {
        Dictionary<T, Y> partition = new Dictionary<T, Y>(size);
        foreach (var item in sequence)
        {
            partition.Add(item.Key, item.Value);
            if (partition.Count == size)
            {
                yield return partition;
                partition = new Dictionary<T, Y>(size);
            }
        }
        if (partition.Count > 0)
            yield return partition;
    }

    /// <summary>
    /// Checks whether enumerable is null or empty
    /// </summary>
    /// <typeparam name="T">The type of the enumerable</typeparam>
    /// <param name="enumerable"></param>
    /// <returns>True if enumerable is null or empty, false otherwise</returns>
    public static bool IsNullOrEmpty(this IEnumerable enumerable)
    {
        return enumerable?.Count() == 0;
    }

    /// <summary>
    /// Checks whether enumerable is null or empty
    /// </summary>
    /// <typeparam name="T">The type of the enumerable</typeparam>
    /// <param name="enumerable"></param>
    /// <returns>True if enumerable is null or empty, false otherwise</returns>
    public static bool IsNullOrEmpty<T>(this IEnumerable<T> enumerable)
    {
        return !enumerable?.Any() ?? true;
    }
}

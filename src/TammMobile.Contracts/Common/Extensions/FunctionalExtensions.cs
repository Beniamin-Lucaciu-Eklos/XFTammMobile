using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace TammMobile.Common.Extensions
{
    public static class FunctionalExtensions
    {
        /// <summary>
        /// Do with checking for nulls
        /// </summary>
        /// <returns>Action if source is not null, default(TResult) otherwise</returns>
        [DebuggerStepThrough]
        public static void With<TSource>(this TSource source, Action<TSource> action)
        {
            if (source != null)
                action(source);
        }

        /// <summary>
        /// Do with checking for nulls
        /// </summary>
        /// <returns>Action if source is not null, default(TResult) otherwise</returns>
        [DebuggerStepThrough]
        public static TResult With<TSource, TResult>(this TSource source, Func<TSource, TResult> action)
        {
            return source.With(action, default(TResult));
        }

        /// <summary>
        /// Do with checking for nulls
        /// </summary>
        /// <returns>Action if source is not null, defaultValue otherwise</returns>
        [DebuggerStepThrough]
        public static TResult With<TSource, TResult>(this TSource source, Func<TSource, TResult> action, TResult defaultValue)
        {
            return source != null && !source.Equals(default(TSource)) ? action(source) : defaultValue;
        }

        [DebuggerStepThrough]
        public static IEnumerable<TResult> With<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> action)
        {
            return source != null ? source.Select(action) : null;
        }

        [DebuggerStepThrough]
        public static TSource ElementAtOrDefault<TSource>(this IEnumerable<TSource> source, int index, TSource defaultValue)
        {
            if (source.With(x => x.Count() > 0))
                return source.ElementAt(index);
            else
                return defaultValue;
        }
    }
}
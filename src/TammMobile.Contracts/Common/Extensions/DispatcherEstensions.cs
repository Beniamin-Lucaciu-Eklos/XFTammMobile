using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Threading;

namespace TammMobile.Common.Extensions
{
    public static class DispatcherEstensions
    {
        public static TResult DispatchByOwn<TResult>(this DispatcherObject source, Func<TResult> func)
        {
            if (source.Dispatcher.CheckAccess())
                return func();

            return (TResult)source.Dispatcher.Invoke(func);
        }

        public static TResult DispatchByOwn<T, TResult>(this T source, Func<T, TResult> func) where T : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                return func(source);

            return (TResult)source.Dispatcher.Invoke(func, source);
        }

        public static TResult DispatchByOwn<TSource, T, TResult>(this TSource source, Func<TSource, T, TResult> func, T param1) where TSource : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                return func(source, param1);

            return (TResult)source.Dispatcher.Invoke(func, source, param1);
        }

        public static TResult DispatchByOwn<TSource, T1, T2, TResult>(this TSource source, Func<TSource, T1, T2, TResult> func, T1 param1, T2 param2) where TSource : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                return func(source, param1, param2);

            return (TResult)source.Dispatcher.Invoke(func, source, param1, param2);
        }

        public static TResult DispatchByOwn<TSource, T1, T2, T3, TResult>(this TSource source, Func<TSource, T1, T2, T3, TResult> func, T1 param1, T2 param2, T3 param3) where TSource : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                return func(source, param1, param2, param3);

            return (TResult)source.Dispatcher.Invoke(func, source, param1, param2, param3);
        }

        public static void DispatchByOwn(this DispatcherObject source, Action action)
        {
            if (source.Dispatcher.CheckAccess())
                action();
            else
                source.Dispatcher.Invoke(action);
        }

        public static void DispatchByOwn<TSource>(this TSource source, Action<TSource> action) where TSource : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                action(source);
            else
                source.Dispatcher.Invoke(action, source);
        }

        public static void DispatchByOwn<TSource, T1>(this TSource source, Action<TSource, T1> action, T1 param1) where TSource : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                action(source, param1);
            else
                source.Dispatcher.Invoke(action, source, param1);
        }

        public static void DispatchByOwn<TSource, T1, T2>(this TSource source, Action<TSource, T1, T2> action, T1 param1, T2 param2) where TSource : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                action(source, param1, param2);
            else
                source.Dispatcher.Invoke(action, source, param1, param2);
        }

        public static void DispatchByOwn<TSource, T1, T2, T3>(this TSource source, Action<TSource, T1, T2, T3> action,
                                                         T1 param1, T2 param2, T3 param3) where TSource : DispatcherObject
        {
            if (source.Dispatcher.CheckAccess())
                action(source, param1, param2, param3);
            else
                source.Dispatcher.Invoke(action, source, param1, param2, param3);
        }
    }
}
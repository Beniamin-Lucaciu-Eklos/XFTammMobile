using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class TaskExtensions
{
    public static Thread CreateLocalizedBackgroundThread<T>(this T obj, Action work, string name) where T : class
    {
        return obj.CreateLocalizedBackgroundThread(work, name, CultureInfo.CurrentCulture);
    }

    public static Thread CreateLocalizedBackgroundThread<T>(this T obj, Action work, string name, CultureInfo culture) where T : class
    {
        Thread newThread = new Thread(new ThreadStart(work));
        newThread.Name = name;
        newThread.IsBackground = true;
        newThread.CurrentCulture = culture;
        newThread.CurrentUICulture = culture;
        return newThread;
    }

    public static void InvokeSafe(this object _, Action perform)
    {
        try
        {
            perform();
        }
        catch
        {
            //nothing to do here
        }
    }

    public static async Task InvokeSafeAsync(this object _, Func<Task> performAsync, Action<Exception> onError = null)
    {
        try
        {
            await performAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            try
            {
                onError?.Invoke(ex);
            }
            catch (Exception exOnError)
            {
                _ = exOnError;
                //nothing to do here
            }
        }
    }

    public static T InvokeSafe<T>(this object _, Func<T> perform)
    {
        try
        {
            return perform();
        }
        catch
        {
            //nothing to do here
        }

        return default;
    }
}
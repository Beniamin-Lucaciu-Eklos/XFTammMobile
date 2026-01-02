using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class WaitHandleExtensions
{
    /// <summary>
    /// this method will not work for a Mutex, because it relies on RegisterWaitForSingleObject, which is documented to work only on wait handles other than Mutex
    /// </summary>
    /// <param name="handle"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private static async Task<bool> WaitOneCoreAsync(WaitHandle handle, TimeSpan timeout, CancellationToken cancellationToken)
    {
        RegisteredWaitHandle registeredHandle = null;
        CancellationTokenRegistration tokenRegistration = default(CancellationTokenRegistration);
        try
        {
            var tcs = new TaskCompletionSource<bool>();

            registeredHandle = ThreadPool.RegisterWaitForSingleObject(
                handle,
                (state, timedOut) => ((TaskCompletionSource<bool>)state).TrySetResult(!timedOut),
                tcs,
                timeout,
                true);

            tokenRegistration = cancellationToken.Register(
                state => ((TaskCompletionSource<bool>)state).TrySetCanceled(),
                tcs);

            bool result = await tcs.Task.ConfigureAwait(false);
            return result;
        }
        finally
        {
            if (registeredHandle is not null)
                registeredHandle.Unregister(null);

            tokenRegistration.Dispose();
        }
    }

    /// <summary>
    /// this method will not work for a Mutex, because it relies on RegisterWaitForSingleObject, which is documented to work only on wait handles other than Mutex
    /// </summary>
    /// <param name="are"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static Task<bool> WaitOneAsync(this AutoResetEvent are, TimeSpan timeout, CancellationToken cancellationToken)
    {
        return WaitOneCoreAsync(are, timeout, cancellationToken);
    }

    /// <summary>
    /// this method will not work for a Mutex, because it relies on RegisterWaitForSingleObject, which is documented to work only on wait handles other than Mutex
    /// </summary>
    /// <param name="are"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static Task<bool> WaitOneAsync(this AutoResetEvent are, CancellationToken cancellationToken)
    {
        return WaitOneCoreAsync(are, Timeout.InfiniteTimeSpan, cancellationToken);
    }

    /// <summary>
    /// this method will not work for a Mutex, because it relies on RegisterWaitForSingleObject, which is documented to work only on wait handles other than Mutex
    /// </summary>
    /// <param name="mre"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static Task<bool> WaitOneAsync(this ManualResetEvent mre, TimeSpan timeout, CancellationToken cancellationToken)
    {
        return WaitOneCoreAsync(mre, timeout, cancellationToken);
    }

    /// <summary>
    /// this method will not work for a Mutex, because it relies on RegisterWaitForSingleObject, which is documented to work only on wait handles other than Mutex
    /// </summary>
    /// <param name="mre"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static Task<bool> WaitOneAsync(this ManualResetEvent mre, CancellationToken cancellationToken)
    {
        return WaitOneCoreAsync(mre, Timeout.InfiniteTimeSpan, cancellationToken);
    }

    /// <summary>
    /// this method will not work for a Mutex, because it relies on RegisterWaitForSingleObject, which is documented to work only on wait handles other than Mutex
    /// </summary>
    /// <param name="mre"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static Task<bool> WaitOneAsync(this ManualResetEventSlim mre, TimeSpan timeout, CancellationToken cancellationToken)
    {
        return WaitOneCoreAsync(mre.WaitHandle, timeout, cancellationToken);
    }

    /// <summary>
    /// this method will not work for a Mutex, because it relies on RegisterWaitForSingleObject, which is documented to work only on wait handles other than Mutex
    /// </summary>
    /// <param name="mre"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static Task<bool> WaitOneAsync(this ManualResetEventSlim mre, CancellationToken cancellationToken)
    {
        return WaitOneCoreAsync(mre.WaitHandle, Timeout.InfiniteTimeSpan, cancellationToken);
    }
}

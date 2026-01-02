using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Devices.Comm;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Core.Comm
{
    public static class CommHelper
    {
        public static async Task ConnectRetryAsync(Func<CancellationToken, Task> connectAsync, int retries, TimeSpan firstRetryTimeout, CancellationToken cancellationToken)
        {
            int retriesCount = retries;

            while (retriesCount-- > -1)
            {
                cancellationToken.ThrowIfCancellationRequested();

                bool firstAttempt = false;// retries - retriesCount == 1;

                try
                {
                    if (firstAttempt)
                    {
                        var cts = new TrnTimedCancellationTokenSource(firstRetryTimeout, cancellationToken);
                        await connectAsync(cts.Token).ConfigureAwait(false);
                    }
                    else
                    {
                        await connectAsync(cancellationToken).ConfigureAwait(false);
                    }

                    break;
                }
                catch (Exception ex) when (ex.IsDeviceTimeoutException())
                {
                    continue;
                }
                catch (OperationCanceledException)
                {
                    if (firstAttempt)
                    {
                        continue;
                    }

                    throw;
                }
                catch (Exception ex)
                {
                    _ = ex;
                    throw;
                }
            }
        }

        public static async Task SafeConnectRetryAsync(Func<CancellationToken, string, Task> connectAsync, int retries, TimeSpan connectionOpenTimeout, CancellationToken cancellationToken, string key)
        {
            while (retries > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    var timedToken = new CancellationTokenSource(connectionOpenTimeout).Token;
                    using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timedToken);

                    await connectAsync(cts.Token, key).ConfigureAwait(false);
                    
                    break;
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _ = ex;
                    continue;
                }
                finally
                {
                    retries--;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnTimedCancellationTokenSource : CancellationTokenSource
    {
        private readonly CancellationTokenSource _cts;
        private readonly CancellationTokenSource _ctsTimeout;

        public TrnTimedCancellationTokenSource(TimeSpan delay, params CancellationToken[] tokens)
        {
            Delay = delay;

            _ctsTimeout = new CancellationTokenSource(delay);

            var allTokens = new List<CancellationToken>
            {
                _ctsTimeout.Token
            };

            allTokens.AddRange(tokens);

            _cts = CreateLinkedTokenSource(allTokens.ToArray());
            _cts.Token.Register(() => Cancel());
        }

        public new void Cancel()
        {
            IsTimeout = _ctsTimeout.IsCancellationRequested;
            base.Cancel();
        }

        public new void Cancel(bool throwOnFirstException)
        {
            IsTimeout = _ctsTimeout.IsCancellationRequested;
            base.Cancel(throwOnFirstException);
        }

        public new void CancelAfter(int millisecondsDelay)
        {
            CancelAfter(TimeSpan.FromMilliseconds(millisecondsDelay));
        }

        public new void CancelAfter(TimeSpan delay)
        {
            if (delay < Delay)
            {
                Delay = delay;
            }

            base.CancelAfter(delay);
        }

        public TimeSpan Delay { get; private set; }

        public bool IsTimeout { get; private set; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cts?.Dispose();
                _ctsTimeout?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
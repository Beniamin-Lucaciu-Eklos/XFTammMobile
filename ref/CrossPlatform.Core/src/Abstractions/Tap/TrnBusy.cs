using System;
using System.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnBusy
    {
        protected bool _isBusy;

        [DebuggerStepThrough]
        public IDisposable Hold()
        {
            bool oldValue = _isBusy;
            _isBusy = true;
            return new TrnDisposableAction(() => _isBusy = oldValue);
        }

        public static implicit operator bool(TrnBusy value)
        {
            return value._isBusy;
        }
    }

    public class TrnBusyAsync
    {
        protected bool _isBusy;

        [DebuggerStepThrough]
        public IAsyncDisposable Hold()
        {
            bool oldValue = _isBusy;
            _isBusy = true;
            return new TrnDisposableActionAsync(() => _isBusy = oldValue);
        }

        public static implicit operator bool(TrnBusyAsync value)
        {
            return value._isBusy;
        }
    }
}

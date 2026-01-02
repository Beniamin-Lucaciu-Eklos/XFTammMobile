using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnNullMetricsProvider : ITrnMetricsProvider
    {
        public bool ForceFlush(int timeoutMilliseconds = Timeout.Infinite)
        {
            return true;
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    //_instruments.Clear();
                    //_underlyingMeter.Dispose();
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}

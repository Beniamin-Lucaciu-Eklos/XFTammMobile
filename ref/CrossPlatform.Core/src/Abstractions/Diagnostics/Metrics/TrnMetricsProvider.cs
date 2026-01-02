using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnMetricsProvider : IDisposable
    {
        bool ForceFlush(int timeoutMilliseconds = Timeout.Infinite);
    }

    [ExcludeFromCodeCoverage]
    public class TrnMetricsProvider : ITrnMetricsProvider
    {
        public virtual bool ForceFlush(int timeoutMilliseconds = Timeout.Infinite)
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
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}

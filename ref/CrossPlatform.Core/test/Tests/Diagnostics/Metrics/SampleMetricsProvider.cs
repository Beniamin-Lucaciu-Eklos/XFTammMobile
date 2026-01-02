using System;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.Metrics
{
    public class SampleMetricsProvider : ITrnMetricsProvider
    {
        public bool ForceFlush(int timeoutMilliseconds = Timeout.Infinite)
        {
            return true;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}

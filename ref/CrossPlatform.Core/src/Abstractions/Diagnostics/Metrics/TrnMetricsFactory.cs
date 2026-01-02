using System;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnMetricsFactory
    {
        ITrnMetrics Build();

        void ForceReload();
    }
}

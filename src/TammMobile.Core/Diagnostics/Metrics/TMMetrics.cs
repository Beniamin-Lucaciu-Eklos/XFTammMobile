using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Diagnostics;

public interface ITMMetrics : ITrnMetrics
{
}

public class TMMetrics : TrnMetrics, ITMMetrics
{
    public TMMetrics(TrnMetricsSettings settings,
                            ITrnMetricsProvider metricsProvider,
                            Dictionary<string, Meter> meters,
                            Dictionary<string, ITrnMetric> metrics)
        : base(settings, metricsProvider, meters, metrics)
    {
    }
}

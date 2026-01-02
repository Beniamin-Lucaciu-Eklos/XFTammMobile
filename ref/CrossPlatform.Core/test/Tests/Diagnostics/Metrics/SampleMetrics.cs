using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.Metrics
{
    public class SampleMetrics : TrnMetrics
    {
        public SampleMetrics(SampleMetricsSettings settings,
                                ITrnMetricsProvider metricsProvider,
                                Dictionary<string, Meter> meters, Dictionary<string, ITrnMetric> metrics)
            : base(settings, metricsProvider, meters, metrics)
        {
        }
    }
}
